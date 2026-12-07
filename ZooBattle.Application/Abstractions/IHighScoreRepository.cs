using ZooBattle.Domain.Entities;

namespace ZooBattle.Application.Abstractions;

/// <summary>
/// DESIGN PATTERN: REPOSITORY - ẩn nơi lưu trữ kỷ lục (file JSON, bộ nhớ, CSDL...).
/// Đổi nơi lưu chỉ cần viết lớp mới cài đặt interface, không sửa GameController.
/// </summary>
public interface IHighScoreRepository
{
    void Save(HighScoreRecord record);
    IReadOnlyList<HighScoreRecord> GetTop(int count);
}
