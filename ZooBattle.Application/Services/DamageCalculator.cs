using ZooBattle.Application.Config;
using ZooBattle.Domain.Entities;
using ZooBattle.Domain.Interfaces;
using ZooBattle.Domain.ValueObjects;

namespace ZooBattle.Application.Services;

/// <summary>
/// Cài đặt các QUY TẮC NGHIỆP VỤ về sát thương:
/// BR1 sát thương = Công × hệ số − nửa Thủ (tối thiểu 1), dao động ±10%;
/// BR2 chí mạng; BR3 né tránh theo chênh lệch Tốc độ; BR4 xuyên giáp; BR5 phòng thủ giảm sát thương.
/// </summary>
public sealed class DamageCalculator : IDamageCalculator
{
    private readonly IRandomProvider _random;
    private readonly BattleSettings _s;

    public DamageCalculator(IRandomProvider random, BattleSettings settings)
    {
        _random = random ?? throw new ArgumentNullException(nameof(random));
        _s = settings ?? throw new ArgumentNullException(nameof(settings));
    }

    public HitResult Strike(Creature attacker, Creature target, double multiplier, bool ignoreArmor)
    {
        if (attacker == null) throw new ArgumentNullException(nameof(attacker));
        if (target == null) throw new ArgumentNullException(nameof(target));
        if (multiplier <= 0) throw new ArgumentOutOfRangeException(nameof(multiplier), "Hệ số phải > 0.");

        // BR3: né tránh
        int dodge = Math.Clamp((target.Stats.Speed - attacker.Stats.Speed) * _s.DodgePercentPerSpeedPoint, 0, _s.MaxDodgePercent);
        if (_random.Next(100) < dodge)
            return HitResult.Dodged(attacker, target);

        // BR1 + BR4: sát thương cơ bản
        double armor = target.Stats.Defense * (ignoreArmor ? _s.PierceDefenseFactor : _s.DefenseFactor);
        double damage = attacker.Stats.Attack * multiplier - armor;
        damage *= 0.9 + _random.NextDouble() * 0.2;

        // BR2: chí mạng
        int critChance = Math.Min(_s.MaxCritPercent, _s.BaseCritPercent + attacker.Stats.Speed);
        bool critical = _random.Next(100) < critChance;
        if (critical) damage *= _s.CritMultiplier;

        // BR5: phòng thủ (đa hình qua IncomingDamageFactor)
        damage *= target.IncomingDamageFactor;

        int final = Math.Max(1, (int)damage);
        target.TakeDamage(final);
        return HitResult.Hit(attacker, target, final, critical);
    }
}
