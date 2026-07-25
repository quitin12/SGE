namespace SGE.Dominio;

public record ValorCaratula 
{
    public string Valor { get; init; } = ""; 

    public ValorCaratula(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor)) throw new DominioException("la caratula es nula o esta vacia");
        else
        {
            if (valor.Contains('|')) throw new DominioException("La carátula no puede contener el carácter '|'");
            else Valor = valor;
        }
    }

    public override string ToString()
    {
        return Valor;
    }

    protected ValorCaratula(){}
}