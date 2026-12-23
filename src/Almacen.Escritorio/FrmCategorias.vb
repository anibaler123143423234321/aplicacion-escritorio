Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports Almacen.Entidades
Imports Almacen.Negocio

Public Class FrmCategorias
    Private ReadOnly _servicio As InventarioServicio
    Private ReadOnly _inicial As Integer
    Private _ocupado As Boolean

    Public Sub New()
        InitializeComponent()
    End Sub

    Public Sub New(servicio As InventarioServicio, Optional seleccionar As Integer = 0,
                   Optional elegir As Boolean = False)
        Me.New()
        _servicio = servicio
        _inicial = seleccionar
        If elegir Then btnCerrar.Text = "Usar selección"
    End Sub

    Public ReadOnly Property Seleccion As Categoria
        Get
            Return TryCast(lstCategorias.SelectedItem, Categoria)
        End Get
    End Property

    Private Async Sub Abrir() Handles MyBase.Shown
        Await EjecutarAsync(Function() CargarAsync(_inicial))
    End Sub

    Private Async Function CargarAsync(id As Integer) As Task
        Dim lista = Await Task.Run(Function() _servicio.ListarCategorias())
        lstCategorias.DisplayMember = NameOf(Categoria.Nombre)
        lstCategorias.ValueMember = NameOf(Categoria.Id)
        lstCategorias.DataSource = lista
        lstCategorias.SelectedIndex = -1
        If id > 0 Then lstCategorias.SelectedValue = id
        MostrarSeleccion()
    End Function

    Private Sub MostrarSeleccion() Handles lstCategorias.SelectedIndexChanged
        Dim actual = Seleccion
        lblAccion.Text = If(actual Is Nothing, "Nombre de la nueva categoría", "Cambiar el nombre de la categoría")
        txtNombre.Text = If(actual?.Nombre, "")
        btnGuardar.Text = If(actual Is Nothing, "Crear", "Renombrar")
        btnEliminar.Enabled = actual IsNot Nothing
        lblEstado.Text = ""
    End Sub

    Private Sub Nueva() Handles btnNueva.Click
        lstCategorias.SelectedIndex = -1
        MostrarSeleccion()
        txtNombre.Select()
    End Sub

    Private Async Sub Guardar() Handles btnGuardar.Click
        Dim actual = Seleccion
        Dim nombre = txtNombre.Text
        Await EjecutarAsync(Async Function()
                                Dim id = Await Task.Run(Function() _servicio.GuardarCategoria(nombre, actual))
                                Await CargarAsync(id)
                                lblEstado.Text = "Categoría guardada."
                            End Function)
    End Sub

    Private Async Sub Eliminar() Handles btnEliminar.Click
        Dim actual = Seleccion
        If actual Is Nothing Then Return
        If MessageBox.Show(Me, $"¿Eliminar la categoría {actual.Nombre}?", "Confirmar eliminación",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                           MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return
        Await EjecutarAsync(Async Function()
                                Await Task.Run(Sub() _servicio.EliminarCategoria(actual))
                                Await CargarAsync(0)
                                lblEstado.Text = "Categoría eliminada."
                            End Function)
    End Sub

    Private Async Function EjecutarAsync(operacion As Func(Of Task)) As Task
        If _ocupado Then Return
        Try
            _ocupado = True
            Enabled = False
            UseWaitCursor = True
            Await operacion()
        Catch ex As Exception
            lblEstado.Text = ParaUsuario(ex)
        Finally
            UseWaitCursor = False
            Enabled = True
            _ocupado = False
        End Try
    End Function

    Private Sub AlCerrar(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If _ocupado Then e.Cancel = True
    End Sub
End Class
