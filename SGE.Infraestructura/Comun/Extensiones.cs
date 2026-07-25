using Microsoft.Extensions.DependencyInjection;
using SGE.Aplicacion;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
namespace SGE.Infraestructura;

public static class Extensiones
{
    public static IServiceCollection AddInfraestructura(this IServiceCollection servicios,
    IConfiguration configuration)

    {
        // A. Base de Datos. Extraemos la cadena de conexión del archivo appsettings.json
        var connectionString = configuration.GetConnectionString("ContextDb");
        servicios.AddDbContext<SgeContext>(opciones => opciones.UseSqlite(connectionString));
        // B. Seguridad (Autorización)
        servicios.AddScoped<IAutorizacionService, AutorizacionService>();
        // C. Patrón Unit of Work y Repositorios
        servicios.AddScoped<IUnidadDeTrabajo, UnidadDeTrabajo>();
        servicios.AddScoped<IExpedienteRepository, ExpedienteRepository>();
        servicios.AddScoped<ITramiteRepository, TramiteRepository>();
        servicios.AddScoped<IUsuarioRepository, UsuarioRepository>();
        servicios.AddScoped<IHashService, HashService>();
        servicios.AddScoped<IAutorizacionService, AutorizacionService>();
        return servicios;
    }
}