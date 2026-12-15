namespace SistemaCuentas.Api.Dominio.Excepciones;

public class CuentaNoEncontradaException(string numeroCuenta)
    : ExcepcionDominio($"No existe la cuenta {numeroCuenta}.");
