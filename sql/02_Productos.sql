-- Ejecutar después de 01_CrearBase.sql. También se usa desde la aplicación.
-- Selecciona AlmacenCristian en la lista de bases de SSMS antes de ejecutar.
IF DB_NAME() NOT IN (N'AlmacenCristian', N'AlmacenCristianPruebas')
    THROW 50001, N'Selecciona la base de inventario antes de instalar la tabla.', 1;

SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.Productos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Productos (
        Id          INT IDENTITY(1,1) CONSTRAINT PK_Productos PRIMARY KEY,
        Codigo      NVARCHAR(20)  NOT NULL,
        Nombre      NVARCHAR(100) NOT NULL,
        Categoria   NVARCHAR(50)  NOT NULL,
        Precio      DECIMAL(10,2) NOT NULL,
        Stock       INT NOT NULL,
        StockMinimo INT NOT NULL,
        VersionFila INT NOT NULL CONSTRAINT DF_Productos_Version DEFAULT (1),
        CONSTRAINT UQ_Productos_Codigo UNIQUE (Codigo),
        CONSTRAINT CK_Productos_Texto CHECK (
            LEN(LTRIM(RTRIM(Codigo))) > 0 AND
            LEN(LTRIM(RTRIM(Nombre))) > 0 AND
            LEN(LTRIM(RTRIM(Categoria))) > 0
        ),
        CONSTRAINT CK_Productos_Precio CHECK (Precio > 0),
        CONSTRAINT CK_Productos_Stock CHECK (Stock >= 0 AND StockMinimo >= 0)
    );

    -- Se insertan una sola vez, incluso si más adelante se vacía la tabla.
    INSERT INTO dbo.Productos (Codigo, Nombre, Categoria, Precio, Stock, StockMinimo)
    VALUES
        (N'ACC-001', N'Mouse inalámbrico',     N'Accesorios',     45.90, 24,  5),
        (N'ACC-002', N'Teclado compacto',      N'Accesorios',     89.00,  4,  5),
        (N'ACC-003', N'Soporte para laptop',   N'Accesorios',     64.50,  8,  3),
        (N'AUD-001', N'Audífonos con micrófono', N'Audio',        79.90,  0,  4),
        (N'CAB-001', N'Cable USB-C 1 m',       N'Conectividad',   18.50, 36, 10),
        (N'CAB-002', N'Adaptador HDMI',        N'Conectividad',   39.90,  3,  3),
        (N'MEM-001', N'Memoria USB 64 GB',     N'Almacenamiento', 29.00, 17,  6),
        (N'MEM-002', N'Disco SSD 480 GB',      N'Almacenamiento',159.00,  7,  2);
END;

COMMIT TRANSACTION;
