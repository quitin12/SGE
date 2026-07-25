using Microsoft.EntityFrameworkCore;
using SGE.Dominio;
namespace SGE.Infraestructura;

using Microsoft.EntityFrameworkCore.ChangeTracking;

public class SgeContext : DbContext
{
    public SgeContext(DbContextOptions<SgeContext> options) : base(options)
    { }
    public DbSet<Expediente> Expedientes { get; set; }
    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Tramite> Tramites { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Expediente>().ComplexProperty(e => e.Caratula);
        modelBuilder.Entity<Tramite>().ComplexProperty(t => t.Contenido);
        modelBuilder.Entity<Tramite>().ComplexProperty(t => t.Etiqueta);
        modelBuilder.Entity<Usuario>().ComplexProperty(u => u.Nombre);
        modelBuilder.Entity<Usuario>().ComplexProperty(u => u.CorreoElectronico);
        modelBuilder.Entity<Usuario>().ComplexProperty(u => u.ContraseñaHash);
        modelBuilder.Entity<Usuario>()
        .Property(u => u.ListaDePermisos)
        .HasConversion(
        v => string.Join(',', v.Select(p => p.ToString())),
        v => v.Split(',', StringSplitOptions.RemoveEmptyEntries)
              .Select(p => Enum.Parse<Permiso>(p))
              .ToList(),
        new ValueComparer<List<Permiso>>(
            (c1, c2) => c1!.SequenceEqual(c2!),
            c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
            c => c.ToList()
        ));
    }
}