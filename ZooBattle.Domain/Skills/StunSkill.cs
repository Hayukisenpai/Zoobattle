using ZooBattle.Domain.Entities;
using ZooBattle.Domain.Interfaces;
using ZooBattle.Domain.ValueObjects;

namespace ZooBattle.Domain.Skills;

/// <summary>Strategy cụ thể: Đánh và làm choáng địch 1 lượt.</summary>
public sealed class StunSkill : SkillBase
{
    public StunSkill(string name) : base(name, "Đánh và làm choáng địch 1 lượt") { }

    public override SkillResult Execute(Creature user, Creature target, IDamageCalculator calculator)
    {
        var result = new SkillResult();
        result.Hits.Add(calculator.Strike(user, target, 1.0, false));
        if (target.IsAlive)
        {
            target.ApplyStun();
            result.TargetStunned = true;
        }
        return result;
    }
}
