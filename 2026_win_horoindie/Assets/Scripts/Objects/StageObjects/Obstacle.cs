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
	[SerializeField] private int penalty = 50; //ぶつかった時の減点.

	private Planet planet;
	private Player player;

	public override void Setup(Planet targetPlanet, Player targetPlayer)
	{
		planet = targetPlanet;
		player = targetPlayer;
	}

	protected override void OnHit()
	{
		ScoreManager.AddPenalty(penalty);
		KnockBack();
		if (player != null && player.TryGetComponent(out BounceEffect bounce)) bounce.Play();
	}

	private void OnTriggerStay(Collider other)
	{
		if (other.GetComponentInParent<Ball>() == null) return;

		KnockBack(); //重なっている間は押し戻し続ける(めり込み対策).
	}

	/// <summary>
	/// 大玉を後ろと横へはじく.
	/// </summary>
	private void KnockBack()
	{
		if (planet != null) planet.KnockBack();
		if (player != null) player.KnockBack(transform.position.x);
	}
}
