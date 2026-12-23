Imports System.Configuration
Imports System.Data.SqlClient

Friend Module Mensajes
    Public Function ParaUsuario(ex As Exception) As String
        If TypeOf ex Is SqlException Then
            Dim numero = DirectCast(ex, SqlException).Number
            If numero = 207 OrElse numero = 208 OrElse numero = 50002 Then
                Return "Revisa las tablas en AlmacenCristian. Si ya tenías productos, ejecuta " &
                       "03_NormalizarCategorias.sql. Para una instalación nueva usa 01 y 02."
            End If
            Return $"SQL Server no completó la operación (error {numero}). " &
                   "Revisa la instancia, los permisos y la configuración de Almacen."
        End If
        If TypeOf ex Is ConfigurationErrorsException Then
            Return "Revisa la cadena Almacen y el valor PrepararLocalDB en App.config."
        End If
        If TypeOf ex Is ArgumentException OrElse TypeOf ex Is InvalidOperationException Then
            Return ex.Message.Split({ControlChars.Cr, ControlChars.Lf}, StringSplitOptions.RemoveEmptyEntries)(0)
        End If
        Return "No se pudo completar la operación. Vuelve a intentarlo."
    End Function
End Module
