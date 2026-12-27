/*
	- Fans.cs -
	惑星に沿って手前へ迫ってくる障害物。当たると真上に跳ね上げ、立ち直るまではすり抜ける。
*/
using UnityEngine;

/// <summary>
/// ファンクラス.
/// </summary>
public class Fans : Obstacle
{
	[Header("- move -")]
	[SerializeField, Min(0)] private float moveSpeed = 5.0f; //手前へ進む速さ.
	[SerializeField, Range(0, 180)] private float startAngle = 40.0f; //走り出す角度(大玉が0, 前がプラス).
	[SerializeField, Range(0, 180)] private float stopAngle = 30.0f;  //大玉の後ろで止まる角度.

	[Header("- jump -")]
	[SerializeField, Min(0)] private float jumpHeight = 2.0f;  //跳ね上がる高さ.
	[SerializeField, Min(0.1f)] private float jumpTime = 0.7f; //着地するまでの秒数.

	private Ball ball; //ぶつかる相手.
	private bool isRunning; //走り出したか.

	public override bool IsPassable => planet != null && planet.IsPassing;

	protected override Se HitSe => Se.Fans;

	protected override bool CanPassOnStun => true;

	public Fans()
	{
		stunPower = 1.5f; //障害物より強めを初期値にする.
	}

	public override void Setup(Planet targetPlanet, Player targetPlayer)
	{
		base.Setup(targetPlanet, targetPlayer);
		ball = FindAnyObjectByType<Ball>();
	}

	private void Update()
	{
		if (planet == null || ball == null) return;

		Advance();
	}

	/// <summary>
	/// 惑星を止めて, 大玉を真上に跳ね上げる.
	/// </summary>
	protected override void KnockBack()
	{
		if (planet != null) planet.Halt(jumpTime);
		if (player != null) player.Jump(jumpHeight, jumpTime);
	}

	/// <summary>
	/// 惑星の表面に沿って進み、大玉や障害物の手前で止まる.
	/// </summary>
	private void Advance()
	{
		Vector3 offset = Vector3.ProjectOnPlane(transform.position - planet.transform.position, Planet.ROLL_AXIS);
		float current = Vector3.SignedAngle(Vector3.up, offset, Planet.ROLL_AXIS); //大玉から見た角度.

		if (!isRunning)
		{
			if (current > startAngle || current < -stopAngle) return; //出番の範囲に来るまで待つ.

			isRunning = true;
		}
		else if (current < -stopAngle)
		{
			enabled = false; //通り過ぎたら, 走るのをやめる.
			return;
		}

		//大玉が前に進んだ場合として調べると、近づいた時のめり込みを防げる.
		float step = moveSpeed * Time.deltaTime;
		float distance = ball.LimitMove(Vector3.forward, step, out Obstacle obstacle);
		bool isHit = obstacle == this;

		if (!isHit)
		{
			if (IsBlocked(Vector3.Cross(offset, Planet.ROLL_AXIS).normalized, step)) return; //前が空くまで待つ.

			distance = step;
		}

		float angle = distance / offset.magnitude * Mathf.Rad2Deg;
		transform.RotateAround(planet.transform.position, Planet.ROLL_AXIS, -angle);

		if (isHit) Touch(); //怯みや減点は、障害物の処理に任せる.
	}

	/// <summary>
	/// 進む先に, 他の障害物があるか.
	/// </summary>
	private bool IsBlocked(Vector3 direction, float distance)
	{
		Bounds bounds = hitArea.bounds;
		RaycastHit[] hits = Physics.BoxCastAll(bounds.center, bounds.extents, direction,
			Quaternion.identity, distance + Ball.SKIN, Physics.AllLayers, QueryTriggerInteraction.Collide);

		foreach (RaycastHit hit in hits)
		{
			if (hit.distance <= 0.0f) continue; //最初から重なる物は, 動けなくなるので除く.

			Obstacle target = hit.collider.GetComponentInParent<Obstacle>();
			if (target != null && target != this) return true;
		}

		return false;
	}
}
