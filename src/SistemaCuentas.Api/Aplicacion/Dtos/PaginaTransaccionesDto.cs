namespace SistemaCuentas.Api.Aplicacion.Dtos;

public record PaginaTransaccionesDto(
    string NumeroCuenta,
    int Pagina,
    int Tamano,
    int Total,
    IReadOnlyList<TransaccionDto> Transacciones);
