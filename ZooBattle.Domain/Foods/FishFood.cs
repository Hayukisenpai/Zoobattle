using ZooBattle.Domain.Entities;
using ZooBattle.Domain.Enums;

namespace ZooBattle.Domain.Foods;

public sealed class FishFood : Food
{
    private readonly int _bonus;

    public FishFood(int bonus) : base(FoodType.Fish, "Cá tươi", $"+{bonus} Công") => _bonus = bonus;

    public override string Apply(Animal target)
    {
        target.Boost(attack: _bonus);
        return $"{target.Name} ăn cá: Công +{_bonus} → {target.Stats.Attack}";
    }
}
