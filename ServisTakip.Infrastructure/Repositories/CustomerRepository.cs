using Dapper;
using ServisTakip.Application.Interfaces;
using ServisTakip.Domain.Entities;
using ServisTakip.Infrastructure.Data;

namespace ServisTakip.Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public CustomerRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<Customer>> GetAllAsync()
    {
        const string sql = @"
            SELECT Id, CustomerType, FullName, Phone, Email, Address, TaxNumber, IsActive, CreatedAt
            FROM Customers
            WHERE IsActive = 1
            ORDER BY CreatedAt DESC";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<Customer>(sql);
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT Id, CustomerType, FullName, Phone, Email, Address, TaxNumber, IsActive, CreatedAt
            FROM Customers
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Customer>(sql, new { Id = id });
    }

    public async Task<int> CreateAsync(Customer customer)
    {
        const string sql = @"
            INSERT INTO Customers 
            (CustomerType, FullName, Phone, Email, Address, TaxNumber, IsActive, CreatedAt)
            VALUES
            (@CustomerType, @FullName, @Phone, @Email, @Address, @TaxNumber, 1, GETDATE());

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using var connection = _connectionFactory.CreateConnection();
        return await connection.ExecuteScalarAsync<int>(sql, customer);
    }

    public async Task<bool> UpdateAsync(Customer customer)
    {
        const string sql = @"
            UPDATE Customers
            SET 
                CustomerType = @CustomerType,
                FullName = @FullName,
                Phone = @Phone,
                Email = @Email,
                Address = @Address,
                TaxNumber = @TaxNumber
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        var affectedRows = await connection.ExecuteAsync(sql, customer);
        return affectedRows > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = @"
            UPDATE Customers
            SET IsActive = 0
            WHERE Id = @Id";

        using var connection = _connectionFactory.CreateConnection();
        var affectedRows = await connection.ExecuteAsync(sql, new { Id = id });
        return affectedRows > 0;
    }
}