/*
	- TransitionFade.cs -
	画面を指定の色で覆って、次のシーンへ自然につなぐ。
*/
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// フェード演出クラス.
/// </summary>
public class TransitionFade : TransitionEffect
{
	[Header("- param -")]
	[SerializeField] private Color fadeColor = Color.white; //覆う色.
	[SerializeField] private float fadeTime = 1.0f;         //覆いきるまでの秒数.

	/// <summary>
	/// 画面を少しずつ覆う.
	/// </summary>
	public override IEnumerator Play()
	{
		CanvasGroup group = CreateScreen();

		for (float time = 0.0f; time < fadeTime; time += Time.deltaTime)
		{
			group.alpha = Mathf.SmoothStep(0.0f, 1.0f, time / fadeTime); //緩急を付ける.
			yield return null;
		}

		group.alpha = 1.0f;
		yield return null; //覆いきった画面を1回表示する.
	}

	/// <summary>
	/// 全画面を覆う透明な板を作る.
	/// </summary>
	private CanvasGroup CreateScreen()
	{
		GameObject canvasObject = new GameObject("FadeCanvas", typeof(Canvas), typeof(CanvasGroup));
		Canvas canvas = canvasObject.GetComponent<Canvas>();
		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.sortingOrder = short.MaxValue; //他のUIより手前に出す.

		Image image = new GameObject("FadeImage", typeof(Image)).GetComponent<Image>();
		image.color = fadeColor;

		RectTransform rect = image.rectTransform;
		rect.SetParent(canvasObject.transform, false);
		rect.anchorMin = Vector2.zero;
		rect.anchorMax = Vector2.one;
		rect.sizeDelta = Vector2.zero; //画面の大きさに合わせる.

		CanvasGroup group = canvasObject.GetComponent<CanvasGroup>();
		group.alpha = 0.0f;
		return group;
	}
}
