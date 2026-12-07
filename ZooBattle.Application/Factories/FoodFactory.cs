using ZooBattle.Application.Config;
using ZooBattle.Domain.Enums;
using ZooBattle.Domain.Foods;

namespace ZooBattle.Application.Factories;

/// <summary>DESIGN PATTERN: FACTORY - tạo các loại đồ ăn với thông số từ cấu hình.</summary>
public sealed class FoodFactory
{
    private readonly FoodSettings _s;

    public FoodFactory(FoodSettings settings)
    {
        _s = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public Food Create(FoodType type) => type switch
    {
        FoodType.Meat => new MeatFood(_s.MeatMaxHpBonus, _s.MeatHeal),
        FoodType.Fish => new FishFood(_s.FishAttackBonus),
        FoodType.Vegetable => new VegetableFood(_s.VegetableDefenseBonus),
        FoodType.Fruit => new FruitFood(_s.FruitSpeedBonus),
        FoodType.Honey => new HoneyFood(_s.HoneyHealPercent),
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };

    public IReadOnlyList<Food> CreateAll() => Enum.GetValues<FoodType>().Select(Create).ToList();
}
