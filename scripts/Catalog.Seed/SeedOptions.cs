namespace Catalog.Seed;

public sealed record SeedOptions(
    string ConnectionString,
    string DatasetUrl,
    bool Force,
    bool DryRun,
    bool MigrateOnly)
{
    public static SeedOptions Parse(string[] args)
    {
        var force = args.Contains("--force", StringComparer.OrdinalIgnoreCase);
        var dryRun = args.Contains("--dry-run", StringComparer.OrdinalIgnoreCase);
        var migrateOnly = args.Contains("--migrate-only", StringComparer.OrdinalIgnoreCase);

        var connectionString = GetValue(args, "--connection")
            ?? Environment.GetEnvironmentVariable("CATALOG_CONNECTION_STRING")
            ?? "Host=localhost;Port=5432;Database=bilheteria;Username=postgres;Password=postgres";

        var datasetUrl = GetValue(args, "--dataset")
            ?? Environment.GetEnvironmentVariable("IMDB_DATASET_URL")
            ?? "https://datasets.imdbws.com/title.basics.tsv.gz";

        return new SeedOptions(connectionString, datasetUrl, force, dryRun, migrateOnly);
    }

    private static string? GetValue(string[] args, string flag)
    {
        for (var i = 0; i < args.Length - 1; i++)
        {
            if (string.Equals(args[i], flag, StringComparison.OrdinalIgnoreCase))
                return args[i + 1];
        }

        return null;
    }
}
