using SGE.Dominio;
using SGE.Aplicacion;
namespace SGE.Infraestructura;

public class AutorizacionService(IUsuarioRepository _RepositorioUsuario) : IAutorizacionService
{
    public bool PoseeElPermiso(Guid idUsuario, Permiso permisoRequerido)
    {
        bool temp = false;
        Usuario? usuario = _RepositorioUsuario.ObtenerPorId(idUsuario);
        if (usuario != null)
        {
            temp = usuario.ListaDePermisos.Contains(permisoRequerido);
        }
        else throw new EntidadNoEncontradaException($"no existe un usuario con id {idUsuario}");
        return temp;
    }
    public bool EsAdmin(Guid IdUsuario)
    {
        Usuario? usuario = _RepositorioUsuario.ObtenerPorId(IdUsuario);
        if (usuario == null) throw new EntidadNoEncontradaException("no existe el id de usuario ingresado");
        return usuario.EsAdministrador;
    }
}