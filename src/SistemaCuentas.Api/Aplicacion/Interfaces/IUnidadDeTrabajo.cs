namespace SistemaCuentas.Api.Aplicacion.Interfaces;

public interface IUnidadDeTrabajo
{
    Task EjecutarEnTransaccionAsync(Func<Task> operacion, CancellationToken ct);
}
