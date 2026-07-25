using SGE.Dominio;
using SGE.Aplicacion;
namespace SGE.Infraestructura;

public class Repository<T> : IRepository<T> where T : Entidad
{
    protected readonly SgeContext _context;

    public Repository(SgeContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    public void Agregar(T entidad)
    {
        _context.Set<T>().Add(entidad);
    }


    public void Eliminar(Guid id)
    {
        var entidad = _context.Set<T>().Find(id);
        if (entidad == null)
            throw new RepositorioException($"No se encontró la entidad con ID: {id} para eliminar");
    
        _context.Set<T>().Remove(entidad);
    }


    public T? ObtenerPorId(Guid id)
    {
        var entidad = _context.Set<T>().Find(id);
        return entidad;
    }

    public IEnumerable<T> ObtenerTodos()
    {
        return _context.Set<T>().ToList();
    }
}