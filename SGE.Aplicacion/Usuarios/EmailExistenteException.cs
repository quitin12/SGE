using SGE.Dominio;

namespace SGE.Aplicacion;

[System.Serializable]
public class EmailExistenteException : DominioException
{
    public EmailExistenteException() { }
    public EmailExistenteException(string message) : base(message) { }
}