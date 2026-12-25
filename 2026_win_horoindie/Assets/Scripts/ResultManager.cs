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

	private void Start()
	{
		backButton.onClick.AddListener(OnClickTitle);
		SoundManager.PlayBgm(Bgm.Result);
	}

	private void OnClickTitle()
	{
		backButton.onClick.RemoveListener(OnClickTitle); //連打対策.
		SoundManager.PlaySe(Se.Back);
		StartCoroutine(BackToTitle());
	}

	private IEnumerator BackToTitle()
	{
		if (transition != null) yield return transition.Play();
		SceneManager.LoadScene(titleScene);
	}
}
