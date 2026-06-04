using Dapper;
using ServisTakip.Application.Interfaces;
using ServisTakip.Domain.Entities;
using ServisTakip.Infrastructure.Data;

namespace ServisTakip.Infrastructure.Repositories;

public class ServiceStatusRepository : IServiceStatusRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public ServiceStatusRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<ServiceStatus>> GetAllAsync()
    {
        const string sql = @"
            SELECT Id, Name, SortOrder
            FROM ServiceStatuses
            ORDER BY SortOrder";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<ServiceStatus>(sql);
    }

    public async Task<ServiceStatus?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT Id, Name, SortOrder
            FROM ServiceStatuses
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<ServiceStatus>(sql, new { Id = id });
    }
}