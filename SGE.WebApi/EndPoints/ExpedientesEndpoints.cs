using SGE.Aplicacion;
using SGE.Infraestructura;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
namespace SGE.WebApi;

public static class ExpedientesEndpoints
{
    public static void MapExpedientesEndpoints(this IEndpointRouteBuilder app)
    {
        var expedientesApi = app.MapGroup("/expedientes").WithTags("gestion de Expedientes").RequireAuthorization();

        expedientesApi.MapGet("/listarExpedientes", (ListarExpedientesUseCase useCase, ClaimsPrincipal user) =>
        {
            var request = new ListarExpedientesRequest();
            var response = useCase.Ejecutar(request);
            return Results.Ok(response);
        });

        expedientesApi.MapPost("/AgregarExpediente", (AgregarExpedienteUseCase useCase, AgregarExpedienteRequest request, ClaimsPrincipal user) =>
        {
            var userIdString = user.FindFirst("ID")?.Value;
            var idUsuario = Guid.Parse(userIdString!);
            var response = useCase.ejecutar(request, idUsuario);
            return Results.Ok(response);
        });

        expedientesApi.MapDelete("/EliminarExpediente", (BajaExpedienteUseCase useCase, [FromBody] BajaExpedienteRequest request, ClaimsPrincipal user) =>
        {
            var userIdString = user.FindFirst("ID")?.Value;
            var idUsuario = Guid.Parse(userIdString!);
            var response = useCase.ejecutar(request, idUsuario);
            return Results.Ok(response);
        });

        expedientesApi.MapPatch("/ModificarCaratula", (ModificarCaratulaExpedienteUseCase useCase, [FromBody] ModificarCaratulaExpedienteRequest request, ClaimsPrincipal user) =>
        {
            var userIdString = user.FindFirst("ID")?.Value;
            var idUsuario = Guid.Parse(userIdString!);
            var response = useCase.ejecutar(request, idUsuario);
            return Results.Ok(response);
        });

        expedientesApi.MapPatch("/CambiarEstado", (CambiarEstadoExpedienteUseCase useCase, [FromBody] CambiarEstadoExpedienteRequest request, ClaimsPrincipal user) =>
        {
            var userIdString = user.FindFirst("ID")?.Value;
            var idUsuario = Guid.Parse(userIdString!);
            var response = useCase.ejecutar(request, idUsuario);
            return Results.Ok(response);
        });

        expedientesApi.MapGet("/ObtenerPorId/{id}/", (ObtenerExpedientePorIdUseCase useCase, Guid id, ClaimsPrincipal user) =>
        {
            var request = new ObtenerExpedientePorIdRequest(id);
            var response = useCase.Ejecutar(request);
            return Results.Ok(response);
        });
    }
}