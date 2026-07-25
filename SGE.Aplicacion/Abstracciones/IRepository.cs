using SGE.Dominio;
namespace SGE.Aplicacion;

public interface IRepository<T>
{
    void Agregar(T entidad); // entidad = tramite, expediente o usuario  
    void Eliminar(Guid id);
    T? ObtenerPorId(Guid id);
    IEnumerable<T> ObtenerTodos();
}