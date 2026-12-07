using ZooBattle.Domain.Enums;

namespace ZooBattle.Application.Models;

public sealed class RewardResult
{
    public int HpGain { get; init; }
    public int AttackGain { get; init; }
    public int DefenseGain { get; init; }
    public int SpeedGain { get; init; }
    public int Healed { get; init; }
    public IReadOnlyList<FoodType> Drops { get; init; } = Array.Empty<FoodType>();
}
