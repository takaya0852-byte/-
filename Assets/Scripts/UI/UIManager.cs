using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ReverseRun.Core;

namespace ReverseRun.UI
{
    /// <summary>
    /// スタート / プレイ / リザルト画面の切替と、
    /// スコア・ベスト・フェーズ表示を担当する。
    /// PlayerPrefs によるベストスコア保存も内包。
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        private const string BEST_KEY = "ReverseRun.Best";

        [Header("Panels")]
        [SerializeField] private GameObject startPanel;
        [SerializeField] private GameObject playPanel;
        [SerializeField] private GameObject resultPanel;

        [Header("Start Panel")]
        [SerializeField] private TMP_Text startBestText;

        [Header("Play HUD")]
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text phaseText;       // フェーズ表示 (一時表示)
        [SerializeField] private CanvasGroup phaseCanvas;

        [Header("Result")]
        [SerializeField] private TMP_Text resultScoreText;
        [SerializeField] private TMP_Text resultBestText;
        [SerializeField] private Button   retryButton;
        [SerializeField] private Button   reviveButton;     // リワード広告で復活

        public System.Action OnTapToStart;
        public System.Action OnRetry;
        public System.Action OnRevive;

        private int _best;

        private void Awake()
        {
            _best = PlayerPrefs.GetInt(BEST_KEY, 0);
            RefreshBestDisplays();

            if (retryButton  != null) retryButton.onClick.AddListener(() => OnRetry?.Invoke());
            if (reviveButton != null) reviveButton.onClick.AddListener(() => OnRevive?.Invoke());
        }

        private void OnEnable()
        {
            GameEvents.OnGameStateChanged += HandleStateChanged;
            GameEvents.OnScoreChanged     += HandleScore;
            GameEvents.OnInputModeChanged += HandleModeChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnGameStateChanged -= HandleStateChanged;
            GameEvents.OnScoreChanged     -= HandleScore;
            GameEvents.OnInputModeChanged -= HandleModeChanged;
        }

        private void Update()
        {
            // 「TAP TO START」: Start 状態中に画面タップで開始
            if (startPanel.activeSelf &&
                (UnityEngine.Input.GetMouseButtonDown(0) || UnityEngine.Input.touchCount > 0))
            {
                OnTapToStart?.Invoke();
            }
        }

        private void HandleStateChanged(GameState s)
        {
            startPanel.SetActive (s == GameState.Start);
            playPanel.SetActive  (s == GameState.Play || s == GameState.Ready);
            resultPanel.SetActive(s == GameState.GameOver);
            if (s == GameState.GameOver) ShowResult();
        }

        private void HandleScore(int score)
        {
            if (scoreText != null) scoreText.text = score.ToString();
            if (score > _best)
            {
                _best = score;
                PlayerPrefs.SetInt(BEST_KEY, _best);
                RefreshBestDisplays();
            }
        }

        private void HandleModeChanged(Core.InputMode mode)
        {
            if (phaseText == null || phaseCanvas == null) return;
            phaseText.text = $"MODE: {mode.ToString().ToUpper()}";
            StopAllCoroutines();
            StartCoroutine(FlashPhase());
        }

        private IEnumerator FlashPhase()
        {
            phaseCanvas.alpha = 1f;
            yield return new WaitForSecondsRealtime(1.2f);
            float t = 0f;
            while (t < 0.5f)
            {
                t += Time.unscaledDeltaTime;
                phaseCanvas.alpha = 1f - (t / 0.5f);
                yield return null;
            }
            phaseCanvas.alpha = 0f;
        }

        private void ShowResult()
        {
            int cur = int.TryParse(scoreText != null ? scoreText.text : "0", out var v) ? v : 0;
            if (resultScoreText != null) resultScoreText.text = $"SCORE  {cur}";
            if (resultBestText  != null) resultBestText.text  = $"BEST   {_best}";
        }

        private void RefreshBestDisplays()
        {
            if (startBestText != null) startBestText.text = $"BEST  {_best}";
        }
    }
}
