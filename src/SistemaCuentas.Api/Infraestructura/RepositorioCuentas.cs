using Microsoft.EntityFrameworkCore;
using SistemaCuentas.Api.Aplicacion.Dtos;
using SistemaCuentas.Api.Aplicacion.Interfaces;
using SistemaCuentas.Api.Dominio.Entidades;
using SistemaCuentas.Api.Dominio.Excepciones;

namespace SistemaCuentas.Api.Infraestructura;

public class RepositorioCuentas(ContextoCuentas contexto) : IRepositorioCuentas
{
    public async Task<IReadOnlyList<CuentaDto>> ListarAsync(CancellationToken ct) =>
        await contexto.Cuentas
            .OrderBy(c => c.NumeroCuenta)
            .Select(c => new CuentaDto(c.Id, c.NumeroCuenta, c.Cliente.Nombre, c.Moneda, c.Balance, c.Activa))
            .ToListAsync(ct);

    public async Task<PaginaTransaccionesDto?> ListarTransaccionesAsync(
        string numeroCuenta, int pagina, int tamano, CancellationToken ct)
    {
        var cuenta = await contexto.Cuentas
            .Where(c => c.NumeroCuenta == numeroCuenta)
            .Select(c => new { c.Id, c.NumeroCuenta })
            .SingleOrDefaultAsync(ct);

        if (cuenta is null)
            return null;

        var consulta = contexto.Transacciones.Where(t => t.CuentaId == cuenta.Id);
        var total = await consulta.CountAsync(ct);
        var omitir = (int)Math.Min((long)(pagina - 1) * tamano, total);

        var transacciones = await consulta
            .OrderByDescending(t => t.Fecha)
            .ThenByDescending(t => t.Id)
            .Skip(omitir)
            .Take(tamano)
            .Select(t => new TransaccionDto(
                t.Id, t.Fecha, t.Tipo, t.Descripcion, t.Monto, t.BalanceResultante, t.TransferenciaId))
            .ToListAsync(ct);

        return new PaginaTransaccionesDto(cuenta.NumeroCuenta, pagina, tamano, total, transacciones);
    }

    public async Task<(Cuenta Origen, Cuenta Destino)> ObtenerConBloqueoAsync(
        string numeroOrigen, string numeroDestino, CancellationToken ct)
    {
        // El orden fijo evita interbloqueos entre transferencias cruzadas.
        if (string.CompareOrdinal(numeroOrigen, numeroDestino) <= 0)
        {
            var origen = await BloquearAsync(numeroOrigen, ct);
            return (origen, await BloquearAsync(numeroDestino, ct));
        }

        var destino = await BloquearAsync(numeroDestino, ct);
        return (await BloquearAsync(numeroOrigen, ct), destino);
    }

    private async Task<Cuenta> BloquearAsync(string numeroCuenta, CancellationToken ct) =>
        await contexto.Cuentas
            .FromSql($"SELECT * FROM dbo.Cuentas WITH (UPDLOCK, ROWLOCK)")
            .SingleOrDefaultAsync(c => c.NumeroCuenta == numeroCuenta, ct)
        ?? throw new CuentaNoEncontradaException(numeroCuenta);
}
