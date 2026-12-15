namespace SistemaCuentas.Api.Aplicacion.Dtos;

public record SolicitudTransferenciaDto(
    string? CuentaOrigen,
    string? CuentaDestino,
    decimal Monto,
    string? Descripcion);
