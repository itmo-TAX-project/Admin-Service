using Application.DTO;

namespace Application.Services.Interfaces;

public interface IRefundService
{
    Task ApproveRefundAsync(RefundRequestDto refund, CancellationToken cancellationToken);

    Task RejectRefundAsync(RefundRequestDto refund, CancellationToken cancellationToken);
}