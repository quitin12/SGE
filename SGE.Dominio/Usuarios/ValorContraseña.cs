namespace SGE.Dominio;
public record ValorContraseña
{
    public string Valor { get; init; } = "";
    public ValorContraseña(string valor)
    {
        if (string.IsNullOrWhiteSpace(valor)) throw new DominioException("la contraseña es nula o esta vacia");
        else Valor = valor;
    }
    protected ValorContraseña() { }
}