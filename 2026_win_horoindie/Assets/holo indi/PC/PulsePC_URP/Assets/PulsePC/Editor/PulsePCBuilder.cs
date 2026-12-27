using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

internal static class PulsePCBuilder
{
    const string Dir = "Assets/PulsePC/";
    [MenuItem("Tools/Pulse PC/Create URP Prefab")]
    static void Build()
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        var model = AssetDatabase.LoadAssetAtPath<GameObject>(Dir+"PulsePC.fbx");
        var atlas = AssetDatabase.LoadAssetAtPath<Texture2D>(Dir+"PulseAtlas.png");
        if (!shader || !model || !atlas)
        {
            Debug.LogError("URP Lit と Assets/PulsePC の FBX、PNG を確認してください。");
            return;
        }
        var root = (GameObject)PrefabUtility.InstantiatePrefab(model);
        try
        {
            foreach (var r in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                var slots = r.sharedMaterials;
                for (int i=0;i<slots.Length;i++)
                {
                    string id = slots[i] ? slots[i].name : "";
                    var mesh = r.GetComponent<MeshFilter>().sharedMesh;
                    if (i < mesh.subMeshCount)
                    {
                        // Fallback for the supplied FBX when Unity remaps material names.
                        switch (mesh.GetIndexCount(i)/3)
                        {
                            case 1194: id="PC_Body"; break;
                            case 200: id="RGB_Fans"; break;
                            case 76: id="RGB_Core"; break;
                            case 56: id="RGB_Trim"; break;
                            case 4: id="PC_Glass"; break;
                        }
                    }
                    string path = Dir+id+".mat";
                    if (id!="PC_Glass" && id!="PC_Body" && id!="RGB_Core" && id!="RGB_Fans" && id!="RGB_Trim")
                    {
                        Debug.LogError("FBX Material Creation Mode と Material Naming (From Model's Material) を確認してください。 " + id);
                        return;
                    }
                    var m = AssetDatabase.LoadAssetAtPath<Material>(path);
                    if (!m)
                    {
                        m = new Material(shader) {name=id};
                        if (id=="PC_Body")
                        {
                            m.SetTexture("_BaseMap",atlas);
                            m.SetFloat("_Smoothness",.51f);
                            m.SetFloat("_Metallic",.31f);
                        }
                        else if (id=="PC_Glass")
                        {
                            m.SetFloat("_Surface",1);
                            m.SetFloat("_Blend",0);
                            m.SetFloat("_ZWrite",0);
                            m.SetFloat("_SrcBlend",(int)BlendMode.SrcAlpha);
                            m.SetFloat("_DstBlend",(int)BlendMode.OneMinusSrcAlpha);
                            m.SetFloat("_SrcBlendAlpha",(int)BlendMode.One);
                            m.SetFloat("_DstBlendAlpha",(int)BlendMode.OneMinusSrcAlpha);
                            m.SetColor("_BaseColor",new Color(.15f,.2f,.36f,.14f));
                            m.SetFloat("_Smoothness",.92f);
                            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                            m.SetOverrideTag("RenderType","Transparent");
                            m.SetShaderPassEnabled("ShadowCaster",false);
                            m.renderQueue = (int)RenderQueue.Transparent;
                        }
                        else
                        {
                            var tint=id=="RGB_Core"? new Color(.05f,.55f,1f) :
                                id=="RGB_Fans"? new Color(1f,.018f,.23f) : new Color(.63f,.04f,1f);
                            m.SetColor("_BaseColor",tint);
                            m.SetColor("_EmissionColor",tint*4f);
                            m.EnableKeyword("_EMISSION");
                            m.globalIlluminationFlags=MaterialGlobalIlluminationFlags.None;
                        }
                        AssetDatabase.CreateAsset(m,path);
                    }
                    slots[i]=m;
                    if(id=="PC_Glass") r.shadowCastingMode=ShadowCastingMode.Off;
                }
                r.sharedMaterials=slots;
                PrefabUtility.RecordPrefabInstancePropertyModifications(r);
            }
            root.name="PulsePC_URP";
            var output=AssetDatabase.GenerateUniqueAssetPath(Dir+"PulsePC_URP.prefab");
            var prefab=PrefabUtility.SaveAsPrefabAsset(root,output);
            AssetDatabase.SaveAssets();
            EditorGUIUtility.PingObject(prefab);
            Debug.Log("Pulse PC を生成しました " + output,prefab);
        }
        finally { Object.DestroyImmediate(root); }
    }
}
