/*
	- Twinkle.cs -
	一瞬だけ星形に光って消える。
*/
using UnityEngine;

/// <summary>
/// きらめきクラス.
/// </summary>
public class Twinkle : MonoBehaviour
{
	private const int TEXTURE_SIZE = 64; //光の画像の一辺.

	private static Sprite star; //全部で使い回す画像.

	private float size;     //一番大きい時の大きさ.
	private float duration; //光っている秒数.
	private float elapsed;  //出てからの秒数.

	/// <summary>
	/// 指定の場所で光らせる(終わると自分で消える).
	/// </summary>
	public static void Spawn(Vector3 position, Color color, float size, float duration)
	{
		Twinkle twinkle = new GameObject("Twinkle").AddComponent<Twinkle>();
		twinkle.transform.position = position;
		twinkle.transform.localScale = Vector3.zero;
		twinkle.size = size;
		twinkle.duration = duration;

		if (star == null) star = CreateStar();

		SpriteRenderer view = twinkle.gameObject.AddComponent<SpriteRenderer>();
		view.sprite = star;
		view.color = color;
	}

	private void LateUpdate()
	{
		elapsed += Time.deltaTime;
		if (elapsed >= duration)
		{
			Destroy(gameObject);
			return;
		}

		float rate = elapsed / duration;
		Quaternion facing = Camera.main != null ? Camera.main.transform.rotation : Quaternion.identity; //常に正面を向ける.
		transform.rotation = facing * Quaternion.Euler(0.0f, 0.0f, rate * 90.0f);
		transform.localScale = Vector3.one * (Mathf.Sin(rate * Mathf.PI) * size); //ぱっと広がって, すぼむ.
	}

	/// <summary>
	/// 中心の丸い光と, 十字の筋を描いた画像を作る.
	/// </summary>
	private static Sprite CreateStar()
	{
		Texture2D texture = new(TEXTURE_SIZE, TEXTURE_SIZE) { wrapMode = TextureWrapMode.Clamp };

		for (int y = 0; y < TEXTURE_SIZE; y++)
		{
			for (int x = 0; x < TEXTURE_SIZE; x++)
			{
				float u = Mathf.Abs((x + 0.5f) / TEXTURE_SIZE * 2.0f - 1.0f); //中心が0, 端が1.
				float v = Mathf.Abs((y + 0.5f) / TEXTURE_SIZE * 2.0f - 1.0f);
				float core = Mathf.Clamp01(1.0f - Mathf.Sqrt(u * u + v * v) * 2.5f);
				float ray = Mathf.Max(Mathf.Clamp01(1.0f - u * 12.0f) * (1.0f - v), Mathf.Clamp01(1.0f - v * 12.0f) * (1.0f - u));
				texture.SetPixel(x, y, new Color(1.0f, 1.0f, 1.0f, Mathf.Clamp01(core + ray)));
			}
		}

		texture.Apply();
		return Sprite.Create(texture, new Rect(0, 0, TEXTURE_SIZE, TEXTURE_SIZE), new Vector2(0.5f, 0.5f), TEXTURE_SIZE); //大きさ1で作る.
	}
}
