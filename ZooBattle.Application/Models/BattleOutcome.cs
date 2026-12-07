namespace ZooBattle.Application.Models;

public sealed class BattleOutcome
{
    public BattleOutcome(bool playerWon, int rounds, bool surrendered = false)
    {
        PlayerWon = playerWon;
        Rounds = rounds;
        Surrendered = surrendered;
    }

    public bool PlayerWon { get; }
    public int Rounds { get; }

    /// <summary>True nếu người chơi chủ động bỏ cuộc giữa trận.</summary>
    public bool Surrendered { get; }
}
