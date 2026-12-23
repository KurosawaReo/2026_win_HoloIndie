/*
    - PatternExampleCreator.cs -
    配置パターンの見本Prefabを作る.
*/
using UnityEditor;
using UnityEngine;

/// <summary>
/// 見本パターン作成クラス.
/// </summary>
public static class PatternExampleCreator
{
    private const string SavePath = "Assets/Prefabs/Pattern_Example.prefab";

    //球の位置(X:左右, Y:高さ, Z:奥行き).
    private static readonly Vector3[] Positions =
    {
        new Vector3(-3f, 1f, 0f),
        new Vector3(3f, 1f, 8f),
        new Vector3(0f, 1f, 16f),
    };

    [MenuItem("Tools/Create Example Pattern")]
    private static void Create()
    {
        GameObject root = new GameObject("Pattern_Example");
        root.AddComponent<PatternGizmo>();

        foreach (Vector3 position in Positions)
        {
            GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sphere.transform.SetParent(root.transform);
            sphere.transform.localPosition = position;
            sphere.transform.localScale = Vector3.one * 2f;
        }

        string path = AssetDatabase.GenerateUniqueAssetPath(SavePath); //上書き防止.
        PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
    }
}
