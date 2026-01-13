using Application.DTO;
using Application.Repositories;
using Npgsql;

namespace Infrastructure.Repositories;

public class AdminRepository(NpgsqlDataSource dataSource) : IAdminRepository
{
    public async Task<long> CreateAdminAsync(AdminDto admin, CancellationToken cancellationToken)
    {
        const string sql = """
                           insert into admins (account_id)
                           values (@account_id)
                           returning admin_id;
                           """;

        await using NpgsqlConnection connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("account_id", admin.AccountId);

        return (long)(await command.ExecuteScalarAsync(cancellationToken) ?? throw new NullReferenceException("Could not create admin"));
    }

    public async Task<AdminDto?> GetByAccountIdAsync(long accountId, CancellationToken cancellationToken)
    {
        const string sql = """
                           select admin_id, account_id
                           from admins
                           where account_id = @account_id;
                           """;
        await using NpgsqlConnection connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("account_id", accountId);

        await using NpgsqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);

        if (!await reader.ReadAsync(cancellationToken))
            return null;

        return new AdminDto
        {
            AdminId = reader.GetInt64(0),
            AccountId = reader.GetInt64(1),
        };
    }

    public async Task DeleteAdminAsync(long adminId, CancellationToken cancellationToken)
    {
        const string sql = "delete from admins where admin_id = @admin_id;";

        await using NpgsqlConnection connection = await dataSource.OpenConnectionAsync(cancellationToken);
        await using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("admin_id", adminId);

        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}