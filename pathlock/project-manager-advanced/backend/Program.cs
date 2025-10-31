using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using ProjectManager.Advanced.Api;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Allow JWT_SECRET alias for JWT__Key
var jwtSecret = builder.Configuration["JWT_SECRET"];
if (!string.IsNullOrEmpty(jwtSecret))
{
  builder.Configuration["JWT__Key"] = jwtSecret;
}

// Config
var jwtSettings = new JwtSettings(
  Key: builder.Configuration["JWT__Key"] ?? "dev-secret-key-please-change",
  Issuer: builder.Configuration["JWT__Issuer"] ?? builder.Configuration["JWT__ISSUER"] ?? "pm-advanced",
  Audience: builder.Configuration["JWT__Audience"] ?? builder.Configuration["JWT__AUDIENCE"] ?? "pm-advanced-clients"
);

builder.Services.AddSingleton(jwtSettings);

// DbContext (SQLite; fallback to InMemory via env PM_DB=InMemory)
var useInMemory = (builder.Configuration["PM_DB"] ?? string.Empty).Equals("InMemory", StringComparison.OrdinalIgnoreCase);
if (useInMemory)
{
  builder.Services.AddDbContext<AppDbContext>(opt => opt.UseInMemoryDatabase("pm-advanced"));
}
else
{
  var connStr = builder.Configuration.GetConnectionString("Default") ?? builder.Configuration["ConnectionStrings__Default"] ?? "Data Source=pm-advanced.db";
  builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlite(connStr));
}

// Auth
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
  .AddJwtBearer(options =>
  {
    options.TokenValidationParameters = new TokenValidationParameters
    {
      ValidateIssuer = true,
      ValidateAudience = true,
      ValidateIssuerSigningKey = true,
      ValidIssuer = jwtSettings.Issuer,
      ValidAudience = jwtSettings.Audience,
      IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key))
    };
  });

builder.Services.AddAuthorization();

// CORS for frontends including deployed URL
const string CorsPolicyName = "AllowLocalhostDev";
var frontendUrl = builder.Configuration["FRONTEND_URL"];
builder.Services.AddCors(options =>
{
  options.AddPolicy(CorsPolicyName, p => p
    .WithOrigins(new[] { "http://localhost:5173", "http://127.0.0.1:5173" }
      .Concat(string.IsNullOrWhiteSpace(frontendUrl) ? Array.Empty<string>() : new[] { frontendUrl })
      .ToArray())
    .AllowAnyHeader()
    .AllowAnyMethod());
});

// App services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ProjectService>();
builder.Services.AddScoped<TaskService>();
builder.Services.AddScoped<SchedulerService>();

var app = builder.Build();

app.UseCors(CorsPolicyName);
app.UseAuthentication();
app.UseAuthorization();

// Ensure DB exists/migrated (for SQLite)
using (var scope = app.Services.CreateScope())
{
  var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
  if (useInMemory)
  {
    // nothing to migrate
  }
  else
  {
    db.Database.EnsureCreated();
  }
}

app.MapGet("/", () => Results.Ok(new { name = "Project Manager Advanced API", status = "ok" }));
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));

// Helpers
int GetUserId(ClaimsPrincipal user) => int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("sub")!);

// Auth endpoints
app.MapPost("/api/auth/register", async (RegisterRequest req, IAuthService auth) =>
{
  try
  {
    var user = await auth.RegisterAsync(req.Username, req.Password);
    var (u, token) = await auth.LoginAsync(req.Username, req.Password);
    return Results.Ok(new AuthResponse(u.Id, u.Username, token));
  }
  catch (Exception ex)
  {
    return Results.BadRequest(new { error = ex.Message });
  }
});

app.MapPost("/api/auth/login", async (LoginRequest req, IAuthService auth) =>
{
  try
  {
    var (u, token) = await auth.LoginAsync(req.Username, req.Password);
    return Results.Ok(new AuthResponse(u.Id, u.Username, token));
  }
  catch (Exception ex)
  {
    return Results.BadRequest(new { error = ex.Message });
  }
});

var authz = new AuthorizeAttribute();

// Projects
app.MapGet("/api/projects", async (ClaimsPrincipal user, ProjectService svc) =>
{
  var uid = GetUserId(user);
  var list = await svc.GetProjectsAsync(uid);
  return Results.Ok(list.Select(p => new ProjectDto(p.Id, p.Name, p.Description)));
}).RequireAuthorization();

