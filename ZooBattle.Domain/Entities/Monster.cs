using ZooBattle.Domain.Interfaces;
using ZooBattle.Domain.ValueObjects;

namespace ZooBattle.Domain.Entities;

/// <summary>Quái vật thường.</summary>
public class Monster : Creature
{
    public Monster(string name, int level, Stats stats) : base(name, stats)
    {
        if (level < 1) throw new ArgumentOutOfRangeException(nameof(level), "Cấp quái phải >= 1.");
        Level = level;
    }

    public int Level { get; }

    public virtual bool IsBoss => false;

    /// <summary>Xác suất (%) tung đòn mạnh. Lớp con có thể thay đổi.</summary>
    protected virtual int HeavyAttackChancePercent => 20;

    public override string DisplayName => $"{Name} Lv{Level}";

    /// <summary>BR14: chọn hệ số sát thương của lượt này (đòn mạnh x1.5 với xác suất 20%, BOSS 35%).</summary>
    public double PickAttackMultiplier(IRandomProvider random)
        => random.Next(100) < HeavyAttackChancePercent ? 1.5 : 1.0;
}
