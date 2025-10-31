using Npgsql;
using Dapper;
using PostsApi.Models;

namespace PostsApi.Repositories;

public class PostRepository
{
    private readonly string _connectionString;

    public PostRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    private NpgsqlConnection GetConnection() => new NpgsqlConnection(_connectionString);

    public async Task<IEnumerable<Post>> GetAllAsync()
    {
        using var conn = GetConnection();
        var posts = await conn.QueryAsync<dynamic>("SELECT id, name, description, image_url as ImageUrl, created_at as CreatedAt, updated_at as UpdatedAt FROM posts ORDER BY id DESC");
        return posts.Select(p => new Post
        {
            Id = p.id,
            Name = p.name,
            Description = p.description,
            ImageUrl = p.imageurl,
            CreatedAt = p.createdat,
            UpdatedAt = p.updatedat
        });
    }

    public async Task<Post?> GetByIdAsync(int id)
    {
        using var conn = GetConnection();
        var post = await conn.QueryFirstOrDefaultAsync<dynamic>("SELECT id, name, description, image_url as ImageUrl, created_at as CreatedAt, updated_at as UpdatedAt FROM posts WHERE id = @Id", new { Id = id });
        if (post == null) return null;
        return new Post
        {
            Id = post.id,
            Name = post.name,
            Description = post.description,
            ImageUrl = post.imageurl,
            CreatedAt = post.createdat,
            UpdatedAt = post.updatedat
        };
    }

    public async Task<Post> CreateAsync(CreatePostDto dto)
    {
        using var conn = GetConnection();
        var sql = @"INSERT INTO posts (name, description, image_url) 
                    VALUES (@Name, @Description, @ImageUrl) 
                    RETURNING id, name, description, image_url as ImageUrl, created_at as CreatedAt, updated_at as UpdatedAt";
        var post = await conn.QuerySingleAsync<dynamic>(sql, dto);
        return new Post
        {
            Id = post.id,
            Name = post.name,
            Description = post.description,
            ImageUrl = post.imageurl,
            CreatedAt = post.createdat,
            UpdatedAt = post.updatedat
        };
    }

    public async Task<Post?> UpdateAsync(int id, UpdatePostDto dto)
    {
        using var conn = GetConnection();
        
        // Get existing post
        var existing = await GetByIdAsync(id);
        if (existing == null) return null;

        var sql = @"UPDATE posts 
                    SET name = @Name, 
                        description = @Description, 
                        image_url = @ImageUrl, 
                        updated_at = now() 
                    WHERE id = @Id 
                    RETURNING id, name, description, image_url as ImageUrl, created_at as CreatedAt, updated_at as UpdatedAt";

        var updated = new
        {
            Id = id,
            Name = dto.Name ?? existing.Name,
            Description = dto.Description ?? existing.Description,
            ImageUrl = dto.ImageUrl ?? existing.ImageUrl
        };

        var post = await conn.QuerySingleAsync<dynamic>(sql, updated);
        return new Post
        {
            Id = post.id,
            Name = post.name,
            Description = post.description,
            ImageUrl = post.imageurl,
            CreatedAt = post.createdat,
            UpdatedAt = post.updatedat
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var conn = GetConnection();
        var rowsAffected = await conn.ExecuteAsync("DELETE FROM posts WHERE id = @Id", new { Id = id });
        return rowsAffected > 0;
    }
}
