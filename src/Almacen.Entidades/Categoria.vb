' El formulario muestra Nombre y guarda Id en el producto.
Public NotInheritable Class Categoria
    Public ReadOnly Property Id As Integer
    Public ReadOnly Property Nombre As String

    Public Sub New(id As Integer, nombre As String)
        Me.Id = id
        Me.Nombre = If(nombre, "").Trim()
    End Sub
End Class
