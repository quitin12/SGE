using SGE.Dominio;
using SGE.Aplicacion;
namespace SGE.Infraestructura;

public class UnidadDeTrabajo : IUnidadDeTrabajo
{
    private readonly SgeContext _context;

    public UnidadDeTrabajo(SgeContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }
    public void GuardarCambios()
    {
        _context.SaveChanges();
    }
}