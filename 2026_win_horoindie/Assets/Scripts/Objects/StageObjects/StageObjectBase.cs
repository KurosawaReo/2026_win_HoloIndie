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
	/// 触れただけで反応するか(子で変えられる).
	/// </summary>
	protected virtual bool CanHit => true;

	private void Start()
	{
		SetupHitArea();
		OnViewReady(SetupModel());
	}

	/// <summary>
	/// 見た目が用意できた時の処理(必要な子だけ書く).
	/// </summary>
	protected virtual void OnViewReady(Transform view)
	{
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!CanHit || other.GetComponentInParent<Ball>() == null) return;

		Hit();
	}

	/// <summary>
	/// 反応して, 音を鳴らす.
	/// </summary>
	protected void Hit()
	{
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
	private Transform SetupModel()
	{
		if (model == null) return transform.childCount > 0 ? transform.GetChild(0) : null; //置いた子を見た目にする.
		if (model.transform.IsChildOf(transform)) return model.transform; //子を登録した時は, 隠さずそのまま使う.

		foreach (Renderer placeholder in GetComponentsInChildren<Renderer>())
		{
			placeholder.enabled = false;
		}

		return Instantiate(model, transform).transform;
	}
}
