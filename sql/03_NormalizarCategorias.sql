-- Solo para actualizar el inventario anterior con la columna Productos.Categoria.
-- Cierra la aplicación, guarda una copia de seguridad y ejecuta el archivo completo en SSMS.
USE [AlmacenCristian];
SET XACT_ABORT ON;

IF DB_NAME() <> N'AlmacenCristian' OR OBJECT_ID(N'dbo.Productos', N'U') IS NULL
    THROW 50003, N'No se encontró la tabla anterior. Para instalar desde cero usa 01 y 02.', 1;

IF COL_LENGTH(N'dbo.Productos', N'Categoria') IS NULL
BEGIN
    IF COL_LENGTH(N'dbo.Productos', N'CategoriaId') IS NOT NULL
       AND OBJECT_ID(N'dbo.FK_Productos_Categorias', N'F') IS NOT NULL
    BEGIN
        PRINT N'El inventario ya está actualizado.';
        RETURN;
    END;
    THROW 50004, N'La estructura de Productos no corresponde a la versión esperada.', 1;
END;

IF COL_LENGTH(N'dbo.Productos', N'CategoriaId') IS NOT NULL OR OBJECT_ID(N'dbo.Categorias', N'U') IS NOT NULL
    THROW 50005, N'Existe una migración parcial o una tabla personalizada. Revisa el esquema antes de continuar.', 1;

BEGIN TRY
    BEGIN TRANSACTION;
    DECLARE @filas BIGINT;
    SELECT @filas = COUNT_BIG(*) FROM dbo.Productos WITH (TABLOCKX, HOLDLOCK);

    CREATE TABLE dbo.Categorias (
        Id     INT IDENTITY(1,1) CONSTRAINT PK_Categorias PRIMARY KEY,
        Nombre NVARCHAR(50) COLLATE Latin1_General_100_CI_AS NOT NULL,
        CONSTRAINT UQ_Categorias_Nombre UNIQUE (Nombre),
        CONSTRAINT CK_Categorias_Nombre CHECK (LEN(LTRIM(RTRIM(Nombre))) > 0)
    );

    ALTER TABLE dbo.Productos ADD CategoriaId INT NULL;

    -- Cada bloque de texto fijo se compila cuando ya existe la columna correspondiente.
    -- No se incorpora ninguna entrada del usuario a estas instrucciones.
    EXEC sys.sp_executesql N'
        INSERT INTO dbo.Categorias (Nombre)
        SELECT DISTINCT LTRIM(RTRIM(Categoria)) COLLATE Latin1_General_100_CI_AS
        FROM dbo.Productos;

        UPDATE p
        SET CategoriaId = c.Id
        FROM dbo.Productos AS p
        INNER JOIN dbo.Categorias AS c
            ON c.Nombre = LTRIM(RTRIM(p.Categoria)) COLLATE Latin1_General_100_CI_AS;

        IF EXISTS (SELECT 1 FROM dbo.Productos WHERE CategoriaId IS NULL)
            THROW 50006, N''Hay productos sin categoría válida. Se canceló la migración.'', 1;';

    -- La clave foránea se valida antes de retirar el antiguo campo de texto.
    EXEC sys.sp_executesql N'
        ALTER TABLE dbo.Productos ALTER COLUMN CategoriaId INT NOT NULL;
        ALTER TABLE dbo.Productos WITH CHECK ADD CONSTRAINT FK_Productos_Categorias
            FOREIGN KEY (CategoriaId) REFERENCES dbo.Categorias(Id) ON DELETE NO ACTION;
        CREATE INDEX IX_Productos_CategoriaId ON dbo.Productos(CategoriaId);';

    IF OBJECT_ID(N'dbo.CK_Productos_Texto', N'C') IS NOT NULL
        ALTER TABLE dbo.Productos DROP CONSTRAINT CK_Productos_Texto;
    EXEC sys.sp_executesql N'ALTER TABLE dbo.Productos DROP COLUMN Categoria;';
    ALTER TABLE dbo.Productos WITH CHECK ADD CONSTRAINT CK_Productos_Texto CHECK (
        LEN(LTRIM(RTRIM(Codigo))) > 0 AND LEN(LTRIM(RTRIM(Nombre))) > 0
    );

    IF (SELECT COUNT_BIG(*) FROM dbo.Productos) <> @filas
        THROW 50007, N'Cambió el número de productos. Se canceló la migración.', 1;

    COMMIT TRANSACTION;
    SELECT @filas AS ProductosConservados, COUNT(*) AS Categorias FROM dbo.Categorias;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
