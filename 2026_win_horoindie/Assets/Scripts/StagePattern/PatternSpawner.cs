/*
    - PatternSpawner.cs -
    配置パターンを惑星の表面に巻き付けて、途切れず出し続ける.
*/
#if UNITY_EDITOR
using UnityEditor;
#endif
using System.Collections;
using System.Collections.Generic;
using System;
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
    [Tooltip("終了の何秒前までに、全部が大玉を通過するか")]
    [SerializeField] private float passMargin = 0.5f;

    [Tooltip("タイトル中に回る速さの倍率")]
    [SerializeField] private float titleSpeedRate = 0.5f;

    private float nextAngle; //次を置く角度(回転前の基準).
    private bool isGame;     //本編を流すか.
    private bool isStopped;  //新しく出すのをやめたか.
    private float passLimit = float.PositiveInfinity; //通過し終える期限の時刻.

    //出した物と、パターンの終わりの角度.
    private readonly Queue<(float endAngle, List<GameObject> objects)> spawned = new();

    private void Awake()
    {
        planet.SpeedRate = titleSpeedRate; //タイトル中はゆっくり回す.
    }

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
    /// タイトルの速さから元の速さへ近づける(rateは0～1).
    /// </summary>
    public void SpeedUp(float rate)
    {
        planet.SpeedRate = Mathf.Lerp(titleSpeedRate, 1.0f, rate);
    }

    /// <summary>
    /// 本編用に切り替えて, タイトル中に出した物を縮めて消す.
    /// </summary>
    public IEnumerator SwitchToGame(float duration)
    {
        isGame = true;
        nextAngle = planet.Angle + spawnAngle; //本編は見えない奥から出し直す.
        return ShrinkAll(duration);
    }

    /// <summary>
    /// 終了までの秒数を受け取り, 間に合う物だけ出すようにする.
    /// </summary>
    public void SetEndTime(float seconds)
    {
        passLimit = Time.time + seconds - passMargin;
    }

    /// <summary>
    /// 新しく出すのをやめる(出ている物は流し続ける).
    /// </summary>
    public void StopSpawn()
    {
        isStopped = true;
    }

    /// <summary>
    /// 出ている物を, 当たらないようにしてから縮めて消す.
    /// </summary>
    public IEnumerator ShrinkAll(float duration)
    {
        List<(Transform target, Vector3 scale)> targets = new();

        //先に取り出して, 縮めている間に出た物は残す.
        while (spawned.Count > 0)
        {
            foreach (GameObject item in spawned.Dequeue().objects)
            {
                if (item == null) continue;

                foreach (Collider hitArea in item.GetComponentsInChildren<Collider>())
                {
                    hitArea.enabled = false;
                }

                targets.Add((item.transform, item.transform.localScale));
            }
        }

        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            foreach (var (target, scale) in targets)
            {
                if (target != null) target.localScale = scale * (1f - time / duration);
            }

            yield return null;
        }

        foreach (var (target, _) in targets)
        {
            if (target != null) Destroy(target.gameObject);
        }
    }

    /// <summary>
    /// 前が空いた分だけ、抽選して出す.
    /// </summary>
    private void SpawnAhead()
    {
        PatternGizmo[] targets = isGame ? patterns : titlePatterns;
        if (isStopped || targets.Length == 0) return;

        while (nextAngle - planet.Angle <= spawnAngle)
        {
            PatternGizmo[] candidates = Array.FindAll(targets, CanPass);
            if (candidates.Length == 0) return; //どれも間に合わない.

            Spawn(candidates[UnityEngine.Random.Range(0, candidates.Length)]);
        }
    }

    /// <summary>
    /// 今出すと, 期限までに終わりが大玉を通過するか.
    /// </summary>
    private bool CanPass(PatternGizmo pattern)
    {
        float endAngle = nextAngle + ToAngle(Mathf.Max(pattern.Length, 1f)) - planet.Angle; //大玉から終わりまでの角度.
        return Time.time + endAngle / planet.AngularSpeed <= passLimit;
    }

    /// <summary>
    /// 通り過ぎたパターンを消す.
    /// </summary>
    private void RemovePassed()
    {
        while (spawned.Count > 0 && spawned.Peek().endAngle - planet.Angle < -removeAngle)
        {
            RemoveOldest();
        }
    }

    /// <summary>
    /// 一番古いパターンを消す.
    /// </summary>
    private void RemoveOldest()
    {
        foreach (GameObject target in spawned.Dequeue().objects)
        {
            Destroy(target);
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
