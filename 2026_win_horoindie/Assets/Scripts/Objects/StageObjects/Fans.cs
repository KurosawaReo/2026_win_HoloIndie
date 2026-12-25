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

	[Header("- jump -")]
	[SerializeField, Min(0)] private float jumpHeight = 2.0f;  //跳ね上がる高さ.
	[SerializeField, Min(0.1f)] private float jumpTime = 0.7f; //着地するまでの秒数.

	private Planet planet;
	private Ball ball; //ぶつかる相手.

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
		planet = targetPlanet;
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
	/// 惑星の表面に沿って進み、大玉の手前で止まる.
	/// </summary>
	private void Advance()
	{
		//大玉が前に進んだ場合として調べると、近づいた時のめり込みを防げる.
		float distance = ball.LimitMove(Vector3.forward, moveSpeed * Time.deltaTime, out Obstacle obstacle);
		bool isHit = obstacle == this;
		if (!isHit) distance = moveSpeed * Time.deltaTime; //他の障害物には止められない.

		Vector3 offset = transform.position - planet.transform.position;
		float radius = Vector3.ProjectOnPlane(offset, Planet.ROLL_AXIS).magnitude;
		float angle = distance / radius * Mathf.Rad2Deg;
		transform.RotateAround(planet.transform.position, Planet.ROLL_AXIS, -angle);

		if (isHit) Touch(); //怯みや減点は、障害物の処理に任せる.
	}
}
