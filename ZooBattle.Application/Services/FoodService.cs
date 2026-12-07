using ZooBattle.Application.Factories;
using ZooBattle.Domain.Entities;
using ZooBattle.Domain.Enums;
using ZooBattle.Domain.Foods;

namespace ZooBattle.Application.Services;

/// <summary>Xử lý nghiệp vụ cho thú ăn. BR9: chỉ được ăn khi trong túi còn món đó.</summary>
public sealed class FoodService
{
    private readonly FoodFactory _factory;

    public FoodService(FoodFactory factory)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        Catalog = factory.CreateAll();
    }

    public IReadOnlyList<Food> Catalog { get; }

    public bool Feed(Animal animal, Inventory inventory, FoodType type, out string message)
    {
        if (animal == null) throw new ArgumentNullException(nameof(animal));
        if (inventory == null) throw new ArgumentNullException(nameof(inventory));

        if (!inventory.TryConsume(type))
        {
            message = "Đã hết món này trong túi!";
            return false;
        }

        message = _factory.Create(type).Apply(animal);
        return true;
    }

    /// <summary>Tạo túi đồ khởi đầu với số lượng mỗi loại theo cấu hình.</summary>
    public Inventory CreateStarterInventory(int amountEach)
    {
        var inventory = new Inventory();
        if (amountEach <= 0) return inventory;
        foreach (FoodType type in Enum.GetValues<FoodType>()) inventory.Add(type, amountEach);
        return inventory;
    }
}
