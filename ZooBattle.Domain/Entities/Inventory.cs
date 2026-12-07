using ZooBattle.Domain.Enums;

namespace ZooBattle.Domain.Entities;

/// <summary>Túi đồ ăn của người chơi.</summary>
public sealed class Inventory
{
    private readonly Dictionary<FoodType, int> _items = new();

    public Inventory()
    {
        foreach (FoodType type in Enum.GetValues<FoodType>()) _items[type] = 0;
    }

    public int Count(FoodType type) => _items[type];

    public void Add(FoodType type, int amount = 1)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount), "Số lượng thêm phải > 0.");
        _items[type] += amount;
    }

    /// <summary>Lấy ra 1 món. Trả về false nếu đã hết.</summary>
    public bool TryConsume(FoodType type)
    {
        if (_items[type] <= 0) return false;
        _items[type]--;
        return true;
    }
}
