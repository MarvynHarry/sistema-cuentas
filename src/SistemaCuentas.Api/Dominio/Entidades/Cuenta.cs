using SistemaCuentas.Api.Dominio.Excepciones;

namespace SistemaCuentas.Api.Dominio.Entidades;

public class Cuenta
{
    public int Id { get; private set; }
    public required string NumeroCuenta { get; init; }
    public int ClienteId { get; private set; }
    public Cliente Cliente { get; init; } = null!;
    public required string Moneda { get; init; }
    public decimal Balance { get; private set; }
    public bool Activa { get; init; } = true;

    public Transaccion Acreditar(decimal monto, string descripcion, DateTimeOffset fecha)
    {
        ValidarMovimiento(monto);
        Balance += monto;
        return new Transaccion(this, TipoTransaccion.Credito, monto, descripcion, fecha);
    }

    public Transaccion Debitar(decimal monto, string descripcion, DateTimeOffset fecha)
    {
        ValidarMovimiento(monto);

        if (Balance < monto)
            throw new OperacionNoPermitidaException("La cuenta de origen no tiene balance suficiente.");

        Balance -= monto;
        return new Transaccion(this, TipoTransaccion.Debito, monto, descripcion, fecha);
    }

    private void ValidarMovimiento(decimal monto)
    {
        if (monto <= 0)
            throw new DatosInvalidosException("El monto debe ser mayor que cero.");

        if (decimal.Round(monto, 2) != monto)
            throw new DatosInvalidosException("El monto admite como máximo dos decimales.");

        if (!Activa)
            throw new OperacionNoPermitidaException($"La cuenta {NumeroCuenta} está inactiva.");
    }
}
