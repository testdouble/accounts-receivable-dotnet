using Microsoft.EntityFrameworkCore;
using AccountsReceivable.Core.Entities;

namespace AccountsReceivable.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Invoice> Invoices { get; set; }
    public DbSet<Client> Clients { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.OwnsMany(e => e.Projects, p =>
            {
                p.Property(li => li.Name);
                p.Property(li => li.Description);
                p.Property(li => li.DiscountPercent);
                p.Property(li => li.PriceCents);
                p.Property(li => li.Quantity);
            });
            entity.OwnsMany(e => e.Services, s =>
            {
                s.Property(li => li.Name);
                s.Property(li => li.Description);
                s.Property(li => li.DiscountPercent);
                s.Property(li => li.PriceCents);
                s.Property(li => li.Quantity);
            });
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.Id);
        });
    }
}