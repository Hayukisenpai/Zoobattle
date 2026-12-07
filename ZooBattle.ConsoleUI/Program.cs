using System.Text;
using ZooBattle.Application.Config;
using ZooBattle.Application.Controllers;
using ZooBattle.Application.Factories;
using ZooBattle.Application.Services;
using ZooBattle.Infrastructure.Configuration;
using ZooBattle.Infrastructure.Logging;
using ZooBattle.Infrastructure.Persistence;
using ZooBattle.Infrastructure.Randomness;

namespace ZooBattle.ConsoleUI;

/// <summary>Điểm khởi chạy (Composition Root): lắp ráp các lớp qua interface rồi chạy game.</summary>
public static class Program
{
    public static int Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        string baseDir = AppContext.BaseDirectory;
        var logger = new FileAppLogger(Path.Combine(baseDir, "logs", "zoobattle.log"));

        try
        {
            // Đường dẫn file cấu hình có thể đổi bằng tham số: --config <đường dẫn>
            string configPath = GetArg(args, "--config") ?? Path.Combine(baseDir, "Config", "gamesettings.json");
            GameSettings settings = new JsonSettingsProvider(configPath, logger).Load();

            var random = new SystemRandomProvider();
            var renderer = new ConsoleRenderer();
            var input = new ConsoleInput(renderer);

            var foods = new FoodService(new FoodFactory(settings.Food));
            var calculator = new DamageCalculator(random, settings.Battle);
            var battle = new BattleService(calculator, random, foods);
            battle.Subscribe(new ConsoleBattleObserver(renderer));

            var scores = new JsonHighScoreRepository(Path.Combine(baseDir, settings.DataFolder, "highscores.json"), logger);

            var controller = new GameController(
                new AnimalFactory(settings, new SkillFactory()),
                new MonsterFactory(settings),
                battle, foods,
                new RewardService(settings.Reward, random),
                scores, input, renderer, settings);

            // PlaySession trả về false khi người chơi chọn "Thoát game" ở màn hình chọn thú
            while (controller.PlaySession() && input.AskPlayAgain())
            {
            }

            return 0;
        }
        catch (EndOfStreamException)
        {
            return 0; // người chơi đóng đầu vào
        }
        catch (Exception ex)
        {
            logger.Error("Lỗi không mong muốn", ex);
            Console.WriteLine("Đã xảy ra lỗi không mong muốn. Chi tiết xem trong thư mục logs.");
            return 1;
        }
    }

    private static string? GetArg(string[] args, string name)
    {
        int i = Array.IndexOf(args, name);
        return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
    }
}
