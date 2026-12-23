Imports System.Data.SqlClient

Friend NotInheritable Class ConexionSql
    Private ReadOnly _cadena As String

    Public Sub New(cadena As String)
        If String.IsNullOrWhiteSpace(cadena) Then
            Throw New ArgumentException("Falta la cadena de conexión Almacen.")
        End If
        Dim opciones As New SqlConnectionStringBuilder(cadena)
        If opciones.DataSource = "" OrElse opciones.InitialCatalog = "" Then
            Throw New ArgumentException("Indica el servidor y la base en App.config.")
        End If
        _cadena = opciones.ConnectionString
    End Sub

    ' Cada operación abre su propia conexión. Using la devuelve al pool al salir.
    Public Function Crear() As SqlConnection
        Return New SqlConnection(_cadena)
    End Function
End Class
