using ZooBattle.Domain.Interfaces;
using ZooBattle.Domain.Skills;

namespace ZooBattle.Application.Factories;

/// <summary>
/// DESIGN PATTERN: FACTORY - tạo kỹ năng (Strategy) từ khóa chuỗi trong file cấu hình.
/// Mở rộng: chỉ cần thêm 1 dòng Register cho kỹ năng mới (Open/Closed).
/// </summary>
public sealed class SkillFactory
{
    private readonly Dictionary<string, Func<string, ISkill>> _creators =
        new(StringComparer.OrdinalIgnoreCase);

    public SkillFactory()
    {
        Register("Heavy", n => new HeavyStrikeSkill(n));
        Register("Pierce", n => new PierceSkill(n));
        Register("Double", n => new DoubleStrikeSkill(n));
        Register("Stun", n => new StunSkill(n));
        Register("Lifesteal", n => new LifestealSkill(n));
        Register("Heal", n => new HealSkill(n));
    }

    public void Register(string key, Func<string, ISkill> creator)
    {
        if (string.IsNullOrWhiteSpace(key)) throw new ArgumentException("Khóa kỹ năng trống.", nameof(key));
        _creators[key] = creator ?? throw new ArgumentNullException(nameof(creator));
    }

    public ISkill Create(string key, string displayName)
    {
        if (!_creators.TryGetValue(key ?? "", out var creator))
            throw new ArgumentException($"Không có kỹ năng với khóa '{key}'.", nameof(key));
        return creator(displayName);
    }
}
