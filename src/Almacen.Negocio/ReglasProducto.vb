Imports System.Text.RegularExpressions
Imports Almacen.Entidades

Public Module ReglasProducto
    Public Const PrecioMaximo As Decimal = 99999999.99D

    Public Sub Validar(producto As Producto)
        If producto Is Nothing Then Throw New ArgumentNullException(NameOf(producto))
        If producto.Id < 0 OrElse producto.VersionFila < 0 OrElse
           (producto.Id = 0) <> (producto.VersionFila = 0) Then
            Throw New ArgumentException("La identificación del producto es incorrecta.")
        End If
        If Not Regex.IsMatch(producto.Codigo, "\A[A-Z0-9][A-Z0-9-]{0,19}\z") Then
            Throw New ArgumentException("Escribe un código de 1 a 20 letras, números o guiones. " &
                                        "Empieza con una letra o un número.", NameOf(producto.Codigo))
        End If
        If producto.Nombre.Length = 0 OrElse producto.Nombre.Length > 100 Then
            Throw New ArgumentException("El nombre debe tener de 1 a 100 caracteres.", NameOf(producto.Nombre))
        End If
        If producto.CategoriaId <= 0 Then
            Throw New ArgumentException("Selecciona una categoría.", NameOf(producto.CategoriaId))
        End If
        If producto.Precio <= 0D OrElse producto.Precio > PrecioMaximo OrElse
           Decimal.Round(producto.Precio, 2) <> producto.Precio Then
            Throw New ArgumentException("Ingresa un precio positivo con hasta dos decimales.", NameOf(producto.Precio))
        End If
        If producto.Stock < 0 OrElse producto.StockMinimo < 0 Then
            Throw New ArgumentException("Las cantidades deben ser enteros de cero en adelante.", NameOf(producto.Stock))
        End If
    End Sub

    Public Function ValidarNombreCategoria(nombre As String) As String
        Dim valor = If(nombre, "").Trim()
        If valor.Length = 0 OrElse valor.Length > 50 Then
            Throw New ArgumentException("El nombre de la categoría debe tener de 1 a 50 caracteres.")
        End If
        Return valor
    End Function

    Public Function EstadoStock(stock As Integer, minimo As Integer) As String
        If stock = 0 Then Return "Agotado"
        If stock <= minimo Then Return "Stock bajo"
        Return "Disponible"
    End Function
End Module
