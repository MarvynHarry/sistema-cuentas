using SistemaCuentas.Api.Aplicacion.Dtos;

namespace SistemaCuentas.Api.Aplicacion.Interfaces;

public interface IServicioCuentas
{
    Task<IReadOnlyList<CuentaDto>> ListarAsync(CancellationToken ct);

    Task<PaginaTransaccionesDto> ListarTransaccionesAsync(
        string numeroCuenta, int pagina, int tamano, CancellationToken ct);
}
