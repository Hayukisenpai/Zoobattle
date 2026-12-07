using ZooBattle.Application.Abstractions;
using ZooBattle.Domain.Entities;
using ZooBattle.Domain.Enums;
using ZooBattle.Domain.Foods;
using ZooBattle.Domain.Interfaces;
using ZooBattle.Domain.ValueObjects;
using ZooBattle.Domain.Skills;

namespace ZooBattle.Tests;

/// <summary>Bộ ngẫu nhiên giả lập cho kết quả cố định: mặc định không né, không chí mạng, dao động = 1.0.</summary>
public sealed class FixedRandom : IRandomProvider
{
    private readonly int _next;
    private readonly double _double;

    public FixedRandom(int next = 99, double nextDouble = 0.5)
    {
        _next = next;
        _double = nextDouble;
    }

    public int Next(int maxExclusive) => Math.Min(_next, maxExclusive - 1);

    public double NextDouble() => _double;
}

/// <summary>Người chơi giả lập: luôn chọn Tấn công.</summary>
public class AlwaysAttackInput : IGameInput
{
    public virtual int ChooseAnimal(IReadOnlyList<Animal> animals) => 0;
    public PrepareChoice AskPrepareChoice() => PrepareChoice.Fight;
    public virtual BattleChoice AskBattleAction(Animal player, Monster monster, Inventory inventory) => BattleChoice.Attack;
    public FoodType? AskFood(Inventory inventory, IReadOnlyList<Food> catalog) => null;
    public bool Confirm(string question) => true;
    public bool AskPlayAgain() => false;
    public void WaitForKey() { }
}

/// <summary>Người chơi giả lập: chọn bỏ cuộc ngay lượt đầu tiên.</summary>
public sealed class SurrenderInput : AlwaysAttackInput
{
    public override BattleChoice AskBattleAction(Animal player, Monster monster, Inventory inventory) => BattleChoice.Surrender;
}

/// <summary>Người chơi giả lập: chọn "Thoát game" ở màn hình chọn thú.</summary>
public sealed class ExitAtSelectInput : AlwaysAttackInput
{
    public override int ChooseAnimal(IReadOnlyList<Animal> animals) => -1;
}

/// <summary>Giao diện xuất giả lập: bỏ qua mọi thứ cần hiển thị.</summary>
public sealed class NullOutput : IGameOutput
{
    public void ShowTitle() { }
    public void ShowPrepareScreen(Animal animal, Monster monster, Inventory inventory, int level, int maxLevel) { }
    public void ShowDetailedInfo(Animal animal, Monster monster, Inventory inventory) { }
    public void ShowBattleIntro(Animal animal, Monster monster, int level) { }
    public void ShowBattleStatus(Animal animal, Monster monster, int round) { }
    public void ShowMessage(string message, MessageKind kind = MessageKind.Info) { }
    public void ShowReward(ZooBattle.Application.Models.RewardResult reward, string monsterName) { }
    public void ShowHighScores(IReadOnlyList<HighScoreRecord> records) { }
}

/// <summary>Observer giả lập ghi lại sự kiện để kiểm tra.</summary>
public sealed class RecordingObserver : IBattleObserver
{
    public List<BattleEvent> Events { get; } = new();
    public void OnBattleEvent(BattleEvent battleEvent) => Events.Add(battleEvent);
}

public static class Make
{
    public static Animal Animal(int hp = 100, int atk = 20, int def = 0, int spd = 5, ISkill? skill = null)
        => new("Thử nghiệm", new Stats(hp, atk, def, spd), skill ?? new HeavyStrikeSkill("Kỹ năng"));

    public static Monster Monster(int hp = 100, int atk = 10, int def = 0, int spd = 5, int level = 1)
        => new("Quái", level, new Stats(hp, atk, def, spd));
}
