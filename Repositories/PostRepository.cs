using Npgsql;
using Dapper;
using PostsApi.Models;

namespace PostsApi.Repositories;

public class MovieRepository
{
    private readonly string _connectionString;

    public MovieRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    private NpgsqlConnection GetConnection() => new NpgsqlConnection(_connectionString);

    public async Task<IEnumerable<Movie>> GetAllAsync()
    {
        using var conn = GetConnection();
        var movies = await conn.QueryAsync<dynamic>("SELECT id, name, description, image_url as ImageUrl, created_at as CreatedAt, updated_at as UpdatedAt FROM posts ORDER BY id DESC");
        return movies.Select(m => new Movie
        {
            Id = m.id,
            Title = m.name,
            Genre = m.description,
            Rating = null, // Frontend only
            PosterUrl = m.imageurl,
            CreatedAt = m.createdat,
            UpdatedAt = m.updatedat
        });
    }

    public async Task<Movie?> GetByIdAsync(int id)
    {
        using var conn = GetConnection();
        var movie = await conn.QueryFirstOrDefaultAsync<dynamic>("SELECT id, name, description, image_url as ImageUrl, created_at as CreatedAt, updated_at as UpdatedAt FROM posts WHERE id = @Id", new { Id = id });
        if (movie == null) return null;
        return new Movie
        {
            Id = movie.id,
            Title = movie.name,
            Genre = movie.description,
            Rating = null, // Frontend only
            PosterUrl = movie.imageurl,
            CreatedAt = movie.createdat,
            UpdatedAt = movie.updatedat
        };
    }

    public async Task<Movie> CreateAsync(CreateMovieDto dto)
    {
        using var conn = GetConnection();
        var sql = @"INSERT INTO posts (name, description, image_url) 
                    VALUES (@Title, @Genre, @PosterUrl) 
                    RETURNING id, name, description, image_url as ImageUrl, created_at as CreatedAt, updated_at as UpdatedAt";
        var movie = await conn.QuerySingleAsync<dynamic>(sql, dto);
        return new Movie
        {
            Id = movie.id,
            Title = movie.name,
            Genre = movie.description,
            Rating = dto.Rating, // Pass through but don't save
            PosterUrl = movie.imageurl,
            CreatedAt = movie.createdat,
            UpdatedAt = movie.updatedat
        };
    }

    public async Task<Movie?> UpdateAsync(int id, UpdateMovieDto dto)
    {
        using var conn = GetConnection();
        
        // Get existing movie
        var existing = await GetByIdAsync(id);
        if (existing == null) return null;

        var sql = @"UPDATE posts 
                    SET name = @Title, 
                        description = @Genre, 
                        image_url = @PosterUrl, 
                        updated_at = now() 
                    WHERE id = @Id 
                    RETURNING id, name, description, image_url as ImageUrl, created_at as CreatedAt, updated_at as UpdatedAt";

        var updated = new
        {
            Id = id,
            Title = dto.Title ?? existing.Title,
            Genre = dto.Genre ?? existing.Genre,
            PosterUrl = dto.PosterUrl ?? existing.PosterUrl
        };

        var movie = await conn.QuerySingleAsync<dynamic>(sql, updated);
        return new Movie
        {
            Id = movie.id,
            Title = movie.name,
            Genre = movie.description,
            Rating = dto.Rating, // Pass through but don't save
            PosterUrl = movie.imageurl,
            CreatedAt = movie.createdat,
            UpdatedAt = movie.updatedat
        };
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using var conn = GetConnection();
        var rowsAffected = await conn.ExecuteAsync("DELETE FROM posts WHERE id = @Id", new { Id = id });
        return rowsAffected > 0;
    }
}
