using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Collections.Concurrent;

var builder = WebApplication.CreateBuilder(args);

// Map JWT_SECRET -> JWT__Key for consistency if provided
var jwtSecret = builder.Configuration["JWT_SECRET"];
if (!string.IsNullOrEmpty(jwtSecret))
{
  builder.Configuration["JWT__Key"] = jwtSecret;
}

// CORS for local Vite dev server and optional deployed frontend URL
const string CorsPolicyName = "AllowLocalhostDev";
var frontendUrl = builder.Configuration["FRONTEND_URL"];
builder.Services.AddCors(options =>
{
  options.AddPolicy(CorsPolicyName, policy =>
  {
    policy.WithOrigins(new[] { "http://localhost:5173", "http://127.0.0.1:5173" }
      .Concat(string.IsNullOrWhiteSpace(frontendUrl) ? Array.Empty<string>() : new[] { frontendUrl })
      .ToArray())
      .AllowAnyHeader()
      .AllowAnyMethod();
  });
});

var app = builder.Build();

app.UseCors(CorsPolicyName);

// In-memory store
var nextId = 1;
var tasks = new ConcurrentDictionary<int, TaskItem>();

app.MapGet("/", () => Results.Ok(new { name = "Task Manager Basic API", status = "ok" }));
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

app.MapGet("/api/tasks", () => Results.Ok(tasks.Values.OrderBy(t => t.Id)));

app.MapPost("/api/tasks", async (HttpContext ctx) =>
{
  var input = await ctx.Request.ReadFromJsonAsync<CreateTaskRequest>();
  if (input is null || string.IsNullOrWhiteSpace(input.Description))
  {
    return Results.BadRequest(new { error = "Description is required" });
  }
  var id = Interlocked.Increment(ref nextId);
  var task = new TaskItem { Id = id, Description = input.Description.Trim(), IsCompleted = false };
  tasks[id] = task;
  return Results.Created($"/api/tasks/{id}", task);
});

app.MapPut("/api/tasks/{id:int}", async (int id, HttpContext ctx) =>
{
  if (!tasks.TryGetValue(id, out var existing))
  {
    return Results.NotFound();
  }
  var input = await ctx.Request.ReadFromJsonAsync<UpdateTaskRequest>();
  if (input is null)
  {
    return Results.BadRequest(new { error = "Invalid payload" });
  }
  var updated = new TaskItem
  {
    Id = existing.Id,
    Description = input.Description?.Trim() ?? existing.Description,
    IsCompleted = input.IsCompleted ?? existing.IsCompleted
  };
  tasks[id] = updated;
  return Results.Ok(updated);
});

app.MapDelete("/api/tasks/{id:int}", (int id) =>
{
  tasks.TryRemove(id, out _);
  return Results.NoContent();
});

app.Run();

record CreateTaskRequest(string Description);

class UpdateTaskRequest
{
  public string? Description { get; set; }
  public bool? IsCompleted { get; set; }
}

class TaskItem
{
  public int Id { get; set; }
  public string Description { get; set; } = string.Empty;
  public bool IsCompleted { get; set; }
}
