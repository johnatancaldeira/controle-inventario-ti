using ControleInventarioTi.Models;
using Microsoft.EntityFrameworkCore;

namespace ControleInventarioTi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Equipamento> Equipamentos => Set<Equipamento>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Setor> Setores => Set<Setor>();
    public DbSet<Manutencao> Manutencoes => Set<Manutencao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // O patrimônio identifica o equipamento: não pode se repetir.
        modelBuilder.Entity<Equipamento>()
            .HasIndex(e => e.Patrimonio)
            .IsUnique();

        modelBuilder.Entity<Equipamento>()
            .HasOne(e => e.Setor)
            .WithMany(s => s.Equipamentos)
            .HasForeignKey(e => e.SetorId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Equipamento>()
            .HasOne(e => e.Responsavel)
            .WithMany(u => u.Equipamentos)
            .HasForeignKey(e => e.UsuarioId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Manutencao>()
            .HasOne(m => m.Equipamento)
            .WithMany(e => e.Manutencoes)
            .HasForeignKey(m => m.EquipamentoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
