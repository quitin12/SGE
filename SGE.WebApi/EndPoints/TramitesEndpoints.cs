using SGE.Aplicacion;
using SGE.Infraestructura;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
namespace SGE.WebApi;

public static class TramitesEndpoints
{
    public static void MapTramitesEndpoints(this IEndpointRouteBuilder app)
    {
        var tramitesApi = app.MapGroup("/tramites").WithTags("gestion de tramites").RequireAuthorization();

        tramitesApi.MapPost("/AgregarTramite", (AgregarTramiteUseCase useCase, AgregarTramiteRequest request, ClaimsPrincipal user) =>
        {
            var userIdString = user.FindFirst("ID")?.Value;
            var idUsuario = Guid.Parse(userIdString!);
            var response = useCase.ejecutar(request, idUsuario);
            return Results.Ok(response);
        });

        tramitesApi.MapGet("/Lista/{id}", (ListarPorIdUseCase useCase, Guid id, ClaimsPrincipal user) =>
        {
            var request = new ListarPorIdRequest(id);
            var response = useCase.ejecutar(request);
            return Results.Ok(response);
        });

        tramitesApi.MapDelete("EliminarTramite", (BajaTramiteUseCase useCase, [FromBody] BajaTramiteRequest request, ClaimsPrincipal user) =>
        {
            var userIdString = user.FindFirst("ID")?.Value;
            var idUsuario = Guid.Parse(userIdString!);
            var response = useCase.ejecutar(request, idUsuario);
            return Results.Ok(response);
        });

        tramitesApi.MapPut("/ModificarTramite", (ModificarTramiteUseCase useCase, [FromBody] ModificarTramiteRequest request, ClaimsPrincipal user) =>
        {
            var userIdString = user.FindFirst("ID")?.Value;
            var idUsuario = Guid.Parse(userIdString!);
            var response = useCase.ejecutar(request, idUsuario);
            return Results.Ok(response);
        });
    }
}