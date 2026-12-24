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
    [Header("- dependency -\n出す先と、はじく相手")]
    [SerializeField] private Planet planet;
    [Tooltip("障害物がはじくプレイヤー")]
    [SerializeField] private Player player;

    [Header("- object -\n出すパターン")]
    [Tooltip("平らな床に並べて作ったPrefab")]
    [SerializeField] private PatternGizmo[] patterns;
    [Tooltip("タイトル中だけ流すPrefab")]
    [SerializeField] private PatternGizmo[] titlePatterns;

    [Header("- setting -\n位置の調整用")]
    [Tooltip("惑星の中心から表面までの距離")]
    [SerializeField] private float radius = 40f;
    [Tooltip("最初のパターンを置く角度(0が大玉の位置)")]
    [SerializeField] private float startAngle = 20f;
    [Tooltip("次のパターンを出す角度(見えない奥にする)")]
    [SerializeField] private float spawnAngle = 90f;
    [Tooltip("通り過ぎて消すまでの角度")]
    [SerializeField] private float removeAngle = 90f;

    private float nextAngle; //次を置く角度(回転前の基準).
    private bool isGame;     //本編を流すか.

    //出した物と、パターンの終わりの角度.
    private readonly Queue<(float endAngle, List<GameObject> objects)> spawned = new();

    private void Start()
    {
        nextAngle = startAngle;
    }

    private void Update()
    {
        SpawnAhead();
        RemovePassed();
    }

    /// <summary>
    /// これ以降に出すパターンを、本編用にする.
    /// </summary>
    public void StartGame()
    {
        isGame = true;
    }

    /// <summary>
    /// 前が空いた分だけ、抽選して出す.
    /// </summary>
    private void SpawnAhead()
    {
        PatternGizmo[] targets = isGame ? patterns : titlePatterns;
        if (targets.Length == 0) return;

        while (nextAngle - planet.Angle <= spawnAngle)
        {
            Spawn(targets[Random.Range(0, targets.Length)]);
        }
    }

    /// <summary>
    /// 通り過ぎたパターンを消す.
    /// </summary>
    private void RemovePassed()
    {
        while (spawned.Count > 0 && spawned.Peek().endAngle - planet.Angle < -removeAngle)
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
    private void Spawn(PatternGizmo pattern)
    {
        float baseAngle = nextAngle - planet.Angle; //今の惑星から見た角度.
        List<GameObject> objects = new();

        foreach (Transform child in pattern.transform)
        {
            Vector3 flat = child.localPosition; //X:左右, Y:高さ, Z:奥行き.
            Quaternion rotation = Quaternion.AngleAxis(baseAngle + ToAngle(flat.z), Vector3.right);
            Vector3 position = planet.transform.position + rotation * Vector3.up * (radius + flat.y) + Vector3.right * flat.x;
            GameObject target = Instantiate(child.gameObject, position, rotation * child.localRotation);
            target.transform.SetParent(planet.transform); //惑星と一緒に回す.
            if (target.TryGetComponent(out StageObjectBase stageObject)) stageObject.Setup(planet, player);
            objects.Add(target);
        }

        nextAngle += ToAngle(Mathf.Max(pattern.Length, 1f)); //長さ0の無限ループ対策.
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
        Handles.DrawWireDisc(planet.transform.position, Vector3.right, radius);
    }
#endif
}
