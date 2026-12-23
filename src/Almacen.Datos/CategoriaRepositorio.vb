Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient
Imports Almacen.Entidades

Public NotInheritable Class CategoriaRepositorio
    Private ReadOnly _conexion As ConexionSql

    Public Sub New(cadena As String)
        _conexion = New ConexionSql(cadena)
    End Sub

    Public Function Listar() As List(Of Categoria)
        Const sql As String = "SELECT Id, Nombre FROM dbo.Categorias ORDER BY Nombre;"
        Dim categorias As New List(Of Categoria)()
        Using conexion = _conexion.Crear(), comando As New SqlCommand(sql, conexion)
            conexion.Open()
            Using lector = comando.ExecuteReader()
                While lector.Read()
                    categorias.Add(New Categoria(lector.GetInt32(0), lector.GetString(1)))
                End While
            End Using
        End Using
        Return categorias
    End Function

    Public Function Insertar(nombre As String) As Integer
        Const sql As String = "INSERT INTO dbo.Categorias (Nombre) OUTPUT INSERTED.Id VALUES (@nombre);"
        Using conexion = _conexion.Crear(), comando As New SqlCommand(sql, conexion)
            comando.Parameters.Add("@nombre", SqlDbType.NVarChar, 50).Value = nombre
            conexion.Open()
            Return CInt(comando.ExecuteScalar())
        End Using
    End Function

    Public Function Renombrar(original As Categoria, nombre As String) As Boolean
        Const sql As String = "UPDATE dbo.Categorias SET Nombre = @nombre WHERE Id = @id AND Nombre = @anterior;"
        Using conexion = _conexion.Crear(), comando As New SqlCommand(sql, conexion)
            comando.Parameters.Add("@nombre", SqlDbType.NVarChar, 50).Value = nombre
            AgregarOriginal(comando, original)
            conexion.Open()
            Return comando.ExecuteNonQuery() = 1
        End Using
    End Function

    Public Function Eliminar(original As Categoria) As Boolean
        Const sql As String = "DELETE FROM dbo.Categorias WHERE Id = @id AND Nombre = @anterior;"
        Using conexion = _conexion.Crear(), comando As New SqlCommand(sql, conexion)
            AgregarOriginal(comando, original)
            conexion.Open()
            Return comando.ExecuteNonQuery() = 1
        End Using
    End Function

    Private Shared Sub AgregarOriginal(comando As SqlCommand, original As Categoria)
        comando.Parameters.Add("@id", SqlDbType.Int).Value = original.Id
        comando.Parameters.Add("@anterior", SqlDbType.NVarChar, 50).Value = original.Nombre
    End Sub
End Class
