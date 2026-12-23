/*
	- StageObject.cs -
	出現物の種類と見た目を設定して、大玉が当たった時の反応を変える。
*/
using System.Collections;
using UnityEngine;

/// <summary>
/// 出現物の種類.
/// </summary>
public enum StageObjectType
{
	Obstacle, //障害物.
	Item,     //アイテム.
}

/// <summary>
/// 出現物クラス.
/// </summary>
public class StageObject : MonoBehaviour
{
	[Header("- object -")]
	[SerializeField] private GameObject model; //空欄なら置いた形のまま.

	[Header("- param -")]
	[SerializeField] private StageObjectType type = StageObjectType.Obstacle;
	[SerializeField] private int score = 100;          //アイテムの得点.
	[SerializeField] private string seName = "";       //空欄なら鳴らさない.
	[SerializeField] private float restoreTime = 3.0f; //障害物の判定が戻る秒数.

	private Collider hitArea;

	private void Start()
	{
		SetupHitArea();
		SetupModel();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.GetComponentInParent<Ball>() == null) return;

		OnHit(other);
	}

	/// <summary>
	/// 種類ごとの反応をする.
	/// </summary>
	private void OnHit(Collider other)
	{
		switch (type)
		{
			case StageObjectType.Obstacle:
				KnockBack(other);
				StartCoroutine(PauseHit());
				break;
			case StageObjectType.Item:
				ScoreManager.Add(score);
				gameObject.SetActive(false);
				break;
		}

		PlaySe();
	}

	/// <summary>
	/// 大玉を後ろと横へはじく.
	/// </summary>
	private void KnockBack(Collider other)
	{
		Planet planet = GetComponentInParent<Planet>(); //出現物は惑星の子.
		Player player = other.GetComponentInParent<Player>();

		if (planet != null) planet.KnockBack();
		if (player != null) player.KnockBack(transform.position.x);
	}

	/// <summary>
	/// 連続で当たらないように、少しの間だけ判定を消す.
	/// </summary>
	private IEnumerator PauseHit()
	{
		hitArea.enabled = false;
		yield return new WaitForSeconds(restoreTime);
		hitArea.enabled = true;
	}

	private void PlaySe()
	{
		if (string.IsNullOrEmpty(seName) || SoundManager.Instance == null) return;

		SoundManager.Instance.PlaySe(seName);
	}

	/// <summary>
	/// すり抜けて判定だけ行う形にする.
	/// </summary>
	private void SetupHitArea()
	{
		hitArea = GetComponent<Collider>();
		if (hitArea == null) hitArea = gameObject.AddComponent<BoxCollider>();
		hitArea.isTrigger = true;
	}

	/// <summary>
	/// 仮の形を隠して、登録したモデルを出す.
	/// </summary>
	private void SetupModel()
	{
		if (model == null) return;

		foreach (Renderer placeholder in GetComponentsInChildren<Renderer>())
		{
			placeholder.enabled = false;
		}

		Instantiate(model, transform);
	}
}
