using SistemaCuentas.Api.Aplicacion.Dtos;
using SistemaCuentas.Api.Dominio.Entidades;

namespace SistemaCuentas.Api.Aplicacion.Interfaces;

public interface IRepositorioCuentas
{
    Task<IReadOnlyList<CuentaDto>> ListarAsync(CancellationToken ct);

    Task<PaginaTransaccionesDto?> ListarTransaccionesAsync(
        string numeroCuenta, int pagina, int tamano, CancellationToken ct);

    Task<(Cuenta Origen, Cuenta Destino)> ObtenerConBloqueoAsync(
        string numeroOrigen, string numeroDestino, CancellationToken ct);
}
