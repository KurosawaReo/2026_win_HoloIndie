/*
	- StageObjectBase.cs -
	出現物の見た目と当たり判定を、まとめて用意する。
*/
using UnityEngine;

/// <summary>
/// 出現物の親クラス.
/// </summary>
public abstract class StageObjectBase : MonoBehaviour
{
	[Header("- object -")]
	[SerializeField] private GameObject model; //空欄なら置いた形のまま.

	[Header("- se -")]
	[SerializeField] private string seName = ""; //空欄なら鳴らさない.

	protected Collider hitArea;

	/// <summary>
	/// 生成した側から、はじく相手を受け取る(必要な子だけ使う).
	/// </summary>
	public virtual void Setup(Planet targetPlanet, Player targetPlayer)
	{
	}

	/// <summary>
	/// 今当たれるか(子で条件を足せる).
	/// </summary>
	protected virtual bool CanHit => true;

	private void Start()
	{
		SetupHitArea();
		SetupModel();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!CanHit || other.GetComponentInParent<Ball>() == null) return;

		OnHit();
		PlaySe();
	}

	/// <summary>
	/// 当たった時の反応(子で書く).
	/// </summary>
	protected abstract void OnHit();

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
