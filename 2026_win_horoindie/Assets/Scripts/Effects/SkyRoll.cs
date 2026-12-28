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

	private void Start()
	{
		planet = GetComponent<Planet>();
		sky = new Material(RenderSettings.skybox);
		RenderSettings.skybox = sky;
	}

	private void LateUpdate()
	{
		sky.SetFloat(ROLL_NAME, Mathf.Repeat(planet.Angle * rollRate, 360.0f));
	}

	private void OnDestroy()
	{
		Destroy(sky);
	}
}
