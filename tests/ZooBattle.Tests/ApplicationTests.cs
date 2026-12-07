using ZooBattle.Application.Abstractions;
using ZooBattle.Application.Config;
using ZooBattle.Application.Controllers;
using ZooBattle.Application.Factories;
using ZooBattle.Application.Services;
using ZooBattle.Domain.Entities;
using ZooBattle.Domain.Enums;
using ZooBattle.Domain.Skills;
using ZooBattle.Infrastructure.Persistence;

namespace ZooBattle.Tests;

public class ApplicationTests
{
    private readonly GameSettings _settings = GameSettings.CreateDefault();

    [TestCase("MonsterFactory: cấp 10 là BOSS mạnh hơn quái thường")]
    public void MonsterFactory_BossAtLevel10()
    {
        var f = new MonsterFactory(_settings);
        Monster boss = f.Create(10);
        Monster normal = f.Create(9);
        Assert.True(boss is BossMonster);
        Assert.False(normal is BossMonster);
        Assert.True(boss.Stats.MaxHp > normal.Stats.MaxHp);
    }

    [TestCase("MonsterFactory: chỉ số tăng theo cấp, cấp ngoài khoảng bị từ chối")]
    public void MonsterFactory_ScalesAndValidates()
    {
        var f = new MonsterFactory(_settings);
        Assert.True(f.Create(20).Stats.Attack > f.Create(2).Stats.Attack);
        Assert.Throws<ArgumentOutOfRangeException>(() => f.Create(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => f.Create(51));
    }

    [TestCase("AnimalFactory: tạo đủ 10 thú từ cấu hình")]
    public void AnimalFactory_CreatesTen()
    {
        var animals = new AnimalFactory(_settings, new SkillFactory()).CreateAll();
        Assert.Equal(10, animals.Count);
    }

    [TestCase("SkillFactory: khóa không tồn tại ném lỗi; có thể đăng ký kỹ năng mới")]
    public void SkillFactory_UnknownThrows_AndExtensible()
    {
        var f = new SkillFactory();
        Assert.Throws<ArgumentException>(() => f.Create("KhongCo", "x"));
        f.Register("Custom", n => new PierceSkill(n));
        Assert.Equal("Tên", f.Create("custom", "Tên").Name);
    }

    [TestCase("RewardService: thắng tăng chỉ số và nhặt đồ ăn (BOSS rơi nhiều hơn)")]
    public void Reward_GrowsAndDrops()
    {
        var reward = new RewardService(_settings.Reward, new FixedRandom(0));
        Animal a = Make.Animal(hp: 100, atk: 10);
        var inv = new Inventory();

        var r1 = reward.Grant(a, inv, Make.Monster(level: 1));
        Assert.Equal(112, a.Stats.MaxHp);
        Assert.Equal(12, a.Stats.Attack);
        Assert.Equal(2, r1.Drops.Count);

        var r2 = reward.Grant(a, inv, new BossMonster("B", 10, Make.Monster().Stats));
        Assert.Equal(4, r2.Drops.Count);
    }

    [TestCase("FoodService: ăn thành công trừ 1 món, hết đồ thì thất bại")]
    public void FoodService_Feed()
    {
        var foods = new FoodService(new FoodFactory(_settings.Food));
        Inventory inv = foods.CreateStarterInventory(1);
        Animal a = Make.Animal(atk: 10);

        Assert.True(foods.Feed(a, inv, FoodType.Fish, out _));
        Assert.Equal(13, a.Stats.Attack);
        Assert.False(foods.Feed(a, inv, FoodType.Fish, out string msg));
        Assert.True(msg.Contains("hết"));
    }

    [TestCase("BattleService: thú mạnh thắng quái yếu và Observer nhận được sự kiện")]
    public void Battle_PlayerWins_ObserverNotified()
    {
        var random = new FixedRandom();
        var foods = new FoodService(new FoodFactory(_settings.Food));
        var battle = new BattleService(new DamageCalculator(random, _settings.Battle), random, foods);
        var observer = new RecordingObserver();
        battle.Subscribe(observer);

        Animal player = Make.Animal(hp: 500, atk: 60, spd: 10);
        Monster monster = Make.Monster(hp: 100, atk: 5, spd: 1);
        var outcome = battle.Fight(player, monster, new Inventory(), new AlwaysAttackInput());

        Assert.True(outcome.PlayerWon);
        Assert.False(monster.IsAlive);
        Assert.True(observer.Events.Any(e => e.Type == BattleEventType.RoundStart));
        Assert.True(observer.Events.Any(e => e.Type == BattleEventType.PlayerHit));
    }

    [TestCase("BattleService: thú yếu bị quái mạnh đánh bại")]
    public void Battle_PlayerLoses()
    {
        var random = new FixedRandom();
        var foods = new FoodService(new FoodFactory(_settings.Food));
        var battle = new BattleService(new DamageCalculator(random, _settings.Battle), random, foods);

        Animal player = Make.Animal(hp: 30, atk: 1, spd: 1);
        Monster monster = Make.Monster(hp: 9999, atk: 50, spd: 10);
        var outcome = battle.Fight(player, monster, new Inventory(), new AlwaysAttackInput());
        Assert.False(outcome.PlayerWon);
    }

    [TestCase("GameSettings: cấu hình sai bị phát hiện (Validate)")]
    public void Settings_InvalidDetected()
    {
        var s = GameSettings.CreateDefault();
        s.MaxLevel = 0;
        Assert.Throws<InvalidOperationException>(() => s.Validate());
    }

    [TestCase("BattleService: người chơi chọn Bỏ cuộc → trận kết thúc với cờ Surrendered")]
    public void Battle_Surrender()
    {
        var random = new FixedRandom();
        var foods = new FoodService(new FoodFactory(_settings.Food));
        var battle = new BattleService(new DamageCalculator(random, _settings.Battle), random, foods);

        var outcome = battle.Fight(Make.Animal(), Make.Monster(), new Inventory(), new SurrenderInput());
        Assert.True(outcome.Surrendered);
        Assert.False(outcome.PlayerWon);
    }

    [TestCase("GameController: chọn Thoát ở màn hình chọn thú → PlaySession trả về false")]
    public void Controller_ExitAtSelect_ReturnsFalse()
    {
        var random = new FixedRandom();
        var foods = new FoodService(new FoodFactory(_settings.Food));
        var battle = new BattleService(new DamageCalculator(random, _settings.Battle), random, foods);
        var controller = new GameController(
            new AnimalFactory(_settings, new SkillFactory()), new MonsterFactory(_settings), battle, foods,
            new RewardService(_settings.Reward, random), new InMemoryHighScoreRepository(),
            new ExitAtSelectInput(), new NullOutput(), _settings);

        Assert.False(controller.PlaySession());
    }
}
