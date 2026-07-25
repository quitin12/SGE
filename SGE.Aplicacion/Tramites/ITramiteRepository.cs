using SGE.Dominio;
namespace SGE.Aplicacion;

public interface ITramiteRepository : IRepository<Tramite>
{
    public IEnumerable<Tramite> ObtenerPorExpedienteId(Guid id);
}