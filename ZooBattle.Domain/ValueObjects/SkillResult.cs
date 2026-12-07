namespace ZooBattle.Domain.ValueObjects;

/// <summary>Kết quả sau khi dùng một kỹ năng: các đòn đánh, lượng hồi máu và hiệu ứng choáng.</summary>
public sealed class SkillResult
{
    public List<HitResult> Hits { get; } = new();
    public int HealedAmount { get; set; }
    public bool TargetStunned { get; set; }
}
