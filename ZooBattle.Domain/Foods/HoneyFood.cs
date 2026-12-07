using ZooBattle.Domain.Entities;
using ZooBattle.Domain.Enums;

namespace ZooBattle.Domain.Foods;

public sealed class HoneyFood : Food
{
    private readonly int _healPercent;

    public HoneyFood(int healPercent)
        : base(FoodType.Honey, "Mật ong", $"Hồi {healPercent}% HP tối đa")
    {
        if (healPercent <= 0 || healPercent > 100) throw new ArgumentOutOfRangeException(nameof(healPercent));
        _healPercent = healPercent;
    }

    public override string Apply(Animal target)
    {
        int healed = target.Heal(target.Stats.MaxHp * _healPercent / 100);
        return $"{target.Name} ăn mật ong: hồi {healed} HP → {target.Hp}/{target.Stats.MaxHp}";
    }
}
