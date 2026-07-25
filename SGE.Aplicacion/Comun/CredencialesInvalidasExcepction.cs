using SGE.Dominio;
namespace SGE.Aplicacion;

public class CredencialesInvalidasExcepction : Exception
{
    public CredencialesInvalidasExcepction() { }
    public CredencialesInvalidasExcepction(string message) : base(message) { }
    public CredencialesInvalidasExcepction(string message, System.Exception inner) : base(message, inner) { }
}