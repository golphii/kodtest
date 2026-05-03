using Dapper;
using KycAggregationService.Infrastructure.Persistence.Models;
using KycAggregationService.Infrastructure.Persistence.Sql;
using Microsoft.Data.SqlClient;
    
namespace KycAggregationService.Infrastructure.Persistence;

public class CustomerDataRepository(Func<SqlConnection> connectionFactory) : ICustomerDataRepository
{
    private static readonly string InsertAggregatedKycDataSql = SqlLoader.Load("InsertAggregatedKycData.sql");
    private static readonly string GetAggregatedKycDataSql = SqlLoader.Load("GetAggregatedKycData.sql");
    
    public async Task<AggregatedKycDataModel?> GetAggregatedKycData(string ssn, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        using var connection = connectionFactory();

        await connection.OpenAsync();
        
        return await connection.QueryFirstOrDefaultAsync<AggregatedKycDataModel?>(
            GetAggregatedKycDataSql, new { ssn });
    }

    public async Task CreateAggregatedKycData(AggregatedKycDataModel model, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        using var connection = connectionFactory();

        await connection.ExecuteAsync(InsertAggregatedKycDataSql, model);
    }
}
