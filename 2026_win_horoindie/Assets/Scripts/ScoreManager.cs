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
	/// 減点を除いた、稼いだ点数の合計.
	/// </summary>
	public static int Earned { get; private set; }

	/// <summary>
	/// 実際に引かれた点数の合計.
	/// </summary>
	public static int Penalty { get; private set; }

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
	/// スコアが変わった時の通知(加えた点数を渡す).
	/// </summary>
	public static event Action<int> Changed;

	/// <summary>
	/// スコアを加える(マイナスなら減点).
	/// </summary>
	public static void Add(int point)
	{
		int before = Score;
		Score = Math.Clamp(Score + point, 0, MAX_SCORE); //減点しても0より下げない.

		int difference = Score - before;
		if (difference > 0) Earned += difference;
		else Penalty -= difference;

		Changed?.Invoke(point);
	}

	/// <summary>
	/// 新しく遊ぶ前に0へ戻す.
	/// </summary>
	public static void Reset()
	{
		Score = 0;
		Earned = 0;
		Penalty = 0;
		Changed?.Invoke(0);
	}
}
