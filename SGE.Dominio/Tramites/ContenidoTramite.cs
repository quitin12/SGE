namespace SGE.Dominio;

public record ContenidoTramite
{
    public string value { get; init; } = "";

    public ContenidoTramite(string valor)
    {
        if (!valor.IsWhiteSpace())
        {
            if (valor.Contains('|')) throw new DominioException("el contenido no puede contener el carácter '|'");
            else value = valor;
        }
        else throw new DominioException("El contenido del tramite esta vacio ");
    }
    public override string ToString()
    {
        return value;
    }

    protected ContenidoTramite(){}
}