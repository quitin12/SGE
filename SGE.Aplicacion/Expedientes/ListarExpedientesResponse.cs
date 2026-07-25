using SGE.Dominio;
namespace SGE.Aplicacion;

public record ListarExpedientesResponse(IEnumerable<ExpedienteDto> lista);