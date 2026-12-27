/*
	- ResultView.cs -
	リザルトを順番にテンポよく出して、遊んだ結果を見やすく伝える。

	【構成パーツ】
	・画面出現(Appear) : 色は変えない、画面全体とボタン、少し大きくなりながら現れる。
	・見出し(SlideIn) : 色は変えない、各行の見出し画像、少し左から入る。
	・駆け上がり(CountUp) : 色は変えない、各行の数字、0から増えながら跳ねる。
	・浮き上がり(Rise) : 色は変えない、キャラ、下から透明な状態で出てくる。
	・ゆらゆら(Sway) : 色は変えない、キャラ、合計が出るまで足元を軸に小さく傾く。
	・呼吸(Breath) : 色は変えない、キャラ、合計が出るまでゆっくり伸び縮みする。
	・大ジャンプ(Hop) : 色は変えない、キャラ、合計が出た後にゆったり跳ねて、着地でふんわりつぶれる。
*/
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// リザルト表示クラス.
/// </summary>
public class ResultView : MonoBehaviour
{
	private const float HAPPY_RATE = 2.2f;       //喜ぶジャンプの大きさ.
	private const float SWAY_STOP_SPEED = 4.0f; //ゆらゆらを止める速さ.

	/// <summary>
	/// 見出し画像と数字の1行分.
	/// </summary>
	[Serializable]
	private class Row
	{
		public Image label;
		public TMP_Text score;
	}

	[Header("- dependency -")]
	[SerializeField] private RectTransform panel;     //最初に出る画面全体.
	[SerializeField] private RectTransform character; //可愛く動くキャラ.
	[SerializeField] private Row[] rows;              //スコア, ペナルティ, ごうけいの順.
	[SerializeField] private Button backButton;       //最後に出るボタン.

	[Header("- param -")]
	[SerializeField] private float startDelay = 0.5f;    //画面が明けるのを待つ秒数.
	[SerializeField] private float startScale = 0.9f;    //出る前の大きさ.
	[SerializeField] private float characterTime = 0.6f;  //キャラが登場する秒数.
	[SerializeField] private float characterRise = 100.0f; //キャラが下から出てくる距離.
	[SerializeField] private float panelTime = 0.2f;     //画面とボタンが出る秒数.
	[SerializeField] private float slideTime = 0.15f;    //見出しが入る秒数.
	[SerializeField] private float slideDistance = 30.0f; //見出しが入る距離.
	[SerializeField] private float countTime = 0.4f;     //数字が増える秒数.
	[SerializeField] private float interval = 0.1f;      //次の行までの間.
	[SerializeField] private float totalInterval = 0.3f; //ごうけい前の間.
	[SerializeField] private float jumpRate = 0.15f;      //数字が跳ねる高さ.
	[SerializeField] private float jumpDelay = 0.1f;     //次の数字が跳ねるまでのずれ.
	[SerializeField] private float hopHeight = 30.0f;    //キャラが跳ねる高さ.
	[SerializeField, Min(0)] private float squashRate = 0.2f; //着地でつぶれる強さ(0ならつぶれない).
	[SerializeField] private float leanAngle = 1.5f;     //ゆらゆら傾く角度.
	[SerializeField] private float idleSpeed = 1.6f;     //ゆらゆらと呼吸の速さ.
	[SerializeField] private float happySpeed = 3.2f;    //喜んで跳ねる速さ.
	[SerializeField] private float breathRate = 0.02f;   //呼吸で伸び縮みする割合.

	private CanvasGroup panelGroup;  //画面全体の透明度.
	private CanvasGroup buttonGroup; //ボタンの透明度.
	private Vector2 characterPosition; //キャラの元の位置.
	private Vector3 characterScale;    //キャラの元の大きさ.
	private CanvasGroup characterGroup; //キャラの透明度.
	private float characterRate;        //登場の進み具合(0～1).
	private Vector3 panelScale;  //画面の元の大きさ.
	private Vector3 buttonScale; //ボタンの元の大きさ.
	private Quaternion characterRotation; //キャラの元の向き.
	private float swayRate = 1.0f;  //ゆらゆらの強さ(0～1).
	private float happyTime;        //喜び始めた時刻.
	private bool isHappy;           //合計が出て喜んでいるか.
	private bool isSkipped;         //演出を飛ばすか.
	private InputAction submitAction; //決定ボタン(キーとコントローラ).
	private InputAction clickAction;  //クリックとタッチ.

