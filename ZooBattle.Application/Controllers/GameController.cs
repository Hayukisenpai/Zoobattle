using ZooBattle.Application.Abstractions;
using ZooBattle.Application.Config;
using ZooBattle.Application.Models;
using ZooBattle.Application.Services;
using ZooBattle.Domain.Entities;

namespace ZooBattle.Application.Controllers;

/// <summary>
/// Lớp điều khiển luồng game. Mỗi Use Case tương ứng một phương thức public:
/// UC1 SelectAnimal | UC2 Prepare | UC3 FeedAnimal | UC4 FightMonster | UC5 GiveReward | UC6 SaveRecord | UC7 PlaySession.
/// UC8 (xem thông tin) được gọi từ Prepare() và từ ConsoleInput khi đang trong trận;
/// UC9 (bỏ cuộc/thoát) là PrepareChoice.GiveUp, BattleChoice.Surrender và SelectAnimal() trả về null.
/// Chỉ làm việc với giao diện IGameInput/IGameOutput, không biết gì về Console.
/// </summary>
public sealed class GameController
{
    private readonly IAnimalFactory _animals;
    private readonly IMonsterFactory _monsters;
    private readonly BattleService _battle;
    private readonly FoodService _foods;
    private readonly RewardService _rewards;
    private readonly IHighScoreRepository _scores;
    private readonly IGameInput _input;
    private readonly IGameOutput _output;
    private readonly GameSettings _settings;

    public GameController(
        IAnimalFactory animals, IMonsterFactory monsters, BattleService battle, FoodService foods,
        RewardService rewards, IHighScoreRepository scores, IGameInput input, IGameOutput output, GameSettings settings)
    {
        _animals = animals;
        _monsters = monsters;
        _battle = battle;
        _foods = foods;
        _rewards = rewards;
        _scores = scores;
        _input = input;
        _output = output;
        _settings = settings;
    }

    /// <summary>
    /// UC7: chơi trọn một ván từ chọn thú đến khi thắng/thua/bỏ cuộc.
    /// Trả về false nếu người chơi chọn thoát game ngay ở màn hình chọn thú.
    /// </summary>
    public bool PlaySession()
    {
        _output.ShowTitle();
        Animal? animal = SelectAnimal();
        if (animal == null) return false;
        Inventory inventory = _foods.CreateStarterInventory(_settings.StartingFoodEach);

        int reached = 0;
        bool won = false;

        for (int level = 1; level <= _settings.MaxLevel; level++)
        {
            Monster monster = _monsters.Create(level);

            if (!Prepare(animal, monster, inventory, level))
            {
                _output.ShowMessage("Bạn đã bỏ cuộc.", MessageKind.Warning);
                break;
            }

            BattleOutcome outcome = FightMonster(animal, monster, inventory, level);
            if (outcome.Surrendered) break;
            if (!outcome.PlayerWon)
            {
                _output.ShowMessage($"💀 {animal.Name} đã gục ngã ở quái vật cấp {level}. GAME OVER!", MessageKind.Danger);
                break;
            }

            reached = level;
            GiveReward(animal, inventory, monster);

            if (level == _settings.MaxLevel) won = true;
        }

        if (won)
            _output.ShowMessage("🏆 CHÚC MỪNG! Bạn đã đánh bại cả 50 quái vật và trở thành VUA SỞ THÚ!", MessageKind.Highlight);

        SaveRecord(animal.Name, reached, won);
        _output.ShowHighScores(_scores.GetTop(5));
        return true;
    }

    /// <summary>UC1: chọn thú. Trả về null nếu người chơi chọn thoát.</summary>
    public Animal? SelectAnimal()
    {
        IReadOnlyList<Animal> list = _animals.CreateAll();
        int index = _input.ChooseAnimal(list);
        if (index < 0 || index >= list.Count) return null;
        Animal chosen = list[index];
        _output.ShowMessage($"Bạn đã chọn {chosen.Name}!", MessageKind.Success);
        _input.WaitForKey();
        return chosen;
    }

    /// <summary>UC2: màn hình chuẩn bị. Trả về false nếu người chơi bỏ cuộc.</summary>
    public bool Prepare(Animal animal, Monster monster, Inventory inventory, int level)
    {
        while (true)
        {
            _output.ShowPrepareScreen(animal, monster, inventory, level, _settings.MaxLevel);
            switch (_input.AskPrepareChoice())
            {
                case PrepareChoice.Fight:
                    return true;
                case PrepareChoice.Feed:
                    FeedAnimal(animal, inventory);
                    break;
                case PrepareChoice.Info:
                    _output.ShowDetailedInfo(animal, monster, inventory);
                    _input.WaitForKey();
                    break;
                case PrepareChoice.GiveUp:
                    if (_input.Confirm("Chắc chắn bỏ cuộc?")) return false;
                    break;
            }
        }
    }

    /// <summary>UC3: cho thú ăn để tăng chỉ số.</summary>
    public void FeedAnimal(Animal animal, Inventory inventory)
    {
        while (true)
        {
            var type = _input.AskFood(inventory, _foods.Catalog);
            if (type == null) return;

            bool ok = _foods.Feed(animal, inventory, type.Value, out string message);
            _output.ShowMessage(message, ok ? MessageKind.Success : MessageKind.Warning);
        }
    }

    /// <summary>UC4: chiến đấu với quái vật.</summary>
    public BattleOutcome FightMonster(Animal animal, Monster monster, Inventory inventory, int level)
    {
        _output.ShowBattleIntro(animal, monster, level);
        return _battle.Fight(animal, monster, inventory, _input);
    }

    /// <summary>UC5: nhận thưởng sau khi thắng.</summary>
    public RewardResult GiveReward(Animal animal, Inventory inventory, Monster defeated)
    {
        _output.ShowMessage($"✅ Bạn đã hạ gục {defeated.DisplayName}!", MessageKind.Success);
        RewardResult reward = _rewards.Grant(animal, inventory, defeated);
        _output.ShowReward(reward, defeated.DisplayName);
        _input.WaitForKey();
        return reward;
    }

    /// <summary>UC6: lưu kỷ lục.</summary>
    public void SaveRecord(string animalName, int levelReached, bool won)
    {
        _scores.Save(new HighScoreRecord
        {
            AnimalName = animalName,
            LevelReached = levelReached,
            Won = won,
            PlayedAt = DateTime.Now
        });
    }
}
