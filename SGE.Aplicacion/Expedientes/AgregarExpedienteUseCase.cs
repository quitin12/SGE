using SGE.Dominio;
namespace SGE.Aplicacion;

public class AgregarExpedienteUseCase(IExpedienteRepository expediente, IAutorizacionService autorizacion, IUnidadDeTrabajo uow)
{
    public AgregarExpedienteResponse ejecutar(AgregarExpedienteRequest request, Guid usuario)
    {
        bool result = false;
        if (autorizacion.PoseeElPermiso(usuario, Permiso.ExpedienteAlta))
        {
            Expediente temp = new Expediente(request.caratula, usuario);
            expediente.Agregar(temp);
            result = true;
        }
        else { throw new AutorizacionException("No posee el permiso"); }
        uow.GuardarCambios();
        return new AgregarExpedienteResponse(result);
    }
}