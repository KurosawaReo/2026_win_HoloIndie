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

	protected override bool CanHit => planet == null || !planet.IsKnockedBack; //立ち直るまで当たらない.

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

		player.KnockBack(transform.position.x);
		if (player.TryGetComponent(out BounceEffect bounce)) bounce.Play();
	}
}
