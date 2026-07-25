namespace SGE.Dominio;

public record ValorEmail
{
    public string Valor { get; init; } = "";
    public ValorEmail(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor)) throw new DominioException("el email es nulo o esta vacio");
        else
        {
            if (EmailValido(valor)) Valor = valor;
            else throw new DominioException("el email no tiene el formato correcto");
        }
    }
    private static bool EmailValido(string email)
    {

        return email.Contains('@') && email.Contains(".com");
    }

    protected ValorEmail(){} 
}