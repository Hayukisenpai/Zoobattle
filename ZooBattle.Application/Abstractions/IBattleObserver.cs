namespace ZooBattle.Application.Abstractions;

/// <summary>
/// DESIGN PATTERN: OBSERVER - vai trò "Observer".
/// BattleService (Subject) thông báo mọi diễn biến trận đấu, giao diện chỉ việc lắng nghe và hiển thị.
/// </summary>
public interface IBattleObserver
{
    void OnBattleEvent(BattleEvent battleEvent);
}
