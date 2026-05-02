using Dapper;
using KycAggregationService.Infrastructure.Persistence.Models;
using Microsoft.Data.SqlClient;
    
namespace KycAggregationService.Infrastructure.Persistence;

public class CustomerDataRepository(Func<SqlConnection> connectionFactory) : ICustomerDataRepository
{
    public async Task<AggregatedKycDataModel?> GetAggregatedKycData(string ssn, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        using var connection = connectionFactory();

        return await connection.QueryFirstOrDefaultAsync<AggregatedKycDataModel>(
            "SELECT * FROM [AggregatedKycData] WHERE [Ssn] = @ssn", new { ssn });
    }
}
