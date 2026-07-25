using SGE.Dominio;
namespace SGE.Aplicacion;

public record ListarUsuariosResponse(IEnumerable<UsuarioDto> Usarios);