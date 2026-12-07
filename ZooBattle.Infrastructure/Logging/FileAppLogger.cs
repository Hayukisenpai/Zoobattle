using ZooBattle.Application.Abstractions;

namespace ZooBattle.Infrastructure.Logging;

/// <summary>Ghi log ra file. Mọi lỗi khi ghi log đều bị nuốt để không làm sập game.</summary>
public sealed class FileAppLogger : IAppLogger
{
    private readonly string _path;
    private readonly object _lock = new();

    public FileAppLogger(string path)
    {
        _path = path ?? throw new ArgumentNullException(nameof(path));
    }

    public void Info(string message) => Write("INFO", message);

    public void Error(string message, Exception? exception = null)
        => Write("ERROR", exception == null ? message : $"{message} | {exception.GetType().Name}: {exception.Message}");

    private void Write(string level, string message)
    {
        try
        {
            lock (_lock)
            {
                string? dir = Path.GetDirectoryName(_path);
                if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
                File.AppendAllText(_path, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {message}{Environment.NewLine}");
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Không thể ghi log: bỏ qua.
        }
    }
}
