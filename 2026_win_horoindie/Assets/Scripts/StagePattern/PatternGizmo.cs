/*
    - PatternGizmo.cs -
    配置パターンの範囲を、Scene画面に表示する.
*/
#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;

/// <summary>
/// パターン範囲表示クラス.
/// </summary>
public class PatternGizmo : MonoBehaviour
{
    [Header("- setting -\nパターンの範囲")]
    [Tooltip("左右の幅")]
    [SerializeField] private float width = 10f;
    [Tooltip("始まりから終わりまでの長さ")]
    [SerializeField] private float length = 20f;

    /// <summary>
    /// パターンの長さ.
    /// </summary>
    public float Length => length;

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
