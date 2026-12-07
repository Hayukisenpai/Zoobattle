using ZooBattle.Domain.Entities;
using ZooBattle.Domain.Enums;
using ZooBattle.Domain.Foods;

namespace ZooBattle.Application.Abstractions;

/// <summary>Ranh giới NHẬP dữ liệu của hệ thống (người chơi → chương trình).</summary>
public interface IGameInput
{
    /// <summary>Trả về chỉ số (0-based) của thú được chọn, hoặc -1 nếu người chơi chọn thoát game.</summary>
    int ChooseAnimal(IReadOnlyList<Animal> animals);

    PrepareChoice AskPrepareChoice();

    BattleChoice AskBattleAction(Animal player, Monster monster, Inventory inventory);

    /// <summary>Trả về loại đồ ăn được chọn, hoặc null nếu quay lại.</summary>
    FoodType? AskFood(Inventory inventory, IReadOnlyList<Food> catalog);

    bool Confirm(string question);

    bool AskPlayAgain();

    void WaitForKey();
}
