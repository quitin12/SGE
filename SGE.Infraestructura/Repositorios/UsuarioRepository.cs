using SGE.Dominio;
using SGE.Aplicacion;
namespace SGE.Infraestructura;
public class UsuarioRepository : Repository<Usuario>, IUsuarioRepository
{
    public UsuarioRepository(SgeContext c) : base(c) { }
    public Usuario? ObtenerPorEmail(ValorEmail email)
    {
        return _context.Set<Usuario>().FirstOrDefault(u => u.CorreoElectronico == email);
    }
}