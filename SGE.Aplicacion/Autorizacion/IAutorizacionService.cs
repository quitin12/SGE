using SGE.Dominio;
namespace SGE.Aplicacion;

public interface IAutorizacionService
{
    public bool PoseeElPermiso(Guid idUsuario, Permiso permisoRequerido);
    public bool EsAdmin(Guid idUsuario);
}