	private void Awake()
	{
		characterPosition = character.anchoredPosition;
		characterScale = character.localScale;
		characterRotation = character.localRotation;
		characterGroup = GetGroup(character);
		characterGroup.alpha = 0.0f;
		panelScale = panel.localScale;
		buttonScale = backButton.transform.localScale;
		panelGroup = Hide(panel);
		buttonGroup = Hide((RectTransform)backButton.transform);
		buttonGroup.interactable = false; //出きるまで押せない.

		foreach (Row row in rows)
		{
			row.label.canvasRenderer.SetAlpha(0.0f);
			row.score.alpha = 0.0f;
		}
	}

	private void Start()
	{
		submitAction = InputSystem.actions.FindAction("UI/Submit"); //UIのボタンと同じ入力.
		clickAction = InputSystem.actions.FindAction("UI/Click");
		StartCoroutine(Play());
	}

	private void Update()
	{
		if (submitAction.WasPressedThisFrame() || clickAction.WasPressedThisFrame()) isSkipped = true;

		MoveCharacter();
	}

	/// <summary>
	/// 画面, 各行の順に再生する.
	/// </summary>
	private IEnumerator Play()
	{
		int[] points = { ScoreManager.Earned, ScoreManager.Penalty, ScoreManager.Score };
		int count = Mathf.Min(rows.Length, points.Length);

		yield return Wait(startDelay);
		StartCoroutine(AppearCharacter()); //画面と同時に出す.
		yield return Appear(panel, panelGroup, panelScale);

		for (int i = 0; i < count; i++)
		{
			bool isTotal = i == count - 1;
			yield return Wait(isTotal ? totalInterval : interval);
			if (!isSkipped) SoundManager.PlaySe(Se.Row); //飛ばす時は音を重ねない.
			yield return SlideIn(rows[i].label);
			yield return CountUp(rows[i].score, points[i]);
		}

		SoundManager.PlaySe(Se.Total);
		isHappy = true;
		happyTime = Time.time;

		yield return Wait(totalInterval);
		yield return Appear((RectTransform)backButton.transform, buttonGroup, buttonScale);
		yield return new WaitWhile(() => submitAction.IsPressed() || clickAction.IsPressed()); //飛ばした入力でタイトルへ戻らないようにする.
		buttonGroup.interactable = true;
		EventSystem.current.SetSelectedGameObject(backButton.gameObject); //キーやコントローラでも押せる.
	}

	/// <summary>
	/// 透明度を変える部品を用意する.
	/// </summary>
	private CanvasGroup GetGroup(RectTransform target)
	{
		if (!target.TryGetComponent(out CanvasGroup group)) group = target.gameObject.AddComponent<CanvasGroup>();

		return group;
	}

	/// <summary>
	/// 少し小さく透明な状態にする.
	/// </summary>
	private CanvasGroup Hide(RectTransform target)
	{
		CanvasGroup group = GetGroup(target);

		target.localScale *= startScale;
		group.alpha = 0.0f;
		return group;
	}

	/// <summary>
	/// 少し大きくなりながら現れる.
	/// </summary>
	private IEnumerator Appear(RectTransform target, CanvasGroup group, Vector3 endScale)
	{
		return Animate(panelTime, rate =>
		{
			float ease = EaseOut(rate);
			target.localScale = endScale * Mathf.Lerp(startScale, 1.0f, ease);
			group.alpha = ease;
		});
	}

