/*
	- Player.cs -
	大玉を、道の上で左右に動かす。
*/
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// プレイヤークラス.
/// </summary>
public class Player : MonoBehaviour
{
	[Header("- object -")]
	[SerializeField] private Ball ball; //乗っている大玉.

	[Header("- param -")]
	[SerializeField] private float sideSpeed = 8.0f; //左右の速さ.
	[SerializeField] private float moveRange = 4.0f; //初期位置から左右に動ける幅.
	[SerializeField] private float tiltAngle = 30.0f;  //左右移動中に傾ける角度.
	[SerializeField] private float turnSpeed = 180.0f; //向きが変わる速さ(度/秒).

	private float sidePosition; //初期位置からのずれ.
	private Vector3 startPosition; //シーンに置いた位置.
	private float heading; //今の左右の向き.

	private void Start()
	{
		startPosition = transform.position;
	}

	private void Update()
	{
		Turn(Move());
	}

	/// <summary>
	/// A、Dで左右に動かし、実際に動いた向きを返す(左:-1, 右:1).
	/// </summary>
	private float Move()
	{
		float previous = sidePosition;
		sidePosition += InputSide() * sideSpeed * Time.deltaTime;
		sidePosition = Mathf.Clamp(sidePosition, -moveRange, moveRange);
		transform.position = startPosition + Vector3.right * sidePosition;

		if (sidePosition == previous) return 0.0f; //端で止まった時は傾けない.
		return Mathf.Sign(sidePosition - previous);
	}

	/// <summary>
	/// 大玉の向きを、移動方向へ少しずつ傾ける.
	/// </summary>
	private void Turn(float side)
	{
		heading = Mathf.MoveTowards(heading, side * tiltAngle, turnSpeed * Time.deltaTime);
		ball.Turn(heading);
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
