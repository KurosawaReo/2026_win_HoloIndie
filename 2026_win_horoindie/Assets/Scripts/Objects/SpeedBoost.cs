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
	/// 指定の秒数後の倍率を予想する(途中で取り直さない場合).
	/// </summary>
	public float RateAfter(float delay)
	{
		float rising = Mathf.Clamp(endTime - Time.time, 0.0f, delay); //上がり続ける秒数.
		float futureLevel = Mathf.Min(1.0f, level + rising / riseTime);
		futureLevel = Mathf.Max(0.0f, futureLevel - (delay - rising) / fallTime);
		return ToRate(futureLevel);
	}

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
		return ToRate(level);
	}

	/// <summary>
	/// 効き具合を倍率にする(変わり始めと終わりは, なめらか).
	/// </summary>
	private float ToRate(float value)
	{
		return Mathf.Lerp(1.0f, maxRate, Mathf.SmoothStep(0.0f, 1.0f, value));
	}
}
