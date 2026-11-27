using AgenciaTurismo.Models;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Data;

public class AgenciaTurismoContext : DbContext
{
    public AgenciaTurismoContext(DbContextOptions<AgenciaTurismoContext> options) : base(options)
    {
    }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<PaisDestino> PaisesDestino => Set<PaisDestino>();
    public DbSet<CidadeDestino> CidadesDestino => Set<CidadeDestino>();
    public DbSet<PacoteTuristico> PacotesTuristicos => Set<PacoteTuristico>();
    public DbSet<Reserva> Reservas => Set<Reserva>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // País 1:N Cidade
        modelBuilder.Entity<CidadeDestino>()
            .HasOne(c => c.PaisDestino)
            .WithMany(p => p.Cidades)
            .HasForeignKey(c => c.PaisDestinoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Pacote N:N Cidade (tabela de junção PacoteDestino)
        modelBuilder.Entity<PacoteTuristico>()
            .HasMany(p => p.Destinos)
            .WithMany(c => c.Pacotes)
            .UsingEntity<Dictionary<string, object>>(
                "PacoteDestino",
                j => j.HasOne<CidadeDestino>().WithMany().HasForeignKey("CidadeDestinoId"),
                j => j.HasOne<PacoteTuristico>().WithMany().HasForeignKey("PacoteTuristicoId"),
                j =>
                {
                    j.HasKey("PacoteTuristicoId", "CidadeDestinoId");
                    j.HasData(
                        new { PacoteTuristicoId = 1, CidadeDestinoId = 1 },
                        new { PacoteTuristicoId = 1, CidadeDestinoId = 2 },
                        new { PacoteTuristicoId = 2, CidadeDestinoId = 3 },
                        new { PacoteTuristicoId = 2, CidadeDestinoId = 4 },
                        new { PacoteTuristicoId = 3, CidadeDestinoId = 5 },
                        new { PacoteTuristicoId = 4, CidadeDestinoId = 6 });
                });

        // Cliente 1:N Reserva e Pacote 1:N Reserva
        modelBuilder.Entity<Reserva>()
            .HasOne(r => r.Cliente)
            .WithMany(c => c.Reservas)
            .HasForeignKey(r => r.ClienteId);

        modelBuilder.Entity<Reserva>()
            .HasOne(r => r.PacoteTuristico)
            .WithMany(p => p.Reservas)
            .HasForeignKey(r => r.PacoteTuristicoId);

        // mesmo cliente não pode reservar o mesmo pacote duas vezes para a mesma data
        modelBuilder.Entity<Reserva>()
            .HasIndex(r => new { r.ClienteId, r.PacoteTuristicoId, r.DataReserva })
            .IsUnique();

        modelBuilder.Entity<PaisDestino>().HasData(
            new PaisDestino { Id = 1, Nome = "Brasil" },
            new PaisDestino { Id = 2, Nome = "Portugal" },
            new PaisDestino { Id = 3, Nome = "Argentina" },
            new PaisDestino { Id = 4, Nome = "Chile" });

        modelBuilder.Entity<CidadeDestino>().HasData(
            new CidadeDestino { Id = 1, Nome = "Salvador", PaisDestinoId = 1 },
            new CidadeDestino { Id = 2, Nome = "Porto Seguro", PaisDestinoId = 1 },
            new CidadeDestino { Id = 3, Nome = "Lisboa", PaisDestinoId = 2 },
            new CidadeDestino { Id = 4, Nome = "Porto", PaisDestinoId = 2 },
            new CidadeDestino { Id = 5, Nome = "Buenos Aires", PaisDestinoId = 3 },
            new CidadeDestino { Id = 6, Nome = "Santiago", PaisDestinoId = 4 });

        modelBuilder.Entity<PacoteTuristico>().HasData(
            new PacoteTuristico { Id = 1, Titulo = "Bahia Completa", DataInicio = new DateTime(2027, 1, 15), QuantidadeDias = 7, CapacidadeMaxima = 20, Preco = 450.00m },
            new PacoteTuristico { Id = 2, Titulo = "Portugal Clássico", DataInicio = new DateTime(2027, 4, 10), QuantidadeDias = 10, CapacidadeMaxima = 15, Preco = 890.00m },
            new PacoteTuristico { Id = 3, Titulo = "Buenos Aires Express", DataInicio = new DateTime(2027, 3, 5), QuantidadeDias = 4, CapacidadeMaxima = 2, Preco = 600.00m },
            new PacoteTuristico { Id = 4, Titulo = "Santiago de Inverno", DataInicio = new DateTime(2026, 7, 1), QuantidadeDias = 5, CapacidadeMaxima = 10, Preco = 520.00m });

        modelBuilder.Entity<Cliente>().HasData(
            new Cliente { Id = 1, Nome = "Ana Souza", Email = "ana.souza@email.com", Telefone = "21988887777" },
            new Cliente { Id = 2, Nome = "Bruno Lima", Email = "bruno.lima@email.com", Telefone = "21977776666" },
            new Cliente { Id = 3, Nome = "Carla Mendes", Email = "carla.mendes@email.com", Telefone = "11966665555" });
    }
}
