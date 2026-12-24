/*
    - TitleManager.cs -
    タイトル表示から、ゲーム開始への切り替えを行う.
*/
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// タイトル管理クラス.
/// </summary>
public class TitleManager : MonoBehaviour
{
    [Header("- dependency -\n状態を切り替える相手")]
    [Tooltip("本編のパターンに切り替える相手")]
    [SerializeField] private PatternSpawner spawner;
    [Tooltip("STARTするまで操作できないプレイヤー")]
    [SerializeField] private Player player;
    [Tooltip("カメラ移動の後に動かし始めるゲーム進行")]
    [SerializeField] private GameManager gameManager;

    [Header("- title -\nSTARTを押す前の画面で使う")]
    [Tooltip("タイトル中のカメラの位置と向き")]
    [SerializeField] private Transform titleCameraPoint;
    [Tooltip("タイトルUIをまとめた親")]
    [SerializeField] private CanvasGroup titlePanel;
    [Tooltip("ゲームを始めるボタン")]
    [SerializeField] private Button titleStartButton;

    [Header("- sound -\nSoundManagerに登録した曲の名前")]
    [Tooltip("STARTまで繰り返す曲(空欄なら鳴らさない)")]
    [SerializeField] private string bgmName = "title_bgm";

    [Header("- game -\nSTARTするまで隠す物")]
    [Tooltip("ゲーム中だけ表示するUIの親")]
    [SerializeField] private GameObject gameUI;

    [Header("- setting -\n演出の調整用")]
    [Tooltip("タイトルからゲーム画面への移動秒数")]
    [SerializeField] private float cameraMoveTime = 1.5f;

    private Transform mainCamera;
    private Vector3 playPosition;    //ゲーム中のカメラ位置.
    private Quaternion playRotation; //ゲーム中のカメラの向き.

    private void Awake()
    {
        mainCamera = Camera.main.transform;
        playPosition = mainCamera.position;
        playRotation = mainCamera.rotation;
        mainCamera.SetPositionAndRotation(titleCameraPoint.position, titleCameraPoint.rotation);

        SetGameActive(false);
        titleStartButton.onClick.AddListener(OnClickStart);
    }

    private void Start()
    {
        if (string.IsNullOrEmpty(bgmName) || SoundManager.Instance == null) return;

        SoundManager.Instance.PlayBgm(bgmName);
    }

    /// <summary>
    /// STARTボタンを押した時の処理.
    /// </summary>
    private void OnClickStart()
    {
        titleStartButton.interactable = false; //連打対策.
        StartCoroutine(spawner.SwitchToGame(gameManager.ShrinkTime)); //リザルト前と同じ消し方.
        StartCoroutine(StartGame());
    }

    /// <summary>
    /// パネルを消しながら、カメラをゲーム中の位置へ動かして加速する.
    /// </summary>
    private IEnumerator StartGame()
    {
        for (float time = 0f; time < cameraMoveTime; time += Time.deltaTime)
        {
            float rate = Mathf.SmoothStep(0f, 1f, time / cameraMoveTime); //緩急を付ける.
            mainCamera.SetPositionAndRotation(
                Vector3.Lerp(titleCameraPoint.position, playPosition, rate),
                Quaternion.Slerp(titleCameraPoint.rotation, playRotation, rate));
            titlePanel.alpha = 1f - rate;
            spawner.SpeedUp(rate); //カメラの到着で元の速さになる.
            yield return null;
        }

        mainCamera.SetPositionAndRotation(playPosition, playRotation);
        titlePanel.gameObject.SetActive(false);
        SetGameActive(true);
        spawner.SpeedUp(1f);
    }

    /// <summary>
    /// ゲーム中のUIと操作を切り替える.
    /// </summary>
    private void SetGameActive(bool isActive)
    {
        gameUI.SetActive(isActive);
        player.CanControl = isActive;
        gameManager.enabled = isActive;
    }
}
