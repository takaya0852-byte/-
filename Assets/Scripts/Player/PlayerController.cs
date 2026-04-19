using UnityEngine;
using ReverseRun.Core;
using ReverseRun.Config;

namespace ReverseRun.Player
{
    /// <summary>
    /// プレイヤー (ドット) の移動を担当する。
    /// 一定速度で、最後に指示された方向へ進む。
    /// Rigidbody2D(kinematic) を使い、壁との接触は CollisionHandler が判定する。
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private GameConfig config;

        private Rigidbody2D _rb;
        private Vector2 _direction = Vector2.up;   // 初期は上へ
        private float   _speed;
        private bool    _canMove;

        // プロパティ (他マネージャから参照)
        public float TraveledY => transform.position.y;
        public Vector2 Direction => _direction;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.gravityScale   = 0f;
            _rb.bodyType       = RigidbodyType2D.Kinematic;
            _rb.interpolation  = RigidbodyInterpolation2D.Interpolate;
            _speed = config != null ? config.baseSpeed : 5f;
        }

        private void OnEnable()
        {
            GameEvents.OnMoveCommand       += HandleMoveCommand;
            GameEvents.OnGameStateChanged  += HandleStateChanged;
        }

        private void OnDisable()
        {
            GameEvents.OnMoveCommand       -= HandleMoveCommand;
            GameEvents.OnGameStateChanged  -= HandleStateChanged;
        }

        /// <summary>外部 (GameManager) から速度を更新</summary>
        public void SetSpeed(float speed) => _speed = speed;

        /// <summary>スタート地点へリセット</summary>
        public void ResetPlayer()
        {
            transform.position = Vector3.zero;
            _direction = Vector2.up;
            _rb.linearVelocity = Vector2.zero;
        }

        private void HandleMoveCommand(Vector2 dir)
        {
            // InputManager は単位ベクトルで送ってくる想定
            if (dir.sqrMagnitude > 0.01f) _direction = dir.normalized;
        }

        private void HandleStateChanged(GameState s)
        {
            _canMove = (s == GameState.Play);
            if (!_canMove) _rb.linearVelocity = Vector2.zero;
        }

        private void FixedUpdate()
        {
            if (!_canMove) return;
            _rb.linearVelocity = _direction * _speed;
        }
    }
}
