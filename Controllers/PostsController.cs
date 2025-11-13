using Microsoft.AspNetCore.Mvc;
using PostsApi.Models;
using PostsApi.Repositories;

namespace PostsApi.Controllers;

[ApiController]
[Route("movies")]
public class MoviesController : ControllerBase
{
    private readonly MovieRepository _repo;
    private readonly IWebHostEnvironment _env;

    public MoviesController(MovieRepository repo, IWebHostEnvironment env)
    {
        _repo = repo;
        _env = env;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var movies = await _repo.GetAllAsync();
        return Ok(movies);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var movie = await _repo.GetByIdAsync(id);
        if (movie == null) return NotFound(new { error = "Not found" });
        return Ok(movie);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] string? title, [FromForm] string? genre, [FromForm] int? rating, [FromForm] string? posterUrl, IFormFile? imageFile)
    {
        if (string.IsNullOrWhiteSpace(title))
            return BadRequest(new { error = "title is required" });

        var dto = new CreateMovieDto
        {
            Title = title,
            Genre = genre ?? "",
            Rating = rating,
            PosterUrl = posterUrl
        };

        // Handle file upload if present
        if (imageFile != null && imageFile.Length > 0)
        {
            var uploadsDir = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads");
            Directory.CreateDirectory(uploadsDir);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(imageFile.FileName)}";
            var filePath = Path.Combine(uploadsDir, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            // Build absolute URL so FE at :3000 can load from BE :5000
            var scheme = Request.Scheme;
            var host = Request.Host.HasValue ? Request.Host.Value : "localhost:5000";
            dto.PosterUrl = $"{scheme}://{host}/uploads/{fileName}";
        }

        var movie = await _repo.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = movie.Id }, movie);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromForm] string? title, [FromForm] string? genre, [FromForm] int? rating, [FromForm] string? posterUrl, IFormFile? imageFile)
    {
        var dto = new UpdateMovieDto
        {
            Title = title,
            Genre = genre,
            Rating = rating,
            PosterUrl = posterUrl
        };

        // Handle file upload if present
        if (imageFile != null && imageFile.Length > 0)
        {
            var uploadsDir = Path.Combine(_env.WebRootPath ?? "wwwroot", "uploads");
            Directory.CreateDirectory(uploadsDir);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(imageFile.FileName)}";
            var filePath = Path.Combine(uploadsDir, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await imageFile.CopyToAsync(stream);
            }

            // Build absolute URL so FE at :3000 can load from BE :5000
            var scheme = Request.Scheme;
            var host = Request.Host.HasValue ? Request.Host.Value : "localhost:5000";
            dto.PosterUrl = $"{scheme}://{host}/uploads/{fileName}";
        }

        var movie = await _repo.UpdateAsync(id, dto);
        if (movie == null) return NotFound(new { error = "Not found" });
        return Ok(movie);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _repo.DeleteAsync(id);
        if (!success) return NotFound(new { error = "Not found" });
        return Ok(new { success = true });
    }
}
