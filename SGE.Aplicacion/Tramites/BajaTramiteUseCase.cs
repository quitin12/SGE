using SGE.Dominio;
using SGE.Aplicacion;
namespace SGE.Aplicacion;

public class BajaTramiteUseCase(ITramiteRepository _tramiteRepository, ActualizacionEstadoExpedienteService _actualizacionService, IAutorizacionService autorizacion, IUnidadDeTrabajo uow)
{
    public BajaTramiteResponse ejecutar(BajaTramiteRequest request, Guid idUsuario)
    {
        bool result = false;
        if (autorizacion.PoseeElPermiso(idUsuario, Permiso.TramiteBaja) && autorizacion.PoseeElPermiso(idUsuario, Permiso.ExpedienteModificacion))
        {
            Tramite? tr = _tramiteRepository.ObtenerPorId(request.idTramite);
            if (tr != null)
            {
                _tramiteRepository.Eliminar(tr.Id);
                _actualizacionService.ActualizacionEstadoExpediente(tr.ExpedienteId, idUsuario);
                result = true;
            }
            else throw new EntidadNoEncontradaException("no se encontro el tramite");
        }
        else throw new AutorizacionException("no posee el permiso");
        uow.GuardarCambios();
        return new BajaTramiteResponse(result);
    }
}