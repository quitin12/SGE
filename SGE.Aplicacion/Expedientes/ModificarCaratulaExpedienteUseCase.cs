using SGE.Dominio;
namespace SGE.Aplicacion;

public class ModificarCaratulaExpedienteUseCase(IExpedienteRepository expediente, IAutorizacionService autorizacion, IUnidadDeTrabajo uow)
{
    public ModificarCaratulaExpedienteResponse ejecutar(ModificarCaratulaExpedienteRequest request, Guid IdUsuario)
    {
        Expediente? temp = expediente.ObtenerPorId(request.Id);
        if (temp != null)
        {
            if (autorizacion.PoseeElPermiso(IdUsuario, Permiso.ExpedienteModificacion))
            {
                temp.ModificarCaratula(request.Caratula, IdUsuario);
            }
            else throw new AutorizacionException("no tiene permiso");
        }
        else throw new EntidadNoEncontradaException("no se encontro expediente");
        uow.GuardarCambios();
        return new ModificarCaratulaExpedienteResponse(request.Id);
    }
}