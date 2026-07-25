using SGE.Dominio;
using SGE.Aplicacion;
namespace SGE.Infraestructura;

public class ExpedienteRepository : Repository<Expediente>, IExpedienteRepository
{
    public ExpedienteRepository(SgeContext c) : base(c) { }

}