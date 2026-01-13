using AdminMaster.Grpc;
using Application.Services.Interfaces;
using Grpc.Core;
using Presentation.Grpc.Mappers;

namespace Presentation.Grpc.Services;

public class GrpcAdminService : AdminService.AdminServiceBase
{
    private readonly IBanService _banService;

    private readonly IRefundService _refundService;

    public GrpcAdminService(IBanService banService, IRefundService refundService)
    {
        _banService = banService;
        _refundService = refundService;
    }

    public override async Task<BanAccountResponse> BanAccount(BanAccountRequest request, ServerCallContext context)
    {
        await _banService.BanAccountAsync(request.ToDto(), context.CancellationToken);

        return new BanAccountResponse();
    }

    public override async Task<UnbanAccountResponse> UnbanAccount(UnbanAccountRequest request, ServerCallContext context)
    {
        await _banService.UnbanAccountAsync(request.ToDto(), context.CancellationToken);

        return new UnbanAccountResponse();
    }

    public override async Task<ApproveRefundResponse> ApproveRefund(ApproveRefundRequest request, ServerCallContext context)
    {
        await _refundService.ApproveRefundAsync(request.ToDto(), context.CancellationToken);

        return new ApproveRefundResponse();
    }

    public override async Task<RejectRefundResponse> RejectRefund(RejectRefundRequest request, ServerCallContext context)
    {
        await _refundService.RejectRefundAsync(request.ToDto(), context.CancellationToken);

        return new RejectRefundResponse();
    }
}