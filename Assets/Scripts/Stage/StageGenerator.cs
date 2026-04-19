using System.Collections.Generic;
using UnityEngine;
using ReverseRun.Core;
using ReverseRun.Config;
using ReverseRun.Player;

namespace ReverseRun.Stage
{
    /// <summary>
    /// プレイヤーの前方に通路セグメントを連続生成し、
    /// 後方に流れたものは回収 (プーリング再利用) する。
    ///
    /// スコアが上がるほど通路幅が狭くなるよう GameConfig から値を取得。
    /// </summary>
    public class StageGenerator : MonoBehaviour
    {
        [SerializeField] private GameConfig config;
        [SerializeField] private CorridorSegment segmentPrefab;
        [SerializeField] private PlayerController player;
        [SerializeField] private Transform segmentRoot;

        private readonly Queue<CorridorSegment> _active = new Queue<CorridorSegment>(16);
        private readonly Stack<CorridorSegment> _pool   = new Stack<CorridorSegment>(16);

        private float _nextSpawnY;
        private float _currentCenterX;
        private int   _currentScore;

        private void OnEnable()
        {
            GameEvents.OnGameStateChanged += HandleStateChanged;
            GameEvents.OnScoreChanged     += s => _currentScore = s;
        }

        private void OnDisable()
        {
            GameEvents.OnGameStateChanged -= HandleStateChanged;
        }

        private void HandleStateChanged(GameState s)
        {
            if (s == GameState.Ready) ResetStage();
        }

        public void ResetStage()
        {
            // 全セグメントをプールへ戻す
            while (_active.Count > 0)
            {
                var seg = _active.Dequeue();
                seg.gameObject.SetActive(false);
                _pool.Push(seg);
            }
            _currentCenterX = 0f;
            _nextSpawnY     = -5f;
            _currentScore   = 0;

            // 初期前方分を埋める
            while (_nextSpawnY < player.TraveledY + config.spawnAheadDistance)
            {
                SpawnNext();
            }
        }

        private void Update()
        {
            if (player == null || config == null) return;

            // 前方スポーン
            while (_nextSpawnY < player.TraveledY + config.spawnAheadDistance)
            {
                SpawnNext();
            }

            // 後方回収
            while (_active.Count > 0 && _active.Peek().TopY < player.TraveledY - config.despawnBehindDistance)
            {
                var seg = _active.Dequeue();
                seg.gameObject.SetActive(false);
                _pool.Push(seg);
            }
        }

        private void SpawnNext()
        {
            float length = Random.Range(config.segmentLengthMin, config.segmentLengthMax);
            float width  = config.CurrentCorridorWidth(_currentScore);

            // 左右ランダム分岐
            if (Random.value < config.turnProbability)
            {
                float offset = Random.Range(-config.maxLateralOffset, config.maxLateralOffset);
                _currentCenterX = Mathf.Clamp(_currentCenterX + offset, -6f, 6f);
            }

            CorridorSegment seg = _pool.Count > 0 ? _pool.Pop() : Instantiate(segmentPrefab, segmentRoot);
            seg.gameObject.SetActive(true);
            seg.Configure(_currentCenterX, _nextSpawnY, length, width);
            _active.Enqueue(seg);

            _nextSpawnY += length;
        }
    }
}
