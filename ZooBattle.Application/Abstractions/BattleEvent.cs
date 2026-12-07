using ZooBattle.Domain.Entities;

namespace ZooBattle.Application.Abstractions;

/// <summary>Sự kiện phát ra trong trận đấu để các Observer (giao diện, log...) hiển thị.</summary>
public sealed class BattleEvent
{
    public BattleEvent(BattleEventType type, string message, int round = 0, Animal? player = null, Monster? monster = null)
    {
        Type = type;
        Message = message;
        Round = round;
        Player = player;
        Monster = monster;
    }

    public BattleEventType Type { get; }
    public string Message { get; }
    public int Round { get; }
    public Animal? Player { get; }
    public Monster? Monster { get; }
}
