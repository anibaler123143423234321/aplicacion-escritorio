Imports System.Configuration
Imports System.Data
Imports System.Drawing
Imports System.Threading.Tasks
Imports System.Windows.Forms
Imports Almacen.Entidades
Imports Almacen.Negocio

Public Class FrmInventario
    Private _servicio As InventarioServicio
    Private _ocupado As Boolean
    Private _listo As Boolean
    Private _ignorarFiltro As Boolean

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Async Sub Abrir(sender As Object, e As EventArgs) Handles MyBase.Shown
        ConfigurarTabla()
        Await EjecutarAsync(Function() CargarAsync())
        txtFiltro.Select()
    End Sub

    Private Async Function PrepararAsync() As Task
        Dim config = ConfigurationManager.ConnectionStrings("Almacen")
        Dim instalar As Boolean
        If config Is Nothing OrElse Not Boolean.TryParse(ConfigurationManager.AppSettings("PrepararLocalDB"), instalar) Then
            Throw New ConfigurationErrorsException()
        End If
        Dim servicio As New InventarioServicio(config.ConnectionString)
        If instalar Then Await Task.Run(Sub() servicio.PrepararLocalDB())
        _servicio = servicio
    End Function

    ' El bloque Finally reactiva la interfaz incluso después de un error de conexión.
    Private Async Function EjecutarAsync(operacion As Func(Of Task)) As Task
        If _ocupado Then Return
        Try
            _ocupado = True
            pnlLista.Enabled = False
            btnNuevo.Enabled = False
            btnCategorias.Enabled = False
            UseWaitCursor = True
            Await operacion()
        Catch ex As Exception
            lblEstado.Text = "No se completó la operación. Pulsa Actualizar para reintentar."
            MessageBox.Show(Me, ParaUsuario(ex), "Almacén", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            UseWaitCursor = False
            pnlLista.Enabled = True
            btnNuevo.Enabled = _listo
            btnCategorias.Enabled = _listo
            _ocupado = False
            ActualizarBotones()
        End Try
    End Function

    Private Async Function CargarAsync(Optional aviso As String = "", Optional seleccionar As Integer = 0) As Task
        _listo = False
        lblEstado.Text = "Consultando productos…"
        If _servicio Is Nothing Then Await PrepararAsync()
        Dim filtro = txtFiltro.Text
        Dim bajo = chkBajo.Checked
        Dim tabla = Await Task.Run(Function() _servicio.Listar(filtro, bajo))
        grdProductos.DataSource = tabla
        MostrarTotales(tabla)
        If seleccionar > 0 Then
            For Each fila As DataGridViewRow In grdProductos.Rows
                If CInt(DirectCast(fila.DataBoundItem, DataRowView)("Id")) = seleccionar Then
                    grdProductos.CurrentCell = fila.Cells(0)
                    Exit For
                End If
            Next
        End If
        _listo = True
        Dim detalle As String
        If tabla.Rows.Count = 0 Then
            detalle = If(bajo OrElse filtro.Trim() <> "", "Sin coincidencias. Prueba con otro filtro.",
                         "El inventario está vacío. Registra tu primer producto.")
        ElseIf bajo OrElse filtro.Trim() <> "" Then
            detalle = "Los totales corresponden a los productos filtrados."
        Else
            detalle = "Haz doble clic en un producto para editarlo."
        End If
        lblEstado.Text = (aviso & "  " & detalle).Trim()
    End Function

    Private Sub MostrarTotales(tabla As DataTable)
        Dim unidades As Long = 0
        Dim reponer As Integer = 0
        Dim valor As Decimal = 0D
        For Each fila As DataRow In tabla.Rows
            Dim stock = CInt(fila("Stock"))
            unidades += stock
            valor += stock * CDec(fila("Precio"))
            If stock <= CInt(fila("StockMinimo")) Then reponer += 1
        Next
        lblProductos.Text = tabla.Rows.Count.ToString("N0")
        lblUnidades.Text = unidades.ToString("N0")
        lblReposicion.Text = reponer.ToString("N0")
        lblValor.Text = "S/ " & valor.ToString("N2")
    End Sub

    Private ReadOnly Property Seleccion As DataRowView
        Get
            If grdProductos.CurrentRow Is Nothing Then Return Nothing
            Return TryCast(grdProductos.CurrentRow.DataBoundItem, DataRowView)
        End Get
    End Property

    Private Sub ActualizarBotones() Handles grdProductos.SelectionChanged
        Dim habilitar = _listo AndAlso Not _ocupado AndAlso Seleccion IsNot Nothing
        btnEditar.Enabled = habilitar
        btnEliminar.Enabled = habilitar
    End Sub

    Private Async Sub Buscar() Handles btnBuscar.Click, btnActualizar.Click, chkBajo.CheckedChanged
        If Not _ignorarFiltro Then Await EjecutarAsync(Function() CargarAsync())
    End Sub

    Private Sub TeclaBusqueda(sender As Object, e As KeyEventArgs) Handles txtFiltro.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            btnBuscar.PerformClick()
        ElseIf e.KeyCode = Keys.Escape Then
            e.SuppressKeyPress = True
            btnLimpiar.PerformClick()
        End If
    End Sub

    Private Sub QuitarFiltros()
        _ignorarFiltro = True
        txtFiltro.Clear()
        chkBajo.Checked = False
        _ignorarFiltro = False
    End Sub

    Private Async Sub Limpiar() Handles btnLimpiar.Click
        QuitarFiltros()
        Await EjecutarAsync(Function() CargarAsync())
        txtFiltro.Select()
    End Sub

    Private Async Sub Categorias() Handles btnCategorias.Click
        Using ventana As New FrmCategorias(_servicio)
            ventana.ShowDialog(Me)
        End Using
        Await EjecutarAsync(Function() CargarAsync())
    End Sub

    Private Async Sub Nuevo() Handles btnNuevo.Click
        Await AbrirEditorAsync(Nothing)
    End Sub

    Private Async Sub Editar() Handles btnEditar.Click
        Dim fila = Seleccion
        If fila Is Nothing Then Return
        Dim id = CInt(fila("Id"))
        Dim original As Producto = Nothing
        Await EjecutarAsync(Async Function()
                                original = Await Task.Run(Function() _servicio.Obtener(id))
                            End Function)
        If original IsNot Nothing Then Await AbrirEditorAsync(original)
    End Sub

    Private Sub DobleClic(sender As Object, e As DataGridViewCellEventArgs) Handles grdProductos.CellDoubleClick
        If e.RowIndex >= 0 Then btnEditar.PerformClick()
    End Sub

    Private Async Function AbrirEditorAsync(original As Producto) As Task
        Using editor As New FrmProducto(_servicio, original)
            If editor.ShowDialog(Me) <> DialogResult.OK Then
                ' El catálogo puede haber cambiado aunque se cancele el producto.
                If editor.CatalogoAbierto Then Await EjecutarAsync(Function() CargarAsync())
                Return
            End If
            QuitarFiltros()
            Dim aviso = If(original Is Nothing, "Producto registrado.", "Cambios guardados.")
            Await EjecutarAsync(Function() CargarAsync(aviso, editor.IdGuardado))
        End Using
    End Function

    Private Async Sub Eliminar() Handles btnEliminar.Click
        Dim fila = Seleccion
        If fila Is Nothing Then Return
        Dim id = CInt(fila("Id"))
        Dim version = CInt(fila("VersionFila"))
        Dim pregunta = $"¿Eliminar {fila("Codigo")} · {fila("Nombre")} del inventario?"
        If MessageBox.Show(Me, pregunta, "Confirmar eliminación", MessageBoxButtons.YesNo,
                           MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return
        Await EjecutarAsync(Async Function()
                                Await Task.Run(Sub() _servicio.Eliminar(id, version))
                                Await CargarAsync("Producto eliminado.")
                            End Function)
    End Sub

    Private Sub AlCerrar(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If _ocupado Then e.Cancel = True
    End Sub
End Class
