using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SGE.Dominio;
using SGE.Aplicacion;
using SGE.Infraestructura;
namespace SGE.WebApi;

public class ManejadorDeExcepcionesGlobales : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
    HttpContext httpContext, Exception exception, CancellationToken
    cancellationToken)
    {
        var problemDetails = new ProblemDetails { Instance = httpContext.Request.Path };
        if (exception is EmailExistenteException)
        {
            problemDetails.Title = "email no disponible";
            problemDetails.Status = StatusCodes.Status409Conflict;
            problemDetails.Detail = exception.Message;
        }
        else if (exception is DominioException)
        {
            problemDetails.Title = "Error de validación";
            problemDetails.Status = StatusCodes.Status400BadRequest;
            problemDetails.Detail = exception.Message;
        }
        else if (exception is EntidadNoEncontradaException)
        {
            problemDetails.Title = "Recurso no encontrado";
            problemDetails.Status = StatusCodes.Status404NotFound;
            problemDetails.Detail = exception.Message;
        }
        else if (exception is AutorizacionException)
        {
            problemDetails.Title = "Acceso denegado";
            problemDetails.Status = StatusCodes.Status403Forbidden;
            problemDetails.Detail = exception.Message;
        }
        else if (exception is RepositorioException)
        {
            problemDetails.Title = "recurso no encontrado";
            problemDetails.Status = StatusCodes.Status404NotFound;
            problemDetails.Detail = exception.Message;
        }
        else if (exception is CredencialesInvalidasExcepction)
        {
            problemDetails.Title = "credenciales invalidas";
            problemDetails.Status = StatusCodes.Status401Unauthorized;
            problemDetails.Detail = exception.Message;
        }
        else
        {
            problemDetails.Title = "Error interno del servidor";
            problemDetails.Status = StatusCodes.Status500InternalServerError;
            problemDetails.Detail = "Ha ocurrido un error inesperado.";
        }
        // Escribimos la respuesta final
        httpContext.Response.StatusCode = problemDetails.Status.Value;
        await httpContext.Response.WriteAsJsonAsync(problemDetails, cancellationToken);
        return true;
    }
}