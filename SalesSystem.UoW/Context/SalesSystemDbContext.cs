using Microsoft.EntityFrameworkCore;
using SalesSystem.UoW.Models;

namespace SalesSystem.UoW.Context;

public class SalesSystemDbContext : DbContext
{
    public SalesSystemDbContext(DbContextOptions<SalesSystemDbContext> options) : base(options)
    {

    }

    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Pedido> Pedidos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>()
            .HasMany(c => c.Pedidos)
            .WithOne(p => p.Cliente)
            .HasForeignKey(p => p.ClienteId);

        base.OnModelCreating(modelBuilder);
    }
}
