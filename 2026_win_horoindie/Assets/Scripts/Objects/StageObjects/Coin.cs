/*
	- Coin.cs -
	取るとスコアが増える。
*/
using UnityEngine;

/// <summary>
/// コインクラス.
/// </summary>
public class Coin : Item
{
	[Header("- param -")]
	[SerializeField] private int score = 100; //得点.

	protected override Se HitSe => Se.Coin;

	protected override void OnGet()
	{
		ScoreManager.Add(score);
	}
}
