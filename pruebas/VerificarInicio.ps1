# La prueba se ejecuta con la base de integración creada por Almacen.Pruebas --sql.
# Usamos una copia para que el paquete descargable conserve su conexión a SQLEXPRESS.
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
$origen = Join-Path $PSScriptRoot '../src/Almacen.Escritorio/bin/Release/net48'
$temporal = Join-Path ([IO.Path]::GetTempPath()) ('Almacen-' + [Guid]::NewGuid().ToString('N'))
Copy-Item -LiteralPath $origen -Destination $temporal -Recurse
$ruta = Join-Path $temporal 'Almacen.Escritorio.exe'
$archivo = "$ruta.config"
[xml]$config = Get-Content -LiteralPath $archivo -Raw
$entrada = $config.configuration.connectionStrings.add | Where-Object { $_.name -eq 'Almacen' }
$preparar = $config.configuration.appSettings.add | Where-Object { $_.key -eq 'PrepararLocalDB' }
$cadena = [System.Data.SqlClient.SqlConnectionStringBuilder]::new($entrada.connectionString)
if ($cadena['Data Source'] -ne '.\SQLEXPRESS' -or $cadena['Initial Catalog'] -ne 'AlmacenCristian' -or
    -not $cadena['Integrated Security'] -or $preparar.value -ne 'false') {
    throw 'El paquete debe usar SQLEXPRESS, autenticación de Windows y la base ya instalada.'
}
$cadena['Data Source'] = '(localdb)\MSSQLLocalDB'
$cadena['Initial Catalog'] = 'AlmacenCristianPruebas'
$entrada.connectionString = $cadena.ToString()
$config.Save($archivo)
$app = Start-Process -FilePath $ruta -PassThru
$limite = (Get-Date).AddSeconds(60)
try {
    do {
        Start-Sleep -Milliseconds 500
        $app.Refresh()
        if ($app.HasExited) { throw "La aplicación terminó antes de abrir el formulario." }
        if ($app.MainWindowHandle -eq [IntPtr]::Zero) { continue }
        $ventana = [System.Windows.Automation.AutomationElement]::FromHandle($app.MainWindowHandle)
        $condicion = [System.Windows.Automation.PropertyCondition]::new(
            [System.Windows.Automation.AutomationElement]::NameProperty, '8')
        $contador = $ventana.FindFirst([System.Windows.Automation.TreeScope]::Descendants, $condicion)
        if ($contador -and $contador.Current.Name -eq '8') {
            Write-Output 'La ventana de inventario muestra los ocho productos de ejemplo.'
            return
        }
    } while ((Get-Date) -lt $limite)
    if ($ventana) {
        $hijos = $ventana.FindAll([System.Windows.Automation.TreeScope]::Descendants, [System.Windows.Automation.Condition]::TrueCondition)
        $hijos | ForEach-Object { Write-Output $_.Current.Name }
    }
    throw "La ventana no mostró el inventario inicial en el tiempo previsto."
} finally {
    if (-not $app.HasExited) {
        [void]$app.CloseMainWindow()
        if (-not $app.WaitForExit(4000)) { $app.Kill() }
    }
    $app.Dispose()
    Remove-Item -LiteralPath $temporal -Recurse -Force
}
