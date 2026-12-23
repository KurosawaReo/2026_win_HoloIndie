/*
	- Planet.cs -
	惑星を回し続けて、大玉が道を進んでいるように見せる。
*/
using UnityEngine;

/// <summary>
/// 惑星クラス.
/// </summary>
public class Planet : MonoBehaviour
{
	public static readonly Vector3 ROLL_AXIS = Vector3.right; //大玉が前に転がる軸.

	[Header("- object -")]
	[SerializeField] private Ball ball; //中心で転がす大玉.

	[Header("- param -")]
	[SerializeField] private float moveSpeed = 15.0f; //道を進む速さ.

	private float groundRadius; //回転の中心から地面までの距離.

	private void Start()
	{
		MeasureGround();
	}

	private void Update()
	{
		Advance();
	}

	/// <summary>
	/// 大玉の初期位置から、地面までの距離を測る.
	/// </summary>
	private void MeasureGround()
	{
		Vector3 offset = ball.transform.position - transform.position;
		groundRadius = Vector3.ProjectOnPlane(offset, ROLL_AXIS).magnitude - ball.Radius; //左右のずれは除く.
	}

	/// <summary>
	/// 前に進んだように、惑星と大玉を回す.
	/// </summary>
	private void Advance()
	{
		float distance = moveSpeed * Time.deltaTime;

		transform.Rotate(ROLL_AXIS, -distance / groundRadius * Mathf.Rad2Deg, Space.World);
		ball.Roll(distance);
	}
}
