using SGE.Dominio;
namespace SGE.Aplicacion;

public class CambiarEstadoExpedienteUseCase(IExpedienteRepository expediente, IAutorizacionService autorizacion, IUnidadDeTrabajo uow)
{
    public CambiarEstadoExpedienteResponse ejecutar(CambiarEstadoExpedienteRequest request, Guid IdUsuario)
    {
        Expediente? temp = expediente.ObtenerPorId(request.Id);
        if (temp != null)
        {
            if (autorizacion.PoseeElPermiso(IdUsuario, Permiso.ExpedienteModificacion))
            {
                temp.CambiarEstado(EstadoExpediente.Parse<EstadoExpediente>(request.NuevoEstado), IdUsuario);
            }
            else throw new AutorizacionException("no tiene permiso");
        }
        else throw new EntidadNoEncontradaException("no se encontro el expediente");
        uow.GuardarCambios();
        return new CambiarEstadoExpedienteResponse(request.Id);
    }
}