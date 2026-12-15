using SistemaCuentas.Api.Aplicacion.Dtos;

namespace SistemaCuentas.Api.Aplicacion.Interfaces;

public interface IServicioTransferencias
{
    Task<TransferenciaDto> TransferirAsync(SolicitudTransferenciaDto solicitud, CancellationToken ct);
}
