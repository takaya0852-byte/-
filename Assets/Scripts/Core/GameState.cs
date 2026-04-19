namespace ReverseRun.Core
{
    /// <summary>
    /// ゲーム全体の状態を表す列挙型。
    /// Start → Ready → Play → GameOver の順に遷移する。
    /// </summary>
    public enum GameState
    {
        Start,
        Ready,
        Play,
        GameOver
    }
}
