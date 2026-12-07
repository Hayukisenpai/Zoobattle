using ZooBattle.Domain.Entities;
using ZooBattle.Domain.Interfaces;
using ZooBattle.Domain.ValueObjects;

namespace ZooBattle.Domain.Skills;

/// <summary>Strategy cụ thể: Xuyên giáp (bỏ qua phần lớn Thủ).</summary>
public sealed class PierceSkill : SkillBase
{
    public PierceSkill(string name) : base(name, "Xuyên giáp (bỏ qua phần lớn Thủ)") { }

    public override SkillResult Execute(Creature user, Creature target, IDamageCalculator calculator)
    {
        var result = new SkillResult();
        result.Hits.Add(calculator.Strike(user, target, 1.4, true));
        return result;
    }
}
