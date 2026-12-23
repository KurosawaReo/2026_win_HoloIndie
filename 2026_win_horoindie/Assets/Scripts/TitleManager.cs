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
    [Header("- title -\nSTARTを押す前の画面で使う")]
    [Tooltip("タイトル中のカメラの位置と向き")]
    [SerializeField] private Transform titleCameraPoint;
    [Tooltip("タイトルUIをまとめた親")]
    [SerializeField] private CanvasGroup titlePanel;
    [Tooltip("ゲームを始めるボタン")]
    [SerializeField] private Button titleStartButton;

    [Header("- game -\nここに登録した物は、STARTするまで隠れる・止まる")]
    [Tooltip("ゲーム中だけ表示するUIの親")]
    [SerializeField] private GameObject gameUI;
    [Tooltip("カメラ移動の後に動かし始めるスクリプト")]
    [SerializeField] private MonoBehaviour[] gameScripts;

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

    /// <summary>
    /// STARTボタンを押した時の処理.
    /// </summary>
    private void OnClickStart()
    {
        titleStartButton.interactable = false; //連打対策.
        StartCoroutine(StartGame());
    }

    /// <summary>
    /// パネルを消しながら、カメラをゲーム中の位置へ動かす.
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
            yield return null;
        }

        mainCamera.SetPositionAndRotation(playPosition, playRotation);
        titlePanel.gameObject.SetActive(false);
        SetGameActive(true);
    }

    /// <summary>
    /// ゲーム中のUIと操作を切り替える.
    /// </summary>
    private void SetGameActive(bool isActive)
    {
        gameUI.SetActive(isActive);

        foreach (MonoBehaviour script in gameScripts)
        {
            if (script != null) script.enabled = isActive; //空欄は飛ばす.
        }
    }
}
