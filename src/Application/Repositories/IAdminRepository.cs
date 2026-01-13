using Application.DTO;

namespace Application.Repositories;

public interface IAdminRepository
{
    Task<long> CreateAdminAsync(AdminDto admin, CancellationToken cancellationToken);

    Task<AdminDto?> GetByAccountIdAsync(long accountId, CancellationToken cancellationToken);

    Task DeleteAdminAsync(long adminId, CancellationToken cancellationToken);
}