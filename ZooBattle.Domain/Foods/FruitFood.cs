using ZooBattle.Domain.Entities;
using ZooBattle.Domain.Enums;

namespace ZooBattle.Domain.Foods;

public sealed class FruitFood : Food
{
    private readonly int _bonus;

    public FruitFood(int bonus) : base(FoodType.Fruit, "Trái cây", $"+{bonus} Tốc độ") => _bonus = bonus;

    public override string Apply(Animal target)
    {
        target.Boost(speed: _bonus);
        return $"{target.Name} ăn trái cây: Tốc độ +{_bonus} → {target.Stats.Speed}";
    }
}
