using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TaskManager.Data;


[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TaskController : ControllerBase
{
    private readonly AppDbContext _db;

    public TaskController(AppDbContext db)
    {
        _db = db;
    }

    private int GetUserId() => int.Parse(User.FindFirstValue("userId")!);

    // GET: api/task/{projectId}
    [HttpGet("{projectId}")]
    public async Task<IActionResult> GetTasks(Guid projectId)
    {
        var userId = GetUserId();
        var project = await _db.Projects.FirstOrDefaultAsync(p => p.Id == projectId && p.UserId == userId);
        if (project == null)
            return NotFound();

        var tasks = await _db.Tasks.Where(t => t.ProjectId == projectId).ToListAsync();
        return Ok(tasks);
    }

    // POST: api/task
    [HttpPost]
    public async Task<IActionResult> CreateTask([FromBody] TaskDto dto)
    {
        var userId = GetUserId();
        var project = await _db.Projects.FirstOrDefaultAsync(p => p.Id == dto.ProjectId && p.UserId == userId);
        if (project == null)
            return Unauthorized();

        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Completed = false,
            DueDate = dto.DueDate,
            ProjectId = dto.ProjectId
        };

        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();
        return Ok(task);
    }

    // PUT: api/task/toggle/{id}
    [HttpPut("toggle/{id}")]
    public async Task<IActionResult> ToggleCompletion(Guid id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task == null) return NotFound();

        task.Completed = !task.Completed;
        await _db.SaveChangesAsync();

        return Ok(task);
    }

    // DELETE: api/task/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTask(Guid id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task == null) return NotFound();

        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}

public class TaskDto
{
    public Guid ProjectId { get; set; }
    public string Title { get; set; } = "";
    public DateTime? DueDate { get; set; }
}
