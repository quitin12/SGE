using SGE.Dominio;
namespace SGE.Aplicacion;

public record ModificarPermisoUsuarioRequest(Guid IdUsuario, List<Permiso> AgregarPermisos, List<Permiso> RemoverPermisos);