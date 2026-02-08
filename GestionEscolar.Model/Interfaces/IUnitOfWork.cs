using GestionEscolar.Model.Entities;
using GestionEscolar.Model.Interfaces.Repository;

namespace GestionEscolar.Model.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IGenericRepository<Alumno> Alumnos { get; }
    IGenericRepository<Solicitud> Solicitudes { get; }
    IGenericRepository<Documento> Documentos { get; }
    IGenericRepository<CategoriaServicio> CategoriasServicios { get; }
    
    // Persistencia básica
    Task<int> SaveChangesAsync();
    
    // Gestión de Transacciones especificas
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}