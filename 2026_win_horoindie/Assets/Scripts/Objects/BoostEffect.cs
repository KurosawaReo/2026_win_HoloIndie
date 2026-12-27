/*
	- BoostEffect.cs -
	加速中と分かるように、大玉を光らせて、画面に速さを出す。

	【構成パーツ】
	・発光(Glow) : ピンク、大玉とプレイヤー、ゆっくり明滅する。
	・照り返し(Light) : ピンク、大玉の少し上、周りの地面を照らす。
	・広角(Zoom) : 色は変えない、メインカメラ、視野が広がって速く見える。
	・風の線(Line) : 白の半透明、画面の外側、手前へ流れ続ける。
*/
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 加速の演出クラス.
/// </summary>
[RequireComponent(typeof(Player))]
public class BoostEffect : MonoBehaviour
{
	private const string EMISSION_COLOR = "_EmissionColor"; //発光色の項目名.
	private const string LINE_SHADER = "Sprites/Default"; //ビルドにも含まれる, 半透明のShader.
	private static readonly string[] BASE_COLORS = { "_BaseColor", "_Color" }; //Shaderで違う, 元の色の項目名.

	[Header("- param -")]
	[SerializeField] private Color glowColor = new(1.0f, 0.1f, 0.5f); //光の色.
	[SerializeField, Range(0, 1)] private float tintRate = 0.6f;    //元の色を, 光の色へ染める割合.
	[SerializeField, Min(0)] private float glowStrength = 0.2f;     //発光の強さ(上げすぎると白く飛ぶ).
	[SerializeField, Min(0)] private float lightStrength = 2.0f;    //照り返しの明るさ(上げすぎると白く飛ぶ).
	[SerializeField, Min(0)] private float lightRange = 6.0f;  //照り返しが届く距離.
	[SerializeField, Min(0)] private float lightHeight = 2.0f; //大玉の中心から光を置く高さ.
	[SerializeField] private float blinkSpeed = 8.0f;          //明滅の速さ.

	[Header("- speed -")]
	[SerializeField, Range(0, 40)] private float zoomAngle = 12.0f; //加速中に広げる視野角.
	[SerializeField] private Color lineColor = new(1.0f, 1.0f, 1.0f, 0.6f); //風の線の色.
	[SerializeField, Min(0)] private float lineCount = 60.0f;    //1秒に出す本数.
	[SerializeField, Min(0)] private float lineWidth = 0.05f;    //線の太さ.
	[SerializeField, Min(1)] private float lineSpeed = 40.0f;    //手前へ流れる速さ.
	[SerializeField, Min(1)] private float lineDistance = 20.0f; //線が出る, カメラからの距離.

	private readonly List<(Material material, Color baseColor)> targets = new(); //光らせる素材と, 元の発光色.
	private readonly List<(Material material, string name, Color baseColor)> tints = new(); //染める素材と, 元の色.
	private Player player; //加速の状態を見る相手.
	private Ball ball;     //光を置く場所.
	private Light glowLight;
	private Camera view;          //視野を広げるカメラ.
	private float baseAngle;      //元の視野角.
	private ParticleSystem lines; //風の線.
	private float lineStock;      //まだ出していない本数(端数を持ち越す).

	private void Start()
	{
		player = GetComponent<Player>();
		ball = FindAnyObjectByType<Ball>();

		foreach (Renderer shape in GetComponentsInChildren<Renderer>())
		{
			foreach (Material material in shape.materials)
			{
				foreach (string name in BASE_COLORS)
				{
					if (material.HasProperty(name)) tints.Add((material, name, material.GetColor(name)));
				}

				if (!material.HasProperty(EMISSION_COLOR)) continue; //発光できないShaderは, 染めると照り返しだけになる.

				material.EnableKeyword("_EMISSION");
				targets.Add((material, material.GetColor(EMISSION_COLOR)));
			}
		}

		glowLight = new GameObject("BoostLight").AddComponent<Light>();
		glowLight.transform.SetParent(transform);
		glowLight.type = LightType.Point;
		glowLight.color = glowColor;
		glowLight.range = lightRange;
		glowLight.enabled = false;

		view = Camera.main;
		baseAngle = view.fieldOfView;
		CreateLines();
	}

	private void LateUpdate()
	{
		float level = player.BoostLevel; //加減速に合わせて, 光もゆるやかに変わる.
		float power = level * (0.5f + Mathf.Sin(Time.time * blinkSpeed) * 0.5f); //0～100%で明滅させる.

		foreach (var (material, baseColor) in targets)
		{
			material.SetColor(EMISSION_COLOR, baseColor + glowColor * (glowStrength * power));
		}

		//色を足すと白に近づくので, 掛け合わせて色を出す.
		foreach (var (material, name, baseColor) in tints)
		{
			material.SetColor(name, Color.Lerp(baseColor, baseColor * glowColor, tintRate * power));
		}

		glowLight.enabled = level > 0.0f;
		glowLight.intensity = lightStrength * power;
		glowLight.transform.position = ball.transform.position + Vector3.up * lightHeight; //宙返りしても, 常に上.

		view.fieldOfView = baseAngle + zoomAngle * Mathf.SmoothStep(0.0f, 1.0f, level);
		EmitLines(level);
	}

	/// <summary>
	/// 風の線を, カメラの子として作る.
	/// </summary>
	private void CreateLines()
	{
		lines = new GameObject("BoostLines").AddComponent<ParticleSystem>();
		lines.transform.SetParent(view.transform, false); //カメラと一緒に動かす.

		var main = lines.main;
		main.simulationSpace = ParticleSystemSimulationSpace.Local;
		main.maxParticles = 200;

		//自動では出さず, EmitLinesで位置を決めて出す.
		var emission = lines.emission;
		emission.enabled = false;
		var shape = lines.shape;
		shape.enabled = false;

		var shapeRenderer = lines.GetComponent<ParticleSystemRenderer>();
		shapeRenderer.material = new Material(Shader.Find(LINE_SHADER));
		shapeRenderer.renderMode = ParticleSystemRenderMode.Stretch; //進む向きへ引き伸ばす.
		shapeRenderer.velocityScale = 0.08f;
	}

	/// <summary>
	/// 中央を空けて, 画面の外側に風の線を出す.
	/// </summary>
	private void EmitLines(float level)
	{
		lineStock += lineCount * level * Time.deltaTime;
		float height = Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad) * lineDistance; //線が出る位置の, 画面の半分の高さ.

		for (; lineStock >= 1.0f; lineStock--)
		{
			float angle = Random.Range(0.0f, Mathf.PI * 2.0f);
			float radius = height * Random.Range(0.6f, 1.0f);

			lines.Emit(new ParticleSystem.EmitParams
			{
				position = new Vector3(Mathf.Cos(angle) * radius * view.aspect, Mathf.Sin(angle) * radius, lineDistance),
				velocity = Vector3.back * lineSpeed,
				startLifetime = lineDistance / lineSpeed * 0.9f, //カメラの手前で消す.
				startSize = lineWidth,
				startColor = lineColor,
			}, 1);
		}
	}
}
