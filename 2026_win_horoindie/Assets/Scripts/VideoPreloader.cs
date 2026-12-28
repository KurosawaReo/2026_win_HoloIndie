/*
	- VideoPreloader.cs -
	ゲーム開始時に動画を先読みし、再生用のURLを渡す。
*/
#if UNITY_WEBGL && !UNITY_EDITOR
using System.Runtime.InteropServices;
#endif
using UnityEngine;

/// <summary>
/// 動画先読みクラス.
/// </summary>
public static class VideoPreloader
{
	private const string VIDEO_URL = "https://kurosawareo.github.io/2026_win_HoloIndie/result_back_movie.mp4"; //リザルトの動画.

#if UNITY_WEBGL && !UNITY_EDITOR
	[DllImport("__Internal")] private static extern void VideoPreloadStart(string url);
	[DllImport("__Internal")] private static extern bool VideoPreloadIsLoading();
	[DllImport("__Internal")] private static extern string VideoPreloadGetUrl();

	/// <summary>
	/// 読み込み中か.
	/// </summary>
	public static bool IsLoading => VideoPreloadIsLoading();

	/// <summary>
	/// 再生に使うURL(先読みできていなければ元のURL).
	/// </summary>
	public static string Url
	{
		get
		{
			string url = VideoPreloadGetUrl();
			return string.IsNullOrEmpty(url) ? VIDEO_URL : url;
		}
	}

	/// <summary>
	/// ゲーム開始時に先読みを始める.
	/// </summary>
	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
	private static void Load()
	{
		VideoPreloadStart(VIDEO_URL);
	}
#else
	//エディタでは先読みせず, 元のURLを使う.
	public static bool IsLoading => false;
	public static string Url => VIDEO_URL;
#endif
}
