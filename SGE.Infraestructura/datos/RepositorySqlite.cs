
using Microsoft.EntityFrameworkCore;
using SGE.Dominio;
using SGE.Aplicacion;
namespace SGE.Infraestructura;

public class RepositorySqlite
{
  public static void Inicializar(SgeContext context)
  {
    if (context.Database.EnsureCreated())
    {
      Console.WriteLine("Se creó base de datos");

      var connection = context.Database.GetDbConnection();
      connection.Open();
      using (var command = connection.CreateCommand())
      {
        command.CommandText = "PRAGMA journal_mode=DELETE;";
        command.ExecuteNonQuery();
      }
      IHashService hash = new HashService();
      var admin = new Usuario("Admin", "admin@sge.com", hash.Cifrar("admin123"), true);
      var usuario1 = new Usuario("usuario1", "usuario1@sge.com", hash.Cifrar("us1123"));
      var usuario2 = new Usuario("usuario2", "usuario2@sge.com", hash.Cifrar("us2123"), false, new List<Permiso> { Permiso.TramiteModificacion, Permiso.ExpedienteModificacion, Permiso.ExpedienteAlta });
      context.Usuarios.Add(admin);
      context.Usuarios.Add(usuario1);
      context.Usuarios.Add(usuario2);
      context.SaveChanges();
    }
  }
}