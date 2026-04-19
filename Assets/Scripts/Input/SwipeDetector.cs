using UnityEngine;

namespace ReverseRun.InputSystem
{
    /// <summary>
    /// タッチ / マウスのスワイプを検出して 4方向 (上下左右) の
    /// 正規化ベクトルに変換するだけの純粋なクラス。
    /// Unity の InputManager 依存を InputManager.cs 側に閉じ込めるため分離。
    /// </summary>
    public class SwipeDetector
    {
        private readonly float _minPixels;
        private Vector2 _startPos;
        private bool _tracking;

        public SwipeDetector(float minPixels)
        {
            _minPixels = minPixels;
        }

        /// <summary>
        /// 毎フレーム呼び出し、スワイプが確定したら true を返し dir に方向を入れる。
        /// dir は (1,0)(-1,0)(0,1)(0,-1) のいずれか。
        /// </summary>
        public bool TryDetect(out Vector2 dir)
        {
            dir = Vector2.zero;

            // ---- モバイルタッチ ----
            if (UnityEngine.Input.touchCount > 0)
            {
                Touch t = UnityEngine.Input.GetTouch(0);
                switch (t.phase)
                {
                    case TouchPhase.Began:
                        _startPos = t.position;
                        _tracking = true;
                        break;
                    case TouchPhase.Ended:
                    case TouchPhase.Canceled:
                        if (_tracking && Resolve(t.position, out dir)) { _tracking = false; return true; }
                        _tracking = false;
                        break;
                }
                return false;
            }

            // ---- エディタ / PC 用マウス ----
            if (UnityEngine.Input.GetMouseButtonDown(0))
            {
                _startPos = UnityEngine.Input.mousePosition;
                _tracking = true;
            }
            else if (UnityEngine.Input.GetMouseButtonUp(0) && _tracking)
            {
                _tracking = false;
                if (Resolve(UnityEngine.Input.mousePosition, out dir)) return true;
            }
            return false;
        }

        private bool Resolve(Vector2 endPos, out Vector2 dir)
        {
            dir = Vector2.zero;
            Vector2 delta = endPos - _startPos;
            if (delta.magnitude < _minPixels) return false;

            // より大きい成分を優先し、軸方向 (上下左右) にスナップする
            dir = Mathf.Abs(delta.x) > Mathf.Abs(delta.y)
                ? new Vector2(Mathf.Sign(delta.x), 0f)
                : new Vector2(0f, Mathf.Sign(delta.y));
            return true;
        }
    }
}
