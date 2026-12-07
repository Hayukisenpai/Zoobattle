using ZooBattle.Application.Abstractions;
using ZooBattle.Domain.Entities;
using ZooBattle.Domain.Enums;
using ZooBattle.Domain.Foods;

namespace ZooBattle.ConsoleUI;

/// <summary>
/// Lớp giao diện NHẬP: người chơi điều khiển bằng phím mũi tên + Enter hoặc phím tắt.
/// Phím tắt: [C] Chiến đấu · [D] Đồ ăn · [A] Xem thông tin · [E] Thoát / Bỏ cuộc · [Y]/[N] Có/Không · [B] Quay lại.
/// </summary>
public sealed class ConsoleInput : IGameInput
{
    private readonly IGameOutput _output;

    public ConsoleInput(IGameOutput output)
    {
        _output = output ?? throw new ArgumentNullException(nameof(output));
    }

    public int ChooseAnimal(IReadOnlyList<Animal> animals)
    {
        var items = new List<MenuItem>();
        for (int i = 0; i < animals.Count; i++)
        {
            Animal a = animals[i];
            items.Add(new MenuItem(i.ToString(),
                $"{a.Name,-12} HP:{a.Stats.MaxHp,-4} Công:{a.Stats.Attack,-3} Thủ:{a.Stats.Defense,-3} Tốc:{a.Stats.Speed,-3}"));
        }
        items.Add(new MenuItem("exit", "Thoát game", 'E', color: ConsoleColor.DarkGray));

        string id = ArrowMenu.Show("Chọn thú của bạn:", items, index =>
            index < animals.Count
                ? new[]
                {
                    $"Kỹ năng [{animals[index].Skill.Name}]: {animals[index].Skill.Description}",
                    $"Hồi chiêu: {animals[index].Skill.Cooldown} lượt"
                }
                : new[] { "Thoát khỏi game.", "" });

        return id == "exit" ? -1 : int.Parse(id);
    }

    public PrepareChoice AskPrepareChoice()
    {
        var items = new List<MenuItem>
        {
            new("fight", "Chiến đấu", 'C'),
            new("feed", "Cho ăn (dùng đồ ăn tăng chỉ số)", 'D'),
            new("info", "Xem thông tin chi tiết", 'A'),
            new("quit", "Bỏ cuộc", 'E', color: ConsoleColor.DarkGray),
        };

        return ArrowMenu.Show("Bạn muốn làm gì?", items) switch
        {
            "fight" => PrepareChoice.Fight,
            "feed" => PrepareChoice.Feed,
            "info" => PrepareChoice.Info,
            _ => PrepareChoice.GiveUp
        };
    }

    public BattleChoice AskBattleAction(Animal player, Monster monster, Inventory inventory)
    {
        while (true)
        {
            string skillLabel = player.CanUseSkill
                ? $"Kỹ năng [{player.Skill.Name}]"
                : $"Kỹ năng [{player.Skill.Name}] (hồi chiêu {player.SkillCooldownLeft} lượt)";

            var items = new List<MenuItem>
            {
                new("attack", "Tấn công", 'T'),
                new("skill", skillLabel, 'K', color: player.CanUseSkill ? null : ConsoleColor.DarkGray),
                new("defend", "Phòng thủ", 'P'),
                new("food", "Dùng đồ ăn", 'D'),
                new("info", "Xem thông tin", 'A'),
                new("surrender", "Bỏ cuộc", 'E', color: ConsoleColor.DarkGray),
            };
            string[] tips =
            {
                "Đòn đánh thường.",
                player.Skill.Description,
                "Giảm 50% sát thương nhận vào trong lượt này.",
                "Ăn để tăng chỉ số hoặc hồi máu (mất lượt).",
                "Xem chỉ số chi tiết của hai bên (không mất lượt).",
                "Kết thúc ván chơi hiện tại."
            };

            string id = ArrowMenu.Show($"Lượt của {player.Name} - chọn hành động:", items, i => new[] { tips[i] });
            switch (id)
            {
                case "attack": return BattleChoice.Attack;
                case "skill": return BattleChoice.Skill;
                case "defend": return BattleChoice.Defend;
                case "food": return BattleChoice.UseFood;
                case "surrender": return BattleChoice.Surrender;
                default: // "info": xem thông tin rồi hiện lại menu
                    _output.ShowDetailedInfo(player, monster, inventory);
                    WaitForKey();
                    break;
            }
        }
    }

    public FoodType? AskFood(Inventory inventory, IReadOnlyList<Food> catalog)
    {
        var items = new List<MenuItem>();
        foreach (Food food in catalog)
        {
            int count = inventory.Count(food.Type);
            items.Add(new MenuItem(food.Type.ToString(), $"{food.Name,-10} x{count}",
                color: count > 0 ? null : ConsoleColor.DarkGray));
        }
        items.Add(new MenuItem("back", "Quay lại", 'B', isCancel: true));

        string id = ArrowMenu.Show("Chọn đồ ăn (Esc: quay lại):", items,
            index => new[] { index < catalog.Count ? catalog[index].Description : "" });

        return id == "back" ? null : Enum.Parse<FoodType>(id);
    }

    /// <summary>Hỏi Có/Không, mặc định chọn "Không" để tránh bấm nhầm.</summary>
    public bool Confirm(string question) => AskYesNo(question, defaultIndex: 1);

    public bool AskPlayAgain() => AskYesNo("Chơi lại?", defaultIndex: 0);

    public void WaitForKey()
    {
        Console.Write("\n(Nhấn phím bất kỳ để tiếp tục)");
        if (Console.IsInputRedirected)
            _ = Console.ReadLine() ?? throw new EndOfStreamException("Đầu vào đã kết thúc.");
        else
            Console.ReadKey(true);
        Console.WriteLine();
    }

    private static bool AskYesNo(string question, int defaultIndex)
    {
        var items = new List<MenuItem>
        {
            new("yes", "Có", 'Y'),
            new("no", "Không", 'N', isCancel: true),
        };
        return ArrowMenu.Show(question, items, start: defaultIndex) == "yes";
    }
}
