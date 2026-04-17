using AutosApi.Models;

namespace AutosApi.Repositories;

public interface IAutoRepository
{
    Task<IEnumerable<Auto>> GetAllAsync(CancellationToken ct = default);
    Task<Auto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<int> CreateAsync(Auto auto, CancellationToken ct = default);
    Task<bool> UpdateAsync(Auto auto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
