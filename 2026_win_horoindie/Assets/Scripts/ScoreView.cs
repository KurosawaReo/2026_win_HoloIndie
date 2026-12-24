/*
	- ScoreView.cs -
	スコアを画面に表示して、増えた時の気持ちよさを出す。

	【構成パーツ】
	・駆け上がり(CountUp) : 色は変えない、スコアの数字、前の値から順に増える。
	・跳ね(Hop) : 色は変えない、スコアの数字1つずつ、左から順にぴょこんと跳ねる。
	・色づき(Tint) : 紫色、スコアの文字全体、染まってから元の色へ戻る。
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
	[SerializeField] private float jumpRate = 0.3f;  //跳ねる高さ(文字サイズとの割合).
	[SerializeField] private float jumpDelay = 0.1f; //次の数字が跳ねるまでのずれ(演出全体を1とする).
	[SerializeField] private Color effectColor = new Color(0.7f, 0.4f, 1.0f); //増えた時の色(紫).

	private Color startColor;
	private int fromScore;  //駆け上がりの開始値.
	private int shownScore; //今表示している値.
	private float time;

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
	/// 増えた時は演出を始め、それ以外はすぐ合わせる.
	/// </summary>
	private void Refresh()
	{
		if (ScoreManager.Score > shownScore)
		{
			fromScore = shownScore;
			time = 0.0f;
			return;
		}

		shownScore = ScoreManager.Score;
		Show(1.0f);
	}

	/// <summary>
	/// 進み具合(0～1)に合わせて表示する.
	/// </summary>
	private void Show(float rate)
	{
		if (rate >= 1.0f) time = duration;

		shownScore = rate >= 1.0f ? ScoreManager.Score : (int)Mathf.Lerp(fromScore, ScoreManager.Score, rate);
		scoreText.text = ScoreManager.Format(shownScore);
		scoreText.color = Color.Lerp(effectColor, startColor, rate);
		Hop(rate);
	}

	/// <summary>
	/// 左の数字から順に跳ねさせる.
	/// </summary>
	private void Hop(float rate)
	{
		scoreText.ForceMeshUpdate(); //跳ねる前の形に戻す.

		TMP_TextInfo info = scoreText.textInfo;
		float length = Mathf.Max(1.0f - jumpDelay * (info.characterCount - 1), 0.1f); //1文字が跳ねる長さ.

		for (int i = 0; i < info.characterCount; i++)
		{
			TMP_CharacterInfo character = info.characterInfo[i];
			if (!character.isVisible) continue;

			float progress = Mathf.Clamp01((rate - jumpDelay * i) / length);
			Vector3 offset = Vector3.up * (Mathf.Sin(progress * Mathf.PI) * scoreText.fontSize * jumpRate);
			Vector3[] vertices = info.meshInfo[character.materialReferenceIndex].vertices;

			for (int v = 0; v < 4; v++)
			{
				vertices[character.vertexIndex + v] += offset;
			}
		}

		scoreText.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
	}
}
