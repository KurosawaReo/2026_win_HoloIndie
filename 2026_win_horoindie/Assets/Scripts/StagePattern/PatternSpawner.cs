/*
    - PatternSpawner.cs -
    配置パターンを惑星の表面に巻き付けて、途切れず出し続ける.
*/
#if UNITY_EDITOR
using UnityEditor;
#endif
using System.Collections.Generic;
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
    [Tooltip("最初のパターンを置く角度(0が大玉の位置)")]
    [SerializeField] private float startAngle = 20f;
    [Tooltip("次のパターンを出す角度(見えない奥にする)")]
    [SerializeField] private float spawnAngle = 90f;
    [Tooltip("通り過ぎて消すまでの角度")]
    [SerializeField] private float removeAngle = 90f;

    private const float DefaultLength = 20f; //PatternGizmoが無い時の長さ.

    private Planet rollingPlanet;
    private float nextAngle; //次を置く角度(回転前の基準).

    //出した物と、パターンの終わりの角度.
    private readonly Queue<(float endAngle, List<GameObject> objects)> spawned = new();

    private void Start()
    {
        rollingPlanet = planet.GetComponentInParent<Planet>();
        nextAngle = startAngle;
    }

    private void Update()
    {
        SpawnAhead();
        RemovePassed();
    }

    /// <summary>
    /// 前が空いた分だけ、抽選して出す.
    /// </summary>
    private void SpawnAhead()
    {
        if (patterns.Length == 0) return;

        while (nextAngle - rollingPlanet.Angle <= spawnAngle)
        {
            Spawn(patterns[Random.Range(0, patterns.Length)]);
        }
    }

    /// <summary>
    /// 通り過ぎたパターンを消す.
    /// </summary>
    private void RemovePassed()
    {
        while (spawned.Count > 0 && spawned.Peek().endAngle - rollingPlanet.Angle < -removeAngle)
        {
            foreach (GameObject target in spawned.Dequeue().objects)
            {
                Destroy(target);
            }
        }
    }

    /// <summary>
    /// パターンを1つ出す.
    /// </summary>
    private void Spawn(GameObject pattern)
    {
        float baseAngle = nextAngle - rollingPlanet.Angle; //今の惑星から見た角度.
        List<GameObject> objects = new();

        foreach (Transform child in pattern.transform)
        {
            Vector3 flat = child.localPosition; //X:左右, Y:高さ, Z:奥行き.
            Quaternion rotation = Quaternion.AngleAxis(baseAngle + ToAngle(flat.z), Vector3.right);
            Vector3 position = planet.position + rotation * Vector3.up * (radius + flat.y) + Vector3.right * flat.x;
            GameObject target = Instantiate(child.gameObject, position, rotation * child.localRotation);
            target.transform.SetParent(planet); //惑星と一緒に回す.
            objects.Add(target);
        }

        float length = pattern.TryGetComponent(out PatternGizmo gizmo) ? gizmo.Length : DefaultLength;
        nextAngle += ToAngle(Mathf.Max(length, 1f)); //長さ0の無限ループ対策.
        spawned.Enqueue((nextAngle, objects));
    }

    /// <summary>
    /// 表面の距離を角度に変換する.
    /// </summary>
    private float ToAngle(float distance)
    {
        return distance / radius * Mathf.Rad2Deg;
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
