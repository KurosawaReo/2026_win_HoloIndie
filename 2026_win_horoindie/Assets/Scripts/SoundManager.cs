/*
	- SoundManager.cs -
	BGMとSEを登録して、どのシーンからでも鳴らせるようにする。
*/
using System;
using UnityEngine;

/// <summary>
/// サウンド管理クラス.
/// </summary>
public class SoundManager : MonoBehaviour
{
	[Header("- bgm -")]
	[SerializeField] private AudioClip[] bgmClips; //曲を登録する.
	[SerializeField, Range(0.0f, 1.0f)] private float bgmVolume = 0.5f;

	[Header("- se -")]
	[SerializeField] private AudioClip[] seClips; //効果音を登録する.
	[SerializeField, Range(0.0f, 1.0f)] private float seVolume = 1.0f;

	private AudioSource bgmSource;
	private AudioSource seSource;

	/// <summary>
	/// どこからでも呼べる本体.
	/// </summary>
	public static SoundManager Instance { get; private set; }

	/// <summary>
	/// BGMが再生中か.
	/// </summary>
	public bool IsBgmPlaying => bgmSource.isPlaying;

	private void Awake()
	{
		if (Instance != null)
		{
			Destroy(gameObject); //2つ目は作らない.
			return;
		}

		Instance = this;
		DontDestroyOnLoad(gameObject); //シーンを移っても残す.
		bgmSource = CreateSource(bgmVolume);
		seSource = CreateSource(seVolume);
	}

	/// <summary>
	/// ファイル名を指定してBGMを流す.
	/// </summary>
	public void PlayBgm(string clipName, bool isLoop = true)
	{
		AudioClip clip = Find(bgmClips, clipName);
		if (clip == null) return;

		bgmSource.clip = clip;
		bgmSource.loop = isLoop;
		bgmSource.Play();
	}

	/// <summary>
	/// BGMを止める.
	/// </summary>
	public void StopBgm()
	{
		bgmSource.Stop();
	}

	/// <summary>
	/// ファイル名を指定してSEを鳴らす(重ねて鳴る).
	/// </summary>
	public void PlaySe(string clipName)
	{
		AudioClip clip = Find(seClips, clipName);
		if (clip == null) return;

		seSource.PlayOneShot(clip);
	}

	/// <summary>
	/// 再生用のAudioSourceを作る.
	/// </summary>
	private AudioSource CreateSource(float volume)
	{
		AudioSource source = gameObject.AddComponent<AudioSource>();
		source.playOnAwake = false;
		source.volume = volume;
		return source;
	}

	/// <summary>
	/// 登録した中から、同じ名前の音を探す.
	/// </summary>
	private AudioClip Find(AudioClip[] clips, string clipName)
	{
		AudioClip clip = Array.Find(clips, item => item != null && item.name == clipName);
		if (clip == null) Debug.LogWarning($"{clipName} が登録されていない");
		return clip;
	}
}
