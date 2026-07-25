using SGE.Dominio;
namespace SGE.Aplicacion;

public record ObtenerExpedientePorIdResponse(ExpedienteDto Exp, IEnumerable<TramiteDto> Tramites);