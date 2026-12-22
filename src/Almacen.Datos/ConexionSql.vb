Imports System.Data.SqlClient
Imports System.IO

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

    Public Sub PrepararLocalDB()
        Dim opciones As New SqlConnectionStringBuilder(_cadena)
        If Not opciones.DataSource.StartsWith("(localdb)\", StringComparison.OrdinalIgnoreCase) Then
            Throw New InvalidOperationException(
                "Para otro servidor instala los scripts y desactiva PrepararLocalDB.")
        End If

        ' Solo se crea la base predeterminada. Una base alternativa debe existir.
        If String.Equals(opciones.InitialCatalog, "AlmacenCristian", StringComparison.OrdinalIgnoreCase) Then
            opciones.InitialCatalog = "master"
            EjecutarScript(opciones.ConnectionString, "CrearBase.sql")
        End If
        EjecutarScript(_cadena, "Productos.sql")
    End Sub

    Private Shared Sub EjecutarScript(cadena As String, recurso As String)
        ' Solo se ejecutan los dos recursos incluidos durante la compilación.
        Using flujo = GetType(ConexionSql).Assembly.GetManifestResourceStream(recurso)
            If flujo Is Nothing Then Throw New InvalidOperationException("Falta el recurso " & recurso)
            Using lector As New StreamReader(flujo),
                  conexion As New SqlConnection(cadena),
                  comando As New SqlCommand(lector.ReadToEnd(), conexion)
                conexion.Open()
                comando.ExecuteNonQuery()
            End Using
        End Using
    End Sub
End Class
