using ZooBattle.Domain.Entities;
using ZooBattle.Domain.Enums;

namespace ZooBattle.Domain.Foods;

/// <summary>Lớp trừu tượng cho đồ ăn. Mỗi loại tự quyết định hiệu ứng lên thú (đa hình).</summary>
public abstract class Food
{
    protected Food(FoodType type, string name, string description)
    {
        Type = type;
        Name = name;
        Description = description;
    }

    public FoodType Type { get; }
    public string Name { get; }
    public string Description { get; }

    /// <summary>Áp dụng hiệu ứng lên thú, trả về thông báo kết quả.</summary>
    public abstract string Apply(Animal target);
}
