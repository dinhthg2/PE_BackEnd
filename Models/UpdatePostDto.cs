namespace PostsApi.Models;

public class UpdateMovieDto
{
    public string? Title { get; set; }
    public string? Genre { get; set; }
    public int? Rating { get; set; }
    public string? PosterUrl { get; set; }
}
