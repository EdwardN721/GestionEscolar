using GestionEscolar.Infrastructure.Data;
using GestionEscolar.Model.Entities;
using GestionEscolar.Model.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;
using GestionEscolar.Model.Interfaces.Repository;

namespace GestionEscolar.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    private IDbContextTransaction? _transaction;

    private IGenericRepository<Alumno>? _alumnos;
    private IGenericRepository<Solicitud>? _solicitudes;
    private IGenericRepository<Documento>? _documentos;
    private IGenericRepository<CategoriaServicio>? _categoriasServicios;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public IGenericRepository<Alumno> Alumnos
    {
        get
        {
            return _alumnos ??= new GenericRepository<Alumno>(_context);
        }
    }

    public IGenericRepository<Solicitud> Solicitudes
    {
        get
        {
            return _solicitudes ??= new GenericRepository<Solicitud>(_context);
        }
    }

    public IGenericRepository<Documento> Documentos
    {
        get
        {
            return _documentos ??= new GenericRepository<Documento>(_context);
        }
    }

    public IGenericRepository<CategoriaServicio> CategoriasServicios
    {
        get
        {
            return _categoriasServicios ??= new GenericRepository<CategoriaServicio>(_context);
        }
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        if (_transaction != null)
        {
            return;
        }
        
        _transaction = await _context.Database.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        try
        {
            await _context.SaveChangesAsync();

            if (_transaction != null)
            {
                await _transaction.CommitAsync();
            }
        }
        catch
        {
            await RollbackTransactionAsync();
            throw;
        }
        finally
        {
            if (_transaction != null)
            {
                _transaction.Dispose();
                _transaction = null;
            }
        }
    }

    public async Task RollbackTransactionAsync()
    {
        try
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
            }
        }
        finally
        {
            if (_transaction != null)
            {
                _transaction.Dispose();
                _transaction = null;
            }
        }
    }
    
    public void Dispose()
    {
        if (_transaction != null)
        {
            _transaction.Dispose();
        }
        _context.Dispose();
    }
}