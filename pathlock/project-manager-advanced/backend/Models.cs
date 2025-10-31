using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectManager.Advanced.Api;

public class User
{
  public int Id { get; set; }
  [MaxLength(100)] public string Username { get; set; } = string.Empty;
  [MaxLength(200)] public string PasswordHash { get; set; } = string.Empty;
  public List<Project> Projects { get; set; } = new();
}

public class Project
{
  public int Id { get; set; }
  [MaxLength(200)] public string Name { get; set; } = string.Empty;
  public string? Description { get; set; }
  public int UserId { get; set; }
  public User? User { get; set; }
  public List<TaskItem> Tasks { get; set; } = new();
}

public class TaskItem
{
  public int Id { get; set; }
  [MaxLength(400)] public string Title { get; set; } = string.Empty;
  public string? Notes { get; set; }
  public bool IsCompleted { get; set; }
  public int? EstimatedHours { get; set; }
  public DateTime? DueDate { get; set; }
  public int ProjectId { get; set; }
  public Project? Project { get; set; }
}
