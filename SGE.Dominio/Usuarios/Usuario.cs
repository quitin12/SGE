namespace SGE.Dominio;

public class Usuario: Entidad
{
    public ValorNombre Nombre { get; private set; } = null!;
    public ValorEmail CorreoElectronico { get; private set; } = null!;
    public ValorContraseña ContraseñaHash { get; private set; } = null!;
    public bool EsAdministrador { get; private set; } 
    public List<Permiso> ListaDePermisos { get; private set; } = null!;

    public Usuario(string nombre, string correo, string contraseña, bool admin, List<Permiso> lista)
    {
        Nombre = new ValorNombre(nombre);
        CorreoElectronico = new ValorEmail(correo);
        ContraseñaHash = new ValorContraseña(contraseña);
        EsAdministrador = admin;
        if (admin) ListaDePermisos = Enum.GetValues<Permiso>().ToList();
        else ListaDePermisos = lista;
    }
    public Usuario(string nombre, string correo, string contraseña, bool admin = false) : this(nombre, correo, contraseña, admin, new List<Permiso>()) { }
    public void AsignarPermiso(Permiso permiso)
    {
        if (!ListaDePermisos.Contains(permiso)) ListaDePermisos.Add(permiso);
        if (permiso == Permiso.ExpedienteBaja) this.AsignarPermiso(Permiso.TramiteBaja);
    }

    public void RemoverPermiso(Permiso permiso)
    {
        if (ListaDePermisos.Remove(permiso)) if (permiso == Permiso.TramiteBaja) this.RemoverPermiso(Permiso.ExpedienteBaja);
    }

    public void SetContraseña(string contraseña)
    {
        ContraseñaHash = new ValorContraseña(contraseña);
    }
    public void CambiarEmail(string mail)
    {
        CorreoElectronico = new ValorEmail(mail);
    }
    public void CambiarNombre(string nom)
    {
        Nombre = new ValorNombre(nom);
    }
    protected Usuario(){}

}