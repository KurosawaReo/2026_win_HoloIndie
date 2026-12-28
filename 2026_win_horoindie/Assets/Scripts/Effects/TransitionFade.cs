/*
	- TransitionFade.cs -
	画面を指定の色で覆ったり明けたりして、シーンを自然につなぐ。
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
	[SerializeField] private bool isFadeInOnStart = true;    //シーンの始めに明けるか.
	[SerializeField] private float fadeInTime = 0.6f;       //明けきるまでの秒数.
	[SerializeField] private VideoLoadWaiter videoWaiter;    //明ける前に待つ動画(空欄なら待たない).

	private IEnumerator Start()
	{
		if (!isFadeInOnStart) yield break;

		CanvasGroup group = CreateScreen();
		group.alpha = 1.0f;
		if (videoWaiter != null) yield return videoWaiter.Wait();
		yield return null; //読み込み直後の時間の飛びを避ける.
		yield return Fade(group, 1.0f, 0.0f, fadeInTime);
		Destroy(group.gameObject);
	}

	/// <summary>
	/// 画面を少しずつ覆う.
	/// </summary>
	public override IEnumerator Play()
	{
		CanvasGroup group = CreateScreen();
		yield return Fade(group, 0.0f, 1.0f, fadeTime);
		yield return null; //覆いきった画面を1回表示する.
	}

	/// <summary>
	/// 緩急を付けて透明度を変える.
	/// </summary>
	private IEnumerator Fade(CanvasGroup group, float from, float to, float duration)
	{
		for (float time = 0.0f; time < duration; time += Time.deltaTime)
		{
			group.alpha = Mathf.SmoothStep(from, to, time / duration);
			yield return null;
		}

		group.alpha = to;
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
