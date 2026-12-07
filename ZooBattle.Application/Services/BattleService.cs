using ZooBattle.Application.Abstractions;
using ZooBattle.Application.Models;
using ZooBattle.Domain.Entities;
using ZooBattle.Domain.Enums;
using ZooBattle.Domain.Interfaces;
using ZooBattle.Domain.ValueObjects;

namespace ZooBattle.Application.Services;

/// <summary>
/// Điều phối một trận đấu theo lượt. Đóng vai trò SUBJECT trong mẫu Observer:
/// mọi diễn biến được phát qua IBattleObserver, không gọi trực tiếp Console.
/// </summary>
public sealed class BattleService
{
    private readonly IDamageCalculator _calculator;
    private readonly IRandomProvider _random;
    private readonly FoodService _foods;
    private readonly List<IBattleObserver> _observers = new();

    public BattleService(IDamageCalculator calculator, IRandomProvider random, FoodService foods)
    {
        _calculator = calculator ?? throw new ArgumentNullException(nameof(calculator));
        _random = random ?? throw new ArgumentNullException(nameof(random));
        _foods = foods ?? throw new ArgumentNullException(nameof(foods));
    }

    public void Subscribe(IBattleObserver observer)
    {
        if (observer == null) throw new ArgumentNullException(nameof(observer));
        _observers.Add(observer);
    }

    public void Unsubscribe(IBattleObserver observer) => _observers.Remove(observer);

    private void Notify(BattleEvent e)
    {
        foreach (IBattleObserver o in _observers) o.OnBattleEvent(e);
    }

    private void Notify(BattleEventType type, string message) => Notify(new BattleEvent(type, message));

    public BattleOutcome Fight(Animal player, Monster monster, Inventory inventory, IGameInput input)
    {
        player.StartBattle();
        int round = 0;

        while (player.IsAlive && monster.IsAlive)
        {
            round++;
            Notify(new BattleEvent(BattleEventType.RoundStart, $"Lượt {round}", round, player, monster));

            // BR8: bên có Tốc độ cao hơn ra đòn trước
            if (player.Stats.Speed >= monster.Stats.Speed)
            {
                if (PlayerTurn(player, monster, inventory, input)) return Surrender(round);
                if (monster.IsAlive) MonsterTurn(player, monster);
            }
            else
            {
                MonsterTurn(player, monster);
                if (player.IsAlive && PlayerTurn(player, monster, inventory, input)) return Surrender(round);
            }

            player.EndRound();
        }

        return new BattleOutcome(player.IsAlive, round);
    }

    /// <summary>BR13: bỏ cuộc giữa trận thì kết thúc ván chơi (không tính thắng/thua).</summary>
    private BattleOutcome Surrender(int round)
    {
        Notify(BattleEventType.Info, "Bạn đã bỏ cuộc giữa trận.");
        return new BattleOutcome(false, round, surrendered: true);
    }

    /// <summary>Thực hiện lượt của người chơi. Trả về true nếu người chơi chọn bỏ cuộc.</summary>
    private bool PlayerTurn(Animal player, Monster monster, Inventory inventory, IGameInput input)
    {
        if (player.ConsumeStun())
        {
            Notify(BattleEventType.Stun, $"{player.DisplayName} đang choáng, mất lượt!");
            return false;
        }

        player.BeginTurn();

        while (true)
        {
            switch (input.AskBattleAction(player, monster, inventory))
            {
                case BattleChoice.Attack:
                    ReportHit(_calculator.Strike(player, monster, 1.0, false));
                    return false;

                case BattleChoice.Skill:
                    if (!player.CanUseSkill)
                    {
                        Notify(BattleEventType.Info, "Kỹ năng chưa hồi xong!");
                        continue;
                    }
                    Notify(BattleEventType.Skill, $"✨ {player.DisplayName} dùng [{player.Skill.Name}]!");
                    ReportSkill(player.UseSkill(monster, _calculator));
                    return false;

                case BattleChoice.Defend:
                    player.Defend();
                    Notify(BattleEventType.Defend, $"{player.DisplayName} giữ thế phòng thủ!");
                    return false;

                case BattleChoice.UseFood:
                    FoodType? type = input.AskFood(inventory, _foods.Catalog);
                    if (type == null) continue;
                    if (_foods.Feed(player, inventory, type.Value, out string message))
                    {
                        Notify(BattleEventType.Heal, message);
                        return false;
                    }
                    Notify(BattleEventType.Info, message);
                    continue;

                case BattleChoice.Surrender:
                    if (input.Confirm("Bỏ cuộc và kết thúc ván chơi?")) return true;
                    continue;
            }
        }
    }

    private void MonsterTurn(Animal player, Monster monster)
    {
        if (monster.ConsumeStun())
        {
            Notify(BattleEventType.Stun, $"{monster.DisplayName} đang choáng, mất lượt!");
            return;
        }

        double multiplier = monster.PickAttackMultiplier(_random);
        if (multiplier > 1.0) Notify(BattleEventType.Info, $"{monster.DisplayName} tung đòn mạnh!");
        ReportHit(_calculator.Strike(monster, player, multiplier, false));
    }

    private void ReportSkill(SkillResult result)
    {
        foreach (HitResult hit in result.Hits) ReportHit(hit);
        if (result.HealedAmount > 0) Notify(BattleEventType.Heal, $"Hồi {result.HealedAmount} HP!");
        if (result.TargetStunned) Notify(BattleEventType.Stun, "Mục tiêu bị choáng!");
    }

    private void ReportHit(HitResult hit)
    {
        if (hit.IsDodged)
        {
            Notify(BattleEventType.Dodge, $"{hit.Target.DisplayName} né được đòn của {hit.Attacker.DisplayName}!");
            return;
        }

        string crit = hit.IsCritical ? " (CHÍ MẠNG!)" : "";
        BattleEventType type = hit.Attacker is Animal ? BattleEventType.PlayerHit : BattleEventType.MonsterHit;
        Notify(type, $"{hit.Attacker.DisplayName} đánh {hit.Target.DisplayName}: -{hit.Damage} HP{crit}");
    }
}
