using System;
using UnityEngine;

namespace ReverseRun.Core
{
    /// <summary>
    /// クラス間を疎結合にするための静的イベントバス。
    /// 参照をばら撒かずに、各マネージャが必要なイベントだけ購読する。
    /// </summary>
    public static class GameEvents
    {
        // --- ゲーム状態 ---
        public static event Action<GameState> OnGameStateChanged;
        public static void RaiseGameStateChanged(GameState s) => OnGameStateChanged?.Invoke(s);

        // --- スコア / フェーズ ---
        public static event Action<int> OnScoreChanged;
        public static void RaiseScoreChanged(int score) => OnScoreChanged?.Invoke(score);

        public static event Action<InputMode> OnInputModeChanged;
        public static void RaiseInputModeChanged(InputMode mode) => OnInputModeChanged?.Invoke(mode);

        // --- 入力 ---
        /// <summary>遅延・変換適用後の最終的な移動方向が発行される</summary>
        public static event Action<Vector2> OnMoveCommand;
        public static void RaiseMoveCommand(Vector2 dir) => OnMoveCommand?.Invoke(dir);

        // --- プレイヤー ---
        public static event Action OnPlayerDied;
        public static void RaisePlayerDied() => OnPlayerDied?.Invoke();

        public static event Action OnPlayerRevived;
        public static void RaisePlayerRevived() => OnPlayerRevived?.Invoke();

        // --- SE / フィードバック ---
        public static event Action<string> OnPlaySfx;
        public static void RaisePlaySfx(string id) => OnPlaySfx?.Invoke(id);
    }
}
