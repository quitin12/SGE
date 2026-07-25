using SGE.Dominio;
namespace SGE.Aplicacion;

public class ModificarMisDatosUseCase(IUsuarioRepository repo, IHashService Hash, IUnidadDeTrabajo uow)
{
    public ModificarMisDatosResponse Ejecutar(ModificarMisDatosRequest request, Guid idUsuario)
    {
        Usuario? usuario = repo.ObtenerPorId(idUsuario);
        if (usuario != null)
        {
            new ValorContraseña(request.Contraseña);
            usuario.SetContraseña(Hash.Cifrar(request.Contraseña));
            usuario.CambiarEmail(request.Email);
            usuario.CambiarNombre(request.Nombre);
        }
        else throw new EntidadNoEncontradaException("el id de usuario no existe");
        uow.GuardarCambios();
        return new ModificarMisDatosResponse();
    }
}