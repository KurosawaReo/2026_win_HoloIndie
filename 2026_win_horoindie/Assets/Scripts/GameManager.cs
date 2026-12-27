/*
	- GameManager.cs -
	決めた時間でゲームを締めて、走り続けたままリザルトへつなぐ。

	【構成パーツ】
	・縮み消え(Shrink) : 色は変えない、残った出現物、小さくなって消える。
	・先行カメラ(Rush) : 色は変えない、メインカメラ、惑星に沿って加速しながら走る。
	・表示消し(Fade) : 色は変えない、スコア表示、ふわっと透明になる。
	・画面切り替え(Transition) : 登録した演出の色、画面全体、覆ってからリザルトへ移る。
*/
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// ゲーム進行クラス.
/// </summary>
public class GameManager : MonoBehaviour
{
	[Header("- dependency -")]
	[SerializeField] private Player player;                //終了時に中央へ戻すプレイヤー.
	[SerializeField] private Planet planet;                //終了時にカメラが沿って走る惑星.
	[SerializeField] private PatternSpawner spawner;       //終了時に止める生成.
	[SerializeField] private CanvasGroup scoreUI;          //終了時に先に消すスコア表示.
	[SerializeField] private TransitionEffect transition;  //リザルトへ移る前の演出.

	[Header("- param -")]
	[SerializeField] private string resultScene = "Result"; //移動先のシーン名.
	[SerializeField] private float playTime = 60.0f;       //終了するまでの秒数.
	[SerializeField] private float shrinkTime = 0.5f;      //残った物が縮んで消える秒数.
	[SerializeField] private float cameraSpeed = 60.0f;    //終了時にカメラが走る速さ(度/秒).
	[SerializeField] private float cameraAccelTime = 1.0f; //最高速になるまでの秒数.
	[SerializeField] private float uiFadeTime = 0.5f;      //スコア表示が消える秒数.

	[Header("- debug -\nエディタと開発ビルドだけで使える")]
	[SerializeField] private Key endingKey = Key.P;        //終了演出をすぐ見るキー.

	/// <summary>
	/// 残った物が縮んで消える秒数.
	/// </summary>
	public float ShrinkTime => shrinkTime;

	private void Start()
	{
		ScoreManager.Reset();
		StartCoroutine(PlayGame());
	}

#if UNITY_EDITOR || DEVELOPMENT_BUILD
	private void Update()
	{
		if (endingKey == Key.None || Keyboard.current == null) return;
		if (!Keyboard.current[endingKey].wasPressedThisFrame) return;

		SkipToEnding();
	}

	/// <summary>
	/// 残り時間を飛ばして, 終了する.
	/// </summary>
	private void SkipToEnding()
	{
		StopAllCoroutines(); //時間待ちを止める.
		StartCoroutine(FinishGame());
	}
#endif

	/// <summary>
	/// 曲を流し, 時間が来たら終了する.
	/// </summary>
	private IEnumerator PlayGame()
	{
		SoundManager.PlayBgm(Bgm.Game, false);
		spawner.SetEndTime(playTime); //終了間際に, 通過できない物を出さない.
		yield return new WaitForSeconds(playTime);
		yield return FinishGame();
	}

	/// <summary>
	/// 生成を止め, 残った物を消してから終了演出へ移る.
	/// </summary>
	private IEnumerator FinishGame()
	{
		enabled = false; //Updateを止めて二重起動を防ぐ(コルーチンは続く).
		spawner.StopSpawn();
		yield return spawner.ShrinkAll(shrinkTime);
		yield return PlayEnding();
	}

	/// <summary>
	/// 走り続けながら白くして, リザルトへ移る.
	/// </summary>
	private IEnumerator PlayEnding()
	{
		player.CanControl = false; //操作を切ると, 中央へなめらかに戻る.
		StartCoroutine(RushCamera()); //白くなる間も走らせる.
		StartCoroutine(FadeOutScore());
		if (transition != null) yield return transition.Play(); //空欄なら演出なし.
		SceneManager.LoadScene(resultScene);
	}

	/// <summary>
	/// 惑星に沿って, 加速しながらプレイヤーの先へ走る.
	/// </summary>
	private IEnumerator RushCamera()
	{
		Transform mainCamera = Camera.main.transform;

		for (float time = 0.0f; ; time += Time.deltaTime)
		{
			float speed = cameraSpeed * Mathf.SmoothStep(0.0f, 1.0f, time / cameraAccelTime);
			mainCamera.RotateAround(planet.transform.position, Planet.ROLL_AXIS, speed * Time.deltaTime);
			yield return null;
		}
	}

	/// <summary>
	/// スコア表示をふわっと消す.
	/// </summary>
	private IEnumerator FadeOutScore()
	{
		if (scoreUI == null) yield break; //空欄なら消さない.

		for (float time = 0.0f; time < uiFadeTime; time += Time.deltaTime)
		{
			scoreUI.alpha = 1.0f - time / uiFadeTime;
			yield return null;
		}

		scoreUI.alpha = 0.0f;
	}
}
