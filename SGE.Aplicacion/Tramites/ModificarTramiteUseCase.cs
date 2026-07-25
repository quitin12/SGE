using SGE.Dominio;
namespace SGE.Aplicacion;

public class ModificarTramiteUseCase(ITramiteRepository _tramiteRepository, ActualizacionEstadoExpedienteService _actualizacionService, IAutorizacionService autorizacion, IUnidadDeTrabajo uow)
{
    public ModificarTramiteResponse ejecutar(ModificarTramiteRequest request, Guid usuarioId)
    {
        Tramite? tr = _tramiteRepository.ObtenerPorId(request.id);
        if (tr != null)
        {
            if (autorizacion.PoseeElPermiso(usuarioId, Permiso.TramiteModificacion))
            {
                tr.Modificar(request.etiqueta, new ContenidoTramite(request.contenido), usuarioId);
                _actualizacionService.ActualizacionEstadoExpediente(tr.ExpedienteId, usuarioId);
            }
            else throw new AutorizacionException("no posee el permiso");
        }
        else throw new EntidadNoEncontradaException("no se encontro el tramite");
        uow.GuardarCambios();
        return new ModificarTramiteResponse(new(tr.Id,
                                            tr.ExpedienteId,
                                            tr.Etiqueta,
                                            tr.Contenido.ToString(),
                                            tr.FechaCreacion,
                                            tr.FechaUltimaModificacion,
                                            tr.UsuarioUltimoCambio));
    }
}