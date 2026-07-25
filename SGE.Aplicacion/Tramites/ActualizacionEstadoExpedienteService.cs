using SGE.Dominio;
namespace SGE.Aplicacion;

public class ActualizacionEstadoExpedienteService(ITramiteRepository _tramiteRepository, IExpedienteRepository _expedienteRepository)
{
    public void ActualizacionEstadoExpediente(Guid idExpediente, Guid idUsuario)
    {
        Expediente? exp = _expedienteRepository.ObtenerPorId(idExpediente);
        IEnumerable<Tramite> tr = _tramiteRepository.ObtenerPorExpedienteId(idExpediente);
        DateTime max = DateTime.MinValue;
        Tramite? trMAx = null;
        foreach (Tramite item in tr)
        {
            if (item.FechaCreacion > max)
            {
                max = item.FechaCreacion;
                trMAx = item;
            }
        }
        EtiquetaTramite? etiqueta = null;
        if (trMAx != null) etiqueta = trMAx.Etiqueta;
        exp!.ActualizarEstado(etiqueta, idUsuario);
    }
}
