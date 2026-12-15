using Microsoft.AspNetCore.Diagnostics;
using SistemaCuentas.Api.Dominio.Excepciones;

namespace SistemaCuentas.Api.Configuracion;

public class ManejadorExcepcionesDominio(IProblemDetailsService problemDetails) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext http, Exception exception, CancellationToken ct)
    {
        if (exception is not ExcepcionDominio)
            return false;

        var (estado, titulo) = exception switch
        {
            CuentaNoEncontradaException => (StatusCodes.Status404NotFound, "Cuenta no encontrada"),
            OperacionNoPermitidaException => (StatusCodes.Status422UnprocessableEntity, "Operación no permitida"),
            _ => (StatusCodes.Status400BadRequest, "Solicitud inválida")
        };

        http.Response.StatusCode = estado;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = http,
            ProblemDetails = { Status = estado, Title = titulo, Detail = exception.Message }
        });
    }
}
