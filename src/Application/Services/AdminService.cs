using Application.DTO;
using Application.Kafka.Producers.MessageValues;
using Application.Repositories;
using Application.Services.Interfaces;
using Itmo.Dev.Platform.Kafka.Extensions;
using Itmo.Dev.Platform.Kafka.Producer;
using System.Transactions;

namespace Application.Services;

public class AdminService : IAdminService
{
    private readonly IAdminRepository _adminRepository;
    private readonly IKafkaMessageProducer<long, AdminCreatedMessage> _kafkaMessageProducer;

    public AdminService(IAdminRepository adminRepository, IKafkaMessageProducer<long, AdminCreatedMessage> kafkaMessageProducer)
    {
        _adminRepository = adminRepository;
        _kafkaMessageProducer = kafkaMessageProducer;
    }

    public async Task<long> CreateAdminAsync(AdminDto admin, CancellationToken cancellationToken)
    {
        TransactionScope transaction = CreateTransactionScope();

        AdminDto? isAdminExists = await _adminRepository.GetByAccountIdAsync(admin.AccountId, cancellationToken);

        if (isAdminExists != null)
        {
            throw new Exception("Admin with this account already exists");
        }

        long adminId = await _adminRepository.CreateAdminAsync(admin, cancellationToken);

        var message = new AdminCreatedMessage()
        {
            AdminId = adminId,
            AccountId = admin.AccountId,
        };

        var kafkaMessage = new KafkaProducerMessage<long, AdminCreatedMessage>(adminId, message);

        await _kafkaMessageProducer.ProduceAsync(kafkaMessage, cancellationToken);

        transaction.Complete();
        transaction.Dispose();

        return adminId;
    }

    public async Task<AdminDto?> GetAdminByAccountIdAsync(long accountId, CancellationToken cancellationToken)
    {
        return await _adminRepository.GetByAccountIdAsync(accountId, cancellationToken);
    }

    private static TransactionScope CreateTransactionScope()
    {
        return new TransactionScope(
            TransactionScopeOption.Required,
            new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted },
            TransactionScopeAsyncFlowOption.Enabled);
    }
}