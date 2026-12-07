using ZooBattle.Domain.Entities;
using ZooBattle.Domain.Interfaces;
using ZooBattle.Domain.ValueObjects;

namespace ZooBattle.Domain.Skills;

/// <summary>Strategy cụ thể: Đánh và hút máu 50% sát thương.</summary>
public sealed class LifestealSkill : SkillBase
{
    public LifestealSkill(string name) : base(name, "Đánh và hút máu 50% sát thương") { }

    public override SkillResult Execute(Creature user, Creature target, IDamageCalculator calculator)
    {
        var result = new SkillResult();
        HitResult hit = calculator.Strike(user, target, 1.2, false);
        result.Hits.Add(hit);
        result.HealedAmount = user.Heal(hit.Damage / 2);
        return result;
    }
}
