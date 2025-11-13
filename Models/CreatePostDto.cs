namespace PostsApi.Models;

public class CreateMovieDto
{
    public string Title { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public int? Rating { get; set; }
    public string? PosterUrl { get; set; }
}
