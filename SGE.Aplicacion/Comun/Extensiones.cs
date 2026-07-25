using Microsoft.Extensions.DependencyInjection;
namespace SGE.Aplicacion;

public static class Extensiones
{
    public static IServiceCollection AddAplicacion(this IServiceCollection servicios)
    {
        servicios.AddScoped<AgregarExpedienteUseCase>();
        servicios.AddScoped<BajaExpedienteUseCase>();
        servicios.AddScoped<CambiarEstadoExpedienteUseCase>();
        servicios.AddScoped<ListarExpedientesUseCase>();
        servicios.AddScoped<ModificarCaratulaExpedienteUseCase>();
        servicios.AddScoped<ActualizacionEstadoExpedienteService>();
        servicios.AddScoped<AgregarTramiteUseCase>();
        servicios.AddScoped<BajaTramiteUseCase>();
        servicios.AddScoped<ListarPorIdUseCase>();
        servicios.AddScoped<ModificarTramiteUseCase>();
        servicios.AddScoped<RegistrarUsuarioUseCase>();
        servicios.AddScoped<ListarUsuariosUseCase>();
        servicios.AddScoped<EliminarUsuarioUseCase>();
        servicios.AddScoped<ModificarPermisoUsuarioUseCase>();
        servicios.AddScoped<ModificarMisDatosUseCase>();
        servicios.AddScoped<LoginUseCase>();
        servicios.AddScoped<ObtenerExpedientePorIdUseCase>();
        return servicios;
    }
}