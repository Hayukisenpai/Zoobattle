using ZooBattle.Domain.Entities;

namespace ZooBattle.Domain.ValueObjects;

/// <summary>Kết quả của một đòn đánh.</summary>
public sealed class HitResult
{
    private HitResult(Creature attacker, Creature target, int damage, bool critical, bool dodged)
    {
        Attacker = attacker;
        Target = target;
        Damage = damage;
        IsCritical = critical;
        IsDodged = dodged;
    }

    public Creature Attacker { get; }
    public Creature Target { get; }
    public int Damage { get; }
    public bool IsCritical { get; }
    public bool IsDodged { get; }

    public static HitResult Hit(Creature attacker, Creature target, int damage, bool critical)
        => new(attacker, target, damage, critical, false);

    public static HitResult Dodged(Creature attacker, Creature target)
        => new(attacker, target, 0, false, true);
}
