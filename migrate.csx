using Npgsql;

var connectionString = Environment.GetEnvironmentVariable("DATABASE_URL");
if (string.IsNullOrEmpty(connectionString))
{
    connectionString = "Host=ep-small-violet-a126z0wo-pooler.ap-southeast-1.aws.neon.tech; Database=postdb; Username=neondb_owner; Password=npg_kTsfeigxlD42; SSL Mode=VerifyFull; Channel Binding=Require;";
}

using var conn = new NpgsqlConnection(connectionString);
await conn.OpenAsync();

Console.WriteLine("Running migration...");
var migrationSql = @"
CREATE TABLE IF NOT EXISTS posts (
  id SERIAL PRIMARY KEY,
  name TEXT NOT NULL,
  description TEXT NOT NULL,
  image_url TEXT,
  created_at TIMESTAMPTZ DEFAULT now(),
  updated_at TIMESTAMPTZ DEFAULT now()
);";

using var cmd = new NpgsqlCommand(migrationSql, conn);
await cmd.ExecuteNonQueryAsync();

Console.WriteLine("Migration completed successfully!");
