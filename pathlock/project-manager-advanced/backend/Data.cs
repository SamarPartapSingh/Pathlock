using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace ProjectManager.Advanced.Api;

public class AppDbContext : DbContext
{
  public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

  public DbSet<User> Users => Set<User>();
  public DbSet<Project> Projects => Set<Project>();
  public DbSet<TaskItem> Tasks => Set<TaskItem>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<User>()
      .HasIndex(u => u.Username)
      .IsUnique();

    modelBuilder.Entity<User>()
      .HasMany(u => u.Projects)
      .WithOne(p => p.User!)
      .HasForeignKey(p => p.UserId)
      .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<Project>()
      .HasMany(p => p.Tasks)
      .WithOne(t => t.Project!)
      .HasForeignKey(t => t.ProjectId)
      .OnDelete(DeleteBehavior.Cascade);
  }
}

public static class PasswordHasher
{
  public static string Hash(string password)
  {
    using var rfc = new Rfc2898DeriveBytes(password, 16, 100_000, HashAlgorithmName.SHA256);
    var salt = rfc.Salt;
    var hash = rfc.GetBytes(32);
    return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
  }

  public static bool Verify(string password, string stored)
  {
    var parts = stored.Split(':');
    if (parts.Length != 2) return false;
    var salt = Convert.FromBase64String(parts[0]);
    var storedHash = Convert.FromBase64String(parts[1]);
    using var rfc = new Rfc2898DeriveBytes(password, salt, 100_000, HashAlgorithmName.SHA256);
    var computed = rfc.GetBytes(32);
    return CryptographicOperations.FixedTimeEquals(storedHash, computed);
  }
}
