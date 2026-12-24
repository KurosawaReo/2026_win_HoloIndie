/*
	- ResultView.cs -
	リザルトを順番にテンポよく出して、遊んだ結果を見やすく伝える。
*/
using System;
using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// リザルト表示クラス.
/// </summary>
public class ResultView : MonoBehaviour
{
	/// <summary>
	/// 見出しと数字の1行分.
	/// </summary>
	[Serializable]
	private class Row
	{
		public TMP_Text label;
		public TMP_Text score;
	}

	[Header("- dependency -")]
	[SerializeField] private RectTransform panel;     //最初に出る画面全体.
	[SerializeField] private RectTransform character; //跳ねるキャラ.
	[SerializeField] private Row[] rows;              //スコア, ペナルティ, ごうけいの順.

	[Header("- se -\n空欄なら鳴らさない")]
	[SerializeField] private string popSe = "";    //行が出る音.
	[SerializeField] private string finishSe = ""; //ごうけいが出た音.

	[Header("- param -")]
	[SerializeField] private float startScale = 0.9f;    //出る前の大きさ.
	[SerializeField] private float panelTime = 0.2f;     //画面が出る秒数.
	[SerializeField] private float slideTime = 0.15f;    //見出しが入る秒数.
	[SerializeField] private float slideDistance = 30.0f; //見出しが入る距離.
	[SerializeField] private float countTime = 0.4f;     //数字が増える秒数.
	[SerializeField] private float interval = 0.1f;      //次の行までの間.
	[SerializeField] private float totalInterval = 0.3f; //ごうけい前の間.
	[SerializeField] private float jumpRate = 0.15f;      //数字が跳ねる高さ.
	[SerializeField] private float jumpDelay = 0.1f;     //次の数字が跳ねるまでのずれ.
	[SerializeField] private float hopHeight = 30.0f;    //キャラが跳ねる高さ.

	private CanvasGroup panelGroup; //画面全体の透明度.
	private Vector2 characterPosition;
	private float hopScale = 1.0f; //喜ぶ時は大きく跳ねる.

	private void Awake()
	{
		characterPosition = character.anchoredPosition;
		panel.localScale = Vector3.one * startScale;

		if (!panel.TryGetComponent(out panelGroup)) panelGroup = panel.gameObject.AddComponent<CanvasGroup>();
		panelGroup.alpha = 0.0f;

		foreach (Row row in rows)
		{
			row.label.alpha = 0.0f;
			row.score.alpha = 0.0f;
		}
	}

	private void Start()
	{
		StartCoroutine(Play());
	}

	private void Update()
	{
		HopCharacter();
	}

	/// <summary>
	/// 画面, 各行の順に再生する.
	/// </summary>
	private IEnumerator Play()
	{
		int[] points = { ScoreManager.Earned, ScoreManager.Penalty, ScoreManager.Score };
		int count = Mathf.Min(rows.Length, points.Length);

		yield return Animate(panelTime, rate =>
		{
			panel.localScale = Vector3.one * Mathf.Lerp(startScale, 1.0f, rate);
			panelGroup.alpha = rate;
		});

		for (int i = 0; i < count; i++)
		{
			bool isTotal = i == count - 1;
			yield return new WaitForSeconds(isTotal ? totalInterval : interval);
			PlaySe(popSe);
			yield return SlideIn(rows[i].label);
			yield return CountUp(rows[i].score, points[i]);
		}

		PlaySe(finishSe);
		hopScale = 2.5f;
	}

	/// <summary>
	/// 見出しを, 少し左から入れる.
	/// </summary>
	private IEnumerator SlideIn(TMP_Text label)
	{
		RectTransform rect = label.rectTransform;
		Vector2 end = rect.anchoredPosition;
		Vector2 start = end + Vector2.left * slideDistance;

		yield return Animate(slideTime, rate =>
		{
			rect.anchoredPosition = Vector2.Lerp(start, end, rate);
			label.alpha = rate;
		});
	}

	/// <summary>
	/// 本編のスコアと同じように, 増やしながら跳ねさせる.
	/// </summary>
	private IEnumerator CountUp(TMP_Text text, int point)
	{
		yield return Animate(countTime, rate =>
		{
			text.text = ScoreManager.Format((int)Mathf.Lerp(0.0f, point, rate));
			text.alpha = Mathf.Clamp01(rate * 3.0f); //最初の3分の1で現れる.
			TextEffect.Hop(text, rate, jumpRate, jumpDelay);
		});
	}

	/// <summary>
	/// 指定の秒数をかけて, 0から1まで進める.
	/// </summary>
	private IEnumerator Animate(float duration, Action<float> show)
	{
		for (float time = 0.0f; time < duration; time += Time.deltaTime)
		{
			show(time / duration);
			yield return null;
		}

		show(1.0f);
	}

	/// <summary>
	/// ぴょんぴょん跳ねて, 着地でつぶれる.
	/// </summary>
	private void HopCharacter()
	{
		float height = Mathf.Abs(Mathf.Sin(Time.time * 4.0f)); //0が着地.
		float squash = Mathf.Max(0.0f, 0.3f - height) * 0.6f;

		character.anchoredPosition = characterPosition + Vector2.up * (height * hopHeight * hopScale);
		character.localScale = new Vector3(1.0f + squash, 1.0f - squash, 1.0f);
	}

	private void PlaySe(string seName)
	{
		if (string.IsNullOrEmpty(seName) || SoundManager.Instance == null) return;

		SoundManager.Instance.PlaySe(seName);
	}
}
