namespace SistemaCuentas.Api.Dominio.Entidades;

public class Transaccion
{
    private Transaccion() { } // Requerido por EF Core

    internal Transaccion(Cuenta cuenta, TipoTransaccion tipo, decimal monto, string descripcion, DateTimeOffset fecha)
    {
        Cuenta = cuenta;
        Tipo = tipo;
        Monto = monto;
        Descripcion = descripcion;
        Fecha = fecha;
        BalanceResultante = cuenta.Balance;
    }

    public int Id { get; private set; }
    public int CuentaId { get; private set; }
    public Cuenta Cuenta { get; private set; } = null!;
    public int? TransferenciaId { get; private set; }
    public DateTimeOffset Fecha { get; private set; }
    public TipoTransaccion Tipo { get; private set; }
    public string Descripcion { get; private set; } = null!;
    public decimal Monto { get; private set; }
    public decimal BalanceResultante { get; private set; }
}
