namespace SGE.Dominio;

public record ValorNombre
{
    public string Valor { get; init; } = ""; 
    public ValorNombre(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor)) throw new DominioException("el nombre es nulo o esta vacio");
        else Valor = valor;

    }

    protected ValorNombre(){}
}