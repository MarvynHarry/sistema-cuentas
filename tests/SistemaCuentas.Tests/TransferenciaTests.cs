using SistemaCuentas.Api.Dominio.Entidades;
using SistemaCuentas.Api.Dominio.Excepciones;

namespace SistemaCuentas.Tests;

public class TransferenciaTests
{
    private static readonly DateTimeOffset Fecha = new(2026, 12, 15, 10, 0, 0, TimeSpan.FromHours(-4));

    private static Cuenta CrearCuenta(string numero, decimal balance = 0, string moneda = "DOP")
    {
        var cuenta = new Cuenta { NumeroCuenta = numero, Moneda = moneda };
        if (balance > 0)
            cuenta.Acreditar(balance, "Depósito inicial", Fecha);
        return cuenta;
    }

    [Fact]
    public void Mueve_el_dinero_y_genera_un_debito_y_un_credito()
    {
        var origen = CrearCuenta("1", 100);
        var destino = CrearCuenta("2", 20);

        var transferencia = Transferencia.Realizar(origen, destino, 30.25m, " Almuerzo ", Fecha);

        Assert.Equal(69.75m, origen.Balance);
        Assert.Equal(50.25m, destino.Balance);
        Assert.Equal("Almuerzo", transferencia.Descripcion);
        Assert.Collection(transferencia.Transacciones,
            t => Assert.Equal((TipoTransaccion.Debito, origen, 69.75m), (t.Tipo, t.Cuenta, t.BalanceResultante)),
            t => Assert.Equal((TipoTransaccion.Credito, destino, 50.25m), (t.Tipo, t.Cuenta, t.BalanceResultante)));
    }

    [Fact]
    public void Permite_transferir_todo_el_balance()
    {
        var origen = CrearCuenta("1", 100);

        Transferencia.Realizar(origen, CrearCuenta("2"), 100, null, Fecha);

        Assert.Equal(0, origen.Balance);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-10)]
    [InlineData(10.001)]
    public void Rechaza_montos_invalidos(decimal monto)
    {
        var origen = CrearCuenta("1", 100);

        Assert.Throws<DatosInvalidosException>(
            () => Transferencia.Realizar(origen, CrearCuenta("2"), monto, null, Fecha));
        Assert.Equal(100, origen.Balance);
    }

    [Fact]
    public void Rechaza_balance_insuficiente()
    {
        var origen = CrearCuenta("1", 100);

        Assert.Throws<OperacionNoPermitidaException>(
            () => Transferencia.Realizar(origen, CrearCuenta("2"), 100.01m, null, Fecha));
        Assert.Equal(100, origen.Balance);
    }

    [Fact]
    public void Rechaza_monedas_distintas()
    {
        var pesos = CrearCuenta("1", 100);
        var dolares = CrearCuenta("2", moneda: "USD");

        Assert.Throws<OperacionNoPermitidaException>(
            () => Transferencia.Realizar(pesos, dolares, 10, null, Fecha));
    }

    [Fact]
    public void Rechaza_la_misma_cuenta()
    {
        var cuenta = CrearCuenta("1", 100);

        Assert.Throws<DatosInvalidosException>(
            () => Transferencia.Realizar(cuenta, cuenta, 10, null, Fecha));
    }
}