	/// <summary>
	/// キャラを, 透明な状態から浮き上がらせる.
	/// </summary>
	private IEnumerator AppearCharacter()
	{
		return Animate(characterTime, rate =>
		{
			characterRate = EaseOut(rate);
			characterGroup.alpha = characterRate;
		});
	}

	/// <summary>
	/// 見出しを, 少し左から入れる.
	/// </summary>
	private IEnumerator SlideIn(Image label)
	{
		RectTransform rect = label.rectTransform;
		Vector2 end = rect.anchoredPosition;
		Vector2 start = end + Vector2.left * slideDistance;

		yield return Animate(slideTime, rate =>
		{
			float ease = EaseOut(rate);
			rect.anchoredPosition = Vector2.Lerp(start, end, ease);
			label.canvasRenderer.SetAlpha(ease);
		});
	}

	/// <summary>
	/// 本編のスコアと同じように, 増やしながら跳ねさせる.
	/// </summary>
	private IEnumerator CountUp(TMP_Text text, int point)
	{
		yield return Animate(countTime, rate =>
		{
			text.text = ScoreManager.Format((int)Mathf.Lerp(0.0f, point, EaseOut(rate)));
			text.alpha = Mathf.Clamp01(rate * 3.0f); //最初の3分の1で現れる.
			TextEffect.Hop(text, rate, jumpRate, jumpDelay);
		});
	}

	/// <summary>
	/// 指定の秒数だけ待つ(飛ばす時は待たない).
	/// </summary>
	private IEnumerator Wait(float seconds)
	{
		return Animate(seconds, _ => { });
	}

	/// <summary>
	/// 指定の秒数をかけて, 0から1まで進める.
	/// </summary>
	private IEnumerator Animate(float duration, Action<float> show)
	{
		for (float time = 0.0f; time < duration && !isSkipped; time += Time.deltaTime)
		{
			show(time / duration);
			yield return null;
		}

		show(1.0f);
	}

	/// <summary>
	/// 勢いよく動き出して, ゆっくり止まる値にする.
	/// </summary>
	private float EaseOut(float rate)
	{
		return 1.0f - Mathf.Pow(1.0f - rate, 3.0f);
	}

	/// <summary>
	/// 合計が出るまではゆらゆら, 出た後はぴょんぴょん跳ねる.
	/// </summary>
	private void MoveCharacter()
	{
		float height = isHappy ? Mathf.Abs(Mathf.Sin((Time.time - happyTime) * happySpeed)) : 0.0f; //0が着地.
		swayRate = Mathf.MoveTowards(swayRate, isHappy ? 0.0f : 1.0f, SWAY_STOP_SPEED * Time.deltaTime);
		float wave = Time.time * idleSpeed;
		float tilt = Mathf.Sin(wave) * leanAngle * swayRate;
		float ground = (1.0f - height) * (1.0f - height); //着地に近いほど, なめらかに増える.
		float squash = ground * squashRate * 0.2f * (1.0f - swayRate); //喜び始めは, 少しずつ効かせる.
		float stretch = squash - Mathf.Sin(wave * 2.0f) * breathRate * swayRate; //正なら横に広く, 縦に低く.

		float hop = height * hopHeight * HAPPY_RATE;
		float sink = (1.0f - characterRate) * characterRise; //登場前は下にずらす.

		Quaternion rotation = characterRotation * Quaternion.Euler(0.0f, 0.0f, tilt);
		Vector3 scale = Vector3.Scale(characterScale, new Vector3(1.0f + stretch, 1.0f - stretch, 1.0f)); //元の大きさを基準に伸び縮み.

		//足元の位置がずれないように, 傾きと伸び縮みの分を戻す.
		Vector3 foot = new Vector3(0.0f, character.rect.yMin, 0.0f);
		Vector2 footFix = characterRotation * Vector3.Scale(characterScale, foot) - rotation * Vector3.Scale(scale, foot);

		character.anchoredPosition = characterPosition + footFix + Vector2.up * (hop - sink);
		character.localRotation = rotation;
		character.localScale = scale;
	}

}
