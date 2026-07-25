using SGE.Dominio;
namespace SGE.Aplicacion;

public class ListarPorIdUseCase(ITramiteRepository _tramiteRepository)
{
    public ListarPorIdResponse ejecutar(ListarPorIdRequest request)
    {
        List<TramiteDto> lista = new List<TramiteDto>();
        foreach (Tramite t in _tramiteRepository.ObtenerPorExpedienteId(request.id))
        {
            lista.Add(new(t.Id,
            t.ExpedienteId,
            t.Etiqueta,
            t.Contenido.ToString(),
            t.FechaCreacion,
            t.FechaUltimaModificacion,
            t.UsuarioUltimoCambio));
        }
        return (new ListarPorIdResponse(lista));
    }
}