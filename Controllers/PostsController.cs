using Microsoft.AspNetCore.Mvc;
using PostsApi.Models;
using PostsApi.Repositories;

namespace PostsApi.Controllers;

[ApiController]
[Route("posts")]
public class PostsController : ControllerBase
{
    private readonly PostRepository _repo;
    private readonly IWebHostEnvironment _env;

    public PostsController(PostRepository repo, IWebHostEnvironment env)
    {
        _repo = repo;
        _env = env;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var posts = await _repo.GetAllAsync();
        return Ok(posts);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var post = await _repo.GetByIdAsync(id);
        if (post == null) return NotFound(new { error = "Not found" });
        return Ok(post);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromForm] string? name, [FromForm] string? description, [FromForm] string? imageUrl, IFormFile? imageFile)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(description))
            return BadRequest(new { error = "name and description required" });

        var dto = new CreatePostDto
        {
            Name = name,
            Description = description,
            ImageUrl = imageUrl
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
            dto.ImageUrl = $"{scheme}://{host}/uploads/{fileName}";
        }

        var post = await _repo.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = post.Id }, post);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromForm] string? name, [FromForm] string? description, [FromForm] string? imageUrl, IFormFile? imageFile)
    {
        var dto = new UpdatePostDto
        {
            Name = name,
            Description = description,
            ImageUrl = imageUrl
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
            dto.ImageUrl = $"{scheme}://{host}/uploads/{fileName}";
        }

        var post = await _repo.UpdateAsync(id, dto);
        if (post == null) return NotFound(new { error = "Not found" });
        return Ok(post);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var success = await _repo.DeleteAsync(id);
        if (!success) return NotFound(new { error = "Not found" });
        return Ok(new { success = true });
    }
}
