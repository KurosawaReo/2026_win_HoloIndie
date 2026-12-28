/*
	- Player.cs -
	大玉を、道の上で左右に動かす。

	【構成パーツ】
	・傾き(Turn) : 色は変えない、大玉、左右に動く向きへ少しずつ向く。
	・宙返り(Flip) : 色は変えない、プレイヤーと大玉、ジャンプ中に前へ1回転する。
	・弾み(Bounce) : 色は変えない、BounceEffectを付けた物、跳ねる時と当たった時にぼよんと揺れる。
*/
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

/// <summary>
/// プレイヤークラス.
/// </summary>
public class Player : MonoBehaviour
{
	[Header("- dependency -")]
	[SerializeField] private Ball ball; //乗っている大玉.

	[Header("- param -")]
	[SerializeField] private float sideSpeed = 8.0f; //左右の速さ.
	[SerializeField, Min(0.01f)] private float accelTime = 0.06f; //最高速になるまでの秒数.
	[SerializeField, Min(0.01f)] private float brakeTime = 0.12f; //離してから止まるまでの秒数.
	[SerializeField, Min(0.01f)] private float slowRange = 0.05f; //指の手前で減速する幅(画面幅との割合).
	[SerializeField] private float moveRange = 4.0f; //初期位置から左右に動ける幅.
	[SerializeField] private float tiltAngle = 30.0f;  //左右移動中に傾ける角度.
	[SerializeField] private float turnSpeed = 180.0f; //向きが変わる速さ(度/秒).
	[SerializeField] private float pushSpeed = 8.0f;    //当たった時に横へはじかれる速さ.
	[SerializeField] private float pushDamping = 30.0f; //はじかれた勢いが弱まる強さ.
	[SerializeField] private float returnDelay = 1.0f;  //操作できない時, 中央へ戻り始めるまでの秒数.
	[SerializeField] private float returnSmoothTime = 0.5f; //中央へ戻るのにかける秒数の目安.
	[SerializeField, Range(0.0f, 1.0f)] private float stunControl = 0.2f; //怯んだ直後に動ける割合.
	[SerializeField] private float stunTime = 0.6f; //元の動きに戻るまでの秒数.
	[SerializeField, Min(0)] private float landPower = 1.8f; //着地で弾む強さの倍率.
	[SerializeField, Min(0.1f)] private float landScale = 1.3f; //着地の揺れの長さの倍率.

	private float sidePosition; //初期位置からのずれ.
	private Vector3 startPosition; //シーンに置いた位置.
	private Quaternion startRotation; //シーンに置いた向き.
	private float heading; //今の左右の向き.
	private float pushVelocity; //はじかれた勢い.
	private float moveVelocity; //入力で動く今の速さ(慣性).
	private InputAction moveAction; //移動の入力.
	private float returnTime; //中央へ戻り始める時刻.
	private float returnVelocity; //中央へ戻る今の速さ.
	private float stunRecovery = 1.0f; //怯みからの立ち直り具合(1で元通り).
	private float stunScale = 1.0f;    //今の怯みの長さの倍率.
	private float jumpHeight;          //今のジャンプの高さ.
	private float jumpDuration;        //今のジャンプの秒数.
	private float jumpElapsed;         //跳ねてからの秒数.
	private readonly SpeedBoost boost = new(); //左右の加速.

	/// <summary>
	/// 入力を受け付けるか.
	/// </summary>
	public bool CanControl { get; set; } = true;

	/// <summary>
	/// マイクの効果中か.
	/// </summary>
	public bool IsBoosting => boost.IsActive;

	/// <summary>
	/// 左右の加速の効き具合(0～1).
	/// </summary>
	public float BoostLevel => boost.Level;

	/// <summary>
	/// 跳ねて浮いている間か.
	/// </summary>
	private bool IsJumping => jumpElapsed < jumpDuration;

	private void OnEnable()
	{
		EnhancedTouchSupport.Enable(); //指の状態を読めるようにする.
	}

	private void OnDisable()
	{
		EnhancedTouchSupport.Disable();
	}

	private void Start()
	{
		startPosition = transform.position; //左右移動の基準を覚える.
		startRotation = transform.rotation;
		moveAction = InputSystem.actions.FindAction("Player/Move"); //キーボードとコントローラ共通.
		ball.SetBody(transform);
	}

	private void Update()
	{
		transform.rotation = startRotation; //前のフレームの回転を戻す.
		Turn(Move()); //移動して、動いた方向へ傾ける.
		Flip();
	}

	/// <summary>
	/// 当たった物の反対側へはじく.
	/// </summary>
	public void KnockBack(float hitX, float scale)
	{
		stunScale = scale;
		float side = ball.transform.position.x < hitX ? -1.0f : 1.0f;
		ResetVelocity(); //当たったら, 操作の勢いは消す.
		pushVelocity = side * pushSpeed;
		returnTime = Time.time + returnDelay;
		stunRecovery = 0.0f;
	}

	/// <summary>
	/// 指定の秒数だけ左右の速さを上げる(重ねて取ると, 秒数を数え直す).
	/// </summary>
	public void Boost(float rate, float time, float rise, float fall)
	{
		boost.Start(rate, time, rise, fall);
	}

	/// <summary>
	/// 真上に跳ね上げる.
	/// </summary>
	public void Jump(float height, float duration)
	{
		jumpHeight = height;
		jumpDuration = duration;
		jumpElapsed = 0.0f;
		ResetVelocity(); //空中では横に動かさない.
		Bounce(1.0f);
	}

