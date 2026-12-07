using ZooBattle.Domain.Entities;
using ZooBattle.Domain.ValueObjects;

namespace ZooBattle.Domain.Interfaces;

/// <summary>Tính và áp dụng sát thương. Kỹ năng phụ thuộc vào interface này thay vì cài đặt cụ thể.</summary>
public interface IDamageCalculator
{
    /// <summary>Thực hiện một đòn đánh (đã trừ máu mục tiêu) và trả về kết quả.</summary>
    /// <param name="multiplier">Hệ số nhân sát thương (&gt; 0).</param>
    /// <param name="ignoreArmor">True nếu đòn đánh xuyên giáp.</param>
    HitResult Strike(Creature attacker, Creature target, double multiplier, bool ignoreArmor);
}
