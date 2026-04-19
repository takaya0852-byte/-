using UnityEngine;
using ReverseRun.Core;

namespace ReverseRun.Player
{
    /// <summary>
    /// プレイヤーに取り付け、"Wall" レイヤーに触れたら死亡イベントを発行する。
    /// ロジック以外 (演出) には関与せず、通知だけに責務を限定。
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class CollisionHandler : MonoBehaviour
    {
        [Tooltip("壁とみなすレイヤー")]
        [SerializeField] private LayerMask wallLayer;

        private bool _dead;

        private void OnEnable()
        {
            GameEvents.OnGameStateChanged += s => { if (s == GameState.Play) _dead = false; };
            GameEvents.OnPlayerRevived    += () => _dead = false;
        }

        private void OnCollisionEnter2D(Collision2D other) => TryDie(other.gameObject);
        private void OnTriggerEnter2D(Collider2D other)    => TryDie(other.gameObject);

        private void TryDie(GameObject go)
        {
            if (_dead) return;
            if (((1 << go.layer) & wallLayer) == 0) return;
            _dead = true;
            GameEvents.RaisePlaySfx("Explode");
            GameEvents.RaisePlayerDied();
        }
    }
}
