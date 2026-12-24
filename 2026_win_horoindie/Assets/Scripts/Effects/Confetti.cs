/*
	- Confetti.cs -
	星の紙吹雪を飛ばして、お祝い感を出す。
*/
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 紙吹雪演出クラス.
/// </summary>
public class Confetti : MonoBehaviour
{
	private const int TEXTURE_SIZE = 64; //星の画像の大きさ.

	[Header("- param -")]
	[SerializeField] private float lifeTime = 1.6f;  //消えるまでの秒数.
	[SerializeField] private float speed = 900.0f;   //飛び出す速さ.
	[SerializeField] private float gravity = 1200.0f; //落ちる強さ.
	[SerializeField] private float size = 50.0f;     //星の大きさ.
	[SerializeField] private Color[] colors =
	{
		new Color(1.0f, 0.55f, 0.75f), //ピンク.
		new Color(1.0f, 0.85f, 0.3f),  //黄色.
		new Color(0.5f, 0.85f, 1.0f),  //水色.
		new Color(0.75f, 0.55f, 1.0f), //紫.
	};

	private Sprite star;

	private void Awake()
	{
		star = CreateStar();
	}

	/// <summary>
	/// 指定した場所から星を飛ばす.
	/// </summary>
	public void Burst(Transform origin, int count)
	{
		for (int i = 0; i < count; i++)
		{
			StartCoroutine(Fly(origin.position));
		}
	}

	/// <summary>
	/// 星1個を、回しながら飛ばして落とす.
	/// </summary>
	private IEnumerator Fly(Vector3 start)
	{
		Image image = new GameObject("Star", typeof(Image)).GetComponent<Image>();
		image.sprite = star;
		image.color = colors[Random.Range(0, colors.Length)];
		image.raycastTarget = false;

		RectTransform rect = image.rectTransform;
		rect.SetParent(transform, false);
		rect.position = start;
		rect.sizeDelta = Vector2.one * (size * Random.Range(0.5f, 1.3f));

		Vector3 velocity = Random.insideUnitCircle * speed + Vector2.up * (speed * 0.5f);
		float spin = Random.Range(-360.0f, 360.0f);

		for (float time = 0.0f; time < lifeTime; time += Time.deltaTime)
		{
			velocity.y -= gravity * Time.deltaTime;
			rect.localPosition += velocity * Time.deltaTime;
			rect.Rotate(0.0f, 0.0f, spin * Time.deltaTime);
			rect.localScale = Vector3.one * Mathf.Clamp01((lifeTime - time) * 2.0f); //最後は縮んで消える.
			yield return null;
		}

		Destroy(image.gameObject);
	}

	/// <summary>
	/// 画像を用意しなくて済むように、星の形を作る.
	/// </summary>
	private Sprite CreateStar()
	{
		Texture2D texture = new Texture2D(TEXTURE_SIZE, TEXTURE_SIZE);
		float half = TEXTURE_SIZE * 0.5f;

		for (int y = 0; y < TEXTURE_SIZE; y++)
		{
			for (int x = 0; x < TEXTURE_SIZE; x++)
			{
				Vector2 point = new Vector2(x - half, y - half) / half;
				float angle = Mathf.Repeat(Mathf.Atan2(point.x, point.y) * Mathf.Rad2Deg, 72.0f); //星の1区画.
				float corner = Mathf.Abs(angle - 36.0f) / 36.0f; //先端で1, くぼみで0.
				bool isInside = point.magnitude <= Mathf.Lerp(0.5f, 1.0f, corner);
				texture.SetPixel(x, y, isInside ? Color.white : Color.clear);
			}
		}

		texture.Apply();
		return Sprite.Create(texture, new Rect(0, 0, TEXTURE_SIZE, TEXTURE_SIZE), Vector2.one * 0.5f);
	}
}
