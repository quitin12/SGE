namespace SGE.Dominio;

public class Expediente : Entidad
{
    public ValorCaratula Caratula { get; private set; } = null!;
    public DateTime FechaCreacion { get; private set; }
    public DateTime FechaUltimaModificacion { get; private set; }
    public Guid UsuarioUltimoCambio { get; private set; }
    public EstadoExpediente Estado { get; private set; }

    private Expediente(string caratula, DateTime fechaCreacion, DateTime fechaUltimaModificacion, Guid usuarioUltimoCambio, EstadoExpediente estado)
    {
        Caratula = new ValorCaratula(caratula);
        FechaCreacion = fechaCreacion;
        if (fechaCreacion <= fechaUltimaModificacion)
        {
            FechaUltimaModificacion = fechaUltimaModificacion;
        }
        else throw new DominioException("la fecha de la ultima modificacion es antes que la de creacion");
        UsuarioUltimoCambio = usuarioUltimoCambio;
        Estado = estado;
    }

    public Expediente(string caratula, Guid usuarioUltimoCambio) : this(caratula, DateTime.Now, DateTime.Now, usuarioUltimoCambio, EstadoExpediente.RecienIniciado) { }

    public void ModificarCaratula(string nuevaCaratula, Guid idUsuario)
    {
        Caratula = new ValorCaratula(nuevaCaratula);
        UsuarioUltimoCambio = idUsuario;
    }

    public bool ActualizarEstado(EtiquetaTramite? ultimaEtiqueta, Guid idUsuario)
    {
        bool cambio = false;
        switch (ultimaEtiqueta)
        {
            case EtiquetaTramite.Resolucion:
                {
                    Estado = EstadoExpediente.ConResolucion;
                    cambio = true;
                    break;
                }
            case EtiquetaTramite.PaseAEstudio:
                {
                    Estado = EstadoExpediente.ParaResolver;
                    cambio = true;
                    break;
                }
            case EtiquetaTramite.PaseAlArchivo:
                {
                    Estado = EstadoExpediente.Finalizado;
                    cambio = true;
                    break;
                }
            case null:
                {
                    Estado = EstadoExpediente.RecienIniciado;
                    cambio = true;
                    break;
                }
        }
        if (cambio) UsuarioUltimoCambio = idUsuario;

        return cambio;
    }

    public void CambiarEstado(EstadoExpediente nuevoEstado, Guid idUsuario)
    {
        Estado = nuevoEstado;
        UsuarioUltimoCambio = idUsuario;
    }

    public override string ToString()
    {
        return ($"{Id}|{Caratula.ToString()}|{FechaCreacion}|{FechaUltimaModificacion}|{UsuarioUltimoCambio}|{Estado}");
    }

    public void ActualizarFecha()
    {
        FechaUltimaModificacion = DateTime.Now;
    }
    protected Expediente() { }
}