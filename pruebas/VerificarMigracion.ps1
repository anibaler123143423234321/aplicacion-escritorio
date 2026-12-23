# Prueba en el equipo desechable de GitHub Actions, sin tocar SQLEXPRESS.
$ErrorActionPreference = 'Stop'
$conexion = [System.Data.SqlClient.SqlConnection]::new('Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True')
function Ejecutar-Lote([string]$sql) {
    $comando = $conexion.CreateCommand()
    try {
        $comando.CommandText = $sql
        [void]$comando.ExecuteNonQuery()
    } finally {
        $comando.Dispose()
    }
}
try {
    $conexion.Open()
    # CREATE DATABASE falla y detiene la prueba si ya existe una base con ese nombre.
    Ejecutar-Lote 'CREATE DATABASE [AlmacenCristian];'
    Ejecutar-Lote @'
USE [AlmacenCristian];
CREATE TABLE dbo.Productos (
    Id INT IDENTITY PRIMARY KEY, Codigo NVARCHAR(20) NOT NULL UNIQUE, Nombre NVARCHAR(100) NOT NULL,
    Categoria NVARCHAR(50) NOT NULL, Precio DECIMAL(10,2) NOT NULL,
    Stock INT NOT NULL, StockMinimo INT NOT NULL, VersionFila INT NOT NULL,
    CONSTRAINT CK_Productos_Texto CHECK (LEN(Codigo)>0 AND LEN(Nombre)>0 AND LEN(Categoria)>0)
);
INSERT dbo.Productos (Codigo, Nombre, Categoria, Precio, Stock, StockMinimo, VersionFila)
VALUES ('Z-01', 'Uno', ' Audio ', 14.50, 11, 2, 7),
       ('Z-02', 'Dos', 'audio', 8.99, 0, 3, 1),
       ('Z-03', 'Tres', 'Oficina', 90.00, 20, 5, 2);
SELECT * INTO #Antes FROM dbo.Productos;
'@
    $script = Get-Content -LiteralPath "$PSScriptRoot/../sql/03_NormalizarCategorias.sql" -Raw
    Ejecutar-Lote $script
    Ejecutar-Lote $script
    Ejecutar-Lote @'
IF COL_LENGTH('dbo.Productos', 'Categoria') IS NOT NULL OR (SELECT COUNT(*) FROM dbo.Categorias) <> 2
    THROW 50020, 'Estructura o cantidad de categorias incorrecta.', 1;
IF (SELECT COUNT(*) FROM dbo.Productos) <> 3 OR EXISTS (
    SELECT Id, Codigo, Nombre, Precio, Stock, StockMinimo, VersionFila, LTRIM(RTRIM(Categoria)) COLLATE Latin1_General_100_CI_AS FROM #Antes
    EXCEPT
    SELECT p.Id, p.Codigo, p.Nombre, p.Precio, p.Stock, p.StockMinimo, p.VersionFila, c.Nombre
    FROM dbo.Productos AS p INNER JOIN dbo.Categorias AS c ON c.Id = p.CategoriaId
)
    THROW 50021, 'Se alteraron datos durante la actualizacion.', 1;
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_Productos_Categorias'
               AND is_disabled = 0 AND is_not_trusted = 0 AND delete_referential_action = 0)
    THROW 50022, 'Falta la clave foranea activa y validada.', 1;
'@
    Ejecutar-Lote (Get-Content -LiteralPath "$PSScriptRoot/../sql/04_VerificarRelacion.sql" -Raw)
    Write-Output 'Migración repetible. Tres productos conservados en dos categorías.'
} finally {
    $conexion.Dispose()
}
