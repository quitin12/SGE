using SGE.Aplicacion;
using SGE.Infraestructura;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;
namespace SGE.WebApi;

public static class UsuarioEndpoints
{
    public static void MapUsuarioEndpoints(this IEndpointRouteBuilder app)
    {
        var usuariosApi = app.MapGroup("/usuarios").WithTags("gestion de usuarios");

        usuariosApi.MapPost("/Login", (LoginRequest request, LoginUseCase useCase) =>
        {
            var response = useCase.Ejecutar(request);
            return Results.Ok(response);
        });

        usuariosApi.MapPut("/ModificarMisDatos", (ModificarMisDatosUseCase useCase, [FromBody] ModificarMisDatosRequest request, ClaimsPrincipal user) =>
        {
            var userIdString = user.FindFirst("ID")?.Value;
            var idUsuario = Guid.Parse(userIdString!);
            var response = useCase.Ejecutar(request, idUsuario);
            return Results.Ok(response);
        }).RequireAuthorization();

        usuariosApi.MapPost("/Registrarse", (RegistrarUsuarioUseCase useCase, RegistrarUsuarioRequest request) =>
        {
            var response = useCase.Ejecutar(request);
            return Results.Ok(response);
        });
    }
}
