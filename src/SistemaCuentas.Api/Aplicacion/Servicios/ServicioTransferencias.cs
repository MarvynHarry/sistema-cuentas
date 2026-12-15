using SistemaCuentas.Api.Aplicacion.Dtos;
using SistemaCuentas.Api.Aplicacion.Interfaces;
using SistemaCuentas.Api.Dominio.Entidades;
using SistemaCuentas.Api.Dominio.Excepciones;

namespace SistemaCuentas.Api.Aplicacion.Servicios;

public class ServicioTransferencias(
    IRepositorioCuentas cuentas,
    IRepositorioTransferencias transferencias,
    IUnidadDeTrabajo unidadDeTrabajo,
    TimeProvider reloj) : IServicioTransferencias
{
    public async Task<TransferenciaDto> TransferirAsync(SolicitudTransferenciaDto solicitud, CancellationToken ct)
    {
        var numeroOrigen = ValidarNumeroCuenta(solicitud.CuentaOrigen, "origen");
        var numeroDestino = ValidarNumeroCuenta(solicitud.CuentaDestino, "destino");
        Transferencia transferencia = null!;

        await unidadDeTrabajo.EjecutarEnTransaccionAsync(async () =>
        {
            var (origen, destino) = await cuentas.ObtenerConBloqueoAsync(numeroOrigen, numeroDestino, ct);

            transferencia = Transferencia.Realizar(
                origen, destino, solicitud.Monto, solicitud.Descripcion, reloj.GetLocalNow());

            transferencias.Agregar(transferencia);
        }, ct);

        return ConvertirADto(transferencia);
    }

    private static string ValidarNumeroCuenta(string? numeroCuenta, string nombre) =>
        string.IsNullOrWhiteSpace(numeroCuenta)
            ? throw new DatosInvalidosException($"Debe indicar la cuenta de {nombre}.")
            : numeroCuenta.Trim();

    private static TransferenciaDto ConvertirADto(Transferencia transferencia) => new(
        transferencia.Id,
        transferencia.Fecha,
        transferencia.CuentaOrigen.NumeroCuenta,
        transferencia.CuentaDestino.NumeroCuenta,
        transferencia.CuentaOrigen.Moneda,
        transferencia.Monto,
        transferencia.Descripcion,
        transferencia.CuentaOrigen.Balance);
}
