/*
	- Ball.cs -
	大玉を、進む向きに合わせて自然に転がす。
*/
using UnityEngine;

/// <summary>
/// 大玉クラス.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class Ball : MonoBehaviour
{
	public const float SKIN = 0.02f; //障害物との間に残すすき間.

	[Header("- param -")]
	[SerializeField] private float rollRate = 1.0f; //回転速度の倍率(見た目だけ変わる).

	private float rollAngle;          //前に転がった角度.
	private float heading;            //左右の向き.
	private float flipAngle;          //宙返りの角度.
	private Quaternion startRotation; //シーンに置いた向き.
	private Transform body;           //判定の基準(つぶれ演出の影響を受けない).
	private Vector3 bodyOffset;       //基準から中心までのずれ.
	private float bodyRadius;         //演出で変わらない半径.

	/// <summary>
	/// 大玉の半径.
	/// </summary>
	public float Radius => transform.lossyScale.y * 0.5f;

	private void Start()
	{
		startRotation = transform.rotation;
		GetComponent<Rigidbody>().isKinematic = true; //物理で動かさない(当たり判定は残る).
	}

	/// <summary>
	/// 判定の基準と大きさを覚える.
	/// </summary>
	public void SetBody(Transform target)
	{
		body = target;
		bodyOffset = transform.position - target.position;
		bodyRadius = Radius;
	}

	/// <summary>
	/// 障害物の手前までに縮めた移動距離を返す(止めた相手も渡す).
	/// </summary>
	public float LimitMove(Vector3 direction, float distance, out Obstacle obstacle)
	{
		obstacle = null;
		if (distance == 0.0f || body == null) return distance;

		Physics.SyncTransforms(); //惑星と一緒に回した判定を, 今の位置にする.
		float sign = Mathf.Sign(distance);
		float allowed = Mathf.Abs(distance);
		//すき間の分だけ小さい球を, 少し長めに飛ばして調べる.
		RaycastHit[] hits = Physics.SphereCastAll(body.position + bodyOffset, bodyRadius - SKIN, direction * sign,
			allowed + SKIN * 2.0f, Physics.AllLayers, QueryTriggerInteraction.Collide);

		foreach (RaycastHit hit in hits)
		{
			if (hit.distance <= 0.0f) continue; //最初から重なる物は, 動けなくなるので除く.

			float gap = Mathf.Max(hit.distance - SKIN * 2.0f, 0.0f);
			if (gap >= allowed) continue;

			Obstacle target = hit.collider.GetComponentInParent<Obstacle>();
			//ふっとばせる相手は, すり抜け中でも飛ばして, 止まらずに進む.
			if (target == null || target.TryBlowAway() || target.IsPassable) continue;

			allowed = gap; //一番手前で止める.
			obstacle = target;
		}

		return allowed * sign;
	}

	/// <summary>
	/// 進んだ距離の分だけ転がす.
	/// </summary>
	public void Roll(float distance)
	{
		rollAngle = Mathf.Repeat(rollAngle + distance / Radius * Mathf.Rad2Deg * rollRate, 360.0f); //角度が増え続けて, 精度が落ちないようにする.
		ApplyRotation();
	}

	/// <summary>
	/// 転がる向きを左右に傾ける.
	/// </summary>
	public void Turn(float angle)
	{
		heading = angle;
		ApplyRotation();
	}

	/// <summary>
	/// 宙返りの角度を決める.
	/// </summary>
	public void Flip(float angle)
	{
		flipAngle = angle;
		ApplyRotation();
	}

	/// <summary>
	/// 前への回転に、左右の向きと宙返りを重ねる.
	/// </summary>
	private void ApplyRotation()
	{
		Quaternion turn = Quaternion.Euler(0.0f, heading, 0.0f);
		Quaternion roll = Quaternion.AngleAxis(rollAngle, Planet.ROLL_AXIS);
		Quaternion flip = Quaternion.AngleAxis(flipAngle, Planet.ROLL_AXIS);
		transform.rotation = flip * turn * roll * startRotation; //右から順にかかるので, 順番は変えない.
	}
}
