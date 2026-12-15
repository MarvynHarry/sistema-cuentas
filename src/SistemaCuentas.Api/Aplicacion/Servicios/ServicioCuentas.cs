using SistemaCuentas.Api.Aplicacion.Dtos;
using SistemaCuentas.Api.Aplicacion.Interfaces;
using SistemaCuentas.Api.Dominio.Excepciones;

namespace SistemaCuentas.Api.Aplicacion.Servicios;

public class ServicioCuentas(IRepositorioCuentas repositorio) : IServicioCuentas
{
    private const int TamanoMaximoPagina = 100;

    public Task<IReadOnlyList<CuentaDto>> ListarAsync(CancellationToken ct) =>
        repositorio.ListarAsync(ct);

    public async Task<PaginaTransaccionesDto> ListarTransaccionesAsync(
        string numeroCuenta, int pagina, int tamano, CancellationToken ct)
    {
        if (pagina < 1)
            throw new DatosInvalidosException("La página debe ser mayor o igual que 1.");

        if (tamano is < 1 or > TamanoMaximoPagina)
            throw new DatosInvalidosException($"El tamaño de página debe estar entre 1 y {TamanoMaximoPagina}.");

        return await repositorio.ListarTransaccionesAsync(numeroCuenta, pagina, tamano, ct)
            ?? throw new CuentaNoEncontradaException(numeroCuenta);
    }
}