app.MapPost("/api/projects", async (ClaimsPrincipal user, ProjectService svc, CreateProjectRequest req) =>
{
  if (string.IsNullOrWhiteSpace(req.Name)) return Results.BadRequest(new { error = "Name required" });
  var uid = GetUserId(user);
  var p = await svc.CreateProjectAsync(uid, req.Name.Trim(), req.Description);
  return Results.Created($"/api/projects/{p.Id}", new ProjectDto(p.Id, p.Name, p.Description));
}).RequireAuthorization();

app.MapGet("/api/projects/{projectId:int}", async (ClaimsPrincipal user, ProjectService svc, int projectId) =>
{
  var uid = GetUserId(user);
  var p = await svc.GetProjectAsync(uid, projectId);
  var dto = new ProjectDto(p.Id, p.Name, p.Description);
  var tasks = p.Tasks.Select(t => new TaskDto(t.Id, t.Title, t.Notes, t.IsCompleted, t.EstimatedHours, t.DueDate)).ToList();
  return Results.Ok(new { project = dto, tasks });
}).RequireAuthorization();

app.MapPut("/api/projects/{projectId:int}", async (ClaimsPrincipal user, ProjectService svc, int projectId, UpdateProjectRequest req) =>
{
  var uid = GetUserId(user);
  var p = await svc.UpdateProjectAsync(uid, projectId, req.Name, req.Description);
  return Results.Ok(new ProjectDto(p.Id, p.Name, p.Description));
}).RequireAuthorization();

app.MapDelete("/api/projects/{projectId:int}", async (ClaimsPrincipal user, ProjectService svc, int projectId) =>
{
  var uid = GetUserId(user);
  await svc.DeleteProjectAsync(uid, projectId);
  return Results.NoContent();
}).RequireAuthorization();

// Tasks
app.MapGet("/api/projects/{projectId:int}/tasks", async (ClaimsPrincipal user, TaskService svc, int projectId) =>
{
  var uid = GetUserId(user);
  var list = await svc.GetTasksAsync(uid, projectId);
  return Results.Ok(list.Select(t => new TaskDto(t.Id, t.Title, t.Notes, t.IsCompleted, t.EstimatedHours, t.DueDate)));
}).RequireAuthorization();

app.MapPost("/api/projects/{projectId:int}/tasks", async (ClaimsPrincipal user, TaskService svc, int projectId, CreateTaskRequest req) =>
{
  if (string.IsNullOrWhiteSpace(req.Title)) return Results.BadRequest(new { error = "Title required" });
  var uid = GetUserId(user);
  var t = await svc.CreateTaskAsync(uid, projectId, req.Title.Trim(), req.Notes, req.EstimatedHours, req.DueDate);
  return Results.Created($"/api/projects/{projectId}/tasks/{t.Id}", new TaskDto(t.Id, t.Title, t.Notes, t.IsCompleted, t.EstimatedHours, t.DueDate));
}).RequireAuthorization();

app.MapPut("/api/projects/{projectId:int}/tasks/{taskId:int}", async (ClaimsPrincipal user, TaskService svc, int projectId, int taskId, UpdateTaskRequest req) =>
{
  var uid = GetUserId(user);
  var t = await svc.UpdateTaskAsync(uid, projectId, taskId, req);
  return Results.Ok(new TaskDto(t.Id, t.Title, t.Notes, t.IsCompleted, t.EstimatedHours, t.DueDate));
}).RequireAuthorization();

app.MapDelete("/api/projects/{projectId:int}/tasks/{taskId:int}", async (ClaimsPrincipal user, TaskService svc, int projectId, int taskId) =>
{
  var uid = GetUserId(user);
  await svc.DeleteTaskAsync(uid, projectId, taskId);
  return Results.NoContent();
}).RequireAuthorization();

app.MapPost("/api/projects/{projectId:int}/tasks/{taskId:int}/toggle", async (ClaimsPrincipal user, TaskService svc, int projectId, int taskId) =>
{
  var uid = GetUserId(user);
  var t = await svc.ToggleCompletionAsync(uid, projectId, taskId);
  return Results.Ok(new TaskDto(t.Id, t.Title, t.Notes, t.IsCompleted, t.EstimatedHours, t.DueDate));
}).RequireAuthorization();

// Smart Scheduler
app.MapPost("/api/v1/projects/{projectId:int}/schedule", async (ClaimsPrincipal user, SchedulerService svc, int projectId, ScheduleRequest req) =>
{
  var uid = GetUserId(user);
  var result = await svc.GenerateScheduleAsync(uid, projectId, req);
  return Results.Ok(result);
}).RequireAuthorization();

app.Run();
