using SistemaCuentas.Api.Aplicacion.Interfaces;

namespace SistemaCuentas.Api.Infraestructura;

public class UnidadDeTrabajo(ContextoCuentas contexto) : IUnidadDeTrabajo
{
    public async Task EjecutarEnTransaccionAsync(Func<Task> operacion, CancellationToken ct)
    {
        await using var transaccion = await contexto.Database.BeginTransactionAsync(ct);
        await operacion();
        await contexto.SaveChangesAsync(ct);
        await transaccion.CommitAsync(ct);
    }
}
