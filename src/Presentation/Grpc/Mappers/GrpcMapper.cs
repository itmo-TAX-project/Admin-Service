using AdminMaster.Grpc;
using Application.DTO;

namespace Presentation.Grpc.Mappers;

public static class GrpcMapper
{
    public static BanDto ToDto(this BanAccountRequest banAccountRequest)
    {
        return new BanDto
        {
            AccountId = banAccountRequest.SubjectAccountId,
            CreatedByAdminId = banAccountRequest.CreatedByAdminId,
        };
    }

    public static BanDto ToDto(this UnbanAccountRequest unbanAccountRequest)
    {
        return new BanDto
        {
            AccountId = unbanAccountRequest.SubjectAccountId,
            CreatedByAdminId = unbanAccountRequest.CreatedByAdminId,
        };
    }

    public static RefundRequestDto ToDto(this MakeRefundRequest approveRefundRequest)
    {
        return new RefundRequestDto
        {
            RideId = approveRefundRequest.RideId,
            CreatedByAdminId = approveRefundRequest.CreatedByAdminId,
        };
    }
}