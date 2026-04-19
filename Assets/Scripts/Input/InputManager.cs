using System.Collections.Generic;
using UnityEngine;
using ReverseRun.Core;
using ReverseRun.Config;

namespace ReverseRun.InputSystem
{
    /// <summary>
    /// スワイプ検出 → モード変換 → 遅延キュー → GameEvents.OnMoveCommand 発行
    /// までを担当する。
    ///
    /// GameManager から現在の InputMode / 遅延時間 を受け取るだけの疎結合設計。
    /// </summary>
    public class InputManager : MonoBehaviour
    {
        [SerializeField] private GameConfig config;

        // 遅延キュー要素
        private struct PendingInput
        {
            public Vector2 Direction;
            public float   FireAtTime;
        }

        private readonly Queue<PendingInput> _queue = new Queue<PendingInput>(8);
        private SwipeDetector _detector;

        private InputMode _mode = InputMode.Normal;
        private float     _delay;
        private bool      _acceptInput;

        private void Awake()
        {
            _detector = new SwipeDetector(config != null ? config.minSwipePixels : 40f);
            _delay    = config != null ? config.baseInputDelay : 0.25f;
        }

        private void OnEnable()
        {
            GameEvents.OnGameStateChanged += HandleStateChanged;
            GameEvents.OnInputModeChanged += HandleModeChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnGameStateChanged -= HandleStateChanged;
            GameEvents.OnInputModeChanged -= HandleModeChanged;
        }

        private void HandleStateChanged(GameState s)
        {
            _acceptInput = (s == GameState.Play);
            if (s != GameState.Play) _queue.Clear();
        }

        private void HandleModeChanged(InputMode m) => _mode = m;

        /// <summary>外部 (GameManager) から遅延時間を上書きできる</summary>
        public void SetDelay(float seconds) => _delay = Mathf.Max(0f, seconds);

        private void Update()
        {
            if (!_acceptInput) return;

            if (_detector.TryDetect(out Vector2 rawDir))
            {
                Vector2 transformed = Transform(rawDir, _mode);
                _queue.Enqueue(new PendingInput
                {
                    Direction  = transformed,
                    FireAtTime = Time.time + _delay
                });
            }

            // 遅延が過ぎたものから順次適用
            while (_queue.Count > 0 && _queue.Peek().FireAtTime <= Time.time)
            {
                PendingInput p = _queue.Dequeue();
                GameEvents.RaiseMoveCommand(p.Direction);
            }
        }

        /// <summary>InputMode に応じて方向ベクトルを変換する純粋関数</summary>
        private static Vector2 Transform(Vector2 dir, InputMode mode)
        {
            switch (mode)
            {
                case InputMode.Normal:     return dir;
                case InputMode.ReverseX:   return new Vector2(-dir.x,  dir.y);
                case InputMode.ReverseY:   return new Vector2( dir.x, -dir.y);
                case InputMode.ReverseAll: return -dir;
                case InputMode.Random:
                    int r = Random.Range(0, 4);
                    return r switch
                    {
                        0 => dir,
                        1 => new Vector2(-dir.x,  dir.y),
                        2 => new Vector2( dir.x, -dir.y),
                        _ => -dir
                    };
                default: return dir;
            }
        }
    }
}
