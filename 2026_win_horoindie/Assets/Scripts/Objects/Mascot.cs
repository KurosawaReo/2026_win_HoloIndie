/*
	- Mascot.cs -
	大玉が近づいたら、体を傾けずに横の向きだけ変えて応援する。
*/
using UnityEngine;

/// <summary>
/// マスコットクラス.
/// </summary>
public class Mascot : MonoBehaviour
{
	[Header("- param -")]
	[SerializeField] private float lookRange = 25.0f;  //大玉の方を向き始める距離.
	[SerializeField] private float turnSpeed = 360.0f; //向きが変わる速さ(度/秒).

	private Transform target;         //見る相手.
	private Quaternion startRotation; //シーンに置いた向き(親から見た向き).

	private void Start()
	{
		startRotation = transform.localRotation;
		Ball ball = FindAnyObjectByType<Ball>(); //パターンから生成されても見つけられるようにする.
		if (ball != null) target = ball.transform;
	}

	//惑星が回った後の位置で向きを決める.
	private void LateUpdate()
	{
		if (target == null) return;

		transform.rotation = Quaternion.RotateTowards(transform.rotation, GoalRotation(), turnSpeed * Time.deltaTime);
	}

	/// <summary>
	/// 目指す向きを返す(遠い時は置いた向き).
	/// </summary>
	private Quaternion GoalRotation()
	{
		Vector3 offset = target.position - transform.position;
		if (offset.sqrMagnitude > lookRange * lookRange)
		{
			return transform.parent != null ? transform.parent.rotation * startRotation : startRotation;
		}

		Vector3 direction = Vector3.ProjectOnPlane(offset, transform.up); //マスコットから見た上下の差を消す.
		if (direction == Vector3.zero) return transform.rotation; //真上や真下では向きを変えない.

		return Quaternion.LookRotation(direction, transform.up);
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.yellow; //距離の確認用.
		Gizmos.DrawWireSphere(transform.position, lookRange);
	}
}
