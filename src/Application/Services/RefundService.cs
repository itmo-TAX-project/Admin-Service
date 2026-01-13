using Application.DTO;
using Application.DTO.Enums;
using Application.Kafka.Producers.MessageValues;
using Application.Repositories;
using Application.Services.Interfaces;
using Itmo.Dev.Platform.Kafka.Extensions;
using Itmo.Dev.Platform.Kafka.Producer;
using System.Transactions;

namespace Application.Services;

public class RefundService : IRefundService
{
    private readonly IAdminRepository _adminRepository;
    private readonly IKafkaMessageProducer<long, RefundStatusChangedMessage> _kafkaMessageProducer;

    public RefundService(
        IAdminRepository adminRepository,
        IKafkaMessageProducer<long, RefundStatusChangedMessage> kafkaMessageProducer)
    {
        _adminRepository = adminRepository;
        _kafkaMessageProducer = kafkaMessageProducer;
    }

    public async Task ApproveRefundAsync(RefundRequestDto refund, CancellationToken cancellationToken)
    {
        TransactionScope transaction = CreateTransactionScope();

        await ValidateAdminAsync(refund.CreatedByAdminId, cancellationToken);

        await _kafkaMessageProducer.ProduceAsync(
            CreateRefundKafkaMessage(refund.RefundRequestId, refund.CreatedByAdminId, RefundRequestStatus.Approved),
            cancellationToken);

        transaction.Complete();
    }

    public async Task RejectRefundAsync(RefundRequestDto refund, CancellationToken cancellationToken)
    {
        TransactionScope transaction = CreateTransactionScope();

        await ValidateAdminAsync(refund.CreatedByAdminId, cancellationToken);

        await _kafkaMessageProducer.ProduceAsync(
            CreateRefundKafkaMessage(refund.RefundRequestId, refund.CreatedByAdminId, RefundRequestStatus.Rejected),
            cancellationToken);

        transaction.Complete();
    }

    private static KafkaProducerMessage<long, RefundStatusChangedMessage> CreateRefundKafkaMessage(
        long refundRequestId,
        long adminId,
        RefundRequestStatus refundRequestStatus)
    {
        var message = new RefundStatusChangedMessage
        {
            RequestId = refundRequestId,
            RefundRequestStatus = refundRequestStatus,
            AdminId = adminId,
        };

        return new KafkaProducerMessage<long, RefundStatusChangedMessage>(refundRequestId, message);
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