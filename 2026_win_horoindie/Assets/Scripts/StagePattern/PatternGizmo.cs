/*
    - PatternGizmo.cs -
    配置パターンの範囲と出方を設定して、範囲をScene画面に表示する。
*/
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

/// <summary>
/// パターン設定クラス.
/// </summary>
public class PatternGizmo : MonoBehaviour
{
    [Header("- setting -\nパターンの範囲")]
    [Tooltip("左右の幅")]
    [SerializeField] private float width = 10f;
    [Tooltip("始まりから終わりまでの長さ")]
    [SerializeField] private float length = 20f;

    [Header("- option -\n本編での出方(タイトル中は無視)")]
    [Tooltip("本編の前半に出すか")]
    [SerializeField] private bool firstHalf = true;
    [Tooltip("本編の後半に出すか")]
    [SerializeField] private bool secondHalf = true;
    [Tooltip("出やすさの倍率(2なら2倍, 0なら出ない)")]
    [SerializeField, Min(0f)] private float rate = 1f;

    /// <summary>
    /// パターンの長さ.
    /// </summary>
    public float Length => length;

    public bool FirstHalf => firstHalf;   //前半に出すか.
    public bool SecondHalf => secondHalf; //後半に出すか.
    public float Rate => rate;            //出やすさの倍率.

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = new Color(0f, 1f, 1f, 0.15f); //範囲の床.
        Gizmos.DrawCube(new Vector3(0f, 0f, length * 0.5f), new Vector3(width, 0f, length));
        Gizmos.color = Color.white;
        Gizmos.DrawWireCube(new Vector3(0f, 0f, length * 0.5f), new Vector3(width, 0f, length));

        DrawLine(0f, Color.green, "始まり");
        DrawLine(length, Color.red, "終わり");
    }

    /// <summary>
    /// 名前付きの横線を引く.
    /// </summary>
    private void DrawLine(float z, Color color, string label)
    {
        Vector3 left = new Vector3(-width * 0.5f, 0f, z);
        Gizmos.color = color;
        Gizmos.DrawLine(left, new Vector3(width * 0.5f, 0f, z));
        Handles.Label(transform.TransformPoint(left), label);
    }
#endif
}
