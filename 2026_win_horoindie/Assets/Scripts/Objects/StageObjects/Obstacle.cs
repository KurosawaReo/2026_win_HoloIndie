/*
	- Obstacle.cs -
	大玉をはじいて、進むのを邪魔する。
*/
using UnityEngine;

/// <summary>
/// 障害物クラス.
/// </summary>
public class Obstacle : StageObjectBase
{
	[Header("- param -")]
	[SerializeField] private bool isKnockBack = true; //ぶつかった時に怯ませるか.
	[SerializeField, Min(0)] private int penalty = 50; //ぶつかった時の減点(0なら引かない).
	[SerializeField, Min(0.1f)] protected float stunPower = 1.0f; //怯みの強さ(下がる速さと長さの倍率).

	protected Planet planet;
	protected Player player;

	public override void Setup(Planet targetPlanet, Player targetPlayer)
	{
		planet = targetPlanet;
		player = targetPlayer;
	}

	protected override Se HitSe => Se.Obstacle;

	protected override bool CanPlaySe => player == null || player.CanControl; //タイトル中は鳴らさない.

	protected override bool CanHit => false; //触れた通知ではなく, 止められた時に反応する.

	/// <summary>
	/// 今はすり抜けられるか.
	/// </summary>
	public virtual bool IsPassable => false;

	/// <summary>
	/// 当たって怯んでいる間, すり抜けを許すか.
	/// </summary>
	protected virtual bool CanPassOnStun => false;

	/// <summary>
	/// 大玉を止めた時の反応(立ち直るまでは止めるだけ).
	/// </summary>
	public void Touch()
	{
		if (planet != null)
		{
			if (planet.IsKnockedBack) return;

			planet.StartStun(stunPower, CanPassOnStun);
		}

		Hit();
	}

	protected override void OnHit()
	{
		if (penalty > 0) ScoreManager.Add(-penalty);
		if (isKnockBack) KnockBack();
	}

	/// <summary>
	/// 大玉を後ろと横へはじく.
	/// </summary>
	protected virtual void KnockBack()
	{
		if (planet != null) planet.KnockBack();
		if (player == null) return;

		float scale = planet != null ? planet.StunScale : 1.0f;
		player.KnockBack(transform.position.x, scale);
		player.Bounce(scale);
	}
}
