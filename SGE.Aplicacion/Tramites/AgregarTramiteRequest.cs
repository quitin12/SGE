using SGE.Dominio;
namespace SGE.Aplicacion;

public record AgregarTramiteRequest(Guid expedienteId, string etiqueta, string contenido);