using UnityEngine;
using UnityEditor;
using System.Collections.Generic;

public static class HoloCoinBuilder
{
    static string Locate(string filename)
    {
        var matches = new List<string>();
        foreach (var guid in AssetDatabase.FindAssets(System.IO.Path.GetFileNameWithoutExtension(filename), new[]{"Assets"}))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (string.Equals(System.IO.Path.GetFileName(path), filename, System.StringComparison.OrdinalIgnoreCase))
                matches.Add(path);
        }
        if (matches.Count == 1) return matches[0];
        if (matches.Count == 0)
            Debug.LogError("[HoloCoin 1.1] Assets 内に " + filename + " が見つかりません。ZIP からこのファイルをコピーしてください。");
        else Debug.LogError("[HoloCoin 1.1] " + filename + " が複数あります。使用する1組だけを Assets 内に置いてください。\n" + string.Join("\n",matches));
        return null;
    }
    [MenuItem("Tools/Holo Coin/Create Prefab")]
    static void Build()
    {
        string sp = Locate("HoloCoin.shader");
        string tp = Locate("HoloFace.png");
        if (sp == null || tp == null) return;
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(tp);
        if (!tex)
        {
            Debug.LogError("[HoloCoin 1.1] Texture2D として読み込めません。Texture Type を Default にして Apply 後に再実行してください。 " + tp);
            return;
        }
        AssetDatabase.ImportAsset(sp,ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
        var shader = AssetDatabase.LoadAssetAtPath<Shader>(sp);
        if (!shader)
        {
            Debug.LogError("[HoloCoin 1.1] Shader のインポート失敗 " + sp + " を右クリックして Reimport し、Console の Shader error を確認してください。");
            return;
        }
        if (ShaderUtil.ShaderHasError(shader))
        {
            var log = new System.Text.StringBuilder("[HoloCoin 1.1] Shader error in " + sp);
            foreach (var msg in ShaderUtil.GetShaderMessages(shader))
                log.AppendLine().Append(msg.file).Append(" (line ").Append(msg.line).Append(") ").Append(msg.message);
            Debug.LogError(log.ToString(),shader);
            return;
        }
        var pipeline=UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline;
        if (!pipeline || pipeline.GetType().Name != "UniversalRenderPipelineAsset")
            Debug.LogWarning("[HoloCoin 1.1] 現在の描画設定が URP ではありません。表示には URP が必要です。");
        string parent=sp.Substring(0,sp.LastIndexOf('/'));
        string folder=AssetDatabase.GUIDToAssetPath(AssetDatabase.CreateFolder(parent,"Generated"));
        if (string.IsNullOrEmpty(folder))
        {
            Debug.LogError("[HoloCoin 1.1] 出力フォルダーの作成失敗 " + parent);
            return;
        }
        var mat = new Material(shader) { mainTexture=tex, enableInstancing=true };
        AssetDatabase.CreateAsset(mat,folder+"/Projection.mat");
        var mesh = MakeMesh();
        AssetDatabase.CreateAsset(mesh,folder+"/Disc.asset");
        var root = new GameObject("HoloCoin");
        try
        {
            var col=root.AddComponent<SphereCollider>();
            col.radius=.45f;
            col.isTrigger=true;
            var body=new GameObject("Visual");
            body.transform.SetParent(root.transform,false);
            body.AddComponent<MeshFilter>().sharedMesh=mesh;
            var r=body.AddComponent<MeshRenderer>();
            r.sharedMaterial=mat;
            r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows=false;
            body.AddComponent<HoloCoinMotion>();
            var prefab=PrefabUtility.SaveAsPrefabAsset(root,folder+"/HoloCoin.prefab");
            if (!prefab) { Debug.LogError("[HoloCoin 1.1] Prefab 保存失敗 " + folder); return; }
            Debug.Log("[HoloCoin 1.1] 作成完了 " + folder + "/HoloCoin.prefab",prefab);
            Selection.activeObject=prefab;
            EditorGUIUtility.PingObject(prefab);
        }
        finally { Object.DestroyImmediate(root); }
    }
    static Mesh MakeMesh()
    {
        const int n=64;
        var v=new List<Vector3>();
        var uv=new List<Vector2>();
        var tri=new List<int>();
        v.Add(Vector3.zero);
        uv.Add(new Vector2(.49f,.51f));
        for(int j=0;j<=n;j++)
        {
            float u=(float)j/n, a=u*Mathf.PI*2;
            float x=Mathf.Cos(a), y=Mathf.Sin(a);
            int k=v.Count;
            v.Add(new Vector3(.6f*x,.6f*y,0));
            uv.Add(new Vector2(.49f+.49f*x,.51f+.49f*y));
            for(int s=0;s<2;s++)
            {
                v.Add(new Vector3(.5f*x,.5f*y,(s-.5f)*.055f));
                uv.Add(new Vector2(2+u,s));
            }
            if(j<n) tri.AddRange(new[]{0,k+3,k,k+1,k+4,k+2,k+2,k+4,k+5});
        }
        var m=new Mesh {name="Hologram Disc"};
        m.SetVertices(v);
        m.SetUVs(0,uv);
        m.SetTriangles(tri,0);
        m.RecalculateNormals();
        m.RecalculateBounds();
        return m;
    }
}
