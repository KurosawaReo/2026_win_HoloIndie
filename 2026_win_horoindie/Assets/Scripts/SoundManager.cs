/*
	- SoundManager.cs -
	BGMとSEを登録して、どのシーンからでも鳴らせるようにする。
*/
using UnityEngine;

/// <summary>
/// 曲の種類.
/// </summary>
public enum Bgm
{
	Title,  //タイトル.
	Game,   //ゲーム中.
	Result, //リザルト.
}

/// <summary>
/// 効果音の種類.
/// </summary>
public enum Se
{
	Start,    //タイトルのスタートボタン.
	Back,     //タイトルへ戻るボタン.
	Coin,     //コインを取った.
	Obstacle, //障害物に当たった.
	Fans,     //ファンに当たった.
	Land,     //ファンで飛んで着地した.
	Row,      //リザルトの行が出る.
	Total,    //リザルトの合計が出た.
	Mic,      //マイクを取った.
}

/// <summary>
/// サウンド管理クラス.
/// </summary>
public class SoundManager : MonoBehaviour
{
	[Header("- bgm -\n空欄なら鳴らさない")]
	[Header("タイトル")]
	[SerializeField] private AudioClip titleBgm;
	[SerializeField, Range(0.0f, 1.0f)] private float titleBgmVolume = 1.0f;
	[Header("ゲーム中")]
	[SerializeField] private AudioClip gameBgm;
	[SerializeField, Range(0.0f, 1.0f)] private float gameBgmVolume = 1.0f;
	[Header("リザルト")]
	[SerializeField] private AudioClip resultBgm;
	[SerializeField, Range(0.0f, 1.0f)] private float resultBgmVolume = 1.0f;
	[Header("BGM全体の音量")]
	[SerializeField, Range(0.0f, 1.0f)] private float bgmVolume = 0.5f;

	[Header("- se -\n空欄なら鳴らさない")]
	[Header("スタートボタン")]
	[SerializeField] private AudioClip startSe;
	[SerializeField, Range(0.0f, 1.0f)] private float startSeVolume = 1.0f;
	[Header("タイトルへ戻るボタン")]
	[SerializeField] private AudioClip backSe;
	[SerializeField, Range(0.0f, 1.0f)] private float backSeVolume = 1.0f;
	[Header("コイン")]
	[SerializeField] private AudioClip coinSe;
	[SerializeField, Range(0.0f, 1.0f)] private float coinSeVolume = 1.0f;
	[Header("障害物")]
	[SerializeField] private AudioClip obstacleSe;
	[SerializeField, Range(0.0f, 1.0f)] private float obstacleSeVolume = 1.0f;
	[Header("ファンに当たった")]
	[SerializeField] private AudioClip fansSe;
	[SerializeField, Range(0.0f, 1.0f)] private float fansSeVolume = 1.0f;
	[Header("ファンで飛んで着地")]
	[SerializeField] private AudioClip landSe;
	[SerializeField, Range(0.0f, 1.0f)] private float landSeVolume = 1.0f;
	[Header("リザルトの行")]
	[SerializeField] private AudioClip rowSe;
	[SerializeField, Range(0.0f, 1.0f)] private float rowSeVolume = 1.0f;
	[Header("リザルトの合計")]
	[SerializeField] private AudioClip totalSe;
	[SerializeField, Range(0.0f, 1.0f)] private float totalSeVolume = 1.0f;
	[Header("マイク")]
	[SerializeField] private AudioClip micSe;
	[SerializeField, Range(0.0f, 1.0f)] private float micSeVolume = 1.0f;
	[Header("SE全体の音量")]
	[SerializeField, Range(0.0f, 1.0f)] private float seVolume = 1.0f;

	private AudioSource bgmSource;
	private AudioSource seSource;
	private Bgm currentBgm; //流している曲(音量の反映に使う).

	/// <summary>
	/// どこからでも呼べる本体.
	/// </summary>
	public static SoundManager Instance { get; private set; }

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
		LoadBgm();
	}

	/// <summary>
	/// 流す瞬間に固まらないように, 全部の曲を先に読み込んでおく.
	/// </summary>
	private void LoadBgm()
	{
		foreach (Bgm bgm in System.Enum.GetValues(typeof(Bgm)))
		{
			AudioClip clip = GetBgm(bgm).clip;
			if (clip != null) clip.LoadAudioData();
		}
	}

	/// <summary>
	/// 再生中にInspectorで変えた音量を, すぐ反映する.
	/// </summary>
	private void OnValidate()
	{
		if (bgmSource == null) return; //再生中の本体だけ.

		ApplyBgmVolume();
		seSource.volume = seVolume;
	}

	/// <summary>
	/// 全体と曲ごとの音量をかけて反映する.
	/// </summary>
	private void ApplyBgmVolume()
	{
		bgmSource.volume = bgmVolume * GetBgm(currentBgm).volume;
	}

	/// <summary>
	/// 種類を指定してBGMを流す.
	/// </summary>
	public static void PlayBgm(Bgm bgm, bool isLoop = true)
	{
		if (Instance == null) return;

		AudioClip clip = Instance.GetBgm(bgm).clip;
		if (clip == null) return;

		Instance.currentBgm = bgm;
		Instance.ApplyBgmVolume();
		Instance.bgmSource.clip = clip;
		Instance.bgmSource.loop = isLoop;
		Instance.bgmSource.Play();
	}

	/// <summary>
	/// 流れているBGMを, 元の音量に対する割合にする(次に流す時は元に戻る).
	/// </summary>
	public static void SetBgmRate(float rate)
	{
		if (Instance == null) return;

		Instance.ApplyBgmVolume();
		Instance.bgmSource.volume *= Mathf.Clamp01(rate);
	}

	/// <summary>
	/// 種類を指定してSEを鳴らす(重ねて鳴る).
	/// </summary>
	public static void PlaySe(Se se)
	{
		if (Instance == null) return;

		(AudioClip clip, float volume) = Instance.GetSe(se);
		if (clip != null) Instance.seSource.PlayOneShot(clip, volume);
	}

	/// <summary>
	/// 種類に対応する音と音量を返す.
	/// </summary>
	private (AudioClip clip, float volume) GetSe(Se se)
	{
		return se switch
		{
			Se.Start => (startSe, startSeVolume),
			Se.Back => (backSe, backSeVolume),
			Se.Coin => (coinSe, coinSeVolume),
			Se.Obstacle => (obstacleSe, obstacleSeVolume),
			Se.Fans => (fansSe, fansSeVolume),
			Se.Land => (landSe, landSeVolume),
			Se.Row => (rowSe, rowSeVolume),
			Se.Total => (totalSe, totalSeVolume),
			Se.Mic => (micSe, micSeVolume),
			_ => default,
		};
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
	/// 種類に対応する曲と音量を返す.
	/// </summary>
	private (AudioClip clip, float volume) GetBgm(Bgm bgm)
	{
		return bgm switch
		{
			Bgm.Title => (titleBgm, titleBgmVolume),
			Bgm.Game => (gameBgm, gameBgmVolume),
			Bgm.Result => (resultBgm, resultBgmVolume),
			_ => default,
		};
	}
}
