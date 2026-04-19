using UnityEngine;
using ReverseRun.Core;

namespace ReverseRun.Config
{
    /// <summary>
    /// ゲーム全体のパラメータを保持する ScriptableObject。
    /// Assets > Create > ReverseRun > GameConfig から生成し、
    /// GameManager にアサインして使う。
    ///
    /// 値だけを差し替えることで、企画側だけで難易度調整が完結する。
    /// </summary>
    [CreateAssetMenu(fileName = "GameConfig", menuName = "ReverseRun/GameConfig")]
    public class GameConfig : ScriptableObject
    {
        // ------------------------------------------------------------------
        // プレイヤー
        // ------------------------------------------------------------------
        [Header("Player")]
        [Tooltip("プレイヤーの基本速度 (units/sec)")]
        public float baseSpeed = 5f;

        [Tooltip("スコアに応じた最大速度 (units/sec)")]
        public float maxSpeed = 9f;

        [Tooltip("この距離進むごとに +1 スコア")]
        public float scorePerDistance = 3f;

        // ------------------------------------------------------------------
        // 入力遅延
        // ------------------------------------------------------------------
        [Header("Input Delay")]
        [Tooltip("基本入力遅延 (秒)")]
        public float baseInputDelay = 0.25f;

        [Tooltip("難易度上昇時の最大入力遅延 (秒)")]
        public float maxInputDelay = 0.40f;

        [Tooltip("最小スワイプ距離 (px)")]
        public float minSwipePixels = 40f;

        // ------------------------------------------------------------------
        // ステージ
        // ------------------------------------------------------------------
        [Header("Stage")]
        [Tooltip("初期通路幅")]
        public float initialCorridorWidth = 3.0f;

        [Tooltip("通路幅の最小値")]
        public float minCorridorWidth = 1.2f;

        [Tooltip("セグメント1個分の長さ (units) の最小値")]
        public float segmentLengthMin = 3f;

        [Tooltip("セグメント1個分の長さ (units) の最大値")]
        public float segmentLengthMax = 6f;

        [Tooltip("プレイヤーの前方にどれだけ先までステージを出しておくか")]
        public float spawnAheadDistance = 20f;

        [Tooltip("プレイヤーの後方でどれだけ超えたらセグメントを回収するか")]
        public float despawnBehindDistance = 8f;

        [Tooltip("左右分岐が発生する確率 (0〜1)")]
        [Range(0, 1)] public float turnProbability = 0.35f;

        [Tooltip("1分岐あたりの横ズレ量の最大値")]
        public float maxLateralOffset = 2.5f;

        // ------------------------------------------------------------------
        // フェーズ (スコアしきい値と InputMode)
        // ------------------------------------------------------------------
        [System.Serializable]
        public class Phase
        {
            public int scoreThreshold;
            public InputMode mode;
        }

        [Header("Phases (昇順)")]
        public Phase[] phases = new[]
        {
            new Phase { scoreThreshold = 0,  mode = InputMode.Normal     },
            new Phase { scoreThreshold = 10, mode = InputMode.ReverseX   },
            new Phase { scoreThreshold = 20, mode = InputMode.ReverseY   },
            new Phase { scoreThreshold = 30, mode = InputMode.ReverseAll },
            new Phase { scoreThreshold = 40, mode = InputMode.Random     }
        };

        [Tooltip("フェーズ切替時の停止時間")]
        public float phaseFreezeSeconds = 0.3f;

        // ------------------------------------------------------------------
        // 難易度曲線
        // ------------------------------------------------------------------
        [Header("Difficulty")]
        [Tooltip("最大難易度に到達するスコア")]
        public int difficultyPeakScore = 60;

        // ------------------------------------------------------------------
        // 広告
        // ------------------------------------------------------------------
        [Header("Ads")]
        [Tooltip("この回数プレイするごとにインタースティシャル表示")]
        public int interstitialEveryNPlays = 3;

        // ------------------------------------------------------------------
        // 進行度(0〜1)を取得するユーティリティ
        // ------------------------------------------------------------------
        public float DifficultyT(int score)
        {
            if (difficultyPeakScore <= 0) return 1f;
            return Mathf.Clamp01((float)score / difficultyPeakScore);
        }

        public float CurrentSpeed(int score)
            => Mathf.Lerp(baseSpeed, maxSpeed, DifficultyT(score));

        public float CurrentCorridorWidth(int score)
            => Mathf.Lerp(initialCorridorWidth, minCorridorWidth, DifficultyT(score));

        public float CurrentInputDelay(int score)
            => Mathf.Lerp(baseInputDelay, maxInputDelay, DifficultyT(score));

        public InputMode ResolveMode(int score)
        {
            InputMode mode = InputMode.Normal;
            for (int i = 0; i < phases.Length; i++)
            {
                if (score >= phases[i].scoreThreshold) mode = phases[i].mode;
                else break;
            }
            return mode;
        }
    }
}
