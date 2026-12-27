/*
	- SpeedBoost.cs -
	一時的な加速の倍率を、ゆるやかに上げ下げする。
*/
using UnityEngine;

/// <summary>
/// 加速の倍率クラス.
/// </summary>
public class SpeedBoost
{
	private float maxRate = 1.0f;  //効果が最大の時の倍率.
	private float riseTime = 1.0f; //最大になるまでの秒数.
	private float fallTime = 1.0f; //元に戻るまでの秒数.
	private float endTime;         //戻り始める時刻.
	private float level;           //効き具合(0で通常, 1で最大).

	/// <summary>
	/// 効果中か(元の速さに戻りきるまで含む).
	/// </summary>
	public bool IsActive => Time.time < endTime || level > 0.0f;

	/// <summary>
	/// 効き具合(演出の強さにも使う).
	/// </summary>
	public float Level => level;

	/// <summary>
	/// 加速を始める(効果中なら, 今の速さから続ける).
	/// </summary>
	public void Start(float rate, float duration, float rise, float fall)
	{
		maxRate = rate;
		riseTime = rise;
		fallTime = fall;
		endTime = Time.time + duration;
	}

	/// <summary>
	/// 1フレーム進めて, 今の倍率を返す(毎フレーム1回だけ呼ぶ).
	/// </summary>
	public float Step()
	{
		bool isRising = Time.time < endTime;
		level = Mathf.MoveTowards(level, isRising ? 1.0f : 0.0f, Time.deltaTime / (isRising ? riseTime : fallTime));
		return Mathf.Lerp(1.0f, maxRate, Mathf.SmoothStep(0.0f, 1.0f, level)); //変わり始めと終わりを, なめらかにする.
	}
}
