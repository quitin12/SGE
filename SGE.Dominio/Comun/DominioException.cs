namespace SGE.Dominio;
public class DominioException : Exception
{
    public DominioException() { }
    public DominioException(string message) : base(message) { }
    public DominioException(string message, Exception inner) : base(message, inner) { }
}