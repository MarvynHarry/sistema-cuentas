-- Ejecutar después de 01-esquema.sql.
USE SistemaCuentas;
GO

SET XACT_ABORT ON;
SET NOCOUNT ON;
BEGIN TRANSACTION;

SET IDENTITY_INSERT dbo.Clientes ON;
INSERT INTO dbo.Clientes (Id, Documento, Nombre) VALUES
    (1, '00100000001', N'María Pérez'),
    (2, '00100000002', N'José Núñez'),
    (3, '00100000003', N'Ana Rodríguez');
SET IDENTITY_INSERT dbo.Clientes OFF;

SET IDENTITY_INSERT dbo.Cuentas ON;
INSERT INTO dbo.Cuentas (Id, NumeroCuenta, ClienteId, Moneda, Balance, Activa) VALUES
    (1, '1000000001', 1, 'DOP', 42500.00, 1),
    (2, '1000000002', 2, 'DOP', 17500.00, 1),
    (3, '1000000003', 3, 'DOP',  8000.50, 1),
    (4, '2000000001', 1, 'USD',  1200.00, 1),
    (5, '1000000004', 3, 'DOP',   500.00, 0);
SET IDENTITY_INSERT dbo.Cuentas OFF;

SET IDENTITY_INSERT dbo.Transferencias ON;
INSERT INTO dbo.Transferencias (Id, CuentaOrigenId, CuentaDestinoId, Monto, Descripcion, Fecha) VALUES
    (1, 1, 2, 2500.00, N'Pago de alquiler compartido', '2026-11-05T10:15:00-04:00');
SET IDENTITY_INSERT dbo.Transferencias OFF;

INSERT INTO dbo.Transacciones (CuentaId, TransferenciaId, Fecha, Tipo, Descripcion, Monto, BalanceResultante) VALUES
    (1, NULL, '2026-11-01T09:00:00-04:00', 'Credito', N'Depósito inicial',            50000.00, 50000.00),
    (2, NULL, '2026-11-01T09:30:00-04:00', 'Credito', N'Depósito inicial',            15000.00, 15000.00),
    (3, NULL, '2026-11-02T11:00:00-04:00', 'Credito', N'Depósito inicial',            10000.50, 10000.50),
    (4, NULL, '2026-11-02T11:30:00-04:00', 'Credito', N'Depósito inicial',             1200.00,  1200.00),
    (5, NULL, '2026-11-02T12:00:00-04:00', 'Credito', N'Depósito inicial',              500.00,   500.00),
    (1, NULL, '2026-11-03T16:20:00-04:00', 'Debito',  N'Retiro en cajero automático',  5000.00, 45000.00),
    (1, 1,    '2026-11-05T10:15:00-04:00', 'Debito',  N'Pago de alquiler compartido',  2500.00, 42500.00),
    (2, 1,    '2026-11-05T10:15:00-04:00', 'Credito', N'Pago de alquiler compartido',  2500.00, 17500.00),
    (3, NULL, '2026-11-06T18:45:00-04:00', 'Debito',  N'Compra en supermercado',       2000.00,  8000.50);

COMMIT TRANSACTION;
GO
