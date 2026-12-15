using SistemaCuentas.Api.Aplicacion.Interfaces;
using SistemaCuentas.Api.Dominio.Entidades;

namespace SistemaCuentas.Api.Infraestructura;

public class RepositorioTransferencias(ContextoCuentas contexto) : IRepositorioTransferencias
{
    public void Agregar(Transferencia transferencia) => contexto.Transferencias.Add(transferencia);
}
