using Application.DTO;
using Application.Repositories;
using Application.Services.Interfaces;
using System.Transactions;

namespace Application.Services;

public class AccountDeleteService(IAdminRepository adminRepository) : IAccountDeleteService
{
    public async Task AccountDeleteAsync(long accountId, CancellationToken cancellationToken)
    {
        using TransactionScope transaction = CreateTransactionScope();

        AdminDto? admin = await adminRepository.GetByAccountIdAsync(accountId, cancellationToken);
        if (admin is null)
            return;

        await adminRepository.DeleteAdminAsync(admin.AdminId, cancellationToken);

        transaction.Complete();
    }

    private static TransactionScope CreateTransactionScope()
    {
        return new TransactionScope(
            TransactionScopeOption.Required,
            new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted },
            TransactionScopeAsyncFlowOption.Enabled);
    }
}