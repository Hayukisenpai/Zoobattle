using ZooBattle.Application.Models;
using ZooBattle.Domain.Entities;

namespace ZooBattle.Application.Abstractions;

/// <summary>Ranh giới XUẤT dữ liệu của hệ thống (chương trình → người chơi).</summary>
public interface IGameOutput
{
    void ShowTitle();
    void ShowPrepareScreen(Animal animal, Monster monster, Inventory inventory, int level, int maxLevel);
    void ShowDetailedInfo(Animal animal, Monster monster, Inventory inventory);
    void ShowBattleIntro(Animal animal, Monster monster, int level);
    void ShowBattleStatus(Animal animal, Monster monster, int round);
    void ShowMessage(string message, MessageKind kind = MessageKind.Info);
    void ShowReward(RewardResult reward, string monsterName);
    void ShowHighScores(IReadOnlyList<HighScoreRecord> records);
}
