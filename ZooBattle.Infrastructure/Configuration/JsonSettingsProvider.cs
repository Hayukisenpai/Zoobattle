using System.Text.Json;
using ZooBattle.Application.Abstractions;
using ZooBattle.Application.Config;

namespace ZooBattle.Infrastructure.Configuration;

/// <summary>Đọc cấu hình từ file JSON. Nếu file thiếu hoặc sai định dạng thì ghi log và dùng cấu hình mặc định.</summary>
public sealed class JsonSettingsProvider : ISettingsProvider
{
    private readonly string _path;
    private readonly IAppLogger _logger;

    public JsonSettingsProvider(string path, IAppLogger logger)
    {
        _path = path ?? throw new ArgumentNullException(nameof(path));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public GameSettings Load()
    {
        try
        {
            string json = File.ReadAllText(_path);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true, ReadCommentHandling = JsonCommentHandling.Skip };
            GameSettings settings = JsonSerializer.Deserialize<GameSettings>(json, options)
                                    ?? throw new InvalidOperationException("File cấu hình rỗng.");
            settings.Validate();
            _logger.Info($"Đã nạp cấu hình từ {_path}");
            return settings;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or InvalidOperationException)
        {
            _logger.Error($"Không đọc được cấu hình '{_path}', dùng cấu hình mặc định", ex);
            return GameSettings.CreateDefault();
        }
    }
}
