using GestionEscolar.Model.Entities;
using Microsoft.EntityFrameworkCore;

namespace GestionEscolar.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions options) : base(options)
    {
    }
    
    public DbSet<Alumno> Alumnos { get; set; }
    public DbSet<CategoriaServicio> CategoriaServicios { get; set; }
    public DbSet<Solicitud> Solicitudes { get; set; }
    public DbSet<Documento> Documentos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Alumno>().HasQueryFilter(x => !x.Eliminado);
        modelBuilder.Entity<Solicitud>().HasQueryFilter(x => !x.Eliminado);
        modelBuilder.Entity<Documento>().HasQueryFilter(x => !x.Eliminado);
        modelBuilder.Entity<CategoriaServicio>().HasQueryFilter(x => !x.Eliminado);
        
        modelBuilder.Entity<Solicitud>()
            .HasOne(s => s.Alumno)
            .WithMany(s => s.Solicitudes)
            .HasForeignKey(s => s.IdAlumno)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Solicitud>()
            .HasOne(s => s.Servicio)
            .WithMany()
            .HasForeignKey(s => s.IdServicio);
        
        modelBuilder.Entity<Documento>()
            .HasOne(s => s.Solicitud)
            .WithMany(s => s.Documentos)
            .HasForeignKey(s => s.IdSolicitud)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Alumno>(entity =>
        {
            entity.ToTable("Alumnos");
            entity.Property(e => e.Id)
                .HasDefaultValueSql("NEWSEQUENTIALID()");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("GETDATE()");
        });
        
        modelBuilder.Entity<CategoriaServicio>(entity =>
        {
            entity.ToTable("CategoriaServicios");
            entity.Property(e => e.Id)
                .HasDefaultValueSql("NEWSEQUENTIALID()");
        });
        
        modelBuilder.Entity<Documento>(entity =>
        {
            entity.ToTable("Documentos");
            entity.Property(e => e.Id)
                .HasDefaultValueSql("NEWSEQUENTIALID()");
            
            entity.Property(d => d.FechaCarga)
                .HasDefaultValueSql("GETDATE()");
        });
        
        modelBuilder.Entity<Solicitud>(entity =>
        {
            entity.ToTable("Solicitudes");
            entity.Property(e => e.Id)
                .HasDefaultValueSql("NEWSEQUENTIALID()");
        });

    }
}