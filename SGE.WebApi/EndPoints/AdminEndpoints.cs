using SGE.Aplicacion;
using SGE.Infraestructura;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
namespace SGE.WebApi;

public static class AdminEndpoints
{
    public static void MapAdminEndpoints(this IEndpointRouteBuilder app)
    {
        var adminApi = app.MapGroup("/admin").WithTags("operaciones de administrador").RequireAuthorization();

        adminApi.MapGet("/ListarUsuarios", (ListarUsuariosUseCase useCase, ClaimsPrincipal user) =>
        {
            var userIdString = user.FindFirst("ID")?.Value;
            var idUsuario = Guid.Parse(userIdString!);
            var response = useCase.Ejecutar(new ListarUsuariosRequest(), idUsuario);
            return Results.Ok(response);
        });

        adminApi.MapDelete("/EliminarUsuario", (EliminarUsuarioUseCase useCase, [FromBody] EliminarUsuarioRequest request, ClaimsPrincipal user) =>
        {
            var userIdString = user.FindFirst("ID")?.Value;
            var idUsuario = Guid.Parse(userIdString!);
            var response = useCase.Ejecutar(request, idUsuario);
            return Results.Ok(response);
        });

        adminApi.MapPut("/ModificarPermisos", (ModificarPermisoUsuarioUseCase useCase, [FromBody] ModificarPermisoUsuarioRequest request, ClaimsPrincipal user) =>
        {
            var userIdString = user.FindFirst("ID")?.Value;
            var idUsuario = Guid.Parse(userIdString!);
            var response = useCase.Ejecutar(request, idUsuario);
            return Results.Ok(response);
        });
    }
}