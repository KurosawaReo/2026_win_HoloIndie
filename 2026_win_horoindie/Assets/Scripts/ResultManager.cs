/*
	- ResultManager.cs -
	リザルトの曲を流して、結果発表の雰囲気を作る。
*/
using UnityEngine;

/// <summary>
/// リザルト進行クラス.
/// </summary>
public class ResultManager : MonoBehaviour
{
	[Header("- param -")]
	[SerializeField] private string bgmName = "result_bgm"; //リザルト中の曲(空欄なら鳴らさない).

	private void Start()
	{
		if (string.IsNullOrEmpty(bgmName) || SoundManager.Instance == null) return;

		SoundManager.Instance.PlayBgm(bgmName);
	}
}