	/// <summary>
	/// ぼよんと弾ませる.
	/// </summary>
	public void Bounce(float scale, float power = 1.0f)
	{
		if (TryGetComponent(out BounceEffect bounce)) bounce.Play(scale, power);
	}

	/// <summary>
	/// ジャンプを進めて, 今の高さを返す(着地した時は弾む).
	/// </summary>
	private float JumpOffset()
	{
		if (!IsJumping) return 0.0f;

		jumpElapsed += Time.deltaTime;
		if (!IsJumping)
		{
			Bounce(landScale, landPower);
			if (CanControl) SoundManager.PlaySe(Se.Land); //タイトル中は鳴らさない.
			return 0.0f;
		}

		float rate = jumpElapsed / jumpDuration;
		return jumpHeight * 4.0f * rate * (1.0f - rate); //放物線.
	}

	/// <summary>
	/// ジャンプ中に, 大玉ごと前方宙返りさせる.
	/// </summary>
	private void Flip()
	{
		float angle = IsJumping ? 360.0f * Mathf.SmoothStep(0.0f, 1.0f, jumpElapsed / jumpDuration) : 0.0f; //回り始めと終わりはゆっくり.
		transform.RotateAround(ball.transform.position, Planet.ROLL_AXIS, angle);
		ball.Flip(angle); //大玉は向きを直接決めるので, 回転を伝える.
	}

	/// <summary>
	/// 入力で左右に動かし、実際に動いた向きを返す(左:-1, 右:1).
	/// </summary>
	private float Move()
	{
		float previous = sidePosition; //動く前の位置(傾きの判定用).
		stunRecovery = Mathf.MoveTowards(stunRecovery, 1.0f, Time.deltaTime / (stunTime * stunScale));
		float control = Mathf.Lerp(stunControl, 1.0f, stunRecovery * stunRecovery); //最初は重く, 後から一気に戻る.
		float target = InputSide() * sideSpeed * control * boost.Step(); //目標の速さ.
		float changeTime = target != 0.0f ? accelTime : brakeTime; //入力中と切り返しは素早く, 離した時は少し滑る.
		moveVelocity = Mathf.MoveTowards(moveVelocity, target, sideSpeed / changeTime * Time.deltaTime);
		sidePosition += (moveVelocity + pushVelocity) * Time.deltaTime; //PC性能で速さが変わらないようにする.
		pushVelocity = Mathf.MoveTowards(pushVelocity, 0.0f, pushDamping * Time.deltaTime);
		sidePosition = Mathf.Clamp(sidePosition, -moveRange, moveRange); //道からはみ出さない.
		if (Mathf.Abs(sidePosition) >= moveRange) moveVelocity = 0.0f; //端では勢いを残さない.
		if (!CanControl && Time.time >= returnTime) sidePosition = Mathf.SmoothDamp(sidePosition, 0.0f, ref returnVelocity, returnSmoothTime);
		StopAtObstacle(previous); //位置を反映する前に調べて, めり込みを防ぐ.
		transform.position = startPosition + Vector3.right * sidePosition + Vector3.up * JumpOffset(); //実際に大玉を動かす.

		if (sidePosition == previous) return 0.0f; //端で止まった時は傾けない.

		return Mathf.Clamp((sidePosition - previous) / (sideSpeed * Time.deltaTime), -1.0f, 1.0f); //速さに合わせて傾ける(正なら右).
	}

	/// <summary>
	/// 横に障害物があれば, 手前で止める.
	/// </summary>
	private void StopAtObstacle(float previous)
	{
		float distance = ball.LimitMove(Vector3.right, sidePosition - previous, out Obstacle obstacle);
		if (obstacle == null) return;

		sidePosition = previous + distance;
		ResetVelocity();
		obstacle.Touch(); //はじく時は, ここで勢いが入り直す.
	}

	/// <summary>
	/// 横に動く勢いをすべて消す(中央へ戻る動きも, ゆっくり始め直す).
	/// </summary>
	private void ResetVelocity()
	{
		moveVelocity = 0.0f;
		pushVelocity = 0.0f;
		returnVelocity = 0.0f;
	}

	/// <summary>
	/// 大玉の向きを、移動方向へ少しずつ傾ける.
	/// </summary>
	private void Turn(float side)
	{
		heading = Mathf.MoveTowards(heading, side * tiltAngle, turnSpeed * Time.deltaTime); //急に向きが変わらないようにする.
		ball.Turn(heading);
	}

	/// <summary>
	/// 左右の入力を取る(左:-1, 右:1).
	/// </summary>
	private float InputSide()
	{
		if (!CanControl || IsJumping) return 0.0f;

		float touch = TouchSide();
		if (touch != 0.0f) return touch;

		return moveAction.ReadValue<Vector2>().x; //上下は使わない(スティックは倒し具合も反映).
	}

	/// <summary>
	/// 押している指がある方向を返す(左:-1, 右:1, 近いほど弱く, 触れていなければ0).
	/// </summary>
	private float TouchSide()
	{
		float side = 0.0f;
		double newest = double.MinValue;
		float playerX = Camera.main.WorldToScreenPoint(transform.position).x; //画面上のプレイヤーの位置.

		//後から触れた指を優先して, 切り返しやすくする.
		foreach (Touch touch in Touch.activeTouches)
		{
			if (touch.ended || touch.startTime <= newest) continue;

			newest = touch.startTime;
			side = Mathf.Clamp((touch.screenPosition.x - playerX) / (Screen.width * slowRange), -1.0f, 1.0f);
		}

		return side;
	}
}
