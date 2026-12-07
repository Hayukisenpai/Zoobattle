using ZooBattle.Domain.Entities;
using ZooBattle.Domain.Enums;

namespace ZooBattle.Domain.Foods;

public sealed class MeatFood : Food
{
    private readonly int _maxHpBonus;
    private readonly int _heal;

    public MeatFood(int maxHpBonus, int heal)
        : base(FoodType.Meat, "Thịt nướng", $"+{maxHpBonus} HP tối đa, hồi {heal} HP")
    {
        _maxHpBonus = maxHpBonus;
        _heal = heal;
    }

    public override string Apply(Animal target)
    {
        target.Boost(hp: _maxHpBonus);
        target.Heal(_heal);
        return $"{target.Name} ăn thịt: HP tối đa +{_maxHpBonus} → {target.Stats.MaxHp}";
    }
}
