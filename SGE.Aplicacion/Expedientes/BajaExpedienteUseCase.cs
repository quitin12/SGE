using SGE.Dominio;
namespace SGE.Aplicacion;

public class BajaExpedienteUseCase(IExpedienteRepository expediente, ITramiteRepository tramite, IAutorizacionService autorizacion, IUnidadDeTrabajo uow)
{
    public BajaExpedienteResponse ejecutar(BajaExpedienteRequest request, Guid IdUsuario)
    {
        Expediente? temp = expediente.ObtenerPorId(request.Id);
        if (autorizacion.PoseeElPermiso(IdUsuario, Permiso.ExpedienteBaja))
        {
            if (temp != null)
            {
                IEnumerable<Tramite> tr = tramite.ObtenerPorExpedienteId(request.Id);
                foreach (Tramite item in tr)
                {
                    tramite.Eliminar(item.Id);
                }
                expediente.Eliminar(request.Id);
            }
            else throw new EntidadNoEncontradaException("no se encontro el expediente");
        }
        else throw new AutorizacionException("no tiene autorizacion para dar de baja");
        uow.GuardarCambios();
        return new BajaExpedienteResponse(request.Id);
    }
}