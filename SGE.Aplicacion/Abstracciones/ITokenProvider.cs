using SGE.Dominio;
namespace SGE.Aplicacion;

public interface ITokenProvider
{
    string GenerarToken(Usuario usuario);
}