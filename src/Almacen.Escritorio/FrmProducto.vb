Imports System.Globalization
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports Almacen.Entidades
Imports Almacen.Negocio

Public Class FrmProducto
    Private _servicio As InventarioServicio
    Private _original As Producto
    Private _guardando As Boolean

    Public Property IdGuardado As Integer
        Get
            Return _idResultado
        End Get
        Private Set(value As Integer)
            _idResultado = value
        End Set
    End Property
    Private _idResultado As Integer

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(servicio As InventarioServicio, original As Producto)
        Me.New()
        _servicio = servicio
        _original = original
        If original Is Nothing Then
            txtStock.Text = "0"
            txtMinimo.Text = "5"
        Else
            Text = "Editar producto"
            lblTitulo.Text = Text
            txtCodigo.Text = original.Codigo
            txtNombre.Text = original.Nombre
            txtCategoria.Text = original.Categoria
            txtPrecio.Text = original.Precio.ToString("0.00")
            txtStock.Text = original.Stock.ToString()
            txtMinimo.Text = original.StockMinimo.ToString()
        End If
    End Sub

    Private Function LeerCantidad(campo As TextBox, nombre As String) As Integer
        Dim cantidad As Integer
        If Not Integer.TryParse(campo.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, cantidad) Then
            campo.Select()
            Throw New ArgumentException("Ingresa un número entero de cero en adelante en " & nombre & ".")
        End If
        Return cantidad
    End Function

    Private Function LeerFormulario() As Producto
        Dim precio As Decimal
        Dim texto = txtPrecio.Text.Trim().Replace(","c, "."c)
        If Not Decimal.TryParse(texto, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, precio) Then
            Throw New ArgumentException("Escribe el precio sin separador de miles. Ejemplo 49.90.", "Precio")
        End If
        Dim stock = LeerCantidad(txtStock, "stock actual")
        Dim minimo = LeerCantidad(txtMinimo, "stock mínimo")
        Return New Producto(txtCodigo.Text, txtNombre.Text, txtCategoria.Text, precio, stock, minimo,
                            If(_original?.Id, 0), If(_original?.VersionFila, 0))
    End Function

    Private Async Sub Guardar(sender As Object, e As EventArgs) Handles btnGuardar.Click
        If _guardando Then Return
        lblError.Text = ""
        Try
            Dim datos = LeerFormulario()
            _guardando = True
            Enabled = False
            UseWaitCursor = True
            IdGuardado = Await Task.Run(Function() _servicio.Guardar(datos))
        Catch ex As ArgumentException
            lblError.Text = ParaUsuario(ex)
            Dim campo = TryCast(Controls("txt" & ex.ParamName), TextBox)
            If campo IsNot Nothing Then
                ActiveControl = campo
                campo.SelectAll()
            End If
            Return
        Catch ex As Exception
            lblError.Text = ParaUsuario(ex)
            Return
        Finally
            _guardando = False
            Enabled = True
            UseWaitCursor = False
        End Try
        DialogResult = DialogResult.OK
    End Sub

    Private Sub AlCerrar(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If _guardando Then e.Cancel = True
    End Sub
End Class
