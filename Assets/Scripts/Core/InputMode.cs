namespace ReverseRun.Core
{
    /// <summary>
    /// 入力方向の変換モード。
    /// スコアに応じて GameManager が段階的に切り替える。
    /// </summary>
    public enum InputMode
    {
        Normal,      // そのまま
        ReverseX,    // 左右反転
        ReverseY,    // 上下反転
        ReverseAll,  // 全反転
        Random       // 毎スワイプでランダムに変換
    }
}
