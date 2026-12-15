namespace SistemaCuentas.Api.Aplicacion.Dtos;

public record CuentaDto(
    int Id,
    string NumeroCuenta,
    string NombreCliente,
    string Moneda,
    decimal Balance,
    bool Activa);
