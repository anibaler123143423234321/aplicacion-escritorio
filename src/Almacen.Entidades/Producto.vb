' Un producto conserva los datos que se leyeron o capturaron juntos.
' Id = 0 representa un alta pendiente. La versión la asigna SQL Server.
Public NotInheritable Class Producto
    Public ReadOnly Property Id As Integer
    Public ReadOnly Property Codigo As String
    Public ReadOnly Property Nombre As String
    Public ReadOnly Property Categoria As String
    Public ReadOnly Property Precio As Decimal
    Public ReadOnly Property Stock As Integer
    Public ReadOnly Property StockMinimo As Integer
    Public ReadOnly Property VersionFila As Integer

    Public Sub New(codigo As String, nombre As String, categoria As String,
                   precio As Decimal, stock As Integer, stockMinimo As Integer,
                   Optional id As Integer = 0, Optional versionFila As Integer = 0)
        Me.Codigo = If(codigo, "").Trim().ToUpperInvariant()
        Me.Nombre = If(nombre, "").Trim()
        Me.Categoria = If(categoria, "").Trim()
        Me.Precio = precio
        Me.Stock = stock
        Me.StockMinimo = stockMinimo
        Me.Id = id
        Me.VersionFila = versionFila
    End Sub
End Class
