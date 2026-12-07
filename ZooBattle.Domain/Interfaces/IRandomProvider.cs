namespace ZooBattle.Domain.Interfaces;

/// <summary>Nguồn ngẫu nhiên. Tách thành interface để có thể giả lập (mock) khi kiểm thử.</summary>
public interface IRandomProvider
{
    /// <summary>Số nguyên trong khoảng [0, maxExclusive).</summary>
    int Next(int maxExclusive);

    /// <summary>Số thực trong khoảng [0, 1).</summary>
    double NextDouble();
}
