/*
    - PatternSpawner.cs -
    平らに作った配置パターンを、惑星の表面に巻き付けて出す.
*/
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

/// <summary>
/// パターン生成クラス.
/// </summary>
public class PatternSpawner : MonoBehaviour
{
    [Header("- object -\n出す先と、出すパターン")]
    [SerializeField] private Transform planet;
    [Tooltip("平らな床に並べて作ったPrefab")]
    [SerializeField] private GameObject[] patterns;

    [Header("- setting -\n位置の調整用")]
    [Tooltip("惑星の中心から表面までの距離")]
    [SerializeField] private float radius = 40f;
    [Tooltip("出し始める角度(0が大玉の位置)")]
    [SerializeField] private float startAngle = 20f;

    private void Start()
    {
        Spawn(patterns[Random.Range(0, patterns.Length)]);
    }

    /// <summary>
    /// パターンを1つ出す.
    /// </summary>
    private void Spawn(GameObject pattern)
    {
        foreach (Transform child in pattern.transform)
        {
            Vector3 flat = child.localPosition; //X:左右, Y:高さ, Z:奥行き.
            float angle = startAngle + flat.z / radius * Mathf.Rad2Deg; //奥行きを角度に変換.
            Quaternion rotation = Quaternion.AngleAxis(angle, Vector3.right);
            Vector3 position = planet.position + rotation * Vector3.up * (radius + flat.y) + Vector3.right * flat.x;
            Instantiate(child.gameObject, position, rotation * child.localRotation).transform.SetParent(planet); //惑星と一緒に回す.
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (planet == null) return;

        Handles.color = Color.yellow; //半径の確認用.
        Handles.DrawWireDisc(planet.position, Vector3.right, radius);
    }
#endif
}
