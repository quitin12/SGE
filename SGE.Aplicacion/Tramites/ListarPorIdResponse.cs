using SGE.Dominio;
namespace SGE.Aplicacion;

public record ListarPorIdResponse(IEnumerable<TramiteDto> lista);