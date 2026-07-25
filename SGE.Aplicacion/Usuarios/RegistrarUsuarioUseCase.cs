using SGE.Dominio;
namespace SGE.Aplicacion;

public class RegistrarUsuarioUseCase(IUsuarioRepository _UsuarioRepository,IHashService Hash,IUnidadDeTrabajo uow)
{
    public RegistrarUsuarioResponse Ejecutar(RegistrarUsuarioRequest request)
    {
        Usuario usuario = new Usuario(request.Nombre, request.Correo, request.Contraseña);

        if (_UsuarioRepository.ObtenerPorEmail(usuario.CorreoElectronico) == null)
        {
            usuario.SetContraseña(Hash.Cifrar(usuario.ContraseñaHash.Valor));
            _UsuarioRepository.Agregar(usuario);
        }
        else throw new EmailExistenteException("el email le pertenece a otro usuario");
        uow.GuardarCambios();
        return new RegistrarUsuarioResponse(true);
    }
}