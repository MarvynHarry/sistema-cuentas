-- ATENCIÓN: elimina y vuelve a crear las tablas de SistemaCuentas.
IF DB_ID(N'SistemaCuentas') IS NULL
    CREATE DATABASE SistemaCuentas;
GO

USE SistemaCuentas;
GO

DROP TABLE IF EXISTS dbo.Transacciones;
DROP TABLE IF EXISTS dbo.Transferencias;
DROP TABLE IF EXISTS dbo.Cuentas;
DROP TABLE IF EXISTS dbo.Clientes;
GO

CREATE TABLE dbo.Clientes
(
    Id            INT IDENTITY(1,1) NOT NULL,
    Documento     VARCHAR(20)       NOT NULL,
    Nombre        NVARCHAR(150)     NOT NULL,
    FechaCreacion DATETIMEOFFSET(3) NOT NULL CONSTRAINT DF_Clientes_FechaCreacion DEFAULT SYSDATETIMEOFFSET(),

    CONSTRAINT PK_Clientes PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT UQ_Clientes_Documento UNIQUE (Documento)
);

CREATE TABLE dbo.Cuentas
(
    Id            INT IDENTITY(1,1) NOT NULL,
    NumeroCuenta  VARCHAR(20)       NOT NULL,
    ClienteId     INT               NOT NULL,
    Moneda        CHAR(3)           NOT NULL CONSTRAINT DF_Cuentas_Moneda DEFAULT 'DOP',
    Balance       DECIMAL(18,2)     NOT NULL CONSTRAINT DF_Cuentas_Balance DEFAULT 0,
    Activa        BIT               NOT NULL CONSTRAINT DF_Cuentas_Activa DEFAULT 1,
    FechaCreacion DATETIMEOFFSET(3) NOT NULL CONSTRAINT DF_Cuentas_FechaCreacion DEFAULT SYSDATETIMEOFFSET(),

    CONSTRAINT PK_Cuentas PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT UQ_Cuentas_NumeroCuenta UNIQUE (NumeroCuenta),
    CONSTRAINT FK_Cuentas_Clientes FOREIGN KEY (ClienteId) REFERENCES dbo.Clientes (Id),
    CONSTRAINT CK_Cuentas_Moneda CHECK (Moneda IN ('DOP', 'USD', 'EUR')),
    CONSTRAINT CK_Cuentas_Balance CHECK (Balance >= 0)
);

CREATE TABLE dbo.Transferencias
(
    Id              INT IDENTITY(1,1) NOT NULL,
    CuentaOrigenId  INT               NOT NULL,
    CuentaDestinoId INT               NOT NULL,
    Monto           DECIMAL(18,2)     NOT NULL,
    Descripcion     NVARCHAR(200)     NOT NULL,
    Fecha           DATETIMEOFFSET(3) NOT NULL,

    CONSTRAINT PK_Transferencias PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT FK_Transferencias_CuentaOrigen FOREIGN KEY (CuentaOrigenId) REFERENCES dbo.Cuentas (Id),
    CONSTRAINT FK_Transferencias_CuentaDestino FOREIGN KEY (CuentaDestinoId) REFERENCES dbo.Cuentas (Id),
    CONSTRAINT CK_Transferencias_Monto CHECK (Monto > 0),
    CONSTRAINT CK_Transferencias_CuentasDistintas CHECK (CuentaOrigenId <> CuentaDestinoId)
);

CREATE TABLE dbo.Transacciones
(
    Id                INT IDENTITY(1,1) NOT NULL,
    CuentaId          INT               NOT NULL,
    TransferenciaId   INT               NULL,
    Fecha             DATETIMEOFFSET(3) NOT NULL,
    Tipo              VARCHAR(10)       NOT NULL,
    Descripcion       NVARCHAR(200)     NOT NULL,
    Monto             DECIMAL(18,2)     NOT NULL,
    BalanceResultante DECIMAL(18,2)     NOT NULL,

    CONSTRAINT PK_Transacciones PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT FK_Transacciones_Cuentas FOREIGN KEY (CuentaId) REFERENCES dbo.Cuentas (Id),
    CONSTRAINT FK_Transacciones_Transferencias FOREIGN KEY (TransferenciaId) REFERENCES dbo.Transferencias (Id),
    CONSTRAINT CK_Transacciones_Tipo CHECK (Tipo IN ('Debito', 'Credito')),
    CONSTRAINT CK_Transacciones_Monto CHECK (Monto > 0)
);

CREATE INDEX IX_Transacciones_CuentaId_Fecha ON dbo.Transacciones (CuentaId, Fecha DESC, Id DESC);
CREATE INDEX IX_Transacciones_TransferenciaId ON dbo.Transacciones (TransferenciaId);
CREATE INDEX IX_Cuentas_ClienteId ON dbo.Cuentas (ClienteId);
GO
