using ZooBattle.Application.Abstractions;
using ZooBattle.Application.Config;
using ZooBattle.Domain.Entities;
using ZooBattle.Domain.ValueObjects;

namespace ZooBattle.Application.Factories;

/// <summary>DESIGN PATTERN: FACTORY - tạo thú từ dữ liệu mẫu (AnimalTemplate) trong cấu hình.</summary>
public sealed class AnimalFactory : IAnimalFactory
{
    private readonly GameSettings _settings;
    private readonly SkillFactory _skills;

    public AnimalFactory(GameSettings settings, SkillFactory skills)
    {
        _settings = settings ?? throw new ArgumentNullException(nameof(settings));
        _skills = skills ?? throw new ArgumentNullException(nameof(skills));
    }

    public IReadOnlyList<Animal> CreateAll()
    {
        return _settings.Animals
            .Select(t => new Animal(
                t.Name,
                new Stats(t.Hp, t.Attack, t.Defense, t.Speed),
                _skills.Create(t.SkillKey, string.IsNullOrWhiteSpace(t.SkillName) ? t.Name : t.SkillName)))
            .ToList();
    }
}
