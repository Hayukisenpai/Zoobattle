using ZooBattle.Domain.ValueObjects;

namespace ZooBattle.Domain.Entities;

/// <summary>Quái BOSS (xuất hiện mỗi 10 cấp): tung đòn mạnh thường xuyên hơn.</summary>
public sealed class BossMonster : Monster
{
    public BossMonster(string name, int level, Stats stats) : base(name, level, stats) { }

    public override bool IsBoss => true;

    protected override int HeavyAttackChancePercent => 35;

    public override string DisplayName => $"[BOSS] {Name} Lv{Level}";
}
