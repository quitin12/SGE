using SGE.Dominio;
namespace SGE.Aplicacion;

public record UsuarioDto(Guid id,
                            ValorNombre Nombre,
                            ValorEmail CorreoElectronico,
                            bool Admin,
                            IEnumerable<Permiso> Permisos);