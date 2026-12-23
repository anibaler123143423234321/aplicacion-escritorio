-- Instalación nueva. Selecciona AlmacenCristian en SSMS antes de ejecutar.
-- La aplicación también ejecuta este lote en LocalDB. No necesita GO.
IF DB_NAME() NOT IN (N'AlmacenCristian', N'AlmacenCristianPruebas')
    THROW 50001, N'Selecciona la base de inventario antes de instalar las tablas.', 1;

SET XACT_ABORT ON;
BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.Categorias', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.Categorias (
            Id     INT IDENTITY(1,1) CONSTRAINT PK_Categorias PRIMARY KEY,
            Nombre NVARCHAR(50) COLLATE Latin1_General_100_CI_AS NOT NULL,
            CONSTRAINT UQ_Categorias_Nombre UNIQUE (Nombre),
            CONSTRAINT CK_Categorias_Nombre CHECK (LEN(LTRIM(RTRIM(Nombre))) > 0)
        );

        INSERT INTO dbo.Categorias (Nombre)
        VALUES (N'Accesorios'), (N'Audio'), (N'Conectividad'), (N'Almacenamiento');
    END;

    IF OBJECT_ID(N'dbo.Productos', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.Productos (
            Id          INT IDENTITY(1,1) CONSTRAINT PK_Productos PRIMARY KEY,
            Codigo      NVARCHAR(20)  NOT NULL,
            Nombre      NVARCHAR(100) NOT NULL,
            CategoriaId INT NOT NULL,
            Precio      DECIMAL(10,2) NOT NULL,
            Stock       INT NOT NULL,
            StockMinimo INT NOT NULL,
            VersionFila INT NOT NULL CONSTRAINT DF_Productos_Version DEFAULT (1),
            CONSTRAINT UQ_Productos_Codigo UNIQUE (Codigo),
            CONSTRAINT FK_Productos_Categorias FOREIGN KEY (CategoriaId)
                REFERENCES dbo.Categorias(Id) ON DELETE NO ACTION,
            CONSTRAINT CK_Productos_Texto CHECK (
                LEN(LTRIM(RTRIM(Codigo))) > 0 AND LEN(LTRIM(RTRIM(Nombre))) > 0
            ),
            CONSTRAINT CK_Productos_Precio CHECK (Precio > 0),
            CONSTRAINT CK_Productos_Stock CHECK (Stock >= 0 AND StockMinimo >= 0)
        );
        CREATE INDEX IX_Productos_CategoriaId ON dbo.Productos(CategoriaId);

        -- Los Id se buscan por nombre. No se presupone el valor de IDENTITY.
        INSERT INTO dbo.Productos (Codigo, Nombre, CategoriaId, Precio, Stock, StockMinimo)
        SELECT d.Codigo, d.Nombre, c.Id, d.Precio, d.Stock, d.Minimo
        FROM (VALUES
            (N'ACC-001', N'Mouse inalámbrico',       N'Accesorios',      45.90, 24,  5),
            (N'ACC-002', N'Teclado compacto',        N'Accesorios',      89.00,  4,  5),
            (N'ACC-003', N'Soporte para laptop',     N'Accesorios',      64.50,  8,  3),
            (N'AUD-001', N'Audífonos con micrófono',N'Audio',           79.90,  0,  4),
            (N'CAB-001', N'Cable USB-C 1 m',         N'Conectividad',    18.50, 36, 10),
            (N'CAB-002', N'Adaptador HDMI',          N'Conectividad',    39.90,  3,  3),
            (N'MEM-001', N'Memoria USB 64 GB',       N'Almacenamiento',  29.00, 17,  6),
            (N'MEM-002', N'Disco SSD 480 GB',        N'Almacenamiento', 159.00,  7,  2)
        ) AS d(Codigo, Nombre, Categoria, Precio, Stock, Minimo)
        INNER JOIN dbo.Categorias AS c ON c.Nombre = d.Categoria COLLATE Latin1_General_100_CI_AS;
    END;

    IF COL_LENGTH(N'dbo.Productos', N'CategoriaId') IS NULL
        THROW 50002, N'Esta base usa la versión anterior. Ejecuta 03_NormalizarCategorias.sql.', 1;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
