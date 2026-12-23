/*
	- Player.cs -
	大玉と乗っている人を、道の上で左右に動かす。
*/
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// プレイヤークラス.
/// </summary>
public class Player : MonoBehaviour
{
	[Header("- param -")]
	[SerializeField] private float sideSpeed = 8.0f; //左右の速さ.
	[SerializeField] private float moveRange = 4.0f; //初期位置から左右に動ける幅.

	private float sidePosition; //初期位置からのずれ.
	private Vector3 startPosition; //シーンに置いた位置.

	private void Start()
	{
		startPosition = transform.position;
	}

	private void Update()
	{
		Move();
	}

	/// <summary>
	/// A、Dで左右に動かす.
	/// </summary>
	private void Move()
	{
		sidePosition += InputSide() * sideSpeed * Time.deltaTime;
		sidePosition = Mathf.Clamp(sidePosition, -moveRange, moveRange);
		transform.position = startPosition + Vector3.right * sidePosition;
	}

	/// <summary>
	/// 左右の入力を取る(左:-1, 右:1).
	/// </summary>
	private float InputSide()
	{
		Keyboard key = Keyboard.current;
		if (key == null) return 0.0f;

		return (key.dKey.isPressed ? 1.0f : 0.0f) - (key.aKey.isPressed ? 1.0f : 0.0f);
	}
}
