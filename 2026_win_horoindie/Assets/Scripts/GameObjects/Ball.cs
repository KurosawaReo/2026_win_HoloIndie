/*
   - Ball.cs -
   大玉の制御を行う.
*/
using UnityEngine;

/// <summary>
/// 大玉クラス.
/// </summary>
public class Ball : MonoBehaviour
{
	[Header("- object -")]
	[SerializeField] private Transform planet; //足場の惑星.

	private void Start()
	{
		PlaceOnPlanet();
	}

    /// <summary>
    /// 惑星の真上に大玉を置く.
    /// </summary>
    private void PlaceOnPlanet()
	{
		float height = (planet.lossyScale.y + transform.lossyScale.y) * 0.5f; //球のサイズから位置を計算.
		transform.position = planet.position + Vector3.up * height;
	}
}
