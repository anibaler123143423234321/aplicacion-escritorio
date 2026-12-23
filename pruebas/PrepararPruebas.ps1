# Solo se trabaja sobre una base desechable de LocalDB, independiente de SQLEXPRESS.
$ErrorActionPreference = 'Stop'
$conexion = [System.Data.SqlClient.SqlConnection]::new('Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=master;Integrated Security=True')
$comando = $conexion.CreateCommand()
try {
    $conexion.Open()
    $comando.CommandText = "SELECT DB_ID(N'AlmacenCristianPruebas');"
    if ($comando.ExecuteScalar() -ne [DBNull]::Value) {
        Write-Output 'Ya existe una base de pruebas. No se reiniciará.'
        return
    }
    $script = Get-Content -LiteralPath "$PSScriptRoot/../sql/Almacen.sql" -Raw
    $script = $script.Replace('AlmacenCristian', 'AlmacenCristianPruebas')
    # Simular que el estudiante ya tenía la versión con categoría de texto.
    $comando.CommandText = 'CREATE DATABASE [AlmacenCristianPruebas];'
    [void]$comando.ExecuteNonQuery()
    $conexion.ChangeDatabase('AlmacenCristianPruebas')
    $comando.CommandText = "CREATE TABLE dbo.Productos (Categoria NVARCHAR(50)); INSERT dbo.Productos VALUES (N'Anterior');"
    [void]$comando.ExecuteNonQuery()
    # La primera ejecución sustituye el formato antiguo. La segunda prueba un reinicio.
    foreach ($intento in 1,2) {
        foreach ($lote in ($script -split '(?im)^GO\s*$')) {
            if ([string]::IsNullOrWhiteSpace($lote)) { continue }
            $comando.CommandText = $lote
            [void]$comando.ExecuteNonQuery()
        }
        $comando.CommandText = 'SELECT COUNT(*) FROM dbo.Productos p INNER JOIN dbo.Categorias c ON c.Id = p.CategoriaId;'
        if ($comando.ExecuteScalar() -ne 8) { throw "Falló la instalación $intento." }
    }
} finally {
    $comando.Dispose()
    $conexion.Dispose()
}
