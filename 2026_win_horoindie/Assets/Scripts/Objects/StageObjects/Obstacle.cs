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

	protected Planet planet; //怯ませて止める相手.

	public override void Setup(Planet targetPlanet, Player targetPlayer)
	{
		base.Setup(targetPlanet, targetPlayer);
		planet = targetPlanet;
	}

	protected override Se HitSe => Se.Obstacle;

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
	/// ぶつかる直前に, ふっとばせるなら飛ばす(飛ばした時は, 大玉を止めない).
	/// </summary>
	public virtual bool TryBlowAway() => false;

	/// <summary>
	/// 大玉を止めた時の反応(立ち直るまでは止めるだけ).
	/// </summary>
	public void Touch()
	{
		if (planet != null)
		{
			if (planet.IsKnockedBack) return; //怯み中の連続減点と, 怯みの延長を防ぐ.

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

		float scale = planet != null ? planet.StunScale : 1.0f; //惑星と大玉の怯みの長さを揃える.
		player.KnockBack(transform.position.x, scale);
		player.Bounce(scale);
	}
}
