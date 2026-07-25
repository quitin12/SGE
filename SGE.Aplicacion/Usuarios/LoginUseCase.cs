using Microsoft.VisualBasic;
using SGE.Dominio;
namespace SGE.Aplicacion;

public class LoginUseCase(IUsuarioRepository _repo, ITokenProvider tokenProvider, IHashService Hash)
{
    public LoginResponse Ejecutar(LoginRequest request)
    {
        string token = "";
        Usuario? usuario = _repo.ObtenerPorEmail(new ValorEmail(request.Email));
        if (usuario != null)
        {
            if (usuario.ContraseñaHash.Valor == Hash.Cifrar(request.Contraseña))
            {
                token = tokenProvider.GenerarToken(usuario);
            }
            else throw new CredencialesInvalidasExcepction("Email o contraseña incorrectos.");
        }
        else throw new CredencialesInvalidasExcepction("Email o contraseña incorrectos.");
        return new LoginResponse(token);
    }
}