using Application.DTO;

namespace Application.Services.Interfaces;

public interface IAdminService
{
    Task<long> CreateAdminAsync(AdminDto admin, CancellationToken cancellationToken);

    Task<AdminDto?> GetAdminByAccountIdAsync(long accountId, CancellationToken cancellationToken);
}