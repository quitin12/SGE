using SGE.Dominio;
namespace SGE.Aplicacion;

public class EliminarUsuarioUseCase(IUsuarioRepository repo, IAutorizacionService autorizacion, IUnidadDeTrabajo uow)
{
    public EliminarUsuarioResponse Ejecutar(EliminarUsuarioRequest request, Guid idUsuario)
    {
        if (autorizacion.EsAdmin(idUsuario))
        {
            repo.Eliminar(request.Id);
        }
        else throw new AutorizacionException("el usuario no posee el permiso para realizar esta operacion");
        uow.GuardarCambios();
        return new EliminarUsuarioResponse();
    }
}