/*
	- Mic.cs -
	取ると大玉の移動が速くなる。
*/
using UnityEngine;

/// <summary>
/// マイククラス.
/// </summary>
public class Mic : Item
{
	[Header("- param -\n取った時の加速")]
	[SerializeField, Min(0.1f)] private float sideRate = 1.3f;    //左右の速さの倍率(1なら変化なし).
	[SerializeField, Min(0.1f)] private float forwardRate = 1.3f; //進む速さの倍率(1なら変化なし).
	[SerializeField, Min(0.0f)] private float boostTime = 5.0f;   //加速し始めてから, 戻り始めるまでの秒数(0なら終了まで).
	[SerializeField, Min(0.01f)] private float boostRise = 0.5f; //最高速になるまでの秒数.
	[SerializeField, Min(0.01f)] private float boostFall = 1.0f; //元の速さに戻るまでの秒数.

	private Planet planet; //進む速さを上げる相手.

	protected override Se HitSe => Se.Mic;

	protected override bool CanRotate => false; //正面を向けたまま浮かせる.

	public override void Setup(Planet targetPlanet, Player targetPlayer)
	{
		base.Setup(targetPlanet, targetPlayer);
		planet = targetPlanet;
	}

	protected override void OnGet()
	{
		if (player == null || !player.CanControl) return; //タイトル中と, 直接置いた物は加速しない.

		float time = boostTime > 0.0f ? boostTime : float.PositiveInfinity;
		player.Boost(sideRate, time, boostRise, boostFall);
		planet.Boost(forwardRate, time, boostRise, boostFall);
	}
}
