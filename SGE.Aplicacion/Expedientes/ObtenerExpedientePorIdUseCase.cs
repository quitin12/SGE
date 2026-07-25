using SGE.Dominio;
namespace SGE.Aplicacion;

public class ObtenerExpedientePorIdUseCase(IExpedienteRepository _repoExp, ITramiteRepository _repoTra)
{
    public ObtenerExpedientePorIdResponse Ejecutar(ObtenerExpedientePorIdRequest request)
    {
        Expediente? exp = _repoExp.ObtenerPorId(request.Id);
        if (exp != null)
        {
            List<TramiteDto> lista = new List<TramiteDto>();
            foreach (Tramite t in _repoTra.ObtenerPorExpedienteId(request.Id))
            {
                lista.Add(new(t.Id,
                t.ExpedienteId,
                t.Etiqueta,
                t.Contenido.ToString(),
                t.FechaCreacion,
                t.FechaUltimaModificacion,
                t.UsuarioUltimoCambio));
            }
            return (new ObtenerExpedientePorIdResponse(new ExpedienteDto(exp.Id,
                            exp.Caratula.ToString(),
                            exp.FechaCreacion,
                            exp.FechaUltimaModificacion,
                            exp.UsuarioUltimoCambio,
                            exp.Estado), lista));
        }
        else throw new EntidadNoEncontradaException("el Id no correspode a ningun expediente");
    }
}