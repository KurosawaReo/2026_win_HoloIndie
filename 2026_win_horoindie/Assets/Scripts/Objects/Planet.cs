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
	[SerializeField, Min(0.1f)] private float stunScale = 1.3f; //怯み全体の長さの倍率.

	private float groundRadius; //回転の中心から地面までの距離.
	private float speed;        //今の速さ(マイナスは後退).
	private float recoverTime;  //立ち直る時刻.

	/// <summary>
	/// 進む速さの倍率(タイトル中などに下げる).
	/// </summary>
	public float SpeedRate { get; set; } = 1.0f;

	/// <summary>
	/// 怯み全体の長さの倍率.
	/// </summary>
	public float StunScale => stunScale;

	/// <summary>
	/// 開始から回った角度(後退した分は減る).
	/// </summary>
	public float Angle { get; private set; }

	/// <summary>
	/// 当たってから, 立ち直るまでの間か.
	/// </summary>
	public bool IsKnockedBack => Time.time < recoverTime;

	/// <summary>
	/// 通常の速さで, 1秒に回る角度.
	/// </summary>
	public float AngularSpeed => moveSpeed / groundRadius * Mathf.Rad2Deg;

	private void Start()
	{
		speed = moveSpeed * SpeedRate;
		MeasureGround();
	}

	private void Update()
	{
		Advance();
	}

	/// <summary>
	/// 立ち直るまでの時間を数え始める(止められても延びない).
	/// </summary>
	public void StartStun()
	{
		recoverTime = Time.time + (knockSpeed + moveSpeed) / recoverPower * stunScale; //下がってから元の速さに戻るまで.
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
	/// 障害物に当たって止まる(はじかれた時は, そのまま下がる).
	/// </summary>
	private void Stop(Obstacle obstacle)
	{
		bool isForward = speed > 0.0f;
		obstacle.Touch();
		if (isForward == (speed > 0.0f)) speed = 0.0f;
	}

	/// <summary>
	/// 前に進んだように、惑星と大玉を回す.
	/// </summary>
	private void Advance()
	{
		float power = IsKnockedBack ? recoverPower / stunScale : recoverPower; //怯み中はゆっくり戻る.
		speed = Mathf.MoveTowards(speed, moveSpeed * SpeedRate, power * Time.deltaTime);
		float distance = ball.LimitMove(Vector3.forward, speed * Time.deltaTime, out Obstacle obstacle);
		if (obstacle != null) Stop(obstacle);

		float angle = distance / groundRadius * Mathf.Rad2Deg;

		Angle += angle;
		transform.Rotate(ROLL_AXIS, -angle, Space.World);
		ball.Roll(distance);
	}
}
