using ZooBattle.Domain.Entities;
using ZooBattle.Domain.Enums;

namespace ZooBattle.Domain.Foods;

public sealed class VegetableFood : Food
{
    private readonly int _bonus;

    public VegetableFood(int bonus) : base(FoodType.Vegetable, "Rau củ", $"+{bonus} Thủ") => _bonus = bonus;

    public override string Apply(Animal target)
    {
        target.Boost(defense: _bonus);
        return $"{target.Name} ăn rau củ: Thủ +{_bonus} → {target.Stats.Defense}";
    }
}
