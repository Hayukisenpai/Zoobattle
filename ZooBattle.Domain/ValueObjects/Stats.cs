namespace ZooBattle.Domain.ValueObjects;

/// <summary>Bộ chỉ số bất biến (immutable) của một sinh vật. Dữ liệu được kiểm tra hợp lệ ngay khi khởi tạo.</summary>
public sealed class Stats
{
    public int MaxHp { get; }
    public int Attack { get; }
    public int Defense { get; }
    public int Speed { get; }

    public Stats(int maxHp, int attack, int defense, int speed)
    {
        if (maxHp <= 0) throw new ArgumentOutOfRangeException(nameof(maxHp), "HP tối đa phải lớn hơn 0.");
        if (attack < 0) throw new ArgumentOutOfRangeException(nameof(attack), "Công không được âm.");
        if (defense < 0) throw new ArgumentOutOfRangeException(nameof(defense), "Thủ không được âm.");
        if (speed < 0) throw new ArgumentOutOfRangeException(nameof(speed), "Tốc độ không được âm.");

        MaxHp = maxHp;
        Attack = attack;
        Defense = defense;
        Speed = speed;
    }

    /// <summary>Trả về bộ chỉ số mới sau khi cộng thêm (không sửa đối tượng hiện tại).</summary>
    public Stats Plus(int hp = 0, int attack = 0, int defense = 0, int speed = 0)
        => new(MaxHp + hp, Attack + attack, Defense + defense, Speed + speed);
}
