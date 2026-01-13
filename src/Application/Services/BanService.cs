using Application.DTO;
using Application.DTO.Enums;
using Application.Kafka.Producers.MessageValues;
using Application.Repositories;
using Application.Services.Interfaces;
using Itmo.Dev.Platform.Kafka.Extensions;
using Itmo.Dev.Platform.Kafka.Producer;
using System.Transactions;

namespace Application.Services;

public class BanService : IBanService
{
    private readonly IAdminRepository _adminRepository;
    private readonly IKafkaMessageProducer<long, BanChangedMessage> _kafkaMessageProducer;

    public BanService(
        IAdminRepository adminRepository,
        IKafkaMessageProducer<long, BanChangedMessage> kafkaMessageProducer)
    {
        _adminRepository = adminRepository;
        _kafkaMessageProducer = kafkaMessageProducer;
    }

    public async Task BanAccountAsync(BanDto ban, CancellationToken cancellationToken)
    {
        TransactionScope transaction = CreateTransactionScope();

        await ValidateAdminAsync(ban.CreatedByAdminId, cancellationToken);

        await _kafkaMessageProducer.ProduceAsync(
            CreateBanChangeKafkaMessage(BanStatus.Ban, ban.CreatedByAdminId, ban.AccountId),
            cancellationToken);

        transaction.Complete();
    }

    public async Task UnbanAccountAsync(BanDto ban, CancellationToken cancellationToken)
    {
        TransactionScope transaction = CreateTransactionScope();

        await ValidateAdminAsync(ban.CreatedByAdminId, cancellationToken);

        await _kafkaMessageProducer.ProduceAsync(
            CreateBanChangeKafkaMessage(BanStatus.Unban, ban.CreatedByAdminId, ban.AccountId),
            cancellationToken);

        transaction.Complete();
    }

    private static KafkaProducerMessage<long, BanChangedMessage> CreateBanChangeKafkaMessage(
        BanStatus banStatus,
        long adminId,
        long subjectId)
    {
        var message = new BanChangedMessage
        {
            Status = banStatus,
            CreatedByAdminId = adminId,
            SubjectAccountId = subjectId,
        };

        return new KafkaProducerMessage<long, BanChangedMessage>(subjectId, message);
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