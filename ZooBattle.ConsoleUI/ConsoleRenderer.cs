using ZooBattle.Application.Abstractions;
using ZooBattle.Application.Models;
using ZooBattle.Domain.Entities;
using ZooBattle.Domain.Enums;

namespace ZooBattle.ConsoleUI;

/// <summary>Lớp giao diện XUẤT: chỉ vẽ lên màn hình Console, không chứa nghiệp vụ.</summary>
public sealed class ConsoleRenderer : IGameOutput
{
    private static readonly Dictionary<FoodType, string> ShortNames = new()
    {
        { FoodType.Meat, "Thịt" }, { FoodType.Fish, "Cá" }, { FoodType.Vegetable, "Rau" },
        { FoodType.Fruit, "Trái cây" }, { FoodType.Honey, "Mật ong" }
    };

    public void ShowTitle()
    {
        Console.Clear();
        Write("╔══════════════════════════════════════╗", ConsoleColor.Cyan);
        Write("║         🦁  ZOO BATTLE  🐯            ║", ConsoleColor.Cyan);
        Write("║   Chọn 1 thú - Đánh 50 quái vật      ║", ConsoleColor.Cyan);
        Write("╚══════════════════════════════════════╝", ConsoleColor.Cyan);
        Console.WriteLine();
    }

    public void ShowPrepareScreen(Animal animal, Monster monster, Inventory inventory, int level, int maxLevel)
    {
        Console.Clear();
        Write($"═══ CHUẨN BỊ CHO TRẬN {level}/{maxLevel} ═══", ConsoleColor.Cyan);
        Write($"Đối thủ: {monster.DisplayName}  (HP:{monster.Stats.MaxHp} Công:{monster.Stats.Attack} Thủ:{monster.Stats.Defense} Tốc:{monster.Stats.Speed})",
            monster.IsBoss ? ConsoleColor.Magenta : ConsoleColor.Yellow);
        Console.WriteLine();
        Write($"🐾 {animal.Name}", ConsoleColor.Green);
        Console.WriteLine($"   HP: {Bar(animal.Hp, animal.Stats.MaxHp)} {animal.Hp}/{animal.Stats.MaxHp}");
        Console.WriteLine($"   Công: {animal.Stats.Attack}   Thủ: {animal.Stats.Defense}   Tốc độ: {animal.Stats.Speed}");
        string bag = string.Join(" | ", Enum.GetValues<FoodType>().Select(t => $"{ShortNames[t]} x{inventory.Count(t)}"));
        Console.WriteLine($"   Túi: {bag}");
    }

    public void ShowDetailedInfo(Animal animal, Monster monster, Inventory inventory)
    {
        Console.WriteLine();
        Write("──────── THÔNG TIN CHI TIẾT ────────", ConsoleColor.Cyan);
        Write($"🐾 {animal.Name}: HP {animal.Hp}/{animal.Stats.MaxHp} | Công {animal.Stats.Attack} | Thủ {animal.Stats.Defense} | Tốc {animal.Stats.Speed}", ConsoleColor.Green);
        Console.WriteLine($"   Kỹ năng [{animal.Skill.Name}]: {animal.Skill.Description}");
        Console.WriteLine($"   Hồi chiêu: {animal.Skill.Cooldown} lượt (còn {animal.SkillCooldownLeft})");
        Write($"{(monster.IsBoss ? "👑" : "👹")} {monster.DisplayName}: HP {monster.Hp}/{monster.Stats.MaxHp} | Công {monster.Stats.Attack} | Thủ {monster.Stats.Defense} | Tốc {monster.Stats.Speed}",
            monster.IsBoss ? ConsoleColor.Magenta : ConsoleColor.Yellow);
        string bag = string.Join(" | ", Enum.GetValues<FoodType>().Select(t => $"{ShortNames[t]} x{inventory.Count(t)}"));
        Console.WriteLine($"   Túi đồ: {bag}");
    }

    public void ShowBattleIntro(Animal animal, Monster monster, int level)
    {
        Console.Clear();
        Write($"⚔ TRẬN {level}: {animal.Name} VS {monster.DisplayName}", ConsoleColor.Red);
    }

    public void ShowBattleStatus(Animal animal, Monster monster, int round)
    {
        Console.WriteLine($"\n──────── Lượt {round} ────────");
        Console.WriteLine($"{animal.DisplayName,-24} {Bar(animal.Hp, animal.Stats.MaxHp)} {animal.Hp}/{animal.Stats.MaxHp}");
        Console.WriteLine($"{monster.DisplayName,-24} {Bar(monster.Hp, monster.Stats.MaxHp)} {monster.Hp}/{monster.Stats.MaxHp}");
    }

    public void ShowMessage(string message, MessageKind kind = MessageKind.Info)
    {
        ConsoleColor color = kind switch
        {
            MessageKind.Success => ConsoleColor.Green,
            MessageKind.Warning => ConsoleColor.Yellow,
            MessageKind.Danger => ConsoleColor.Red,
            MessageKind.Highlight => ConsoleColor.Magenta,
            _ => ConsoleColor.Gray
        };
        Write(message, color);
    }

    public void ShowReward(RewardResult reward, string monsterName)
    {
        string def = reward.DefenseGain > 0 ? $", Thủ+{reward.DefenseGain}" : "";
        Write($"⬆ Mạnh lên! HP+{reward.HpGain}, Công+{reward.AttackGain}, Tốc+{reward.SpeedGain}{def}. Hồi {reward.Healed} HP.", ConsoleColor.Cyan);
        Write($"🍖 Nhặt được: {string.Join(", ", reward.Drops.Select(d => ShortNames[d]))}", ConsoleColor.Yellow);
    }

    public void ShowHighScores(IReadOnlyList<HighScoreRecord> records)
    {
        Console.WriteLine();
        Write("═══ BẢNG KỶ LỤC ═══", ConsoleColor.Cyan);
        if (records.Count == 0) { Console.WriteLine("(chưa có)"); return; }
        for (int i = 0; i < records.Count; i++)
        {
            HighScoreRecord r = records[i];
            Console.WriteLine($"{i + 1}. {r.AnimalName,-12} đến cấp {r.LevelReached,2} {(r.Won ? "🏆" : "")}  ({r.PlayedAt:dd/MM/yyyy HH:mm})");
        }
    }

    private static string Bar(int cur, int max, int width = 20)
    {
        int fill = (int)Math.Round((double)cur / max * width);
        fill = Math.Clamp(fill, 0, width);
        return "[" + new string('█', fill) + new string('░', width - fill) + "]";
    }

    private static void Write(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }
}
