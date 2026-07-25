using SGE.Dominio;
namespace SGE.Aplicacion;

public interface IUsuarioRepository : IRepository<Usuario>
{
    public Usuario? ObtenerPorEmail(ValorEmail email);
}