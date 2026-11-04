using Microsoft.EntityFrameworkCore;
using AlertService.Domain.Entities;
using AlertService.Infrastructure.Persistence.Entities;

namespace AlertService.Infrastructure.Persistence;

/// <summary>
/// Entity Framework Core DbContext for AlertService.
/// </summary>
public sealed class AlertDbContext : DbContext
{
    public DbSet<AlertEntity> Alerts { get; set; } = null!;
    public DbSet<AlertRuleEntity> AlertRules { get; set; } = null!;

    public AlertDbContext(DbContextOptions<AlertDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AlertDbContext).Assembly);
    }
}