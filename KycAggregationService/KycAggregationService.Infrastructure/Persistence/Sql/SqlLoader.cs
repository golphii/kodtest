namespace KycAggregationService.Infrastructure.Persistence.Sql;

public static class SqlLoader
{
    public static string Load(string fileName)
    {
        var assembly = typeof(CustomerDataRepository).Assembly;

        var resourceName = assembly
            .GetManifestResourceNames()
            .FirstOrDefault(x => x.EndsWith($".Sql.{fileName}"));

        if (resourceName is null) throw new InvalidOperationException($"SQL file '{fileName}' not found.");

        using var stream = assembly.GetManifestResourceStream(resourceName)
                           ?? throw new InvalidOperationException($"Stream was null for '{resourceName}'.");

        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }
}
