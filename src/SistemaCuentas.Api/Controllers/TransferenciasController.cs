using Microsoft.AspNetCore.Mvc;
using SistemaCuentas.Api.Aplicacion.Dtos;
using SistemaCuentas.Api.Aplicacion.Interfaces;

namespace SistemaCuentas.Api.Controllers;

[ApiController]
[Route("api/transferencias")]
[Tags("Transferencias")]
[Produces("application/json")]
public class TransferenciasController(IServicioTransferencias servicio) : ControllerBase
{
    [HttpPost]
    [EndpointSummary("Transferir dinero entre dos cuentas")]
    [EndpointDescription("Ambas cuentas deben estar activas y tener la misma moneda.")]
    [ProducesResponseType<TransferenciaDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<TransferenciaDto>> Transferir(
        SolicitudTransferenciaDto solicitud, CancellationToken ct) =>
        StatusCode(StatusCodes.Status201Created, await servicio.TransferirAsync(solicitud, ct));
}
