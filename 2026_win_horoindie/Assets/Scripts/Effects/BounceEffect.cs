/*
	- BounceEffect.cs -
	惑星の中心へ向けてつぶして、ぶつかった時の「ぼよ～ん」を出す。
*/
using UnityEngine;

/// <summary>
/// 弾み演出クラス.
/// </summary>
public class BounceEffect : MonoBehaviour
{
	[Header("- dependency -")]
	[SerializeField] private Planet planet; //つぶれる向きの基準.
	[SerializeField] private Ball ball;     //地面に接する大玉.

	[Header("- param -")]
	[SerializeField] private float strength = 0.35f; //つぶれる強さ.
	[SerializeField] private float duration = 0.7f;  //揺れが収まるまでの秒数.
	[SerializeField] private float count = 2.5f;     //揺れる回数.

	private Transform pivot; //つぶす軸(地面との接点).
	private float time;
	private float slowRate = 1.0f; //揺れを引き伸ばす倍率.
	private float powerRate = 1.0f; //つぶれを強める倍率.

	private void Awake()
	{
		SetupPivot();
		time = duration; //開始時は揺らさない.
	}

	private void Update()
	{
		if (time >= duration) return;

		time += Time.deltaTime / slowRate;
		float rate = Mathf.Clamp01(time / duration);
		float wave = Mathf.Sin(rate * count * Mathf.PI * 2.0f) * (1.0f - rate) * (1.0f - rate) * strength * powerRate;
		float side = 1.0f + wave * 0.6f; //縦につぶれた分, 横に広げる.
		pivot.localScale = new Vector3(side, 1.0f - wave, side);
	}

	/// <summary>
	/// 最初から揺らす.
	/// </summary>
	public void Play(float scale, float power = 1.0f)
	{
		powerRate = power;
		slowRate = scale;
		time = 0.0f;
	}

	/// <summary>
	/// 子を、惑星の外向きに傾けた軸の下へまとめる(見た目の向きは変えない).
	/// </summary>
	private void SetupPivot()
	{
		Vector3 offset = ball.transform.position - planet.transform.position;
		Vector3 up = Vector3.ProjectOnPlane(offset, Planet.ROLL_AXIS).normalized; //左右のずれは除く.

		pivot = new GameObject("BouncePivot").transform;
		pivot.SetPositionAndRotation(ball.transform.position - up * ball.Radius, Quaternion.FromToRotation(Vector3.up, up));

		Transform holder = new GameObject("BounceHolder").transform; //軸の傾きを打ち消す.
		holder.SetPositionAndRotation(pivot.position, transform.rotation);
		holder.SetParent(pivot, true);

		while (transform.childCount > 0)
		{
			transform.GetChild(0).SetParent(holder, true);
		}

		pivot.SetParent(transform, true);
	}
}
