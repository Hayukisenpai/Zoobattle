using ZooBattle.Domain.ValueObjects;

namespace ZooBattle.Domain.Entities;

/// <summary>
/// Lớp cha trừu tượng của mọi sinh vật chiến đấu (thú của người chơi và quái vật).
/// Che giấu trạng thái (HP, choáng) và chỉ cho thay đổi qua các phương thức đã kiểm tra hợp lệ.
/// </summary>
public abstract class Creature
{
    private int _hp;
    private bool _stunned;

    protected Creature(string name, Stats stats)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tên không được để trống.", nameof(name));

        Name = name;
        Stats = stats ?? throw new ArgumentNullException(nameof(stats));
        _hp = stats.MaxHp;
    }

    public string Name { get; }
    public Stats Stats { get; private set; }
    public int Hp => _hp;
    public bool IsAlive => _hp > 0;
    public bool IsStunned => _stunned;

    /// <summary>Tên hiển thị khi chiến đấu (lớp con có thể ghi đè - đa hình).</summary>
    public virtual string DisplayName => Name;

    /// <summary>Hệ số sát thương nhận vào (lớp con ghi đè, ví dụ khi phòng thủ).</summary>
    public virtual double IncomingDamageFactor => 1.0;

    /// <summary>BR12: HP không bao giờ xuống dưới 0.</summary>
    public void TakeDamage(int amount)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount), "Sát thương không được âm.");
        _hp = Math.Max(0, _hp - amount);
    }

    /// <summary>BR12: hồi máu, không vượt quá HP tối đa. Trả về lượng máu thực sự được hồi.</summary>
    public int Heal(int amount)
    {
        if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount), "Lượng hồi không được âm.");
        int before = _hp;
        _hp = Math.Min(Stats.MaxHp, _hp + amount);
        return _hp - before;
    }

    /// <summary>Cộng thêm chỉ số vĩnh viễn (dùng cho đồ ăn và lên cấp).</summary>
    public void Boost(int hp = 0, int attack = 0, int defense = 0, int speed = 0)
    {
        if (hp < 0 || attack < 0 || defense < 0 || speed < 0)
            throw new ArgumentOutOfRangeException(nameof(hp), "Giá trị cộng thêm không được âm.");
        Stats = Stats.Plus(hp, attack, defense, speed);
    }

    public void ApplyStun() => _stunned = true;

    public void ClearStun() => _stunned = false;

    /// <summary>BR7: kiểm tra và tiêu hao trạng thái choáng. True nghĩa là phải bỏ lượt này.</summary>
    public bool ConsumeStun()
    {
        bool wasStunned = _stunned;
        _stunned = false;
        return wasStunned;
    }
}
