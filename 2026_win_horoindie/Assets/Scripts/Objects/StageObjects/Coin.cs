/*
	- Coin.cs -
	取るとスコアが増える。
*/
using UnityEngine;

/// <summary>
/// コインクラス.
/// </summary>
public class Coin : StageObjectBase
{
	[Header("- param -")]
	[SerializeField] private int score = 100; //得点.

	protected override void OnHit()
	{
		ScoreManager.Add(score);
		gameObject.SetActive(false);
	}
}
