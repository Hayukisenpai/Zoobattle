using ZooBattle.Domain.Entities;
using ZooBattle.Domain.Interfaces;
using ZooBattle.Domain.ValueObjects;

namespace ZooBattle.Domain.Skills;

/// <summary>Lớp cơ sở cho các kỹ năng: giữ thông tin chung, để lớp con chỉ cài đặt hành vi riêng.</summary>
public abstract class SkillBase : ISkill
{
    protected SkillBase(string name, string description, int cooldown = 3)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Tên kỹ năng không được trống.", nameof(name));
        if (cooldown < 0) throw new ArgumentOutOfRangeException(nameof(cooldown));
        Name = name;
        Description = description;
        Cooldown = cooldown;
    }

    public string Name { get; }
    public string Description { get; }
    public int Cooldown { get; }

    public abstract SkillResult Execute(Creature user, Creature target, IDamageCalculator calculator);
}
