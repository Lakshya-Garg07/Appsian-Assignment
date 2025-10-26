using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.Hosting;
using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;

var builder = WebApplication.CreateBuilder(args);

// ✅ Allow React frontend (port 3000)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy => policy
            .WithOrigins("http://localhost:3000")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

// Keep your JSON options
builder.Services.Configure<JsonOptions>(opts =>
{
    opts.SerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
});
var app = builder.Build();

// ✅ Enable CORS before any endpoint
app.UseCors("AllowReactApp");

// ✅ (Optional) Disable HTTPS redirection to avoid port mismatch
// app.UseHttpsRedirection(); // comment out or remove if present

// --- Your existing endpoints ---

app.MapGet("/api/tasks", () =>
{
    return Results.Ok(TaskStore.GetAll());
});

app.MapPost("/api/tasks", (CreateTaskDto dto) =>
{
    if (string.IsNullOrWhiteSpace(dto.Description))
        return Results.BadRequest(new { error = "Description required" });

    var t = TaskStore.Create(dto.Description);
    return Results.Created($"/api/tasks/{t.Id}", t);
});

app.MapPut("/api/tasks/{id}/toggle", (Guid id) =>
{
    var t = TaskStore.Toggle(id);
    if (t == null) return Results.NotFound();
    return Results.Ok(t);
});

app.MapDelete("/api/tasks/{id}", (Guid id) =>
{
    var ok = TaskStore.Delete(id);
    return ok ? Results.NoContent() : Results.NotFound();
});
app.MapGet("/", () => "✅ Backend is running");

app.Run();

// --- Your model classes ---

record CreateTaskDto([Required] string Description);

class TaskItem
{
    public Guid Id { get; set; }
    public string Description { get; set; } = "";
    public bool Completed { get; set; }
    public DateTime CreatedAt { get; set; }
}

static class TaskStore
{
    private static readonly ConcurrentDictionary<Guid, TaskItem> _store = new();

    public static IEnumerable<TaskItem> GetAll() => _store.Values.OrderBy(t => t.CreatedAt);

    public static TaskItem Create(string desc)
    {
        var t = new TaskItem { Id = Guid.NewGuid(), Description = desc, CreatedAt = DateTime.UtcNow };
        _store[t.Id] = t;
        return t;
    }

    public static TaskItem? Toggle(Guid id)
    {
        if (!_store.TryGetValue(id, out var t)) return null;
        t.Completed = !t.Completed;
        return t;
    }

    public static bool Delete(Guid id) => _store.TryRemove(id, out _);
}
