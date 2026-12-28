/*
	- RankingView.cs -
	タイトル画面に、上位のスコアを表示する。
*/
using TMPro;
using UnityEngine;

/// <summary>
/// ランキング表示クラス.
/// </summary>
public class RankingView : MonoBehaviour
{
	[Header("- dependency -")]
	[SerializeField] private TMP_Text[] scoreTexts; //1位から順の数字(順位の画像の子にする).

	[Header("- param -")]
	[SerializeField, Range(1, RankingManager.COUNT)] private int showCount = 3; //表示する順位の数.

	private void Start()
	{
		int[] scores = RankingManager.Load();
		int count = Mathf.Min(scoreTexts.Length, scores.Length);

		for (int i = 0; i < count; i++)
		{
			scoreTexts[i].text = ScoreManager.Format(scores[i]);
			scoreTexts[i].transform.parent.gameObject.SetActive(i < showCount); //画像ごと出し消しする.
		}
	}
}
