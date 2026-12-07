using ZooBattle.Domain.Entities;

namespace ZooBattle.Application.Abstractions;

public interface IMonsterFactory
{
    /// <summary>Tạo quái vật theo cấp (1..MaxLevel).</summary>
    Monster Create(int level);
}
