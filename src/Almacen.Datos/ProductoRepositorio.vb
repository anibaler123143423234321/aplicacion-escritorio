Imports System.Data
Imports System.Data.SqlClient
Imports Almacen.Entidades

Public NotInheritable Class ProductoRepositorio
    Private ReadOnly _conexion As ConexionSql

    Public Sub New(cadena As String)
        _conexion = New ConexionSql(cadena)
    End Sub

    Public Sub PrepararLocalDB()
        _conexion.PrepararLocalDB()
    End Sub

    Public Function Listar(filtro As String, soloBajo As Boolean) As DataTable
        ' CHARINDEX interpreta %, _ y [ como parte del texto buscado.
        Const sql As String =
            "SELECT p.Id, p.Codigo, p.Nombre, p.CategoriaId, c.Nombre AS Categoria, " &
            "p.Precio, p.Stock, p.StockMinimo, p.VersionFila " &
            "FROM dbo.Productos AS p INNER JOIN dbo.Categorias AS c ON c.Id = p.CategoriaId " &
            "WHERE (@filtro = N'' OR CHARINDEX(@filtro, p.Codigo) > 0 " &
            "OR CHARINDEX(@filtro, p.Nombre) > 0 OR CHARINDEX(@filtro, c.Nombre) > 0) " &
            "AND (@soloBajo = 0 OR p.Stock <= p.StockMinimo) ORDER BY p.Codigo;"
        Dim tabla As New DataTable("Productos")
        Using conexion = _conexion.Crear(), comando As New SqlCommand(sql, conexion)
            comando.Parameters.Add("@filtro", SqlDbType.NVarChar, 100).Value = filtro
            comando.Parameters.Add("@soloBajo", SqlDbType.Bit).Value = soloBajo
            Using adaptador As New SqlDataAdapter(comando)
                conexion.Open()
                adaptador.Fill(tabla)
            End Using
        End Using
        Return tabla
    End Function

    Public Function Obtener(id As Integer) As Producto
        Const sql As String =
            "SELECT Codigo, Nombre, CategoriaId, Precio, Stock, StockMinimo, VersionFila " &
            "FROM dbo.Productos WHERE Id = @id;"
        Using conexion = _conexion.Crear(), comando As New SqlCommand(sql, conexion)
            comando.Parameters.Add("@id", SqlDbType.Int).Value = id
            conexion.Open()
            Using lector = comando.ExecuteReader(CommandBehavior.SingleRow)
                If Not lector.Read() Then Return Nothing
                Return New Producto(lector.GetString(0), lector.GetString(1), lector.GetInt32(2),
                                    lector.GetDecimal(3), lector.GetInt32(4), lector.GetInt32(5),
                                    id, lector.GetInt32(6))
            End Using
        End Using
    End Function

    Public Function Insertar(producto As Producto) As Integer
        Const sql As String =
            "INSERT INTO dbo.Productos (Codigo, Nombre, CategoriaId, Precio, Stock, StockMinimo) " &
            "OUTPUT INSERTED.Id VALUES (@codigo, @nombre, @categoriaId, @precio, @stock, @minimo);"
        Using conexion = _conexion.Crear(), comando As New SqlCommand(sql, conexion)
            AgregarDatos(comando, producto)
            conexion.Open()
            Return CInt(comando.ExecuteScalar())
        End Using
    End Function

    Public Function Actualizar(producto As Producto) As Boolean
        ' Si otra ventana modificó el registro, no se sobrescribe esa versión.
        Const sql As String =
            "UPDATE dbo.Productos SET Codigo = @codigo, Nombre = @nombre, CategoriaId = @categoriaId, " &
            "Precio = @precio, Stock = @stock, StockMinimo = @minimo, VersionFila = VersionFila + 1 " &
            "WHERE Id = @id AND VersionFila = @version;"
        Using conexion = _conexion.Crear(), comando As New SqlCommand(sql, conexion)
            AgregarDatos(comando, producto)
            AgregarClave(comando, producto.Id, producto.VersionFila)
            conexion.Open()
            Return comando.ExecuteNonQuery() = 1
        End Using
    End Function

    Public Function Eliminar(id As Integer, version As Integer) As Boolean
        Const sql As String = "DELETE FROM dbo.Productos WHERE Id = @id AND VersionFila = @version;"
        Using conexion = _conexion.Crear(), comando As New SqlCommand(sql, conexion)
            AgregarClave(comando, id, version)
            conexion.Open()
            Return comando.ExecuteNonQuery() = 1
        End Using
    End Function

    Private Shared Sub AgregarClave(comando As SqlCommand, id As Integer, version As Integer)
        comando.Parameters.Add("@id", SqlDbType.Int).Value = id
        comando.Parameters.Add("@version", SqlDbType.Int).Value = version
    End Sub

    Private Shared Sub AgregarDatos(comando As SqlCommand, producto As Producto)
        With comando.Parameters
            .Add("@codigo", SqlDbType.NVarChar, 20).Value = producto.Codigo
            .Add("@nombre", SqlDbType.NVarChar, 100).Value = producto.Nombre
            .Add("@categoriaId", SqlDbType.Int).Value = producto.CategoriaId
            Dim precio = .Add("@precio", SqlDbType.Decimal)
            precio.Precision = 10
            precio.Scale = 2
            precio.Value = producto.Precio
            .Add("@stock", SqlDbType.Int).Value = producto.Stock
            .Add("@minimo", SqlDbType.Int).Value = producto.StockMinimo
        End With
    End Sub
End Class
