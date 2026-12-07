using System.Text.Json;
using ZooBattle.Application.Abstractions;
using ZooBattle.Domain.Entities;

namespace ZooBattle.Infrastructure.Persistence;

/// <summary>Cài đặt Repository lưu kỷ lục vào file JSON. Lỗi I/O được bắt, ghi log và không làm sập game.</summary>
public sealed class JsonHighScoreRepository : IHighScoreRepository
{
    private const int MaxStored = 100;
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly string _filePath;
    private readonly IAppLogger _logger;

    public JsonHighScoreRepository(string filePath, IAppLogger logger)
    {
        _filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public void Save(HighScoreRecord record)
    {
        if (record == null) throw new ArgumentNullException(nameof(record));
        try
        {
            List<HighScoreRecord> all = ReadAll();
            all.Add(record);
            all = Sort(all).Take(MaxStored).ToList();

            string? dir = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            File.WriteAllText(_filePath, JsonSerializer.Serialize(all, Options));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            _logger.Error("Không lưu được kỷ lục", ex);
        }
    }

    public IReadOnlyList<HighScoreRecord> GetTop(int count)
    {
        try
        {
            return Sort(ReadAll()).Take(Math.Max(0, count)).ToList();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            _logger.Error("Không đọc được kỷ lục", ex);
            return Array.Empty<HighScoreRecord>();
        }
    }

    private List<HighScoreRecord> ReadAll()
    {
        if (!File.Exists(_filePath)) return new List<HighScoreRecord>();
        string json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<List<HighScoreRecord>>(json) ?? new List<HighScoreRecord>();
    }

    private static IEnumerable<HighScoreRecord> Sort(IEnumerable<HighScoreRecord> records)
        => records.OrderByDescending(r => r.LevelReached).ThenByDescending(r => r.PlayedAt);
}
