/*
	- ScoreView.cs -
	今のスコアを画面に表示する。
*/
using TMPro;
using UnityEngine;

/// <summary>
/// スコア表示クラス.
/// </summary>
public class ScoreView : MonoBehaviour
{
	[Header("- dependency -")]
	[SerializeField] private TMP_Text scoreText; //数字を出すText.

	private void OnEnable()
	{
		ScoreManager.Changed += Refresh;
		Refresh();
	}

	private void OnDisable()
	{
		ScoreManager.Changed -= Refresh;
	}

	/// <summary>
	/// 表示を今のスコアに合わせる.
	/// </summary>
	private void Refresh()
	{
		scoreText.text = ScoreManager.ScoreText;
	}
}
