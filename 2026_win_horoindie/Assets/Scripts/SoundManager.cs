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
}

/// <summary>
/// サウンド管理クラス.
/// </summary>
public class SoundManager : MonoBehaviour
{
	[Header("- bgm -\n空欄なら鳴らさない")]
	[Header("タイトル")]
	[SerializeField] private AudioClip titleBgm;
	[Header("ゲーム中")]
	[SerializeField] private AudioClip gameBgm;
	[Header("リザルト")]
	[SerializeField] private AudioClip resultBgm;
	[Header("曲の音量")]
	[SerializeField, Range(0.0f, 1.0f)] private float bgmVolume = 0.5f;

	[Header("- se -\n空欄なら鳴らさない")]
	[Header("スタートボタン")]
	[SerializeField] private AudioClip startSe;
	[Header("タイトルへ戻るボタン")]
	[SerializeField] private AudioClip backSe;
	[Header("コイン")]
	[SerializeField] private AudioClip coinSe;
	[Header("障害物")]
	[SerializeField] private AudioClip obstacleSe;
	[Header("ファンに当たった")]
	[SerializeField] private AudioClip fansSe;
	[Header("ファンで飛んで着地")]
	[SerializeField] private AudioClip landSe;
	[Header("リザルトの行")]
	[SerializeField] private AudioClip rowSe;
	[Header("リザルトの合計")]
	[SerializeField] private AudioClip totalSe;
	[Header("効果音の音量")]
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
	/// 種類を指定してBGMを流す.
	/// </summary>
	public static void PlayBgm(Bgm bgm, bool isLoop = true)
	{
		if (Instance == null) return;

		AudioClip clip = Instance.GetBgm(bgm);
		if (clip == null) return;

		Instance.bgmSource.clip = clip;
		Instance.bgmSource.loop = isLoop;
		Instance.bgmSource.Play();
	}

	/// <summary>
	/// BGMを止める.
	/// </summary>
	public void StopBgm()
	{
		bgmSource.Stop();
	}

	/// <summary>
	/// 種類を指定してSEを鳴らす(重ねて鳴る).
	/// </summary>
	public static void PlaySe(Se se)
	{
		if (Instance == null) return;

		AudioClip clip = Instance.GetSe(se);
		if (clip != null) Instance.seSource.PlayOneShot(clip);
	}

	/// <summary>
	/// 種類に対応する音を返す.
	/// </summary>
	private AudioClip GetSe(Se se)
	{
		return se switch
		{
			Se.Start => startSe,
			Se.Back => backSe,
			Se.Coin => coinSe,
			Se.Obstacle => obstacleSe,
			Se.Fans => fansSe,
			Se.Land => landSe,
			Se.Row => rowSe,
			Se.Total => totalSe,
			_ => null,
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
	/// 種類に対応する曲を返す.
	/// </summary>
	private AudioClip GetBgm(Bgm bgm)
	{
		return bgm switch
		{
			Bgm.Title => titleBgm,
			Bgm.Game => gameBgm,
			Bgm.Result => resultBgm,
			_ => null,
		};
	}
}
