using Microsoft.EntityFrameworkCore;
using AccessMonitoringService.Infrastructure.Persistence.Entities;
using AccessMonitoringService.Infrastructure.Persistence.Configurations;

namespace AccessMonitoringService.Infrastructure.Persistence;

public sealed class AccessMonitoringDbContext : DbContext
{
    public DbSet<DoorAccessLogEntity> DoorAccessLogs { get; set; } = null!;


    public AccessMonitoringDbContext(DbContextOptions<AccessMonitoringDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);

        // Global query filter: exclude soft-deleted items from normal queries
        modelBuilder.Entity<DoorAccessLogEntity>()
            .HasQueryFilter(x => !x.IsDeleted);
    }
}
