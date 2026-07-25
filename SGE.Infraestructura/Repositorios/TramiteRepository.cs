using SGE.Dominio;
using SGE.Aplicacion;
namespace SGE.Infraestructura;

public class TramiteRepository : Repository<Tramite>, ITramiteRepository
{
    public TramiteRepository(SgeContext c) : base(c) { }

    public IEnumerable<Tramite> ObtenerPorExpedienteId(Guid id)
    {
        return _context.Set<Tramite>().Where(n => n.ExpedienteId == id).ToList();
    }
}