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
	[Header("- dependency -")]
	[SerializeField] private Ball ball; //乗っている大玉.

	[Header("- param -")]
	[SerializeField] private float sideSpeed = 8.0f; //左右の速さ.
	[SerializeField] private float moveRange = 4.0f; //初期位置から左右に動ける幅.
	[SerializeField] private float tiltAngle = 30.0f;  //左右移動中に傾ける角度.
	[SerializeField] private float turnSpeed = 180.0f; //向きが変わる速さ(度/秒).
	[SerializeField] private float pushSpeed = 8.0f;    //当たった時に横へはじかれる速さ.
	[SerializeField] private float pushDamping = 30.0f; //はじかれた勢いが弱まる強さ.
	[SerializeField] private float returnDelay = 1.0f;  //操作できない時, 中央へ戻り始めるまでの秒数.
	[SerializeField] private float returnSmoothTime = 0.5f; //中央へ戻るのにかける秒数の目安.

	private float sidePosition; //初期位置からのずれ.
	private Vector3 startPosition; //シーンに置いた位置.
	private float heading; //今の左右の向き.
	private float pushVelocity; //はじかれた勢い.
	private InputAction moveAction; //移動の入力.
	private float returnTime; //中央へ戻り始める時刻.
	private float returnVelocity; //中央へ戻る今の速さ.

	/// <summary>
	/// 入力を受け付けるか.
	/// </summary>
	public bool CanControl { get; set; } = true;

	private void Start()
	{
		startPosition = transform.position; //左右移動の基準を覚える.
		moveAction = InputSystem.actions.FindAction("Player/Move"); //キーボードとコントローラ共通.
	}

	private void Update()
	{
		Turn(Move()); //移動して、動いた方向へ傾ける.
	}

	/// <summary>
	/// 当たった物の反対側へはじく.
	/// </summary>
	public void KnockBack(float hitX)
	{
		float side = ball.transform.position.x < hitX ? -1.0f : 1.0f;
		pushVelocity = side * pushSpeed;
		returnTime = Time.time + returnDelay;
		returnVelocity = 0.0f; //戻り始めは毎回ゆっくり.
	}

	/// <summary>
	/// 入力で左右に動かし、実際に動いた向きを返す(左:-1, 右:1).
	/// </summary>
	private float Move()
	{
		float previous = sidePosition; //動く前の位置(傾きの判定用).
		sidePosition += (InputSide() * sideSpeed + pushVelocity) * Time.deltaTime; //PC性能で速さが変わらないようにする.
		pushVelocity = Mathf.MoveTowards(pushVelocity, 0.0f, pushDamping * Time.deltaTime);
		sidePosition = Mathf.Clamp(sidePosition, -moveRange, moveRange); //道からはみ出さない.
		if (!CanControl && Time.time >= returnTime) sidePosition = Mathf.SmoothDamp(sidePosition, 0.0f, ref returnVelocity, returnSmoothTime);
		transform.position = startPosition + Vector3.right * sidePosition; //実際に大玉を動かす.

		if (sidePosition == previous) return 0.0f; //端で止まった時は傾けない.
		if (CanControl) return Mathf.Sign(sidePosition - previous); //正なら右, 負なら左.

		return Mathf.Clamp((sidePosition - previous) / (sideSpeed * Time.deltaTime), -1.0f, 1.0f); //自動の時は速さに合わせて傾ける.
	}

	/// <summary>
	/// 大玉の向きを、移動方向へ少しずつ傾ける.
	/// </summary>
	private void Turn(float side)
	{
		heading = Mathf.MoveTowards(heading, side * tiltAngle, turnSpeed * Time.deltaTime); //急に向きが変わらないようにする.
		ball.Turn(heading); //向きを大玉に反映する.
	}

	/// <summary>
	/// 左右の入力を取る(左:-1, 右:1).
	/// </summary>
	private float InputSide()
	{
		if (!CanControl) return 0.0f;

		return moveAction.ReadValue<Vector2>().x; //上下は使わない(スティックは倒し具合も反映).
	}
}
