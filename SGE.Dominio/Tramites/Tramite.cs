using System.Data.Common;
namespace SGE.Dominio;

public class Tramite : Entidad
{
    public Guid ExpedienteId { get; private set; }
    public EtiquetaTramite Etiqueta { get; private set; }
    public ContenidoTramite Contenido { get; private set; } = null!;
    public DateTime FechaCreacion { get; private set; } 
    public DateTime FechaUltimaModificacion { get; private set; }
    public Guid UsuarioUltimoCambio { get; private set; }

    private Tramite(Guid expedienteId, EtiquetaTramite etiqueta, string contenido, DateTime fechaCreacion, DateTime fechaUltimaModificacion, Guid usuarioUltimoCambio)
    {
        ExpedienteId = expedienteId;
        Etiqueta = etiqueta;
        Contenido = new ContenidoTramite(contenido);
        FechaCreacion = fechaCreacion;
        if (fechaUltimaModificacion >= FechaCreacion) FechaUltimaModificacion = fechaUltimaModificacion;
        else throw new DominioException("La fecha de modificacion no es correcta");
        UsuarioUltimoCambio = usuarioUltimoCambio;
    }
    public Tramite(Guid expedienteId, EtiquetaTramite etiqueta, string contenido, Guid usuarioUltimoCambio) : this(expedienteId, etiqueta, contenido, DateTime.Now, DateTime.Now, usuarioUltimoCambio) { }
    public override string ToString()
    {
        return ($"{Id}|{ExpedienteId}|{Etiqueta}|{Contenido}|{FechaCreacion}|{FechaUltimaModificacion}|{UsuarioUltimoCambio}");
    }

    public void ActualizarFecha()
    {
        FechaUltimaModificacion = DateTime.Now;
    }
    public void Modificar(EtiquetaTramite etiqueta, ContenidoTramite contenido, Guid usuarioId)
    {
        Etiqueta = etiqueta;
        Contenido = contenido;
        UsuarioUltimoCambio = usuarioId;
    }
    protected Tramite() { }
}