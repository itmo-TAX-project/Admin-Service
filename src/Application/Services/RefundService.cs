using Application.DTO;
using Application.Ports.ProducersPorts;
using Application.Ports.ProducersPorts.Events;
using Application.Repositories;
using Application.Services.Interfaces;
using System.Transactions;

namespace Application.Services;

public class RefundService : IRefundService
{
    private readonly IAdminRepository _adminRepository;
    private readonly IAdminProducer _kafkaMessageProducer;

    public RefundService(IAdminRepository adminRepository, IAdminProducer kafkaMessageProducer)
    {
        _adminRepository = adminRepository;
        _kafkaMessageProducer = kafkaMessageProducer;
    }

    public async Task MakeRefundAsync(RefundRequestDto refund, CancellationToken cancellationToken)
    {
        using TransactionScope transaction = CreateTransactionScope();

        await ValidateAdminAsync(refund.CreatedByAdminId, cancellationToken);

        await _kafkaMessageProducer.ProduceAsync(
            new MakeRefundEvent { RideId = refund.RideId },
            cancellationToken);

        transaction.Complete();
    }

    private static TransactionScope CreateTransactionScope()
    {
        return new TransactionScope(
            TransactionScopeOption.Required,
            new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted },
            TransactionScopeAsyncFlowOption.Enabled);
    }

    private async Task ValidateAdminAsync(long adminId, CancellationToken cancellationToken)
    {
        AdminDto? admin = await _adminRepository.GetByAccountIdAsync(adminId, cancellationToken);

        if (admin == null)
        {
            throw new Exception("Admin not found");
        }
    }
}