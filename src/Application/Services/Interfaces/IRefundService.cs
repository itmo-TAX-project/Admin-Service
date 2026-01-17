using Application.DTO;

namespace Application.Services.Interfaces;

public interface IRefundService
{
    Task MakeRefundAsync(RefundRequestDto refund, CancellationToken cancellationToken);
}