using SGE.Dominio;
namespace SGE.Aplicacion;

public class ListarExpedientesUseCase(IExpedienteRepository _expedienteRepository)
{
    public ListarExpedientesResponse Ejecutar(ListarExpedientesRequest request)
    {
        List<ExpedienteDto> lista = new List<ExpedienteDto>();
        foreach (Expediente e in _expedienteRepository.ObtenerTodos())
        {
            lista.Add(new ExpedienteDto(e.Id,
            e.Caratula.ToString(),
            e.FechaCreacion,
            e.FechaUltimaModificacion,
            e.UsuarioUltimoCambio,
            e.Estado));
        }
        return (new ListarExpedientesResponse(lista));
    }
}