/*
	- SkyRoll.cs -
	惑星が回った分に合わせて、空もゆっくり回す。
*/
using UnityEngine;

/// <summary>
/// 空の回転クラス.
/// </summary>
[RequireComponent(typeof(Planet))]
public class SkyRoll : MonoBehaviour
{
	private const string ROLL_NAME = "_Roll"; //Shaderの縦回転の項目名.

	[Header("- param -")]
	[SerializeField, Range(0.0f, 1.0f)] private float rollRate = 0.25f; //惑星に対する空の回る割合.

	private Planet planet;
	private Material sky; //元のファイルを書き換えないための複製.
	private float cameraAngle; //カメラが惑星に沿って回った角度.

	private void Start()
	{
		planet = GetComponent<Planet>();
		sky = new Material(RenderSettings.skybox);
		RenderSettings.skybox = sky;
	}

	/// <summary>
	/// カメラが惑星に沿って回った分を受け取る.
	/// </summary>
	public void AddCameraAngle(float angle)
	{
		cameraAngle += angle;
	}

	private void LateUpdate()
	{
		//カメラの回転を打ち消して, 固定したカメラの前を惑星が回った時と同じ見え方にする.
		float roll = (planet.Angle + cameraAngle) * rollRate - cameraAngle;
		sky.SetFloat(ROLL_NAME, Mathf.Repeat(roll, 360.0f));
	}

	private void OnDestroy()
	{
		Destroy(sky);
	}
}
