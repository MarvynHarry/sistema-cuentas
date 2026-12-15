using SistemaCuentas.Api.Dominio.Excepciones;

namespace SistemaCuentas.Api.Dominio.Entidades;

public class Transferencia
{
    public const int LongitudMaximaDescripcion = 200;
    private const string DescripcionPorDefecto = "Transferencia entre cuentas";

    private readonly List<Transaccion> _transacciones = [];

    private Transferencia() { } // Requerido por EF Core

    public int Id { get; private set; }
    public int CuentaOrigenId { get; private set; }
    public Cuenta CuentaOrigen { get; private set; } = null!;
    public int CuentaDestinoId { get; private set; }
    public Cuenta CuentaDestino { get; private set; } = null!;
    public decimal Monto { get; private set; }
    public string Descripcion { get; private set; } = null!;
    public DateTimeOffset Fecha { get; private set; }
    public IReadOnlyCollection<Transaccion> Transacciones => _transacciones;

    public static Transferencia Realizar(
        Cuenta origen, Cuenta destino, decimal monto, string? descripcion, DateTimeOffset fecha)
    {
        if (ReferenceEquals(origen, destino))
            throw new DatosInvalidosException("La cuenta de origen y la de destino deben ser distintas.");

        if (origen.Moneda != destino.Moneda)
            throw new OperacionNoPermitidaException("Las cuentas deben tener la misma moneda.");

        descripcion = string.IsNullOrWhiteSpace(descripcion) ? DescripcionPorDefecto : descripcion.Trim();
        if (descripcion.Length > LongitudMaximaDescripcion)
            throw new DatosInvalidosException(
                $"La descripción admite como máximo {LongitudMaximaDescripcion} caracteres.");

        var transferencia = new Transferencia
        {
            CuentaOrigen = origen,
            CuentaDestino = destino,
            Monto = monto,
            Descripcion = descripcion,
            Fecha = fecha
        };
        transferencia._transacciones.Add(origen.Debitar(monto, descripcion, fecha));
        transferencia._transacciones.Add(destino.Acreditar(monto, descripcion, fecha));
        return transferencia;
    }
}
