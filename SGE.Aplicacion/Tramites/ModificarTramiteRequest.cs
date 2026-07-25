using SGE.Dominio;
namespace SGE.Aplicacion;

public record ModificarTramiteRequest(Guid id, string contenido, EtiquetaTramite etiqueta);