/*
	- BounceEffect.cs -
	伸び縮みさせて、ぶつかった時の「ぼよ～ん」を出す。
*/
using UnityEngine;

/// <summary>
/// 弾み演出クラス.
/// </summary>
public class BounceEffect : MonoBehaviour
{
	[Header("- param -")]
	[SerializeField] private float strength = 0.35f; //つぶれる強さ.
	[SerializeField] private float duration = 0.7f;  //揺れが収まるまでの秒数.
	[SerializeField] private float count = 2.5f;     //揺れる回数.

	private Vector3 startScale;
	private float time;

	private void Awake()
	{
		startScale = transform.localScale;
		time = duration; //開始時は揺らさない.
	}

	private void Update()
	{
		if (time >= duration) return;

		time += Time.deltaTime;
		float rate = Mathf.Clamp01(time / duration);
		float wave = Mathf.Sin(rate * count * Mathf.PI * 2.0f) * (1.0f - rate) * (1.0f - rate) * strength;
		float side = 1.0f + wave * 0.6f; //縦につぶれた分, 横に広げる.
		transform.localScale = Vector3.Scale(startScale, new Vector3(side, 1.0f - wave, side));
	}

	/// <summary>
	/// 最初から揺らす.
	/// </summary>
	public void Play()
	{
		time = 0.0f;
	}
}
