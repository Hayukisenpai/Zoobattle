using ZooBattle.Application.Abstractions;
using ZooBattle.Application.Config;
using ZooBattle.Domain.Entities;
using ZooBattle.Domain.ValueObjects;

namespace ZooBattle.Application.Factories;

/// <summary>
/// DESIGN PATTERN: FACTORY - quyết định tạo Monster hay BossMonster (đa hình) theo cấp,
/// chỉ số được tính từ cấu hình.
/// </summary>
public sealed class MonsterFactory : IMonsterFactory
{
    private static readonly string[] Types =
        { "Slime", "Dơi quỷ", "Nhện độc", "Sói ma", "Bọ cạp", "Trăn khổng lồ", "Gấu địa ngục", "Quạ đen", "Heo rừng", "Thằn lằn lửa" };

    private static readonly string[] Tiers = { "Nhí", "Hung dữ", "Cuồng bạo", "Tinh anh", "Huyền thoại" };

    private readonly GameSettings _settings;

    public MonsterFactory(GameSettings settings)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    /// <summary>BR11: cấp chia hết cho 10 là BOSS với chỉ số x1.3.</summary>
    public Monster Create(int level)
    {
        if (level < 1 || level > _settings.MaxLevel)
            throw new ArgumentOutOfRangeException(nameof(level), $"Cấp quái phải trong khoảng 1..{_settings.MaxLevel}.");

        MonsterSettings m = _settings.Monster;
        bool boss = level % m.BossEvery == 0;
        double k = boss ? m.BossMultiplier : 1.0;

        var stats = new Stats(
            (int)((m.BaseHp + level * m.HpPerLevel) * k),
            (int)((m.BaseAttack + level * m.AttackPerLevel) * k),
            (int)((m.BaseDefense + level * m.DefensePerLevel) * k),
            (int)(m.BaseSpeed + level * m.SpeedPerLevel));

        string name = $"{Types[(level - 1) % Types.Length]} {Tiers[Math.Min((level - 1) / 10, Tiers.Length - 1)]}";
        return boss ? new BossMonster(name, level, stats) : new Monster(name, level, stats);
    }
}
