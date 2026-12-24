/*
	- ResultManager.cs -
	リザルトの曲を流して、ボタンでタイトルへつなぐ。
*/
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// リザルト進行クラス.
/// </summary>
public class ResultManager : MonoBehaviour
{
	[Header("- dependency -")]
	[SerializeField] private Button backButton;           //タイトルへ戻るボタン.
	[SerializeField] private TransitionEffect transition; //移る前の演出(空欄ならすぐ移る).

	[Header("- param -")]
	[SerializeField] private string titleScene = "GameScene"; //タイトルがあるシーン名.
	[SerializeField] private string bgmName = "result_bgm"; //リザルト中の曲(空欄なら鳴らさない).

	private void Start()
	{
		backButton.onClick.AddListener(OnClickTitle);

		if (string.IsNullOrEmpty(bgmName) || SoundManager.Instance == null) return;

		SoundManager.Instance.PlayBgm(bgmName);
	}

	private void OnClickTitle()
	{
		backButton.onClick.RemoveListener(OnClickTitle); //連打対策.
		StartCoroutine(BackToTitle());
	}

	private IEnumerator BackToTitle()
	{
		if (transition != null) yield return transition.Play();
		SceneManager.LoadScene(titleScene);
	}
}
