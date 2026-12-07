using ZooBattle.Application.Abstractions;
using ZooBattle.Domain.Entities;

namespace ZooBattle.Infrastructure.Persistence;

/// <summary>Cài đặt thay thế lưu kỷ lục trong bộ nhớ - minh họa đổi nơi lưu trữ mà không sửa code cũ.</summary>
public sealed class InMemoryHighScoreRepository : IHighScoreRepository
{
    private readonly List<HighScoreRecord> _records = new();

    public void Save(HighScoreRecord record)
    {
        if (record == null) throw new ArgumentNullException(nameof(record));
        _records.Add(record);
    }

    public IReadOnlyList<HighScoreRecord> GetTop(int count)
        => _records.OrderByDescending(r => r.LevelReached).ThenByDescending(r => r.PlayedAt).Take(Math.Max(0, count)).ToList();
}
