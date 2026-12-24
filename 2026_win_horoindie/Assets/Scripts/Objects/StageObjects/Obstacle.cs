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

	private Planet planet;
	private Player player;

	public override void Setup(Planet targetPlanet, Player targetPlayer)
	{
		planet = targetPlanet;
		player = targetPlayer;
	}

	protected override bool CanHit => false; //触れた通知ではなく, 止められた時に反応する.

	/// <summary>
	/// 大玉を止めた時の反応(立ち直るまでは止めるだけ).
	/// </summary>
	public void Touch()
	{
		if (planet != null)
		{
			if (planet.IsKnockedBack) return;

			planet.StartStun();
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
	private void KnockBack()
	{
		if (planet != null) planet.KnockBack();
		if (player == null) return;

		float scale = planet != null ? planet.StunScale : 1.0f;
		player.KnockBack(transform.position.x, scale);
		if (player.TryGetComponent(out BounceEffect bounce)) bounce.Play(scale);
	}
}
