using ZooBattle.Application.Config;

namespace ZooBattle.Application.Abstractions;

public interface ISettingsProvider
{
    GameSettings Load();
}
