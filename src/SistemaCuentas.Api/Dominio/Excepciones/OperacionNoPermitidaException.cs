namespace SistemaCuentas.Api.Dominio.Excepciones;

public class OperacionNoPermitidaException(string mensaje) : ExcepcionDominio(mensaje);
