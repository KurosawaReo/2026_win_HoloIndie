/*
	- ScoreManager.cs -
	スコアを覚えて、リザルトシーンへ引き継ぐ。
*/

using System;

/// <summary>
/// スコア管理クラス.
/// </summary>
public static class ScoreManager
{
	private const int MAX_SCORE = 99999; //表示できる5桁まで.

	/// <summary>
	/// 今のスコア.
	/// </summary>
	public static int Score { get; private set; }

	/// <summary>
	/// おじゃまで引かれる点数の合計.
	/// </summary>
	public static int Penalty { get; private set; }

	/// <summary>
	/// ペナルティを引いた最終点.
	/// </summary>
	public static int Total => Math.Max(Score - Penalty, 0);

	/// <summary>
	/// 画面に出す形のスコア(00000).
	/// </summary>
	public static string ScoreText => Format(Score);

	/// <summary>
	/// 点数を表示の形にする.
	/// </summary>
	public static string Format(int point)
	{
		return point.ToString("D5");
	}

	/// <summary>
	/// スコアが変わった時の通知.
	/// </summary>
	public static event Action Changed;

	/// <summary>
	/// スコアを加える.
	/// </summary>
	public static void Add(int point)
	{
		Score += point;
		if (Score > MAX_SCORE) Score = MAX_SCORE;
		if (Score < 0) Score = 0; //減点しても0より下げない.
		Changed?.Invoke();
	}

	/// <summary>
	/// ペナルティを加える(リザルトで引く).
	/// </summary>
	public static void AddPenalty(int point)
	{
		Penalty = Math.Min(Penalty + point, MAX_SCORE);
	}

	/// <summary>
	/// 新しく遊ぶ前に0へ戻す.
	/// </summary>
	public static void Reset()
	{
		Score = 0;
		Penalty = 0;
		Changed?.Invoke();
	}
}
