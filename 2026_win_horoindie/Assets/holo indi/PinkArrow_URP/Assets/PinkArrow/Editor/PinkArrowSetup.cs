using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace PinkArrow
{
    public static class PinkArrowSetup
    {
        [MenuItem("Tools/Pink Arrow/Apply to Selected")]
        static void Apply()
        {
            var go = Selection.activeGameObject;
            if (!go || Selection.gameObjects.Length!=1 || EditorUtility.IsPersistent(go))
            {
                Debug.LogError("Hierarchy で矢印だけの親、または結合済みの矢印を1つ選択してください。");
                return;
            }
            var list = go.GetComponentsInChildren<MeshRenderer>(true)
                .Where(r=>r.GetComponent<MeshFilter>() && r.GetComponent<MeshFilter>().sharedMesh).ToArray();
            if (list.Length==0 || list.Any(r=>r.sharedMaterials.Length>1 || r.isPartOfStaticBatch))
            {
                Debug.LogError("矢印専用の MeshRenderer が必要です。複数マテリアルや Static Batching は外してください。",go);
                return;
            }
            var shader = Shader.Find("PinkArrow/Hologram");
            if (!shader || ShaderUtil.ShaderHasError(shader))
            {
                if (shader) foreach (var msg in ShaderUtil.GetShaderMessages(shader))
                    Debug.LogError(msg.file+" ("+msg.line+") "+msg.message,shader);
                Debug.LogError("PinkArrow.shader と URP の設定を確認してください。"); return;
            }
            string path = AssetDatabase.GenerateUniqueAssetPath("Assets/PinkArrowGlow.mat");
            var mat = new Material(shader);
            AssetDatabase.CreateAsset(mat,path);
            Undo.IncrementCurrentGroup();
            int group = Undo.GetCurrentGroup();
            Undo.SetCurrentGroupName("Apply Pink Arrow");
            var flow = go.GetComponent<PinkArrowFlow>();
            if (!flow) flow = Undo.AddComponent<PinkArrowFlow>(go);
            Undo.RecordObject(flow,"Configure Pink Arrow");
            flow.targets = list;
            flow.steps = list.Length > 1 && list.Length <= 16 ? list.Length : 0;
            foreach (var r in list)
            {
                Undo.RecordObject(r,"Assign Pink Arrow");
                r.sharedMaterial = mat;
                r.shadowCastingMode = ShadowCastingMode.Off;
                r.receiveShadows = false;
                PrefabUtility.RecordPrefabInstancePropertyModifications(r);
                if ((GameObjectUtility.GetStaticEditorFlags(r.gameObject) & StaticEditorFlags.BatchingStatic)!=0)
                    Debug.LogWarning("PinkArrow: Batching Static をオフにしてください。",r);
            }
            PrefabUtility.RecordPrefabInstancePropertyModifications(flow);
            flow.Refresh();
            Undo.CollapseUndoOperations(group);
            AssetDatabase.SaveAssets();
            Debug.Log("Pink Arrow 適用完了 ("+list.Length+" Renderer)  "+path,mat);
        }
    }
}
