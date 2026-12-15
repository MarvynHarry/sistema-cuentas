using SistemaCuentas.Api.Dominio.Entidades;

namespace SistemaCuentas.Api.Aplicacion.Interfaces;

public interface IRepositorioTransferencias
{
    void Agregar(Transferencia transferencia);
}
