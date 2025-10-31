using Npgsql;
using DotNetEnv;

// Load .env
Env.Load();

var connectionString = Environment.GetEnvironmentVariable("DATABASE_URL");
if (string.IsNullOrEmpty(connectionString))
{
    Console.WriteLine("Error: DATABASE_URL not set");
    return;
}

using var conn = new NpgsqlConnection(connectionString);
await conn.OpenAsync();

Console.WriteLine("Running migration...");
var migrationSql = await File.ReadAllTextAsync("migrations/create_posts.sql");
using var cmd = new NpgsqlCommand(migrationSql, conn);
await cmd.ExecuteNonQueryAsync();

Console.WriteLine("Migration completed successfully!");
