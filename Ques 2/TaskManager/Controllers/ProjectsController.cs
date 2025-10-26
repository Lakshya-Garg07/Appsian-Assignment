using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManager.Data;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProjectsController(AppDbContext db)
    {
        _db = db;
    }

    // GET: /api/projects
    [HttpGet]
    public async Task<IActionResult> GetProjects()
    {
        // Get userId from JWT token
        var userId = int.Parse(User.Claims.First(c => c.Type == "userId").Value);

        var projects = await _db.Projects
            .Where(p => p.UserId == userId)
            .Include(p => p.Tasks)
            .ToListAsync();

        return Ok(projects);
    }

    // POST: /api/projects
    [HttpPost]
    public async Task<IActionResult> CreateProject([FromBody] ProjectDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userId = int.Parse(User.Claims.First(c => c.Type == "userId").Value);

        var project = new TaskManager.Data.Project
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Description = dto.Description,
            CreatedAt = DateTime.UtcNow,
            UserId = userId
        };

        _db.Projects.Add(project);
        await _db.SaveChangesAsync();

        return Ok(project);
    }

    // GET: /api/projects/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetProject(Guid id)
    {
        var userId = int.Parse(User.Claims.First(c => c.Type == "userId").Value);
        var project = await _db.Projects
            .Include(p => p.Tasks)
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

        if (project == null)
            return NotFound();

        return Ok(project);
    }

    // DELETE: /api/projects/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProject(Guid id)
    {
        var userId = int.Parse(User.Claims.First(c => c.Type == "userId").Value);
        var project = await _db.Projects.FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);

        if (project == null)
            return NotFound();

        _db.Projects.Remove(project);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}

// DTO for creating/updating projects
public class ProjectDto
{
    public string Title { get; set; } = "";
    public string? Description { get; set; }
}
