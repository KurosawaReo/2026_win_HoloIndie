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

	private const float PREDICT_STEP = 0.05f; //到着の予想で進める秒数.

	private float groundRadius; //回転の中心から地面までの距離.
	private float speed;        //今の速さ(マイナスは後退).
	private float recoverTime;  //立ち直る時刻.
	private float haltTime;     //進みを再開する時刻.
	private float stunPower = 1.0f; //今の怯みの強さ.
	private bool isPassStun;        //すり抜けを許す怯みか.
	private readonly SpeedBoost boost = new(); //前進の加速.

	/// <summary>
	/// 進む速さの倍率(タイトル中などに下げる).
	/// </summary>
	public float SpeedRate { get; set; } = 1.0f;

	/// <summary>
	/// 今の怯み全体の長さの倍率.
	/// </summary>
	public float StunScale => stunScale * stunPower;

	/// <summary>
	/// 開始から回った角度(後退した分は減る).
	/// </summary>
	public float Angle { get; private set; }

	/// <summary>
	/// 当たってから, 立ち直るまでの間か.
	/// </summary>
	public bool IsKnockedBack => Time.time < recoverTime;

	/// <summary>
	/// 迫ってくる相手を, すり抜けられる間か.
	/// </summary>
	public bool IsPassing => isPassStun && IsKnockedBack;

	/// <summary>
	/// 通常の速さで, 1秒に回る角度.
	/// </summary>
	public float AngularSpeed => moveSpeed / groundRadius * Mathf.Rad2Deg;

	/// <summary>
	/// 指定の角度だけ進むのにかかる秒数を, 今の加速も含めて予想する(怯みは含まない).
	/// </summary>
	public float SecondsToRotate(float angle)
	{
		float seconds = 0.0f;
		while (angle > 0.0f)
		{
			float step = AngularSpeed * boost.RateAfter(seconds) * PREDICT_STEP;
			if (step >= angle) return seconds + PREDICT_STEP * angle / step;

			angle -= step;
			seconds += PREDICT_STEP;
		}

		return seconds;
	}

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
	public void StartStun(float power, bool canPass)
	{
		stunPower = power;
		isPassStun = canPass;
		recoverTime = Time.time + (knockSpeed * stunPower + moveSpeed) / recoverPower * StunScale; //下がってから元の速さに戻るまで.
	}

	/// <summary>
	/// 少し後ろに下がらせる.
	/// </summary>
	public void KnockBack()
	{
		speed = -knockSpeed * stunPower;
	}

	/// <summary>
	/// 指定の秒数だけ止め, その後ゆっくり進み直す.
	/// </summary>
	public void Halt(float time)
	{
		speed = 0.0f;
		haltTime = Time.time + time;
		recoverTime = haltTime + moveSpeed / recoverPower * StunScale; //元の速さに戻るまで.
	}

	/// <summary>
	/// 指定の秒数だけ進む速さを上げる(重ねて取ると, 秒数を数え直す).
	/// </summary>
	public void Boost(float rate, float time, float rise, float fall)
	{
		boost.Start(rate, time, rise, fall);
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
		if (isForward == (speed > 0.0f)) speed = 0.0f; //Touchで後退に変わった時は, 消さない.
	}

	/// <summary>
	/// 前に進んだように、惑星と大玉を回す.
	/// </summary>
	private void Advance()
	{
		float power = IsKnockedBack ? recoverPower / StunScale : recoverPower; //怯み中はゆっくり戻る.
		float rate = SpeedRate * boost.Step(); //停止中も, 効果の時間は進める.
		float goal = Time.time < haltTime ? 0.0f : moveSpeed * rate; //停止中は進まない.
		speed = Mathf.MoveTowards(speed, goal, power * Time.deltaTime);
		float distance = ball.LimitMove(Vector3.forward, speed * Time.deltaTime, out Obstacle obstacle);
		if (obstacle != null) Stop(obstacle);

		float angle = distance / groundRadius * Mathf.Rad2Deg;

		Angle += angle;
		transform.Rotate(ROLL_AXIS, -angle, Space.World); //大玉が進む代わりに, 惑星を手前へ回す.
		ball.Roll(distance);
	}
}
