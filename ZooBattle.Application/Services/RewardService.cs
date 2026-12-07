using ZooBattle.Application.Config;
using ZooBattle.Application.Models;
using ZooBattle.Domain.Entities;
using ZooBattle.Domain.Enums;
using ZooBattle.Domain.Interfaces;

namespace ZooBattle.Application.Services;

/// <summary>BR10: thắng quái được tăng chỉ số, hồi máu và nhặt đồ ăn (BOSS rơi nhiều hơn).</summary>
public sealed class RewardService
{
    private readonly RewardSettings _s;
    private readonly IRandomProvider _random;

    public RewardService(RewardSettings settings, IRandomProvider random)
    {
        _s = settings ?? throw new ArgumentNullException(nameof(settings));
        _random = random ?? throw new ArgumentNullException(nameof(random));
    }

    public RewardResult Grant(Animal animal, Inventory inventory, Monster defeated)
    {
        if (animal == null) throw new ArgumentNullException(nameof(animal));
        if (inventory == null) throw new ArgumentNullException(nameof(inventory));
        if (defeated == null) throw new ArgumentNullException(nameof(defeated));

        int defGain = _s.DefenseEveryNWins > 0 && defeated.Level % _s.DefenseEveryNWins == 0 ? 1 : 0;
        animal.Boost(_s.HpPerWin, _s.AttackPerWin, defGain, _s.SpeedPerWin);
        int healed = animal.Heal(animal.Stats.MaxHp * _s.HealPercentAfterWin / 100);

        int dropCount = defeated.IsBoss ? _s.FoodDropBoss : _s.FoodDropNormal;
        var types = Enum.GetValues<FoodType>();
        var drops = new List<FoodType>();
        for (int i = 0; i < dropCount; i++)
        {
            FoodType t = types[_random.Next(types.Length)];
            inventory.Add(t);
            drops.Add(t);
        }

        return new RewardResult
        {
            HpGain = _s.HpPerWin,
            AttackGain = _s.AttackPerWin,
            DefenseGain = defGain,
            SpeedGain = _s.SpeedPerWin,
            Healed = healed,
            Drops = drops
        };
    }
}
