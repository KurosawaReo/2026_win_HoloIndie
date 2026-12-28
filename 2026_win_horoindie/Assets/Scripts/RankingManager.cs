/*
	- RankingManager.cs -
	上位のスコアを端末に保存して、ゲームを閉じても残す。
*/
using System;
using UnityEngine;

/// <summary>
/// ランキング管理クラス.
/// </summary>
public static class RankingManager
{
	public const int COUNT = 5; //残す順位の数.

	private const string KEY = "Ranking"; //保存名の先頭(後ろに順番が付く).

	/// <summary>
	/// 上位のスコアを, 高い順で返す(記録がない順位は0).
	/// </summary>
	public static int[] Load()
	{
		int[] scores = new int[COUNT];
		for (int i = 0; i < COUNT; i++) scores[i] = PlayerPrefs.GetInt(KEY + i, 0);

		return scores;
	}

	/// <summary>
	/// スコアを加えて, 上位だけを保存する.
	/// </summary>
	public static void Add(int score)
	{
		int[] scores = Load();
		if (score <= scores[COUNT - 1]) return; //圏外は保存しない.

		scores[COUNT - 1] = score; //最下位と入れ替えてから並べ直す.
		Array.Sort(scores);
		Array.Reverse(scores);

		for (int i = 0; i < COUNT; i++) PlayerPrefs.SetInt(KEY + i, scores[i]);
		PlayerPrefs.Save(); //アプリが強制終了されても残るように, すぐ書き込む.
	}
}
