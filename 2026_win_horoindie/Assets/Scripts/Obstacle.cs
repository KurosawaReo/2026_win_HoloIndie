/*
	- Obstacle.cs -
	大玉が障害物に当たったかを判定する。
*/
using UnityEngine;

/// <summary>
/// 障害物クラス.
/// </summary>
[RequireComponent(typeof(BoxCollider))]
public class Obstacle : MonoBehaviour
{
	private void Start()
	{
		GetComponent<BoxCollider>().isTrigger = true; //すり抜けて判定だけ行う.
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.GetComponentInParent<Ball>() == null) return;

		OnHit();
	}

	/// <summary>
	/// 大玉が当たった時の処理.
	/// </summary>
	private void OnHit()
	{
		Debug.Log($"{name} に当たった"); //確認用.
	}
}
