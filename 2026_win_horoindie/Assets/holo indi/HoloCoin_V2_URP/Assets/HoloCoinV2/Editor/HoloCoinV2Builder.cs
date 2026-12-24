using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace HoloCoinV2.Editor
{
    public static class HoloCoinV2Builder
    {
        const string ShaderName = "HoloCoinV2/Projection";
        [Serializable] class Part { public string name; public float[] vertices; public int[] triangles; }
        [Serializable] class Geometry { public Part[] parts; }

        [MenuItem("Tools/Holo Coin V2/Create Prefab")]
        static void Create()
        {
            string output = null;
            GameObject root = null, burstRoot = null;
            try
            {
                string source = FindFile("HoloCoinGeometry.json");
                string shaderPath = FindFile("HoloProjectionV2.shader");
                var json = AssetDatabase.LoadAssetAtPath<TextAsset>(source);
                if (!json) throw new InvalidOperationException("JSON を TextAsset として読み込めません: " + source);
                var geometry = JsonUtility.FromJson<Geometry>(json.text);
                if (geometry == null || geometry.parts == null || geometry.parts.Length != 3)
                    throw new InvalidOperationException("メッシュデータが不正です: " + source);
                AssetDatabase.ImportAsset(shaderPath,ImportAssetOptions.ForceSynchronousImport);
                var shader = AssetDatabase.LoadAssetAtPath<Shader>(shaderPath);
                if (!shader || shader.name != ShaderName)
                    throw new InvalidOperationException("Shader の読み込みに失敗: " + shaderPath);
                if (ShaderUtil.ShaderHasError(shader))
                {
                    var details = new System.Text.StringBuilder("Shader コンパイルエラー: " + shaderPath);
                    foreach (var message in ShaderUtil.GetShaderMessages(shader))
                        details.AppendLine().Append(message.file).Append(":").Append(message.line).Append(" ").Append(message.message);
                    throw new InvalidOperationException(details.ToString());
                }
                var pipeline = GraphicsSettings.currentRenderPipeline;
                if (!pipeline || pipeline.GetType().Name != "UniversalRenderPipelineAsset")
                    throw new InvalidOperationException("現在の Quality / Graphics の Render Pipeline Asset を URP に設定してください。");

                string parent = Path.GetDirectoryName(source).Replace('\\','/');
                output = AssetDatabase.GUIDToAssetPath(AssetDatabase.CreateFolder(parent,"Generated"));
                if (string.IsNullOrEmpty(output)) throw new InvalidOperationException("出力フォルダーの作成に失敗。");

                var pink = SaveMaterial(shader,output,"Pink",new Color(1f,.10f,.38f,1),2.5f,1f,.22f,3000,true);
                var white = SaveMaterial(shader,output,"White",new Color(1f,.83f,.94f,1),2.1f,1f,.13f,3000,true);
                var glass = SaveMaterial(shader,output,"Glass",new Color(1f,.18f,.48f,1),1.0f,.14f,.75f,3010,false);
                var fxMat = SaveMaterial(shader,output,"Burst",new Color(1f,.24f,.57f,1),2.9f,.8f,.1f,3020,false);
                var whiteFx = SaveMaterial(shader,output,"BurstWhite",new Color(1f,.9f,.98f,1),2.5f,.8f,.05f,3020,false);

                burstRoot = new GameObject("HoloCoinV2_Burst");
                var fx = burstRoot.AddComponent<HoloCoinV2Burst>();
                var fxRing = MakeBurstMesh(false);
                var fxSpark = MakeBurstMesh(true);
                AssetDatabase.CreateAsset(fxRing,output+"/BurstRing.asset");
                AssetDatabase.CreateAsset(fxSpark,output+"/BurstSpark.asset");
                fx.renderers = new Renderer[] {
                    Attach(burstRoot.transform,"PulseRing",fxRing,fxMat),
                    Attach(burstRoot.transform,"Sparks",fxSpark,whiteFx)
                };
                var burstSaved = PrefabUtility.SaveAsPrefabAsset(burstRoot,output+"/HoloCoinV2_Burst.prefab");
                if (!burstSaved) throw new InvalidOperationException("取得エフェクト Prefab の保存に失敗。");

                root = new GameObject("HoloCoinV2");
                var collider = root.AddComponent<SphereCollider>();
                collider.radius = .25f;
                collider.isTrigger = true;
                var visual = new GameObject("Visual");
                visual.transform.SetParent(root.transform,false);
                visual.AddComponent<HoloCoinV2Motion>();
                int triangleCount = 0;
                var names = new HashSet<string>();
                foreach (var part in geometry.parts)
                {
                    if (part == null || !names.Add(part.name))
                        throw new InvalidOperationException("重複または空のパーツ。");
                    Material mat;
                    switch(part.name)
                    {
                        case "PinkRing": mat = pink; break;
                        case "WhiteNote": mat = white; break;
                        case "GlassDisc": mat = glass; break;
                        default: throw new InvalidOperationException("未対応のパーツ: " + part.name);
                    }
                    Mesh mesh = CreateMesh(part);
                    triangleCount += part.triangles.Length / 3;
                    AssetDatabase.CreateAsset(mesh,output+"/"+part.name+".asset");
                    Attach(visual.transform,part.name,mesh,mat);
                }
                var pickup = root.AddComponent<HoloCoinV2Pickup>();
                pickup.visual = visual.transform;
                pickup.burstPrefab = burstSaved.GetComponent<HoloCoinV2Burst>();
                var saved = PrefabUtility.SaveAsPrefabAsset(root,output+"/HoloCoinV2.prefab");
                if (!saved) throw new InvalidOperationException("コイン Prefab の保存に失敗。");
                AssetDatabase.SaveAssets();
                Selection.activeObject = saved;
                EditorGUIUtility.PingObject(saved);
                Debug.Log("[HoloCoin V2] 完成 " + triangleCount + " 三角形 / " + output,saved);
            }
            catch(Exception ex)
            {
                Debug.LogError("[HoloCoin V2] " + ex + (string.IsNullOrEmpty(output) ? "" : "\n途中出力: " + output));
            }
            finally
            {
                if (root) UnityEngine.Object.DestroyImmediate(root);
                if (burstRoot) UnityEngine.Object.DestroyImmediate(burstRoot);
            }
        }

        static string FindFile(string filename)
        {
            var paths = new List<string>();
            foreach(var guid in AssetDatabase.FindAssets(Path.GetFileNameWithoutExtension(filename),new[]{"Assets"}))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (Path.GetFileName(path).Equals(filename,StringComparison.OrdinalIgnoreCase))
                    paths.Add(path);
            }
            if (paths.Count != 1)
                throw new InvalidOperationException(filename + " が " + paths.Count + " 個見つかりました。1個だけ Assets 内に配置してください。\n" + string.Join("\n",paths));
            return paths[0];
        }

        static Material SaveMaterial(Shader shader,string folder,string name,Color color,float emission,float opacity,float scan,int queue,bool depth)
        {
            var m = new Material(shader) { name = name, renderQueue = queue };
            m.SetColor("_GlowColor",color);
            m.SetFloat("_Emission",emission);
            m.SetFloat("_Opacity",opacity);
            m.SetFloat("_ScanStrength",scan);
            m.SetFloat("_DepthWrite",depth ? 1f : 0f);
            m.SetFloat("_Cull",0f);
            if (name.StartsWith("Burst",StringComparison.Ordinal))
            {
                m.SetFloat("_SweepStrength",0f);
                m.SetFloat("_ScanStrength",0f);
            }
            AssetDatabase.CreateAsset(m,folder+"/"+name+".mat");
            return m;
        }

        static Mesh CreateMesh(Part p)
        {
            if (p.vertices == null || p.vertices.Length == 0 || p.vertices.Length % 3 != 0 ||
                p.triangles == null || p.triangles.Length == 0 || p.triangles.Length % 3 != 0)
                throw new InvalidOperationException("不正な配列: " + p.name);
            var v = new Vector3[p.vertices.Length/3];
            for(int i=0;i<v.Length;i++) v[i] = new Vector3(p.vertices[3*i],p.vertices[3*i+1],p.vertices[3*i+2]);
            foreach(int t in p.triangles)
                if(t<0 || t>=v.Length) throw new InvalidOperationException("頂点番号の範囲外: "+p.name);
            return MeshFrom(v,p.triangles,p.name);
        }

        static Mesh MeshFrom(Vector3[] v,int[] indices,string name)
        {
            var mesh = new Mesh {name=name, vertices=v, triangles=indices};
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        static MeshRenderer Attach(Transform parent,string name,Mesh mesh,Material mat)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent,false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            r.lightProbeUsage = LightProbeUsage.Off;
            r.reflectionProbeUsage = ReflectionProbeUsage.Off;
            return r;
        }

        static Mesh MakeBurstMesh(bool sparks)
        {
            var v = new List<Vector3>();
            var tri = new List<int>();
            int n = sparks ? 8 : 64;
            for(int j=0;j<n;j++)
            {
                int k = v.Count;
                float a = j * Mathf.PI * 2 / n;
                Vector3 r = new Vector3(Mathf.Cos(a),Mathf.Sin(a),0);
                Vector3 tangent = new Vector3(-r.y,r.x,0);
                if (sparks)
                {
                    Vector3 center = r * .24f;
                    v.Add(center-r*.014f); v.Add(center+tangent*.006f);
                    v.Add(center+r*.014f); v.Add(center-tangent*.006f);
                }
                else
                {
                    float b = (j+1)*Mathf.PI*2/n;
                    Vector3 q = new Vector3(Mathf.Cos(b),Mathf.Sin(b),0);
                    v.Add(r*.213f);v.Add(r*.220f);v.Add(q*.220f);v.Add(q*.213f);
                }
                tri.AddRange(new[]{k,k+1,k+2,k,k+2,k+3});
            }
            return MeshFrom(v.ToArray(),tri.ToArray(),sparks?"BurstSpark":"BurstRing");
        }
    }
}
