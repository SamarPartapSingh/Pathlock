namespace ProjectManager.Advanced.Api;

public record RegisterRequest(string Username, string Password);
public record LoginRequest(string Username, string Password);
public record AuthResponse(int UserId, string Username, string Token);

public record ProjectDto(int Id, string Name, string? Description);
public record CreateProjectRequest(string Name, string? Description);
public record UpdateProjectRequest(string? Name, string? Description);

public record TaskDto(int Id, string Title, string? Notes, bool IsCompleted, int? EstimatedHours, DateTime? DueDate);
public record CreateTaskRequest(string Title, string? Notes, int? EstimatedHours, DateTime? DueDate);
public record UpdateTaskRequest(string? Title, string? Notes, bool? IsCompleted, int? EstimatedHours, DateTime? DueDate);

public record ScheduleRequest(int? WorkHoursPerDay, string? PriorityOrder);
public record ScheduledItem(int TaskId, DateTime Start, DateTime End);
public record ScheduleResponse(int ProjectId, List<ScheduledItem> Schedule);
