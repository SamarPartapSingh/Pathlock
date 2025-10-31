using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ProjectManager.Advanced.Api;

public interface IAuthService
{
  Task<User> RegisterAsync(string username, string password);
  Task<(User user, string token)> LoginAsync(string username, string password);
}

public class AuthService : IAuthService
{
  private readonly AppDbContext _db;
  private readonly JwtSettings _jwt;

  public AuthService(AppDbContext db, JwtSettings jwt)
  {
    _db = db;
    _jwt = jwt;
  }

  public async Task<User> RegisterAsync(string username, string password)
  {
    if (await _db.Users.AnyAsync(u => u.Username == username))
      throw new InvalidOperationException("Username already exists");

    var user = new User { Username = username, PasswordHash = PasswordHasher.Hash(password) };
    _db.Users.Add(user);
    await _db.SaveChangesAsync();
    return user;
  }

  public async Task<(User user, string token)> LoginAsync(string username, string password)
  {
    var user = await _db.Users.SingleOrDefaultAsync(u => u.Username == username) ??
               throw new InvalidOperationException("Invalid credentials");
    if (!PasswordHasher.Verify(password, user.PasswordHash))
      throw new InvalidOperationException("Invalid credentials");
    var token = GenerateToken(user);
    return (user, token);
  }

  private string GenerateToken(User user)
  {
    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    var claims = new[]
    {
      new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
      new Claim(JwtRegisteredClaimNames.UniqueName, user.Username)
    };

    var token = new JwtSecurityToken(
      issuer: _jwt.Issuer,
      audience: _jwt.Audience,
      claims: claims,
      expires: DateTime.UtcNow.AddDays(7),
      signingCredentials: creds
    );

    return new JwtSecurityTokenHandler().WriteToken(token);
  }
}

public record JwtSettings(string Key, string Issuer, string Audience);

public class ProjectService
{
  private readonly AppDbContext _db;
  public ProjectService(AppDbContext db) { _db = db; }

  public async Task<List<Project>> GetProjectsAsync(int userId)
    => await _db.Projects.Where(p => p.UserId == userId).ToListAsync();

  public async Task<Project> GetProjectAsync(int userId, int projectId)
    => await _db.Projects.Include(p => p.Tasks)
         .SingleAsync(p => p.Id == projectId && p.UserId == userId);

  public async Task<Project> CreateProjectAsync(int userId, string name, string? description)
  {
    var p = new Project { Name = name, Description = description, UserId = userId };
    _db.Projects.Add(p);
    await _db.SaveChangesAsync();
    return p;
  }

  public async Task<Project> UpdateProjectAsync(int userId, int projectId, string? name, string? description)
  {
    var p = await _db.Projects.SingleAsync(p => p.Id == projectId && p.UserId == userId);
    if (!string.IsNullOrWhiteSpace(name)) p.Name = name;
    if (description != null) p.Description = description;
    await _db.SaveChangesAsync();
    return p;
  }

  public async Task DeleteProjectAsync(int userId, int projectId)
  {
    var p = await _db.Projects.SingleAsync(p => p.Id == projectId && p.UserId == userId);
    _db.Projects.Remove(p);
    await _db.SaveChangesAsync();
  }
}

public class TaskService
{
  private readonly AppDbContext _db;
  public TaskService(AppDbContext db) { _db = db; }

  public async Task<List<TaskItem>> GetTasksAsync(int userId, int projectId)
    => await _db.Tasks.Where(t => t.ProjectId == projectId && t.Project!.UserId == userId).ToListAsync();

  public async Task<TaskItem> CreateTaskAsync(int userId, int projectId, string title, string? notes, int? estimatedHours, DateTime? dueDate)
  {
    // Ensure ownership
    var exists = await _db.Projects.AnyAsync(p => p.Id == projectId && p.UserId == userId);
    if (!exists) throw new InvalidOperationException("Project not found");
    var t = new TaskItem { ProjectId = projectId, Title = title, Notes = notes, EstimatedHours = estimatedHours, DueDate = dueDate };
    _db.Tasks.Add(t);
    await _db.SaveChangesAsync();
    return t;
  }

  public async Task<TaskItem> UpdateTaskAsync(int userId, int projectId, int taskId, UpdateTaskRequest req)
  {
    var t = await _db.Tasks.Include(x => x.Project)
      .SingleAsync(x => x.Id == taskId && x.ProjectId == projectId && x.Project!.UserId == userId);
    if (req.Title != null) t.Title = req.Title;
    if (req.Notes != null) t.Notes = req.Notes;
    if (req.IsCompleted.HasValue) t.IsCompleted = req.IsCompleted.Value;
    if (req.EstimatedHours.HasValue) t.EstimatedHours = req.EstimatedHours.Value;
    if (req.DueDate.HasValue) t.DueDate = req.DueDate.Value;
    await _db.SaveChangesAsync();
    return t;
  }

  public async Task DeleteTaskAsync(int userId, int projectId, int taskId)
  {
    var t = await _db.Tasks.Include(x => x.Project)
      .SingleAsync(x => x.Id == taskId && x.ProjectId == projectId && x.Project!.UserId == userId);
    _db.Tasks.Remove(t);
    await _db.SaveChangesAsync();
  }

  public async Task<TaskItem> ToggleCompletionAsync(int userId, int projectId, int taskId)
  {
    var t = await _db.Tasks.Include(x => x.Project)
      .SingleAsync(x => x.Id == taskId && x.ProjectId == projectId && x.Project!.UserId == userId);
    t.IsCompleted = !t.IsCompleted;
    await _db.SaveChangesAsync();
    return t;
  }
}

public class SchedulerService
{
  private readonly AppDbContext _db;
  public SchedulerService(AppDbContext db) { _db = db; }

  public async Task<ScheduleResponse> GenerateScheduleAsync(int userId, int projectId, ScheduleRequest req)
  {
    var project = await _db.Projects.Include(p => p.Tasks)
      .SingleAsync(p => p.Id == projectId && p.UserId == userId);

    var tasks = project.Tasks.Where(t => !t.IsCompleted).ToList();

    // Sort by due date then title, or by title as fallback
    if (string.Equals(req.PriorityOrder, "priority", StringComparison.OrdinalIgnoreCase))
    {
      // Placeholder priority: earlier due date considered higher priority
      tasks = tasks.OrderBy(t => t.DueDate ?? DateTime.MaxValue).ThenBy(t => t.Title).ToList();
    }
    else
    {
      tasks = tasks.OrderBy(t => t.DueDate ?? DateTime.MaxValue).ThenBy(t => t.Title).ToList();
    }

    var workHoursPerDay = req.WorkHoursPerDay.GetValueOrDefault(6);
    if (workHoursPerDay <= 0) workHoursPerDay = 6;

    var cursor = DateTime.UtcNow.Date;
    var schedule = new List<ScheduledItem>();

    foreach (var task in tasks)
    {
      var hours = task.EstimatedHours.GetValueOrDefault(4);
      var days = (int)Math.Ceiling(hours / (double)workHoursPerDay);
      var start = cursor;
      var end = start.AddDays(Math.Max(days - 1, 0));
      schedule.Add(new ScheduledItem(task.Id, start, end));
      cursor = end.AddDays(1);
    }

    return new ScheduleResponse(projectId, schedule);
  }
}
