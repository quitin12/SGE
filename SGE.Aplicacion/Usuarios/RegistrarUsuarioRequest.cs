using SGE.Dominio;
namespace SGE.Aplicacion;

public record RegistrarUsuarioRequest(string Nombre, string Correo, string Contraseña);