namespace ZooBattle.Domain.Entities;

/// <summary>Một bản ghi kỷ lục sau mỗi lượt chơi.</summary>
public sealed class HighScoreRecord
{
    public string AnimalName { get; set; } = "";
    public int LevelReached { get; set; }
    public bool Won { get; set; }
    public DateTime PlayedAt { get; set; }
}
