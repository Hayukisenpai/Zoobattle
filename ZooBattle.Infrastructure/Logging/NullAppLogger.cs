using ZooBattle.Application.Abstractions;

namespace ZooBattle.Infrastructure.Logging;

public sealed class NullAppLogger : IAppLogger
{
    public void Info(string message) { }

    public void Error(string message, Exception? exception = null) { }
}
