using Microsoft.AspNetCore.Mvc;
using SistemaCuentas.Api.Aplicacion.Dtos;
using SistemaCuentas.Api.Aplicacion.Interfaces;

namespace SistemaCuentas.Api.Controllers;

[ApiController]
[Route("api/cuentas")]
[Tags("Cuentas")]
[Produces("application/json")]
public class CuentasController(IServicioCuentas servicio) : ControllerBase
{
    [HttpGet]
    [EndpointSummary("Consultar todas las cuentas")]
    public async Task<ActionResult<IReadOnlyList<CuentaDto>>> Listar(CancellationToken ct) =>
        Ok(await servicio.ListarAsync(ct));

    [HttpGet("{numeroCuenta}/transacciones")]
    [EndpointSummary("Consultar las transacciones de una cuenta")]
    [EndpointDescription("Ordenadas de la más reciente a la más antigua. Cuenta de prueba: 1000000001.")]
    [ProducesResponseType<PaginaTransaccionesDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PaginaTransaccionesDto>> ListarTransacciones(
        string numeroCuenta, CancellationToken ct, int pagina = 1, int tamano = 20) =>
        Ok(await servicio.ListarTransaccionesAsync(numeroCuenta, pagina, tamano, ct));
}
