using Application.DTO;

namespace Application.Services.Interfaces;

public interface IBanService
{
    Task BanAccountAsync(BanDto ban, CancellationToken cancellationToken);

    Task UnbanAccountAsync(BanDto ban, CancellationToken cancellationToken);
}