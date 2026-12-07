using ZooBattle.Domain.Entities;
using ZooBattle.Domain.Interfaces;
using ZooBattle.Domain.ValueObjects;

namespace ZooBattle.Domain.Skills;

/// <summary>Strategy cụ thể: Đánh 2 lần liên tiếp.</summary>
public sealed class DoubleStrikeSkill : SkillBase
{
    public DoubleStrikeSkill(string name) : base(name, "Đánh 2 lần liên tiếp") { }

    public override SkillResult Execute(Creature user, Creature target, IDamageCalculator calculator)
    {
        var result = new SkillResult();
        result.Hits.Add(calculator.Strike(user, target, 0.8, false));
        if (target.IsAlive)
            result.Hits.Add(calculator.Strike(user, target, 0.8, false));
        return result;
    }
}
