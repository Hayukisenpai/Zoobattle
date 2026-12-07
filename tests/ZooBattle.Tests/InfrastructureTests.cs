using ZooBattle.Application.Abstractions;
using ZooBattle.Domain.Entities;
using ZooBattle.Infrastructure.Configuration;
using ZooBattle.Infrastructure.Logging;
using ZooBattle.Infrastructure.Persistence;

namespace ZooBattle.Tests;

public class InfrastructureTests
{
    private static string TempDir() => Path.Combine(Path.GetTempPath(), "zoobattle_test_" + Guid.NewGuid().ToString("N"));

    [TestCase("JsonSettingsProvider: thiếu file cấu hình → dùng mặc định, không sập")]
    public void Settings_MissingFile_FallsBack()
    {
        var s = new JsonSettingsProvider(Path.Combine(TempDir(), "khong_co.json"), new NullAppLogger()).Load();
        Assert.Equal(50, s.MaxLevel);
        Assert.Equal(10, s.Animals.Count);
    }

    [TestCase("JsonSettingsProvider: JSON hỏng → dùng mặc định; JSON hợp lệ → đọc đúng")]
    public void Settings_BadAndGoodJson()
    {
        string dir = TempDir();
        Directory.CreateDirectory(dir);
        string bad = Path.Combine(dir, "bad.json");
        string good = Path.Combine(dir, "good.json");
        File.WriteAllText(bad, "{ khong phai json");
        File.WriteAllText(good, "{ \"MaxLevel\": 7 }");

        Assert.Equal(50, new JsonSettingsProvider(bad, new NullAppLogger()).Load().MaxLevel);
        Assert.Equal(7, new JsonSettingsProvider(good, new NullAppLogger()).Load().MaxLevel);
        Directory.Delete(dir, true);
    }

    [TestCase("JsonHighScoreRepository: lưu rồi đọc lại, sắp xếp theo cấp giảm dần")]
    public void HighScore_RoundTrip()
    {
        string dir = TempDir();
        var repo = new JsonHighScoreRepository(Path.Combine(dir, "sub", "scores.json"), new NullAppLogger());
        repo.Save(new HighScoreRecord { AnimalName = "A", LevelReached = 3, PlayedAt = DateTime.Now });
        repo.Save(new HighScoreRecord { AnimalName = "B", LevelReached = 9, PlayedAt = DateTime.Now });

        var top = repo.GetTop(5);
        Assert.Equal(2, top.Count);
        Assert.Equal("B", top[0].AnimalName);
        Directory.Delete(dir, true);
    }

    [TestCase("Repository: đổi sang InMemory vẫn dùng được qua cùng interface")]
    public void HighScore_InMemory_SameInterface()
    {
        IHighScoreRepository repo = new InMemoryHighScoreRepository();
        repo.Save(new HighScoreRecord { AnimalName = "X", LevelReached = 5 });
        Assert.Equal(1, repo.GetTop(3).Count);
    }

    [TestCase("JsonHighScoreRepository: file hỏng → trả về rỗng, không ném lỗi")]
    public void HighScore_CorruptFile_ReturnsEmpty()
    {
        string dir = TempDir();
        Directory.CreateDirectory(dir);
        string path = Path.Combine(dir, "scores.json");
        File.WriteAllText(path, "!!! hỏng !!!");
        Assert.Equal(0, new JsonHighScoreRepository(path, new NullAppLogger()).GetTop(5).Count);
        Directory.Delete(dir, true);
    }
}
