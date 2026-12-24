/*
	- GameManager.cs -
	曲の終了に合わせて、ゲームを締めてリザルトへつなぐ。
*/
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

/// <summary>
/// ゲーム進行クラス.
/// </summary>
public class GameManager : MonoBehaviour
{
	[Header("- dependency -")]
	[SerializeField] private Transform endCameraPoint;  //終了演出のカメラの位置と向き.
	[SerializeField] private Player player;                //終了時に止めるプレイヤー.
	[SerializeField] private Planet planet;                //終了時に止める惑星.
	[SerializeField] private PatternSpawner spawner;       //終了時に止める生成.
	[SerializeField] private TransitionEffect transition;  //リザルトへ移る前の演出.

	[Header("- param -")]
	[SerializeField] private string bgmName = "game_bgm";  //ゲーム中の曲.
	[SerializeField] private string resultScene = "Result"; //移動先のシーン名.
	[SerializeField] private float cameraMoveTime = 2.0f;  //カメラ移動の秒数.
	[SerializeField] private float waitTime = 1.0f;        //移動後の余韻.

	private void Start()
	{
		ScoreManager.Reset();
		StartCoroutine(PlayGame());
	}

	/// <summary>
	/// 曲を流し、終了後に演出してリザルトへ移る.
	/// </summary>
	private IEnumerator PlayGame()
	{
		SoundManager.Instance.PlayBgm(bgmName, false);
		yield return new WaitWhile(() => SoundManager.Instance.IsBgmPlaying || !Application.isFocused); //別画面にした時の誤判定対策.

		StopGame();
		yield return MoveCamera();
		yield return new WaitForSeconds(waitTime);
		if (transition != null) yield return transition.Play(); //空欄なら演出なし.
		SceneManager.LoadScene(resultScene);
	}

	/// <summary>
	/// 操作や生成などを止める.
	/// </summary>
	private void StopGame()
	{
		player.enabled = false;
		planet.enabled = false;
		spawner.enabled = false;
	}

	/// <summary>
	/// 終了演出の位置へカメラを動かす.
	/// </summary>
	private IEnumerator MoveCamera()
	{
		Transform mainCamera = Camera.main.transform;
		Vector3 startPosition = mainCamera.position;
		Quaternion startRotation = mainCamera.rotation;

		for (float time = 0.0f; time < cameraMoveTime; time += Time.deltaTime)
		{
			float rate = Mathf.SmoothStep(0.0f, 1.0f, time / cameraMoveTime); //緩急を付ける.
			mainCamera.SetPositionAndRotation(
				Vector3.Lerp(startPosition, endCameraPoint.position, rate),
				Quaternion.Slerp(startRotation, endCameraPoint.rotation, rate));
			yield return null;
		}

		mainCamera.SetPositionAndRotation(endCameraPoint.position, endCameraPoint.rotation);
	}
}
