namespace ZooBattle.Application.Config;

/// <summary>Toàn bộ thông số cấu hình game (đọc từ file JSON, không gán cứng trong code).</summary>
public sealed class GameSettings
{
    public int MaxLevel { get; set; } = 50;
    public int StartingFoodEach { get; set; } = 2;
    public string DataFolder { get; set; } = "data";
    public MonsterSettings Monster { get; set; } = new();
    public FoodSettings Food { get; set; } = new();
    public RewardSettings Reward { get; set; } = new();
    public BattleSettings Battle { get; set; } = new();
    public List<AnimalTemplate> Animals { get; set; } = CreateDefaultAnimals();

    public static GameSettings CreateDefault() => new();

    /// <summary>Kiểm tra cấu hình hợp lệ, ném InvalidOperationException nếu sai.</summary>
    public void Validate()
    {
        if (MaxLevel < 1) throw new InvalidOperationException("MaxLevel phải >= 1.");
        if (StartingFoodEach < 0) throw new InvalidOperationException("StartingFoodEach không được âm.");
        if (string.IsNullOrWhiteSpace(DataFolder)) throw new InvalidOperationException("DataFolder không được trống.");
        if (Animals == null || Animals.Count == 0) throw new InvalidOperationException("Danh sách thú trống.");
        if (Monster.BossEvery < 1) throw new InvalidOperationException("BossEvery phải >= 1.");
    }

    private static List<AnimalTemplate> CreateDefaultAnimals() => new()
    {
        new AnimalTemplate("Sư tử", 110, 15, 6, 8, "Heavy", "Gầm vang"),
        new AnimalTemplate("Hổ", 100, 17, 5, 10, "Pierce", "Vồ xé"),
        new AnimalTemplate("Voi", 150, 11, 10, 3, "Heal", "Vòi phun hồi phục"),
        new AnimalTemplate("Gấu", 130, 14, 8, 5, "Double", "Tát gấu"),
        new AnimalTemplate("Tê giác", 140, 12, 12, 2, "Stun", "Húc sừng"),
        new AnimalTemplate("Cá sấu", 120, 15, 9, 4, "Lifesteal", "Cắn xé"),
        new AnimalTemplate("Đại bàng", 85, 14, 4, 13, "Pierce", "Lao xuống"),
        new AnimalTemplate("Khỉ", 90, 12, 5, 14, "Double", "Liên hoàn trảo"),
        new AnimalTemplate("Sói", 105, 15, 6, 11, "Lifesteal", "Cắn hút máu"),
        new AnimalTemplate("Rắn hổ mang", 95, 16, 5, 9, "Stun", "Phun nọc"),
    };
}

public sealed class AnimalTemplate
{
    public AnimalTemplate() { }

    public AnimalTemplate(string name, int hp, int attack, int defense, int speed, string skillKey, string skillName)
    {
        Name = name; Hp = hp; Attack = attack; Defense = defense; Speed = speed;
        SkillKey = skillKey; SkillName = skillName;
    }

    public string Name { get; set; } = "";
    public int Hp { get; set; }
    public int Attack { get; set; }
    public int Defense { get; set; }
    public int Speed { get; set; }
    public string SkillKey { get; set; } = "Heavy";
    public string SkillName { get; set; } = "";
}

public sealed class MonsterSettings
{
    public double BaseHp { get; set; } = 30;
    public double HpPerLevel { get; set; } = 14;
    public double BaseAttack { get; set; } = 5;
    public double AttackPerLevel { get; set; } = 1.8;
    public double BaseDefense { get; set; } = 2;
    public double DefensePerLevel { get; set; } = 0.9;
    public double BaseSpeed { get; set; } = 4;
    public double SpeedPerLevel { get; set; } = 0.7;
    public int BossEvery { get; set; } = 10;
    public double BossMultiplier { get; set; } = 1.3;
}

public sealed class FoodSettings
{
    public int MeatMaxHpBonus { get; set; } = 30;
    public int MeatHeal { get; set; } = 30;
    public int FishAttackBonus { get; set; } = 3;
    public int VegetableDefenseBonus { get; set; } = 3;
    public int FruitSpeedBonus { get; set; } = 2;
    public int HoneyHealPercent { get; set; } = 50;
}

public sealed class RewardSettings
{
    public int HpPerWin { get; set; } = 12;
    public int AttackPerWin { get; set; } = 2;
    public int SpeedPerWin { get; set; } = 1;
    public int DefenseEveryNWins { get; set; } = 2;
    public int HealPercentAfterWin { get; set; } = 30;
    public int FoodDropNormal { get; set; } = 2;
    public int FoodDropBoss { get; set; } = 4;
}

public sealed class BattleSettings
{
    public int DodgePercentPerSpeedPoint { get; set; } = 2;
    public int MaxDodgePercent { get; set; } = 20;
    public int BaseCritPercent { get; set; } = 5;
    public int MaxCritPercent { get; set; } = 35;
    public double CritMultiplier { get; set; } = 1.5;
    public double DefenseFactor { get; set; } = 0.5;
    public double PierceDefenseFactor { get; set; } = 0.15;
}
