using SGE.Dominio;
namespace SGE.Aplicacion;

public record ExpedienteDto(Guid Id,
    string Caratula,
    DateTime FechaCreacion,
    DateTime FechaUltimaModificacion,
    Guid UsuarioUltimoCambio,
    EstadoExpediente Estado);