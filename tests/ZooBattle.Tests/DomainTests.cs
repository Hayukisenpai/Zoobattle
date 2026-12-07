using ZooBattle.Domain.Entities;
using ZooBattle.Domain.Enums;
using ZooBattle.Domain.Foods;
using ZooBattle.Domain.Skills;
using ZooBattle.Domain.ValueObjects;
using ZooBattle.Application.Config;
using ZooBattle.Application.Services;

namespace ZooBattle.Tests;

public class DomainTests
{
    private readonly DamageCalculator _calc = new(new FixedRandom(), new BattleSettings());

    [TestCase("Stats: giá trị âm bị từ chối (đóng gói/kiểm tra hợp lệ)")]
    public void Stats_Negative_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Stats(0, 1, 1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Stats(10, -1, 1, 1));
    }

    [TestCase("Creature: nhận sát thương không làm HP âm")]
    public void TakeDamage_HpNeverBelowZero()
    {
        Animal a = Make.Animal(hp: 50);
        a.TakeDamage(999);
        Assert.Equal(0, a.Hp);
        Assert.False(a.IsAlive);
    }

    [TestCase("Creature: hồi máu không vượt HP tối đa")]
    public void Heal_HpNeverAboveMax()
    {
        Animal a = Make.Animal(hp: 50);
        a.TakeDamage(10);
        int healed = a.Heal(100);
        Assert.Equal(10, healed);
        Assert.Equal(50, a.Hp);
    }

    [TestCase("Creature: sát thương âm ném ngoại lệ")]
    public void TakeDamage_Negative_Throws()
        => Assert.Throws<ArgumentOutOfRangeException>(() => Make.Animal().TakeDamage(-5));

    [TestCase("Animal: phòng thủ giảm 50% sát thương (đa hình IncomingDamageFactor)")]
    public void Defending_HalvesDamage()
    {
        Monster m = Make.Monster(atk: 30, spd: 5);
        Animal normal = Make.Animal(hp: 200, def: 0, spd: 5);
        Animal defending = Make.Animal(hp: 200, def: 0, spd: 5);
        defending.Defend();

        int d1 = _calc.Strike(m, normal, 1.0, false).Damage;
        int d2 = _calc.Strike(m, defending, 1.0, false).Damage;
        Assert.Equal(30, d1);
        Assert.Equal(15, d2);
    }

    [TestCase("Animal: kỹ năng có thời gian hồi chiêu")]
    public void Skill_CooldownEnforced()
    {
        Animal a = Make.Animal();
        Monster m = Make.Monster(hp: 9999);
        a.UseSkill(m, _calc);
        Assert.False(a.CanUseSkill);
        Assert.Throws<InvalidOperationException>(() => a.UseSkill(m, _calc));
        for (int i = 0; i < a.Skill.Cooldown + 1; i++) a.EndRound();
        Assert.True(a.CanUseSkill);
    }

    [TestCase("Skill (Strategy): HeavyStrike gây x2 sát thương")]
    public void HeavyStrike_DoublesDamage()
    {
        Animal a = Make.Animal(atk: 20);
        Monster m = Make.Monster(hp: 500, def: 0);
        SkillResult r = new HeavyStrikeSkill("x").Execute(a, m, _calc);
        Assert.Equal(40, r.Hits[0].Damage);
    }

    [TestCase("Skill (Strategy): DoubleStrike đánh 2 lần")]
    public void DoubleStrike_HitsTwice()
    {
        SkillResult r = new DoubleStrikeSkill("x").Execute(Make.Animal(atk: 20), Make.Monster(hp: 500), _calc);
        Assert.Equal(2, r.Hits.Count);
    }

    [TestCase("Skill (Strategy): StunSkill làm choáng mục tiêu còn sống")]
    public void StunSkill_StunsTarget()
    {
        Monster m = Make.Monster(hp: 500);
        SkillResult r = new StunSkill("x").Execute(Make.Animal(), m, _calc);
        Assert.True(r.TargetStunned);
        Assert.True(m.ConsumeStun());
        Assert.False(m.ConsumeStun());
    }

    [TestCase("Skill (Strategy): Lifesteal hút 50% sát thương")]
    public void Lifesteal_HealsUser()
    {
        Animal a = Make.Animal(hp: 200, atk: 20);
        a.TakeDamage(100);
        SkillResult r = new LifestealSkill("x").Execute(a, Make.Monster(hp: 500), _calc);
        Assert.Equal(r.Hits[0].Damage / 2, r.HealedAmount);
    }

    [TestCase("Food: thịt tăng HP tối đa, cá tăng Công")]
    public void Food_AppliesEffect()
    {
        Animal a = Make.Animal(hp: 100, atk: 10);
        new MeatFood(30, 30).Apply(a);
        new FishFood(3).Apply(a);
        Assert.Equal(130, a.Stats.MaxHp);
        Assert.Equal(13, a.Stats.Attack);
    }

    [TestCase("Inventory: hết đồ thì không ăn được")]
    public void Inventory_ConsumeEmpty_ReturnsFalse()
    {
        var inv = new Inventory();
        Assert.False(inv.TryConsume(FoodType.Fish));
        inv.Add(FoodType.Fish, 2);
        Assert.True(inv.TryConsume(FoodType.Fish));
        Assert.Equal(1, inv.Count(FoodType.Fish));
    }

    [TestCase("Damage: sát thương tối thiểu luôn là 1 (quy tắc nghiệp vụ)")]
    public void Damage_MinimumIsOne()
    {
        Animal weak = Make.Animal(atk: 1);
        Monster tank = Make.Monster(def: 500);
        Assert.Equal(1, _calc.Strike(weak, tank, 1.0, false).Damage);
    }

    [TestCase("Damage: chí mạng nhân 1.5 sát thương")]
    public void Damage_Critical()
    {
        var calc = new DamageCalculator(new FixedRandom(next: 0), new BattleSettings());
        HitResult h = calc.Strike(Make.Animal(atk: 20, spd: 5), Make.Monster(def: 0, spd: 5), 1.0, false);
        Assert.True(h.IsCritical);
        Assert.Equal(30, h.Damage);
    }

    [TestCase("Damage: xuyên giáp bỏ qua phần lớn Thủ")]
    public void Damage_PierceIgnoresArmor()
    {
        Animal a = Make.Animal(atk: 100);
        Monster m = Make.Monster(def: 100);
        int normal = _calc.Strike(a, m, 1.0, false).Damage;
        int pierce = _calc.Strike(a, m, 1.0, true).Damage;
        Assert.True(pierce > normal, "Xuyên giáp phải gây nhiều sát thương hơn.");
    }

    [TestCase("Monster: BossMonster ghi đè IsBoss và DisplayName")]
    public void Boss_OverridesBehaviour()
    {
        Monster boss = new BossMonster("Rồng", 10, new Stats(100, 10, 1, 1));
        Monster normal = Make.Monster(level: 3);
        Assert.True(boss.IsBoss);
        Assert.False(normal.IsBoss);
        Assert.True(boss.DisplayName.Contains("BOSS"));
    }
}
