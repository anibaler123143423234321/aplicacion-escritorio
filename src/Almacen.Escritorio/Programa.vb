Imports System.Globalization
Imports System.Threading
Imports System.Windows.Forms

Friend Module Programa
    <STAThread>
    Public Sub Main()
        Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("es-PE")
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.Run(New FrmInventario())
    End Sub
End Module
