namespace SistemaCuentas.Api.Aplicacion.Dtos;

public record TransferenciaDto(
    int Id,
    DateTimeOffset Fecha,
    string CuentaOrigen,
    string CuentaDestino,
    string Moneda,
    decimal Monto,
    string Descripcion,
    decimal BalanceOrigen);
