/*
	- ScoreView.cs -
	スコアを画面に表示して、増えた時の気持ちよさを出す。

	【構成パーツ】
	・駆け上がり(CountUp) : 色は変えない、スコアの数字、前の値から順に増える。
	・跳ね(Hop) : 色は変えない、スコアの数字1つずつ、左から順にぴょこんと跳ねる。
	・色づき(Tint) : 増加は紫色、減点は薄い赤色、スコアの文字全体、染まってから元の色へ戻る。
	・沈み(Dip) : 減点の時、数字が下へ跳ねる。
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

	[Header("- param -")]
	[SerializeField] private float duration = 0.6f;  //演出の秒数.
	[SerializeField] private float jumpRate = 0.15f;  //跳ねる高さ(文字サイズとの割合).
	[SerializeField] private float jumpDelay = 0.1f; //次の数字が跳ねるまでのずれ(演出全体を1とする).
	[SerializeField] private Color effectColor = new Color(0.7f, 0.4f, 1.0f); //増えた時の色(紫).
	[SerializeField] private Color penaltyColor = new Color(1.0f, 0.55f, 0.55f); //減点の色(薄い赤).

	private Color startColor;
	private int fromScore;  //駆け上がりの開始値.
	private int shownScore; //今表示している値.
	private float time;
	private bool isPenalty; //減点の演出中か.

	private void Awake()
	{
		startColor = scoreText.color;
	}

	private void OnEnable()
	{
		ScoreManager.Changed += Refresh;
		shownScore = ScoreManager.Score; //表示した直後は演出なし.
		Show(1.0f);
	}

	private void OnDisable()
	{
		ScoreManager.Changed -= Refresh;
	}

	private void Update()
	{
		if (time >= duration) return;

		time += Time.deltaTime;
		Show(Mathf.Clamp01(time / duration));
	}

	/// <summary>
	/// 加点と減点は演出を始め, リセットはすぐ合わせる.
	/// </summary>
	private void Refresh(int point)
	{
		if (point == 0)
		{
			Show(1.0f);
			return;
		}

		isPenalty = point < 0;
		fromScore = shownScore;
		time = 0.0f;
	}

	/// <summary>
	/// 進み具合(0～1)に合わせて表示する.
	/// </summary>
	private void Show(float rate)
	{
		if (rate >= 1.0f) time = duration;

		shownScore = rate >= 1.0f ? ScoreManager.Score : (int)Mathf.Lerp(fromScore, ScoreManager.Score, rate);
		scoreText.text = ScoreManager.Format(shownScore);
		scoreText.color = Color.Lerp(isPenalty ? penaltyColor : effectColor, startColor, rate);
		TextEffect.Hop(scoreText, rate, isPenalty ? -jumpRate : jumpRate, jumpDelay);
	}
}
