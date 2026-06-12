using System;
using Microsoft.EntityFrameworkCore;
using PaintStore.Models;

namespace PaintStore.API.DataAccess;

public class PaintStoreDbContext : DbContext
{
    public DbSet<PaintProduct> PaintProducts { get; set; }

    public PaintStoreDbContext(DbContextOptions<PaintStoreDbContext> options):base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PaintProduct>()
            .Property(p => p.Price)
            .HasPrecision(18, 2);
    }
}
