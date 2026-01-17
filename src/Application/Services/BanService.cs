using Application.DTO;
using Application.DTO.Enums;
using Application.Ports.ProducersPorts;
using Application.Ports.ProducersPorts.Events;
using Application.Repositories;
using Application.Services.Interfaces;
using System.Transactions;

namespace Application.Services;

public class BanService : IBanService
{
    private readonly IAdminRepository _adminRepository;
    private readonly IAdminProducer _adminProducer;

    public BanService(IAdminRepository adminRepository, IAdminProducer adminProducer)
    {
        _adminRepository = adminRepository;
        _adminProducer = adminProducer;
    }

    public async Task BanAccountAsync(BanDto ban, CancellationToken cancellationToken)
    {
        using TransactionScope transaction = CreateTransactionScope();

        await ValidateAdminAsync(ban.CreatedByAdminId, cancellationToken);

        await _adminProducer.ProduceAsync(
            new BanChangedEvent
            {
                Status = BanStatus.Ban,
                CreatedByAdminId = ban.CreatedByAdminId,
                SubjectAccountId = ban.AccountId,
            },
            cancellationToken);

        transaction.Complete();
    }

    public async Task UnbanAccountAsync(BanDto ban, CancellationToken cancellationToken)
    {
        using TransactionScope transaction = CreateTransactionScope();

        await ValidateAdminAsync(ban.CreatedByAdminId, cancellationToken);

        await _adminProducer.ProduceAsync(
            new BanChangedEvent
            {
                Status = BanStatus.Unban,
                CreatedByAdminId = ban.CreatedByAdminId,
                SubjectAccountId = ban.AccountId,
            },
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