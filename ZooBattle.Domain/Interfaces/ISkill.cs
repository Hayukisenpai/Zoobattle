using ZooBattle.Domain.Entities;
using ZooBattle.Domain.ValueObjects;

namespace ZooBattle.Domain.Interfaces;

/// <summary>
/// DESIGN PATTERN: STRATEGY - vai trò "Strategy".
/// Mỗi kỹ năng là một chiến lược tấn công khác nhau, có thể hoán đổi mà không sửa lớp Animal.
/// </summary>
public interface ISkill
{
    string Name { get; }
    string Description { get; }
    int Cooldown { get; }
    SkillResult Execute(Creature user, Creature target, IDamageCalculator calculator);
}
