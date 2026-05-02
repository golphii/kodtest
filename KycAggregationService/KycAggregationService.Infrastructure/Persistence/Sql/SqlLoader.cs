namespace KycAggregationService.Infrastructure.Persistence.Sql;

public static class SqlLoader
{
    public static string Load(string fileName)
    {
        var assembly = typeof(CustomerDataRepository).Assembly;

        using var stream = assembly.GetManifestResourceStream($"KycAggregationService.Infrastructure.Persistence.Sql.{fileName}");
        using var reader = new StreamReader(stream!);

        return reader.ReadToEnd();
    }
}
