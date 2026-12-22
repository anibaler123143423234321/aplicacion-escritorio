# Prueba de arranque para un equipo Windows de CI con LocalDB recién instalado.
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName UIAutomationClient
Add-Type -AssemblyName UIAutomationTypes
$ruta = Join-Path $PSScriptRoot '../src/Almacen.Escritorio/bin/Release/net48/Almacen.Escritorio.exe'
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
}
