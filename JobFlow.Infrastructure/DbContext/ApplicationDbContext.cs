using JobFlow.Core.Models;
using JobFlow.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace JobFlow.Infrastructure.DbContext;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<ScheduledJob> ScheduledJobs => Set<ScheduledJob>();
    public DbSet<BatchJob> BatchJobs => Set<BatchJob>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ScheduledJob>()
            .HasMany(s => s.BatchJobs)
            .WithOne(b => b.ScheduledJob)
            .HasForeignKey(b => b.ScheduledJobId)
            .OnDelete(DeleteBehavior.SetNull);
        
        builder.HasDefaultSchema("app");
    }
}