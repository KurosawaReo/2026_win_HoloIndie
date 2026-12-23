/*
	- Ball.cs -
	大玉を進んだ分だけ転がす。
*/
using UnityEngine;

/// <summary>
/// 大玉クラス.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class Ball : MonoBehaviour
{
	/// <summary>
	/// 大玉の半径.
	/// </summary>
	public float Radius => transform.lossyScale.y * 0.5f;

	private void Start()
	{
		SetupBody();
	}

	/// <summary>
	/// 進んだ距離の分だけ転がす.
	/// </summary>
	public void Roll(float distance)
	{
		transform.Rotate(Planet.ROLL_AXIS, distance / Radius * Mathf.Rad2Deg, Space.World);
	}

	/// <summary>
	/// 物理で動かないようにする(当たり判定は残る).
	/// </summary>
	private void SetupBody()
	{
		GetComponent<Rigidbody>().isKinematic = true;
	}
}
