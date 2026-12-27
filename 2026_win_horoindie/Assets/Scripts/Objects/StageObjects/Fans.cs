/*
	- Fans.cs -
	惑星に沿って手前へ迫ってくる障害物。当たると跳ね上げるが、マイクの効果中は奥へふっとんで得点になる。

	【構成パーツ】
	・ふっとび(Fly) : 色は変えない、ファン、惑星の丸みに関係なく空間の奥へ、左右どちらかに少しそれて飛ぶ。
	・きりもみ(Spin) : 色は変えない、ファン、体の中心を軸に回りながら飛ぶ。
	・縮み消え(Shrink) : 色は変えない、ファン、飛びながら小さくなって消える。
	・きらめき(Twinkle) : 紫、ファンが消えた場所、一瞬だけ星形に光る。
*/
using UnityEngine;

/// <summary>
/// ファンクラス.
/// </summary>
public class Fans : Obstacle
{
	[Header("- move -")]
	[SerializeField, Min(0)] private float moveSpeed = 5.0f; //手前へ進む速さ.
	[SerializeField, Range(0, 180)] private float startAngle = 40.0f; //走り出す角度(大玉が0, 前がプラス).
	[SerializeField, Range(0, 180)] private float stopAngle = 30.0f;  //大玉の後ろで止まる角度.

	[Header("- jump -")]
	[SerializeField, Min(0)] private float jumpHeight = 2.0f;  //跳ね上がる高さ.
	[SerializeField, Min(0.1f)] private float jumpTime = 0.7f; //着地するまでの秒数.

	[Header("- blow -\nマイク中にふっとぶ時")]
	[SerializeField, Min(0)] private int blowScore = 100;    //ふっとばした時の得点(0なら増えない).
	[SerializeField, Min(0)] private float blowSpeed = 60.0f; //奥へ飛ぶ速さ.
	[SerializeField, Min(0.1f)] private float blowTime = 0.6f; //消えるまでの秒数.
	[SerializeField, Min(0)] private float blowSide = 10.0f;   //横にそれる速さの最大.
	[SerializeField, Min(0)] private float blowSpin = 720.0f;  //1秒に回る角度.
	[SerializeField] private Color twinkleTint = new(0.7f, 0.3f, 1.0f); //消える時の光の色.
	[SerializeField, Min(0)] private float twinkleSize = 4.0f;    //光の大きさ.
	[SerializeField, Min(0.05f)] private float twinkleTime = 0.35f; //光っている秒数.

	private Ball ball; //ぶつかる相手.
	private bool isRunning; //走り出したか.
	private bool isBlown;   //ふっとんでいるか.
	private float blowElapsed; //ふっとんでからの秒数.
	private Vector3 blowScale; //ふっとぶ前の大きさ.
	private Vector3 blowCenter;   //飛んでいる体の中心.
	private Vector3 centerOffset; //中心から見た, 足元などの基準の位置.
	private Quaternion blowRotation; //ふっとぶ前の向き.
	private Vector3 blowVelocity; //飛ぶ速さと向き.
	private Vector3 spinAxis;     //回る軸.

	public override bool IsPassable => planet != null && planet.IsPassing;

	protected override Se HitSe => Se.Fans;

	protected override bool CanPassOnStun => true;

	public Fans()
	{
		stunPower = 1.5f; //障害物より強めを初期値にする.
	}

	public override void Setup(Planet targetPlanet, Player targetPlayer)
	{
		base.Setup(targetPlanet, targetPlayer);
		ball = FindAnyObjectByType<Ball>(); //Prefabからはシーンの大玉を登録できないので, ここで探す.
	}

	private void Update()
	{
		if (isBlown)
		{
			Fly();
			return;
		}

		if (planet == null || ball == null) return;

		Advance();
	}

	/// <summary>
	/// マイクの効果中なら, 減点も怯みもなしで, 得点になって奥へふっとぶ.
	/// </summary>
	public override bool TryBlowAway()
	{
		if (isBlown) return true; //モデル側の判定が残っていても, 1回だけ飛ばす.
		if (player == null || !player.IsBoosting) return false;

		isBlown = true;
		enabled = true; //走り終えて止めた後でも, 飛べるようにする.
		hitArea.enabled = false; //飛んでいる間は, 何にも当たらない.
		transform.SetParent(null); //惑星の回転から外す(見た目の位置と大きさは変わらない).
		blowScale = transform.localScale; //外した後の大きさを基準にする.
		SetupBlow();
		if (blowScore > 0) ScoreManager.Add(blowScore);
		PlayHitSe();
		return true;
	}

