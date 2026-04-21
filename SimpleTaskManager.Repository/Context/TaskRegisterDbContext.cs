using Microsoft.EntityFrameworkCore;
using SimpleTaskManager.Repository.Models;

namespace SimpleTaskManager.Repository.Context;

public class TaskRegisterDbContext : DbContext
{
    public DbSet<TaskRegister> Tasks { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        var connectionString = Environment.GetEnvironmentVariable("DevConnectionString", EnvironmentVariableTarget.User);
        var serverVersion = new MySqlServerVersion(ServerVersion.AutoDetect(connectionString));
        optionsBuilder.UseMySql(connectionString, serverVersion);
    }

    public override int SaveChanges()
    {
        AddTimestamps();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        AddTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void AddTimestamps()
    {
        var entities = ChangeTracker.Entries()
            .Where(x => x.Entity is TaskRegister && (x.State == EntityState.Added || x.State == EntityState.Modified));

        foreach (var entity in entities)
        {
            var now = DateTimeOffset.UtcNow;

            if (entity.State == EntityState.Added)
                ((TaskRegister)entity.Entity).CreatedAt = now;

            ((TaskRegister)entity.Entity).UpdatedAt = now;
        }
    }
}
