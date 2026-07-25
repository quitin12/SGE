using SGE.Dominio;
namespace SGE.Aplicacion;

public class ModificarPermisoUsuarioUseCase(IUsuarioRepository repo, IAutorizacionService autorizacion, IUnidadDeTrabajo uow)
{
    public ModificarPermisoUsuarioResponse Ejecutar(ModificarPermisoUsuarioRequest request, Guid idUsuario)
    {
        if (autorizacion.EsAdmin(idUsuario))
        {
            Usuario? usuario = repo.ObtenerPorId(request.IdUsuario);
            if (usuario != null)
            {
                foreach (Permiso p in request.AgregarPermisos)
                {
                    usuario.AsignarPermiso(p);
                }
                foreach (Permiso p in request.RemoverPermisos)
                {
                    usuario.RemoverPermiso(p);
                }
            }
            else throw new EntidadNoEncontradaException("el usuario a modificar no existe");
        }
        else throw new AutorizacionException("no posee el permiso para esta operacion");
        uow.GuardarCambios();
        return new ModificarPermisoUsuarioResponse();
    }
}