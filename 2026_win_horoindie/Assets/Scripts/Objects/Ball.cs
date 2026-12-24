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
	[Header("- param -")]
	[SerializeField] private float rollRate = 1.0f; //回転速度の倍率(見た目だけ変わる).

	private float rollAngle;          //前に転がった角度.
	private float heading;            //左右の向き.
	private Quaternion startRotation; //シーンに置いた向き.

	/// <summary>
	/// 大玉の半径.
	/// </summary>
	public float Radius => transform.lossyScale.y * 0.5f;

	private void Start()
	{
		startRotation = transform.rotation;
		SetupBody();
	}

	/// <summary>
	/// 進んだ距離の分だけ転がす.
	/// </summary>
	public void Roll(float distance)
	{
		rollAngle = Mathf.Repeat(rollAngle + distance / Radius * Mathf.Rad2Deg * rollRate, 360.0f);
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
	/// 前への回転に、左右の向きを重ねる.
	/// </summary>
	private void ApplyRotation()
	{
		Quaternion turn = Quaternion.Euler(0.0f, heading, 0.0f);
		Quaternion roll = Quaternion.AngleAxis(rollAngle, Planet.ROLL_AXIS);
		transform.rotation = turn * roll * startRotation;
	}

	/// <summary>
	/// 物理で動かないようにする(当たり判定は残る).
	/// </summary>
	private void SetupBody()
	{
		GetComponent<Rigidbody>().isKinematic = true;
	}
}
