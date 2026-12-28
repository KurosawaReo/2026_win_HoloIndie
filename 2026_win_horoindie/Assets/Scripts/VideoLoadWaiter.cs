/*
	- VideoLoadWaiter.cs -
	動画を裏で読み込み、映像が出るまではImageで代用する。
*/
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

/// <summary>
/// 動画読み込みクラス.
/// </summary>
[RequireComponent(typeof(VideoPlayer))]
public class VideoLoadWaiter : MonoBehaviour
{
	[Header("- dependency -")]
	[SerializeField] private Image fallbackImage; //映像が出るまで表示する代わりの画像.

	[Header("- param -")]
	[SerializeField] private float timeout = 30.0f; //先読みを待つのを諦める秒数.

	private VideoPlayer videoPlayer;
	private float startTime; //読み込みを始めた時刻.

	private void Awake()
	{
		videoPlayer = GetComponent<VideoPlayer>();
		videoPlayer.playOnAwake = false;
		videoPlayer.prepareCompleted += OnPrepared;
		videoPlayer.errorReceived += OnError;
		startTime = Time.realtimeSinceStartup;
		ShowFallback(true);
	}

	private IEnumerator Start()
	{
		//先読みの途中なら, 終わるのを待つ.
		while (VideoPreloader.IsLoading && !IsTimeout()) yield return null;

		videoPlayer.url = VideoPreloader.Url;
		videoPlayer.Prepare();

		//準備が終わっても映像はまだ届かないことがあるので, コマが進むまで待つ.
		while (videoPlayer.frame <= 0) yield return null;

		ShowFallback(false);
		Debug.Log($"動画に切り替え: {Time.realtimeSinceStartup - startTime:F1}秒");
	}

	private void OnDestroy()
	{
		videoPlayer.prepareCompleted -= OnPrepared;
		videoPlayer.errorReceived -= OnError;
	}

	/// <summary>
	/// 待つのを諦める時間を過ぎたか.
	/// </summary>
	private bool IsTimeout()
	{
		return Time.realtimeSinceStartup - startTime >= timeout;
	}

	/// <summary>
	/// 読み込めたら再生する.
	/// </summary>
	private void OnPrepared(VideoPlayer source)
	{
		source.Play();
	}

	/// <summary>
	/// 失敗した時は, 代わりの画像のままにする.
	/// </summary>
	private void OnError(VideoPlayer source, string message)
	{
		Debug.LogWarning(message);
		StopAllCoroutines(); //映像を待つのをやめる.
		ShowFallback(true);
	}

	/// <summary>
	/// 代わりの画像を出し消しする(空欄なら何もしない).
	/// </summary>
	private void ShowFallback(bool isShow)
	{
		if (fallbackImage != null) fallbackImage.enabled = isShow;
	}
}
