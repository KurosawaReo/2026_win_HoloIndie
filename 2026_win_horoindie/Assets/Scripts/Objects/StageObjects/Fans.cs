/*
	- Fans.cs -
	惑星に沿って手前へ迫ってくる障害物。当たると跳ね上げるが、マイクの効果中はコインをばらまいて奥へふっとぶ。

	【構成パーツ】
	・ふっとび(Fly) : 色は変えない、ファン、惑星の丸みに関係なく空間の奥へ、左右どちらかに少しそれて飛ぶ。
	・きりもみ(Spin) : 色は変えない、ファン、体の中心を軸に回りながら飛ぶ。
	・縮み消え(Shrink) : 色は変えない、ファン、飛びながら小さくなって消える。
	・ばらまき(Drop) : 色はコインのまま、飛ばされたファン、コインが跳ねながら前方に落ちる。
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
	[SerializeField, Min(0)] private float blowSpeed = 60.0f; //奥へ飛ぶ速さ.
	[SerializeField, Min(0.1f)] private float blowTime = 0.6f; //消えるまでの秒数.
	[SerializeField, Min(0)] private float blowSide = 10.0f;   //横にそれる速さの最大.
	[SerializeField, Min(0)] private float blowSpin = 720.0f;  //1秒に回る角度.
	[SerializeField] private Color twinkleTint = new(0.7f, 0.3f, 1.0f); //消える時の光の色.
	[SerializeField, Min(0)] private float twinkleSize = 4.0f;    //光の大きさ.
	[SerializeField, Min(0.05f)] private float twinkleTime = 0.35f; //光っている秒数.

	[Header("- coin -\nふっとぶ時にばらまく")]
	[SerializeField] private Coin coinPrefab;                    //空欄ならばらまかない.
	[SerializeField, Min(0)] private int coinCount = 10;         //出る枚数.
	[SerializeField] private Vector2 coinAhead = new(8.0f, 20.0f); //着地する時の, 大玉より前の距離(最小, 最大).
	[SerializeField, Min(0)] private float coinSide = 4.0f;      //中央から左右に広がる幅.
	[SerializeField] private float coinHeight = 0.5f;            //着地した時の地面からの高さ.
	[SerializeField, Min(0)] private float coinJump = 6.0f;      //最初に跳ねる高さ.
	[SerializeField, Min(0.1f)] private float coinTime = 0.9f;   //落ち着くまでの秒数.

	private Ball ball; //ぶつかる相手.
	private PatternSpawner spawner; //出したコインを片付ける相手.
	private bool isRunning; //走り出したか.
	private bool isBlown;   //ふっとんでいるか.
	private float blowElapsed; //ふっとんでからの秒数.
	private Vector3 blowScale; //ふっとぶ前の大きさ.
	private Vector3 blowCenter;   //飛んでいる体の中心.
	private Vector3 centerOffset; //中心から見た, 足元などの基準の位置.
	private Quaternion blowRotation; //ふっとぶ前の向き.
	private Vector3 blowVelocity; //飛ぶ速さと向き.
	private Vector3 spinAxis;     //回る軸.
	private float spinSpeed;      //1体ごとの, 1秒に回る角度.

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
		spawner = FindAnyObjectByType<PatternSpawner>();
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
	/// マイクの効果中なら, 減点も怯みもなしで, コインをばらまいて奥へふっとぶ.
	/// </summary>
	public override bool TryBlowAway()
	{
		if (isBlown) return true; //モデル側の判定が残っていても, 1回だけ飛ばす.
		if (player == null || !player.IsBoosting) return false;

		isBlown = true;
		enabled = true; //走り終えて止めた後でも, 飛べるようにする.
		hitArea.enabled = false; //飛んでいる間は, 何にも当たらない.
		DropCoins(); //惑星から外す前の位置を使う.
		transform.SetParent(null); //惑星の回転から外す(見た目の位置と大きさは変わらない).
		blowScale = transform.localScale; //外した後の大きさを基準にする.
		SetupBlow();
		PlayHitSe();
		return true;
	}

	/// <summary>
	/// 足元から, 前方へコインをばらまく.
	/// </summary>
	private void DropCoins()
	{
		if (coinPrefab == null)
		{
			Debug.LogWarning($"{name}: Coin Prefabが空欄のため, コインを出せません.", this);
			return;
		}

		if (planet == null || spawner == null) return;

		Vector3 center = planet.transform.position;
		Vector3 offset = Vector3.ProjectOnPlane(transform.position - center, Planet.ROLL_AXIS);
		float radius = offset.magnitude; //足元を地面の半径にする.
		Vector3 start = transform.position + offset.normalized * 1.5f; //足元から体の高さだけ上.
		offset = Vector3.ProjectOnPlane(start - center, Planet.ROLL_AXIS);
		float startAngle = Vector3.SignedAngle(Vector3.up, offset, Planet.ROLL_AXIS);
		Quaternion rotation = Quaternion.AngleAxis(startAngle, Planet.ROLL_AXIS) * coinPrefab.transform.rotation;

		for (int i = 0; i < coinCount; i++)
		{
			Coin coin = Instantiate(coinPrefab, start, rotation);
			coin.transform.SetParent(planet.transform); //大きさを変えずに, 惑星と一緒に回す.
			coin.Setup(planet, player);

			float angle = Random.Range(coinAhead.x, coinAhead.y) / radius * Mathf.Rad2Deg;
			float side = center.x + Random.Range(-coinSide, coinSide) - start.x;
			float jump = coinJump * Random.Range(0.6f, 1.0f); //高さをずらして, 散らばって見せる.
			coin.gameObject.AddComponent<CoinDrop>().Setup(planet, angle, side, radius + coinHeight - offset.magnitude, jump, coinTime);
			spawner.AddDrop(coin.gameObject);
		}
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
		spinAxis = Random.onUnitSphere; //飛ぶ向きと関係なく, 回る向きを毎回変える.
		spinSpeed = blowSpin * Random.Range(0.7f, 1.3f);
	}

	/// <summary>
	/// 奥へ飛びながら縮み, 最後に消える.
	/// </summary>
	private void Fly()
	{
		blowElapsed += Time.deltaTime;
		blowCenter += blowVelocity * Time.deltaTime;
		float shrink = Mathf.Clamp01(1.0f - blowElapsed / blowTime);
		Quaternion spin = Quaternion.AngleAxis(spinSpeed * blowElapsed, spinAxis);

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
