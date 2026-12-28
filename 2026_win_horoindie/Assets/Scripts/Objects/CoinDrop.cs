/*
	- CoinDrop.cs -
	ばらまいたコインを、跳ねながら前方の地面に落とす。
*/
using UnityEngine;

/// <summary>
/// コインの落下クラス.
/// </summary>
public class CoinDrop : MonoBehaviour
{
	private const float REMOVE_ANGLE = -60.0f; //取り逃した物を消す角度(大玉が0, 前がプラス).

	//跳ねる区切り(終わりの進み具合, 高さの割合).
	private static readonly (float end, float height)[] BOUNCES = { (0.6f, 1.0f), (0.85f, 0.35f), (1.0f, 0.12f) };

	private Planet planet;    //落ちる先の惑星.
	private float lastAngle;  //前のフレームの, 惑星が回った角度.
	private float moveAngle;  //前へ進む角度.
	private float moveSide;   //横へ進む距離.
	private float moveHeight; //出た位置から着地までの高さの差.
	private float jump;       //最初に跳ねる高さ.
	private float duration;   //落ち着くまでの秒数.
	private float rate;       //進み具合(0～1).
	private float height;     //今の高さ(出た位置が0).

	/// <summary>
	/// 惑星の中心.
	/// </summary>
	private Vector3 Center => planet.transform.position;

	/// <summary>
	/// 落ち方を受け取り, 落ち着くまで取れないようにする.
	/// </summary>
	public void Setup(Planet targetPlanet, float angle, float side, float endHeight, float jumpHeight, float time)
	{
		planet = targetPlanet;
		lastAngle = planet.Angle;
		moveAngle = angle;
		moveSide = side;
		moveHeight = endHeight;
		jump = jumpHeight;
		duration = time;
		SetHit(false); //出た瞬間に取れてしまわないようにする.
	}

	private void Update()
	{
		if (rate < 1.0f)
		{
			Fall();
			return;
		}

		Vector3 offset = Vector3.ProjectOnPlane(transform.position - Center, Planet.ROLL_AXIS);
		if (Vector3.SignedAngle(Vector3.up, offset, Planet.ROLL_AXIS) < REMOVE_ANGLE) Destroy(gameObject);
	}

	/// <summary>
	/// 前と横へ進みながら, 跳ねる.
	/// </summary>
	private void Fall()
	{
		float next = Mathf.Min(1.0f, rate + Time.deltaTime / duration);
		float step = next - rate;
		float nextHeight = moveHeight * Mathf.Min(1.0f, next / BOUNCES[0].end) + Bounce(next);

		//大玉が進んだ分も足して, 画面で見て前へ飛ぶようにする.
		float travel = planet.Angle - lastAngle;
		lastAngle = planet.Angle;
		transform.RotateAround(Center, Planet.ROLL_AXIS, moveAngle * step + travel);
		Vector3 up = Vector3.ProjectOnPlane(transform.position - Center, Planet.ROLL_AXIS).normalized;
		transform.position += up * (nextHeight - height) + Vector3.right * (moveSide * step);

		rate = next;
		height = nextHeight;
		if (rate >= 1.0f) SetHit(true);
	}

	/// <summary>
	/// 進み具合に合わせた跳ねの高さを返す.
	/// </summary>
	private float Bounce(float value)
	{
		float start = 0.0f;
		foreach (var (end, scale) in BOUNCES)
		{
			if (value < end)
			{
				float part = (value - start) / (end - start);
				return jump * scale * 4.0f * part * (1.0f - part); //放物線.
			}

			start = end;
		}

		return 0.0f;
	}

	/// <summary>
	/// 当たり判定を切り替える.
	/// </summary>
	private void SetHit(bool isEnabled)
	{
		foreach (Collider hitArea in GetComponentsInChildren<Collider>())
		{
			hitArea.enabled = isEnabled;
		}
	}
}
