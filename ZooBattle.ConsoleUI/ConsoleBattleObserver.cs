using ZooBattle.Application.Abstractions;

namespace ZooBattle.ConsoleUI;

/// <summary>Observer cụ thể: nhận sự kiện trận đấu và hiển thị ra Console.</summary>
public sealed class ConsoleBattleObserver : IBattleObserver
{
    private readonly IGameOutput _output;

    public ConsoleBattleObserver(IGameOutput output)
    {
        _output = output ?? throw new ArgumentNullException(nameof(output));
    }

    public void OnBattleEvent(BattleEvent e)
    {
        switch (e.Type)
        {
            case BattleEventType.RoundStart when e.Player != null && e.Monster != null:
                _output.ShowBattleStatus(e.Player, e.Monster, e.Round);
                break;
            case BattleEventType.PlayerHit:
            case BattleEventType.Heal:
                _output.ShowMessage(e.Message, MessageKind.Success);
                break;
            case BattleEventType.MonsterHit:
                _output.ShowMessage(e.Message, MessageKind.Danger);
                break;
            case BattleEventType.Skill:
                _output.ShowMessage(e.Message, MessageKind.Highlight);
                break;
            case BattleEventType.Stun:
            case BattleEventType.Dodge:
                _output.ShowMessage(e.Message, MessageKind.Warning);
                break;
            default:
                _output.ShowMessage(e.Message, MessageKind.Info);
                break;
        }
    }
}
