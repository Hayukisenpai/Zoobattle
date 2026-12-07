using ZooBattle.Domain.Entities;
using ZooBattle.Domain.Interfaces;
using ZooBattle.Domain.ValueObjects;

namespace ZooBattle.Domain.Skills;

/// <summary>Strategy cụ thể: Hồi 35% HP tối đa.</summary>
public sealed class HealSkill : SkillBase
{
    public HealSkill(string name) : base(name, "Hồi 35% HP tối đa") { }

    public override SkillResult Execute(Creature user, Creature target, IDamageCalculator calculator)
    {
        var result = new SkillResult();
        result.HealedAmount = user.Heal(user.Stats.MaxHp * 35 / 100);
        return result;
    }
}
