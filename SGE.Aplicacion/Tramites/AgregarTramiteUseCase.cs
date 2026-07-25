using SGE.Dominio;
using SGE.Aplicacion;
namespace SGE.Aplicacion;

public class AgregarTramiteUseCase(IExpedienteRepository expediente, ITramiteRepository tramites, ActualizacionEstadoExpedienteService actualizar, IAutorizacionService autorizacion, IUnidadDeTrabajo uow)
{
    public AgregarTramiteResponse ejecutar(AgregarTramiteRequest request, Guid usuario)
    {
        Tramite tr;
        if (expediente.ObtenerPorId(request.expedienteId) != null)
        {
            if (autorizacion.PoseeElPermiso(usuario, Permiso.TramiteAlta) && autorizacion.PoseeElPermiso(usuario, Permiso.ExpedienteModificacion))
            {
                tr = new Tramite(request.expedienteId, EtiquetaTramite.Parse<EtiquetaTramite>(request.etiqueta), request.contenido, usuario);
                tramites.Agregar(tr);
            }
            else throw new AutorizacionException("el usuario no tiene autorizacion");
        }
        else throw new EntidadNoEncontradaException("No se encontro la entidad");
        actualizar.ActualizacionEstadoExpediente(request.expedienteId, usuario);
        uow.GuardarCambios();
        return new AgregarTramiteResponse(new(tr.Id,
                                            tr.ExpedienteId,
                                            tr.Etiqueta,
                                            tr.Contenido.ToString(),
                                            tr.FechaCreacion,
                                            tr.FechaUltimaModificacion,
                                            tr.UsuarioUltimoCambio));
    }
}