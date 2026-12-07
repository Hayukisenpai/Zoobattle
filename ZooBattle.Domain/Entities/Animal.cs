using ZooBattle.Domain.Interfaces;
using ZooBattle.Domain.ValueObjects;

namespace ZooBattle.Domain.Entities;

/// <summary>Thú của người chơi. Sở hữu một kỹ năng (Strategy) và quản lý thời gian hồi chiêu, trạng thái phòng thủ.</summary>
public sealed class Animal : Creature
{
    public Animal(string name, Stats stats, ISkill skill) : base(name, stats)
    {
        Skill = skill ?? throw new ArgumentNullException(nameof(skill));
    }

    public ISkill Skill { get; }
    public int SkillCooldownLeft { get; private set; }
    public bool IsDefending { get; private set; }

    public bool CanUseSkill => SkillCooldownLeft == 0;

    /// <summary>BR5: khi phòng thủ chỉ nhận 50% sát thương (ghi đè từ lớp cha).</summary>
    public override double IncomingDamageFactor => IsDefending ? 0.5 : 1.0;

    /// <summary>Đặt lại trạng thái trước mỗi trận đấu.</summary>
    public void StartBattle()
    {
        SkillCooldownLeft = 0;
        IsDefending = false;
        ClearStun();
    }

    public void BeginTurn() => IsDefending = false;

    public void Defend() => IsDefending = true;

    /// <summary>BR6: dùng kỹ năng lên mục tiêu (hồi chiêu 3 lượt). Ném lỗi nếu kỹ năng còn đang hồi.</summary>
    public SkillResult UseSkill(Creature target, IDamageCalculator calculator)
    {
        if (!CanUseSkill)
            throw new InvalidOperationException($"Kỹ năng [{Skill.Name}] còn {SkillCooldownLeft} lượt hồi chiêu.");

        SkillResult result = Skill.Execute(this, target, calculator);
        // +1 vì cuối vòng hiện tại sẽ giảm 1 (EndRound)
        SkillCooldownLeft = Skill.Cooldown + 1;
        return result;
    }

    /// <summary>Gọi khi kết thúc mỗi vòng chiến đấu.</summary>
    public void EndRound()
    {
        if (SkillCooldownLeft > 0) SkillCooldownLeft--;
    }
}
