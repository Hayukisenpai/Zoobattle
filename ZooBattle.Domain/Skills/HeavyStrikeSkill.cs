using ZooBattle.Domain.Entities;
using ZooBattle.Domain.Interfaces;
using ZooBattle.Domain.ValueObjects;

namespace ZooBattle.Domain.Skills;

/// <summary>Strategy cụ thể: Đòn mạnh x2 sát thương.</summary>
public sealed class HeavyStrikeSkill : SkillBase
{
    public HeavyStrikeSkill(string name) : base(name, "Đòn mạnh x2 sát thương") { }

    public override SkillResult Execute(Creature user, Creature target, IDamageCalculator calculator)
    {
        var result = new SkillResult();
        result.Hits.Add(calculator.Strike(user, target, 2.0, false));
        return result;
    }
}
