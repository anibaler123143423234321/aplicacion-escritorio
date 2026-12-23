-- ALMACÉN | Instalación o reinicio del inventario
-- ATENCIÓN. Este archivo borra TODOS los productos y categorías del inventario.
-- Guarda una copia si los necesitas. Cierra la aplicación y ejecuta el archivo
-- COMPLETO en una ventana nueva de SSMS, conectada a .\SQLEXPRESS.
-- La aplicación nunca ejecuta este archivo por su cuenta.

-- 1. Usar la base existente o crearla si todavía no existe.
USE [master];
GO
IF DB_ID(N'AlmacenCristian') IS NULL
    CREATE DATABASE [AlmacenCristian];
GO
USE [AlmacenCristian];
GO

-- 2. Quitar primero los productos porque dependen de las categorías.
-- Estas comprobaciones evitan tocar otra base o una transacción ya abierta.
IF DB_NAME() <> N'AlmacenCristian' OR @@TRANCOUNT <> 0
    THROW 50001, N'Verifica la base y ejecuta el archivo en una ventana nueva.', 1;

SET XACT_ABORT ON;
BEGIN TRANSACTION;
DROP TABLE IF EXISTS dbo.Productos;
DROP TABLE IF EXISTS dbo.Categorias;
GO

-- 3. Crear la tabla principal. El Id se genera automáticamente.
IF DB_NAME() <> N'AlmacenCristian' OR @@TRANCOUNT <> 1
    THROW 50002, N'Falta el paso anterior. Ejecuta el archivo completo.', 1;

CREATE TABLE dbo.Categorias (
    Id     INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(50) COLLATE Latin1_General_100_CI_AS NOT NULL UNIQUE,
    CONSTRAINT CK_Categorias_Nombre CHECK (LEN(LTRIM(RTRIM(Nombre))) > 0)
);

-- 4. Crear los productos. Cada producto pertenece a una categoría existente.
CREATE TABLE dbo.Productos (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    Codigo      NVARCHAR(20) NOT NULL UNIQUE,
    Nombre      NVARCHAR(100) NOT NULL,
    CategoriaId INT NOT NULL,
    Precio      DECIMAL(10,2) NOT NULL CHECK (Precio > 0),
    Stock       INT NOT NULL CHECK (Stock >= 0),
    StockMinimo INT NOT NULL CHECK (StockMinimo >= 0),
    VersionFila INT NOT NULL DEFAULT (1),
    CONSTRAINT CK_Productos_Texto CHECK (
        LEN(LTRIM(RTRIM(Codigo))) > 0 AND LEN(LTRIM(RTRIM(Nombre))) > 0
    ),
    CONSTRAINT FK_Productos_Categorias FOREIGN KEY (CategoriaId)
        REFERENCES dbo.Categorias(Id) ON DELETE NO ACTION
);
CREATE INDEX IX_Productos_CategoriaId ON dbo.Productos(CategoriaId);

-- 5. Cargar cuatro categorías y ocho productos de ejemplo.
INSERT INTO dbo.Categorias (Nombre) VALUES (N'Accesorios');      -- Id 1
INSERT INTO dbo.Categorias (Nombre) VALUES (N'Audio');           -- Id 2
INSERT INTO dbo.Categorias (Nombre) VALUES (N'Conectividad');    -- Id 3
INSERT INTO dbo.Categorias (Nombre) VALUES (N'Almacenamiento');  -- Id 4

INSERT INTO dbo.Productos (Codigo, Nombre, CategoriaId, Precio, Stock, StockMinimo)
VALUES
    (N'ACC-001', N'Mouse inalámbrico',        1,  45.90, 24,  5),
    (N'ACC-002', N'Teclado compacto',         1,  89.00,  4,  5),
    (N'ACC-003', N'Soporte para laptop',      1,  64.50,  8,  3),
    (N'AUD-001', N'Audífonos con micrófono',  2,  79.90,  0,  4),
    (N'CAB-001', N'Cable USB-C 1 m',          3,  18.50, 36, 10),
    (N'CAB-002', N'Adaptador HDMI',           3,  39.90,  3,  3),
    (N'MEM-001', N'Memoria USB 64 GB',        4,  29.00, 17,  6),
    (N'MEM-002', N'Disco SSD 480 GB',         4, 159.00,  7,  2);

COMMIT TRANSACTION;
GO

-- 6. Para consultar los datos otro día, selecciona SOLO este SELECT y pulsa F5.
SELECT p.Codigo, p.Nombre, p.CategoriaId, c.Nombre AS Categoria,
       p.Precio, p.Stock, p.StockMinimo
FROM dbo.Productos AS p
INNER JOIN dbo.Categorias AS c ON c.Id = p.CategoriaId
ORDER BY p.Codigo;
