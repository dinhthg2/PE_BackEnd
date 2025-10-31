using Npgsql;
using Dapper;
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

Console.WriteLine("Seeding posts...");

var samples = new[]
{
    new { Name = "Bài viết mẫu 1", Description = "Mô tả ngắn cho bài viết mẫu 1", ImageUrl = "https://via.placeholder.com/300x200?text=Post+1" },
    new { Name = "Bài viết mẫu 2", Description = "Mô tả ngắn cho bài viết mẫu 2", ImageUrl = "https://via.placeholder.com/300x200?text=Post+2" }
};

foreach (var p in samples)
{
    await conn.ExecuteAsync(
        "INSERT INTO posts (name, description, image_url) VALUES (@Name, @Description, @ImageUrl) ON CONFLICT DO NOTHING",
        p
    );
}

Console.WriteLine("Seed completed!");