	/// <summary>
	/// 飛ぶ向きと回り方を, 1体ごとに少し変える.
	/// </summary>
	private void SetupBlow()
	{
		Renderer shape = GetComponentInChildren<Renderer>();
		blowCenter = shape != null ? shape.bounds.center : transform.position;
		centerOffset = transform.position - blowCenter;
		blowRotation = transform.rotation;

		float side = Random.value < 0.5f ? -1.0f : 1.0f;
		blowVelocity = Vector3.forward * blowSpeed + Vector3.right * (side * blowSide * Random.Range(0.4f, 1.0f)); //必ず少しはそれる.
		spinAxis = new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(-0.5f, 0.5f), -side).normalized; //それる方へ転がるように回す.
	}

	/// <summary>
	/// 奥へ飛びながら縮み, 最後に消える.
	/// </summary>
	private void Fly()
	{
		blowElapsed += Time.deltaTime;
		blowCenter += blowVelocity * Time.deltaTime;
		float shrink = Mathf.Clamp01(1.0f - blowElapsed / blowTime);
		Quaternion spin = Quaternion.AngleAxis(blowSpin * blowElapsed, spinAxis);

		//足元ではなく, 体の中心を軸に回しながら縮める.
		transform.SetPositionAndRotation(blowCenter + spin * centerOffset * shrink, spin * blowRotation);
		transform.localScale = blowScale * shrink;

		if (blowElapsed < blowTime) return;

		Twinkle.Spawn(blowCenter, twinkleTint, twinkleSize, twinkleTime);
		gameObject.SetActive(false); //削除は生成側が行う.
	}

	/// <summary>
	/// 惑星を止めて, 大玉を真上に跳ね上げる.
	/// </summary>
	protected override void KnockBack()
	{
		if (planet != null) planet.Halt(jumpTime);
		if (player != null) player.Jump(jumpHeight, jumpTime);
	}

	/// <summary>
	/// 惑星の表面に沿って進み、大玉や障害物の手前で止まる.
	/// </summary>
	private void Advance()
	{
		Vector3 offset = Vector3.ProjectOnPlane(transform.position - planet.transform.position, Planet.ROLL_AXIS);
		float current = Vector3.SignedAngle(Vector3.up, offset, Planet.ROLL_AXIS); //大玉から見た角度.

		if (!isRunning)
		{
			if (current > startAngle || current < -stopAngle) return; //出番の範囲に来るまで待つ.

			isRunning = true;
		}
		else if (current < -stopAngle)
		{
			enabled = false; //通り過ぎたら, 走るのをやめる.
			return;
		}

		//大玉が前に進んだ場合として調べると、近づいた時のめり込みを防げる.
		float step = moveSpeed * Time.deltaTime;
		float distance = ball.LimitMove(Vector3.forward, step, out Obstacle obstacle); //当たる時は, 大玉の手前までの距離になる.
		if (isBlown) return; //今の判定でふっとんだ.

		bool isHit = obstacle == this;

		if (!isHit)
		{
			if (IsBlocked(Vector3.Cross(offset, Planet.ROLL_AXIS).normalized, step)) return; //前が空くまで待つ.

			distance = step;
		}

		float angle = distance / offset.magnitude * Mathf.Rad2Deg;
		transform.RotateAround(planet.transform.position, Planet.ROLL_AXIS, -angle);

		if (isHit) Touch(); //怯みや減点は、障害物の処理に任せる.
	}

	/// <summary>
	/// 進む先に, 他の障害物があるか.
	/// </summary>
	private bool IsBlocked(Vector3 direction, float distance)
	{
		Bounds bounds = hitArea.bounds;
		RaycastHit[] hits = Physics.BoxCastAll(bounds.center, bounds.extents, direction,
			Quaternion.identity, distance + Ball.SKIN, Physics.AllLayers, QueryTriggerInteraction.Collide);

		foreach (RaycastHit hit in hits)
		{
			if (hit.distance <= 0.0f) continue; //最初から重なる物は, 動けなくなるので除く.

			Obstacle target = hit.collider.GetComponentInParent<Obstacle>();
			if (target != null && target != this) return true;
		}

		return false;
	}
}
