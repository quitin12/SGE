using SGE.Dominio;
namespace SGE.Aplicacion;

public record class CambiarEstadoExpedienteRequest(Guid Id, string NuevoEstado);