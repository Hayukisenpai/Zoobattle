using ZooBattle.Domain.Interfaces;

namespace ZooBattle.Infrastructure.Randomness;

public sealed class SystemRandomProvider : IRandomProvider
{
    private readonly Random _random = new();

    public int Next(int maxExclusive) => _random.Next(maxExclusive);

    public double NextDouble() => _random.NextDouble();
}
