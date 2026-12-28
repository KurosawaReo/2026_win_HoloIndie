/*
	- VideoLoadWaiter.cs -
	動画の読み込みを待ってから再生し、演出側にも待たせる。
*/
using System.Collections;
using UnityEngine;
using UnityEngine.Video;

/// <summary>
/// 動画読み込み待ちクラス.
/// </summary>
[RequireComponent(typeof(VideoPlayer))]
public class VideoLoadWaiter : MonoBehaviour
{
	[Header("- param -")]
	[SerializeField] private float timeout = 10.0f; //待つのを諦める秒数.

	private VideoPlayer videoPlayer;
	private float startTime; //読み込みを始めた時刻.
	private bool isDone;     //読み込みが終わったか(失敗も含む).

	private void Awake()
	{
		videoPlayer = GetComponent<VideoPlayer>();
		videoPlayer.playOnAwake = false;
		videoPlayer.prepareCompleted += OnPrepared;
		videoPlayer.errorReceived += OnError;
		startTime = Time.realtimeSinceStartup;
	}

	private void Start()
	{
		videoPlayer.Prepare();
	}

	private void OnDestroy()
	{
		videoPlayer.prepareCompleted -= OnPrepared;
		videoPlayer.errorReceived -= OnError;
	}

	/// <summary>
	/// 読み込みが終わるか, 時間切れになるまで待たせる.
	/// </summary>
	public IEnumerator Wait()
	{
		while (!isDone && Time.realtimeSinceStartup - startTime < timeout) yield return null;
	}

	/// <summary>
	/// 読み込めたら再生する.
	/// </summary>
	private void OnPrepared(VideoPlayer source)
	{
		source.Play();
		isDone = true;
	}

	/// <summary>
	/// 失敗しても先へ進めるようにする.
	/// </summary>
	private void OnError(VideoPlayer source, string message)
	{
		Debug.LogWarning(message);
		isDone = true;
	}
}
