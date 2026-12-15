using Microsoft.EntityFrameworkCore;
using SistemaCuentas.Api.Dominio.Entidades;

namespace SistemaCuentas.Api.Infraestructura;

public class ContextoCuentas(DbContextOptions<ContextoCuentas> options) : DbContext(options)
{
    public DbSet<Cuenta> Cuentas => Set<Cuenta>();
    public DbSet<Transaccion> Transacciones => Set<Transaccion>();
    public DbSet<Transferencia> Transferencias => Set<Transferencia>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(e =>
        {
            e.ToTable("Clientes");
            e.Property(c => c.Documento).HasMaxLength(20).IsUnicode(false);
            e.Property(c => c.Nombre).HasMaxLength(150);
        });

        modelBuilder.Entity<Cuenta>(e =>
        {
            e.ToTable("Cuentas");
            e.Property(c => c.NumeroCuenta).HasMaxLength(20).IsUnicode(false);
            e.Property(c => c.Moneda).HasMaxLength(3).IsFixedLength().IsUnicode(false);
            e.Property(c => c.Balance).HasPrecision(18, 2);
            e.HasOne(c => c.Cliente).WithMany().HasForeignKey(c => c.ClienteId);
        });

        modelBuilder.Entity<Transferencia>(e =>
        {
            e.ToTable("Transferencias");
            e.Property(t => t.Monto).HasPrecision(18, 2);
            e.Property(t => t.Descripcion).HasMaxLength(Transferencia.LongitudMaximaDescripcion);
            e.Property(t => t.Fecha).HasPrecision(3);
            e.HasOne(t => t.CuentaOrigen).WithMany().HasForeignKey(t => t.CuentaOrigenId);
            e.HasOne(t => t.CuentaDestino).WithMany().HasForeignKey(t => t.CuentaDestinoId);
            e.HasMany(t => t.Transacciones).WithOne().HasForeignKey(t => t.TransferenciaId);
        });

        modelBuilder.Entity<Transaccion>(e =>
        {
            e.ToTable("Transacciones");
            e.Property(t => t.Tipo).HasConversion<string>().HasMaxLength(10).IsUnicode(false);
            e.Property(t => t.Monto).HasPrecision(18, 2);
            e.Property(t => t.BalanceResultante).HasPrecision(18, 2);
            e.Property(t => t.Descripcion).HasMaxLength(Transferencia.LongitudMaximaDescripcion);
            e.Property(t => t.Fecha).HasPrecision(3);
            e.HasOne(t => t.Cuenta).WithMany().HasForeignKey(t => t.CuentaId);
        });
    }
}
