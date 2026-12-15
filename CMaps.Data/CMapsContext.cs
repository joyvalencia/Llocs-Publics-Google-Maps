using CMaps.Data.Entitats;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CMaps.Data;

public class CMapsContext : DbContext
{
    // Consola
    public CMapsContext() { }

    // API (part 2)
    public CMapsContext(DbContextOptions<CMapsContext> options) :
        base(options) { }

    protected override void OnConfiguring(DbContextOptionsBuilder o)
    {
        if (o.IsConfigured) return;

        // Variant A
        o.UseSqlServer(
            @"Server=(localdb)\mssqllocaldb;Database=CMaps;"
            + "Trusted_Connection=True",
            sql => sql.UseNetTopologySuite())
            .UseLazyLoadingProxies()
            .LogTo(Console.WriteLine, LogLevel.Information);
    }

    public DbSet<Usuari> Usuaris => Set<Usuari>();
    public DbSet<Zona> Zones => Set<Zona>();
    public DbSet<LlocPublic> Llocs => Set<LlocPublic>();
    public DbSet<Ressenya> Ressenyes => Set<Ressenya>();

    // Totes les dates en UTC
    protected override void ConfigureConventions(
        ModelConfigurationBuilder b)
        => b.Properties<DateTime>().HaveConversion<UtcConverter>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        // Zona -> Zona (1-N recursiva)
        mb.Entity<Zona>()
            .HasOne(z => z.ZonaPare)
            .WithMany(z => z.Subzones)
            .HasForeignKey(z => z.IdZonaPare)
            .OnDelete(DeleteBehavior.Restrict);

        // Usuari -> Ressenya (1-N)
        mb.Entity<Ressenya>()
            .HasOne(r => r.Usuari)
            .WithMany(u => u.Ressenyes)
            .HasForeignKey(r => r.UsuariID)
            .OnDelete(DeleteBehavior.Restrict);

        // Índexs únics
        mb.Entity<Usuari>()
            .HasIndex(u => u.NomUsuari)
            .IsUnique();

        mb.Entity<Usuari>()
            .HasIndex(u => u.Email)
            .IsUnique();

        mb.Entity<Ressenya>()
            .HasIndex(r => new { r.LlocId, r.UsuariID })
            .IsUnique();

        // Conversió dels enums a text
        mb.Entity<Zona>()
            .Property(z => z.Tipus)
            .HasConversion<string>();

        mb.Entity<LlocPublic>()
            .Property(l => l.Tipus)
            .HasConversion<string>();

        mb.Entity<LlocPublic>()
            .Property(l => l.Estat)
            .HasConversion<string>();

        // Precisió del preu
        mb.Entity<LlocPublic>()
            .Property(l => l.Preu)
            .HasPrecision(4, 2);

        // Ubicació - Variant A
        mb.Entity<LlocPublic>()
            .Property(l => l.Ubicacio)
            .HasColumnType("geography");
        
        // Seed de dades inicials
        Seed.Aplicar(mb);
    }
}