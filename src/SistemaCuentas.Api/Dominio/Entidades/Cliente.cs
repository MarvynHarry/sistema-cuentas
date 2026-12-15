namespace SistemaCuentas.Api.Dominio.Entidades;

public class Cliente
{
    public int Id { get; private set; }
    public required string Documento { get; init; }
    public required string Nombre { get; init; }
}
