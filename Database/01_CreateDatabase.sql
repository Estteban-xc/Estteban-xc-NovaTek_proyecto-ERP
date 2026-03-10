-- ============================================================
-- ERP UMB - Script de Creación de Base de Datos
-- SQL Server Express
-- Sprint 1: Inventario y Proveedores
-- ============================================================

USE master;
GO

-- Crear la base de datos si no existe
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'ERP_UMB')
BEGIN
    CREATE DATABASE ERP_UMB;
END
GO

USE ERP_UMB;
GO

-- ============================================================
-- TABLA: Proveedores
-- Historia: Registro y gestión de proveedores
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Proveedores')
BEGIN
    CREATE TABLE Proveedores (
        Id          INT             PRIMARY KEY IDENTITY(1,1),
        RazonSocial NVARCHAR(200)   NOT NULL,
        NIT         NVARCHAR(20)    NOT NULL,
        Contacto    NVARCHAR(100)   NULL,
        Telefono    NVARCHAR(20)    NULL,
        Correo      NVARCHAR(100)   NULL,
        Activo      BIT             NOT NULL DEFAULT 1,
        FechaRegistro DATETIME      NOT NULL DEFAULT GETDATE(),

        CONSTRAINT UQ_Proveedores_NIT UNIQUE (NIT)
    );
    PRINT 'Tabla Proveedores creada correctamente.';
END
GO

-- ============================================================
-- TABLA: Productos
-- Historia: Registro de productos con IMEI
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Productos')
BEGIN
    CREATE TABLE Productos (
        Id              INT             PRIMARY KEY IDENTITY(1,1),
        Modelo          NVARCHAR(100)   NOT NULL,
        Capacidad       NVARCHAR(50)    NULL,
        Color           NVARCHAR(50)    NULL,
        Precio          DECIMAL(18,2)   NOT NULL,
        IMEI            NVARCHAR(20)    NOT NULL,
        Stock           INT             NOT NULL DEFAULT 1,
        ProveedorId     INT             NULL,
        FechaRegistro   DATETIME        NOT NULL DEFAULT GETDATE(),

        CONSTRAINT UQ_Productos_IMEI UNIQUE (IMEI),
        CONSTRAINT FK_Productos_Proveedor FOREIGN KEY (ProveedorId)
            REFERENCES Proveedores(Id)
    );
    PRINT 'Tabla Productos creada correctamente.';
END
GO

-- ============================================================
-- TABLA: MovimientosStock
-- Historia: Visualizar stock en tiempo real
-- Registra entradas/salidas para mantener trazabilidad
-- ============================================================
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'MovimientosStock')
BEGIN
    CREATE TABLE MovimientosStock (
        Id          INT             PRIMARY KEY IDENTITY(1,1),
        ProductoId  INT             NOT NULL,
        Tipo        NVARCHAR(10)    NOT NULL,   -- 'ENTRADA' o 'SALIDA'
        Cantidad    INT             NOT NULL,
        Motivo      NVARCHAR(200)   NULL,
        Fecha       DATETIME        NOT NULL DEFAULT GETDATE(),

        CONSTRAINT FK_Movimientos_Producto FOREIGN KEY (ProductoId)
            REFERENCES Productos(Id)
    );
    PRINT 'Tabla MovimientosStock creada correctamente.';
END
GO

-- ============================================================
-- DATOS DE PRUEBA
-- ============================================================

-- Proveedores de ejemplo
IF NOT EXISTS (SELECT TOP 1 1 FROM Proveedores)
BEGIN
    INSERT INTO Proveedores (RazonSocial, NIT, Contacto, Telefono, Correo, Activo)
    VALUES
        ('Samsung Colombia S.A.S', '900123456-1', 'Carlos Pérez', '3101234567', 'ventas@samsung.com.co', 1),
        ('Apple Distribuidor Oficial', '800987654-2', 'Laura Gómez', '3209876543', 'distribuciones@apple.co', 1),
        ('Xiaomi Colombia', '901234567-3', 'Andrés Torres', '3156789012', 'ventas@xiaomi.co', 0);
    PRINT 'Proveedores de prueba insertados.';
END
GO

-- Productos de ejemplo
IF NOT EXISTS (SELECT TOP 1 1 FROM Productos)
BEGIN
    INSERT INTO Productos (Modelo, Capacidad, Color, Precio, IMEI, Stock, ProveedorId)
    VALUES
        ('Samsung Galaxy S24', '256GB', 'Negro', 3200000, '357891234567890', 5, 1),
        ('Samsung Galaxy A55', '128GB', 'Azul',  1800000, '490123456789012', 8, 1),
        ('iPhone 15',          '256GB', 'Blanco', 4500000, '123456789012345', 3, 2),
        ('iPhone 14',          '128GB', 'Negro',  3800000, '234567890123456', 2, 2),
        ('Xiaomi Redmi 13',    '128GB', 'Verde',  900000,  '345678901234567', 12, 3);
    PRINT 'Productos de prueba insertados.';
END
GO

-- ============================================================
-- VISTAS ÚTILES
-- ============================================================

-- Vista de stock con información del proveedor
IF OBJECT_ID('vw_StockActual', 'V') IS NOT NULL
    DROP VIEW vw_StockActual;
GO

CREATE VIEW vw_StockActual AS
SELECT
    p.Id,
    p.Modelo,
    p.Capacidad,
    p.Color,
    p.Precio,
    p.IMEI,
    p.Stock,
    p.FechaRegistro,
    pr.RazonSocial AS Proveedor,
    CASE WHEN p.Stock = 0 THEN 'Agotado'
         WHEN p.Stock <= 3 THEN 'Stock Bajo'
         ELSE 'Disponible'
    END AS EstadoStock
FROM Productos p
LEFT JOIN Proveedores pr ON p.ProveedorId = pr.Id;
GO

PRINT '✅ Base de datos ERP_UMB configurada exitosamente.';
GO
