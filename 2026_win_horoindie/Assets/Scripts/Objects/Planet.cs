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

	[Header("- dependency -")]
	[SerializeField] private Ball ball; //中心で転がす大玉.

	[Header("- param -")]
	[SerializeField] private float moveSpeed = 15.0f; //道を進む速さ.
	[SerializeField] private float knockSpeed = 10.0f;    //はじかれた直後に下がる速さ.
	[SerializeField] private float recoverPower = 40.0f; //元の速さに戻る勢い.

	private float groundRadius; //回転の中心から地面までの距離.
	private float speed;        //今の速さ(マイナスは後退).

	/// <summary>
	/// 開始から回った角度(後退した分は減る).
	/// </summary>
	public float Angle { get; private set; }

	/// <summary>
	/// はじかれてから, 元の速さに戻るまでの間か.
	/// </summary>
	public bool IsKnockedBack => speed < moveSpeed;

	private void Start()
	{
		speed = moveSpeed;
		MeasureGround();
	}

	private void Update()
	{
		Advance();
	}

	/// <summary>
	/// 少し後ろに下がらせる.
	/// </summary>
	public void KnockBack()
	{
		speed = -knockSpeed;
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
		speed = Mathf.MoveTowards(speed, moveSpeed, recoverPower * Time.deltaTime);
		float distance = speed * Time.deltaTime;

		float angle = distance / groundRadius * Mathf.Rad2Deg;

		Angle += angle;
		transform.Rotate(ROLL_AXIS, -angle, Space.World);
		ball.Roll(distance);
	}
}
