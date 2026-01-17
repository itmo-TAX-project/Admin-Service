using Application.DTO;
using Application.Ports.ProducersPorts;
using Application.Ports.ProducersPorts.Events;
using Application.Repositories;
using Application.Services.Interfaces;
using System.Transactions;

namespace Application.Services;

public class AdminService : IAdminService
{
    private readonly IAdminRepository _adminRepository;
    private readonly IAdminProducer _adminProducer;

    public AdminService(IAdminRepository adminRepository, IAdminProducer adminProducer)
    {
        _adminRepository = adminRepository;
        _adminProducer = adminProducer;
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

        var message = new AdminCreatedEvent()
        {
            AdminId = adminId,
            AccountId = admin.AccountId,
        };
        await _adminProducer.ProduceAsync(message, cancellationToken);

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