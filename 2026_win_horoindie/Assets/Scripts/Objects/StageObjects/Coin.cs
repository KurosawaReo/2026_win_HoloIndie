/*
	- Coin.cs -
	取るとスコアが増える。ふわふわ浮いて左右に向きを振り、時々回る。
*/
using UnityEngine;

/// <summary>
/// コインクラス.
/// </summary>
public class Coin : StageObjectBase
{
	[Header("- param -")]
	[SerializeField] private int score = 100; //得点.
	[SerializeField] private float floatHeight = 0.25f;   //上に浮く高さ.
	[SerializeField, Min(0.1f)] private float floatTime = 1.6f;    //上下1往復の秒数.
	[SerializeField, Min(0.1f)] private float spinInterval = 3.0f; //回り始める間隔.
	[SerializeField, Min(0.1f)] private float spinTime = 0.7f;     //1回転の秒数.
	[SerializeField] private float swayAngle = 25.0f; //左右に向きを振る角度.
	[SerializeField, Min(0.1f)] private float swayTime = 3.0f; //左右1往復の秒数.

	private Transform visual;     //動かす見た目(当たり判定は動かさない).
	private Vector3 basePosition; //見た目の元の位置.
	private Quaternion baseRotation; //見た目の元の向き.
	private float timeOffset;     //コインごとの動きのずれ.
	private Vector3 spinCenter;  //回る中心(コインから見た位置).

	protected override Se HitSe => Se.Coin;

	protected override void OnViewReady(Transform view)
	{
		if (view == null) return;

		visual = view;
		basePosition = view.localPosition;
		baseRotation = view.localRotation;
		Renderer shape = view.GetComponentInChildren<Renderer>();
		spinCenter = transform.InverseTransformPoint(shape != null ? shape.bounds.center : view.position); //軸がずれたモデルでも, その場で回す.
		timeOffset = Random.value * spinInterval; //全部が同時に回らないようにする.
	}

	private void Update()
	{
		if (visual == null) return;

		float time = Time.time + timeOffset;
		float height = (1.0f - Mathf.Cos(time / floatTime * Mathf.PI * 2.0f)) * 0.5f * floatHeight; //地面に埋まらないよう上だけ.
		float spin = Mathf.SmoothStep(0.0f, 360.0f, (time % spinInterval) / spinTime); //時々1回転.
		float sway = Mathf.Sin(time / swayTime * Mathf.PI * 2.0f) * swayAngle; //ゆっくり左右に振り続ける.
		float angle = spin + sway;

		visual.localPosition = basePosition; //毎回, 元の形から動かす.
		visual.localRotation = baseRotation;
		visual.RotateAround(transform.TransformPoint(spinCenter), transform.up, angle);
		visual.position += transform.up * height; //親の大きさに左右されない距離で浮かせる.
	}

	protected override void OnHit()
	{
		ScoreManager.Add(score);
		gameObject.SetActive(false);
	}
}
