using Aino.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Aino.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Membaca semua konfigurasi tabel terpisah (Best Practice)
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var entries = ChangeTracker
            .Entries()
            .Where(e => e.Entity is BaseEntity<Guid> && (
                    e.State == EntityState.Added
                    || e.State == EntityState.Modified));

        foreach (var entityEntry in entries)
        {
            var now = DateTime.UtcNow;

            if (entityEntry.State == EntityState.Added)
            {
                ((BaseEntity<Guid>)entityEntry.Entity).CreatedAt = now;
            }
            else if (entityEntry.State == EntityState.Modified)
            {
                ((BaseEntity<Guid>)entityEntry.Entity).UpdatedAt = now;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}