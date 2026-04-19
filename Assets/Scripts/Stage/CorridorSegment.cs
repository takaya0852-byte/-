using UnityEngine;

namespace ReverseRun.Stage
{
    /// <summary>
    /// 通路1セグメント分の視覚情報を保持するだけの軽量コンポーネント。
    /// 実体は「左壁 / 右壁」の SpriteRenderer を2つ持つだけ。
    /// StageGenerator からオブジェクトプールで再利用される。
    /// </summary>
    public class CorridorSegment : MonoBehaviour
    {
        [SerializeField] private Transform leftWall;
        [SerializeField] private Transform rightWall;

        public float TopY { get; private set; }
        public float BottomY { get; private set; }

        /// <summary>
        /// 通路を配置する。
        /// </summary>
        /// <param name="centerX">中心X</param>
        /// <param name="bottomY">開始Y</param>
        /// <param name="length">長さ</param>
        /// <param name="width">通路幅</param>
        /// <param name="wallThickness">壁の厚み</param>
        public void Configure(float centerX, float bottomY, float length, float width, float wallThickness = 0.5f)
        {
            BottomY = bottomY;
            TopY    = bottomY + length;
            transform.position = new Vector3(centerX, bottomY + length * 0.5f, 0f);

            float halfW = width * 0.5f;
            // Left
            leftWall.localPosition = new Vector3(-halfW - wallThickness * 0.5f, 0f, 0f);
            leftWall.localScale    = new Vector3(wallThickness, length, 1f);
            // Right
            rightWall.localPosition = new Vector3( halfW + wallThickness * 0.5f, 0f, 0f);
            rightWall.localScale    = new Vector3(wallThickness, length, 1f);
        }
    }
}
