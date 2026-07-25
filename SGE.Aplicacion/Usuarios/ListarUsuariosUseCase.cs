using SGE.Dominio;
namespace SGE.Aplicacion;

public class ListarUsuariosUseCase(IUsuarioRepository repo, IAutorizacionService autorizacion)
{
    public ListarUsuariosResponse Ejecutar(ListarUsuariosRequest request, Guid idUsuario)
    {
        if (autorizacion.EsAdmin(idUsuario))
            return new ListarUsuariosResponse(repo.ObtenerTodos().Select(u => new UsuarioDto(u.Id, u.Nombre, u.CorreoElectronico, u.EsAdministrador, u.ListaDePermisos)));
        else throw new AutorizacionException("no posee el permiso");
    }
}