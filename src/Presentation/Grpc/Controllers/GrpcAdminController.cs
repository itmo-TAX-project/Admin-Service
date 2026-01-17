using AdminMaster.Grpc;
using Application.Services.Interfaces;
using Grpc.Core;
using Presentation.Grpc.Mappers;

namespace Presentation.Grpc.Controllers;

public class GrpcAdminController : AdminService.AdminServiceBase
{
    private readonly IBanService _banService;

    private readonly IRefundService _refundService;

    public GrpcAdminController(IBanService banService, IRefundService refundService)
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

    public override async Task<MakeRefundResponse> MakeRefund(MakeRefundRequest request, ServerCallContext context)
    {
        await _refundService.MakeRefundAsync(request.ToDto(), context.CancellationToken);

        return new MakeRefundResponse();
    }
}