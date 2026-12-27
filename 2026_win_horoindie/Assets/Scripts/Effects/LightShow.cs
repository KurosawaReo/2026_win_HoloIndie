/*
	- LightShow.cs -
	曲のテンポに合わせてライトを動かし、ライブ感を出す。

	【構成パーツ】
	・首振り(Swing) : 色は変えない、ライト本体、最初の向きを中心に左右へ往復する。
	・色替え(Color) : 登録した色を順番に使う、ライトと子のマテリアル、滑らかに切り替わる。
*/
using UnityEngine;

/// <summary>
/// ライブ照明クラス.
/// </summary>
public class LightShow : MonoBehaviour
{
	private const string BASE_COLOR = "_BaseColor";         //マテリアルの色の名前.
	private const string EMISSION_COLOR = "_EmissionColor"; //マテリアルの発光の名前.

	[Header("- beat -")]
	[SerializeField] private float bpm = 120.0f;       //曲のテンポ.
	[SerializeField] private float beatOffset = 0.0f;  //ずらす拍数(ライトごとに変える).

	[Header("- color -")]
	[SerializeField] private Color[] colors = { Color.magenta, Color.cyan, new Color(0.6f, 0.2f, 1.0f) }; //順番に切り替える色.
	[SerializeField] private float colorBeats = 4.0f;  //次の色になるまでの拍数.

	[Header("- swing -")]
	[SerializeField] private Vector3 swingAngle = new Vector3(0.0f, 30.0f, 0.0f); //首を振る角度(0なら動かない).
	[SerializeField] private float swingBeats = 8.0f;  //1往復の拍数.

	private Light targetLight;       //無くても動く.
	private Material[] materials;    //光の筋などの見た目.
	private float[] emissionPowers;  //元の発光の強さ(色を変えても明るさを保つ).
	private Quaternion startRotation;

	private void Start()
	{
		targetLight = GetComponent<Light>();
		startRotation = transform.rotation;
		SetupMaterials();
	}

	private void Update()
	{
		float beat = Time.time * bpm / 60.0f + beatOffset;
		Swing(beat);
		ChangeColor(beat);
	}

	/// <summary>
	/// 最初の向きを中心に、左右へ振る.
	/// </summary>
	private void Swing(float beat)
	{
		float wave = Mathf.Sin(beat / swingBeats * Mathf.PI * 2.0f);
		transform.rotation = Quaternion.Euler(swingAngle * wave) * startRotation;
	}

	/// <summary>
	/// 登録した色を、滑らかに切り替える.
	/// </summary>
	private void ChangeColor(float beat)
	{
		if (colors.Length == 0) return;

		float step = beat / colorBeats;
		int index = (int)Mathf.Repeat(Mathf.FloorToInt(step), colors.Length); //beatOffsetがマイナスでも, 範囲内にする.
		float rate = Mathf.SmoothStep(0.0f, 1.0f, Mathf.Repeat(step, 1.0f));
		Apply(Color.Lerp(colors[index], colors[(index + 1) % colors.Length], rate));
	}

	/// <summary>
	/// ライトとマテリアルに色を反映する.
	/// </summary>
	private void Apply(Color color)
	{
		if (targetLight != null) targetLight.color = color;

		for (int i = 0; i < materials.Length; i++)
		{
			if (materials[i].HasProperty(BASE_COLOR))
			{
				Color baseColor = color;
				baseColor.a = materials[i].GetColor(BASE_COLOR).a; //透け具合は残す.
				materials[i].SetColor(BASE_COLOR, baseColor);
			}

			if (materials[i].HasProperty(EMISSION_COLOR)) materials[i].SetColor(EMISSION_COLOR, color * emissionPowers[i]);
		}
	}

	/// <summary>
	/// 子も含めた見た目を集める.
	/// </summary>
	private void SetupMaterials()
	{
		Renderer[] renderers = GetComponentsInChildren<Renderer>();
		materials = new Material[renderers.Length];
		emissionPowers = new float[renderers.Length];

		for (int i = 0; i < renderers.Length; i++)
		{
			materials[i] = renderers[i].material; //元のファイルは書き換えない.
			if (materials[i].HasProperty(EMISSION_COLOR)) emissionPowers[i] = materials[i].GetColor(EMISSION_COLOR).maxColorComponent;
		}
	}
}
