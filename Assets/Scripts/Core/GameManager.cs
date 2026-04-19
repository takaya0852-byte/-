using System.Collections;
using UnityEngine;
using ReverseRun.Config;
using ReverseRun.Player;
using ReverseRun.InputSystem;
using ReverseRun.UI;
using ReverseRun.Ads;

namespace ReverseRun.Core
{
    /// <summary>
    /// 全体のオーケストレーター。
    /// - 状態遷移 (Start → Ready → Play → GameOver)
    /// - スコア計算 (移動距離ベース)
    /// - フェーズ変更 (InputMode 切替 & 一時停止)
    /// - 難易度曲線 (速度 / 通路幅 / 入力遅延)
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private GameConfig       config;
        [SerializeField] private PlayerController player;
        [SerializeField] private InputManager     inputManager;
        [SerializeField] private UIManager        uiManager;
        [SerializeField] private AdManager        adManager;

        private GameState _state;
        private int   _score;
        private float _startY;
        private InputMode _currentMode = InputMode.Normal;

        // ------------------------------------------------------------------
        // Unity ライフサイクル
        // ------------------------------------------------------------------
        private void Awake()
        {
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount  = 0;
            Screen.orientation          = ScreenOrientation.Portrait;
        }

        private void Start()
        {
            if (uiManager != null)
            {
                uiManager.OnTapToStart = StartRun;
                uiManager.OnRetry      = Retry;
                uiManager.OnRevive     = TryRevive;
            }
            GameEvents.OnPlayerDied += HandlePlayerDied;
            SetState(GameState.Start);
        }

        private void OnDestroy()
        {
            GameEvents.OnPlayerDied -= HandlePlayerDied;
        }

        private void Update()
        {
            if (_state != GameState.Play) return;

            // スコア = 進んだ距離 / scorePerDistance
            float distance = player.TraveledY - _startY;
            int newScore = Mathf.Max(0, Mathf.FloorToInt(distance / config.scorePerDistance));
            if (newScore != _score)
            {
                _score = newScore;
                GameEvents.RaiseScoreChanged(_score);
                ApplyDifficulty();
                MaybeChangePhase();
            }
        }

        // ------------------------------------------------------------------
        // 状態遷移
        // ------------------------------------------------------------------
        private void SetState(GameState s)
        {
            _state = s;
            GameEvents.RaiseGameStateChanged(s);
        }

        private void StartRun()
        {
            if (_state != GameState.Start && _state != GameState.GameOver) return;
            StartCoroutine(ReadyAndPlay());
        }

        private IEnumerator ReadyAndPlay()
        {
            // リセット
            _score  = 0;
            _startY = 0f;
            player.ResetPlayer();
            player.SetSpeed(config.baseSpeed);
            inputManager.SetDelay(config.baseInputDelay);

            SetState(GameState.Ready);
            GameEvents.RaiseScoreChanged(0);
            _currentMode = InputMode.Normal;
            GameEvents.RaiseInputModeChanged(_currentMode);

            yield return new WaitForSecondsRealtime(0.5f);

            SetState(GameState.Play);
        }

        private void Retry()
        {
            // 3 プレイごとにインタースティシャルを挟んでから再開
            if (adManager != null) adManager.NotifyPlayEnded(StartRun);
            else StartRun();
        }

        private void TryRevive()
        {
            if (adManager == null) return;
            adManager.ShowRewardedRevive(ok =>
            {
                if (!ok) return;
                GameEvents.RaisePlayerRevived();
                // 直近位置から再開 (プレイヤーをそのまま & 状態を Play に戻す)
                SetState(GameState.Play);
            });
        }

        // ------------------------------------------------------------------
        // 難易度 / フェーズ
        // ------------------------------------------------------------------
        private void ApplyDifficulty()
        {
            player.SetSpeed(config.CurrentSpeed(_score));
            inputManager.SetDelay(config.CurrentInputDelay(_score));
        }

        private void MaybeChangePhase()
        {
            InputMode resolved = config.ResolveMode(_score);
            if (resolved == _currentMode) return;
            _currentMode = resolved;
            StartCoroutine(PhaseFreeze(resolved));
        }

        private IEnumerator PhaseFreeze(InputMode mode)
        {
            // 0.3秒 停止 + UI表示
            float savedSpeed = config.CurrentSpeed(_score);
            player.SetSpeed(0f);
            GameEvents.RaiseInputModeChanged(mode);
            GameEvents.RaisePlaySfx("Click");
            yield return new WaitForSecondsRealtime(config.phaseFreezeSeconds);
            player.SetSpeed(savedSpeed);
        }

        // ------------------------------------------------------------------
        // 死亡
        // ------------------------------------------------------------------
        private void HandlePlayerDied()
        {
            if (_state != GameState.Play) return;
            SetState(GameState.GameOver);
        }
    }
}
