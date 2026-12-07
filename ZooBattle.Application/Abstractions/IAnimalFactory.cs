using ZooBattle.Domain.Entities;

namespace ZooBattle.Application.Abstractions;

public interface IAnimalFactory
{
    /// <summary>Tạo mới toàn bộ danh sách thú có thể chọn.</summary>
    IReadOnlyList<Animal> CreateAll();
}
