Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmInventario
    Inherits Form

    <Global.System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.pnlCabecera = New Panel()
        Me.pnlIcono = New Panel()
        Me.lblTitulo = New Label()
        Me.lblSubtitulo = New Label()
        Me.btnCategorias = New Button()
        Me.btnNuevo = New Button()
        Me.panelTotales = New TableLayoutPanel()
        Me.pnlProductos = New Panel()
        Me.lblTitProductos = New Label()
        Me.lblProductos = New Label()
        Me.pnlUnidades = New Panel()
        Me.lblTitUnidades = New Label()
        Me.lblUnidades = New Label()
        Me.pnlReposicion = New Panel()
        Me.lblTitReposicion = New Label()
        Me.lblReposicion = New Label()
        Me.pnlValor = New Panel()
        Me.lblTitValor = New Label()
        Me.lblValor = New Label()
        Me.pnlLista = New Panel()
        Me.lblBusqueda = New Label()
        Me.txtFiltro = New TextBox()
        Me.btnBuscar = New Button()
        Me.btnLimpiar = New Button()
        Me.chkBajo = New CheckBox()
        Me.btnActualizar = New Button()
        Me.grdProductos = New DataGridView()
        Me.lblEstado = New Label()
        Me.btnEditar = New Button()
        Me.btnEliminar = New Button()
        Me.pnlCabecera.SuspendLayout()
        Me.panelTotales.SuspendLayout()
        Me.pnlProductos.SuspendLayout()
        Me.pnlUnidades.SuspendLayout()
        Me.pnlReposicion.SuspendLayout()
        Me.pnlValor.SuspendLayout()
        Me.pnlLista.SuspendLayout()
        CType(Me.grdProductos, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        ' pnlCabecera
        Me.pnlCabecera.Controls.Add(Me.pnlIcono)
        Me.pnlCabecera.Controls.Add(Me.lblTitulo)
        Me.pnlCabecera.Controls.Add(Me.lblSubtitulo)
        Me.pnlCabecera.Controls.Add(Me.btnCategorias)
        Me.pnlCabecera.Controls.Add(Me.btnNuevo)
        Me.pnlCabecera.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Me.pnlCabecera.BackColor = Color.FromArgb(18, 41, 62)
        Me.pnlCabecera.Location = New Point(0, 0)
        Me.pnlCabecera.Name = "pnlCabecera"
        Me.pnlCabecera.Size = New Size(1120, 92)
        Me.pnlCabecera.TabIndex = 0
        ' pnlIcono
        Me.pnlIcono.Location = New Point(24, 21)
        Me.pnlIcono.Name = "pnlIcono"
        Me.pnlIcono.Size = New Size(50, 50)
        Me.pnlIcono.TabIndex = 0
        ' lblTitulo
        Me.lblTitulo.ForeColor = Color.FromArgb(255, 255, 255)
        Me.lblTitulo.Font = New Font("Segoe UI", 20!, FontStyle.Bold)
        Me.lblTitulo.TextAlign = ContentAlignment.MiddleLeft
        Me.lblTitulo.Text = "Almacén"
        Me.lblTitulo.Location = New Point(86, 11)
        Me.lblTitulo.Name = "lblTitulo"
        Me.lblTitulo.Size = New Size(400, 40)
        Me.lblTitulo.TabIndex = 1
        ' lblSubtitulo
        Me.lblSubtitulo.ForeColor = Color.FromArgb(193, 214, 226)
        Me.lblSubtitulo.TextAlign = ContentAlignment.MiddleLeft
        Me.lblSubtitulo.Text = "Inventario de productos"
        Me.lblSubtitulo.Location = New Point(88, 50)
        Me.lblSubtitulo.Name = "lblSubtitulo"
        Me.lblSubtitulo.Size = New Size(400, 27)
        Me.lblSubtitulo.TabIndex = 2
        ' btnCategorias
        Me.btnCategorias.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Me.btnCategorias.BackColor = Color.FromArgb(40, 68, 87)
        Me.btnCategorias.ForeColor = Color.White
        Me.btnCategorias.Font = New Font("Segoe UI", 10!, FontStyle.Bold)
        Me.btnCategorias.FlatStyle = FlatStyle.Flat
        Me.btnCategorias.FlatAppearance.BorderSize = 0
        Me.btnCategorias.Cursor = Cursors.Hand
        Me.btnCategorias.Text = "Categorías"
        Me.btnCategorias.Location = New Point(744, 24)
        Me.btnCategorias.Name = "btnCategorias"
        Me.btnCategorias.Size = New Size(146, 44)
        Me.btnCategorias.TabIndex = 4
        ' btnNuevo
        Me.btnNuevo.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Me.btnNuevo.BackColor = Color.FromArgb(101, 228, 196)
        Me.btnNuevo.ForeColor = Color.FromArgb(18, 41, 62)
        Me.btnNuevo.Font = New Font("Segoe UI", 10!, FontStyle.Bold)
        Me.btnNuevo.FlatStyle = FlatStyle.Flat
        Me.btnNuevo.FlatAppearance.BorderSize = 0
        Me.btnNuevo.UseVisualStyleBackColor = False
        Me.btnNuevo.Cursor = Cursors.Hand
        Me.btnNuevo.Text = "+  Nuevo producto"
        Me.btnNuevo.Location = New Point(904, 24)
        Me.btnNuevo.Name = "btnNuevo"
        Me.btnNuevo.Size = New Size(188, 44)
        Me.btnNuevo.TabIndex = 3
        ' panelTotales
        Me.panelTotales.Controls.Add(Me.pnlProductos, 0, 0)
        Me.panelTotales.Controls.Add(Me.pnlUnidades, 1, 0)
        Me.panelTotales.Controls.Add(Me.pnlReposicion, 2, 0)
        Me.panelTotales.Controls.Add(Me.pnlValor, 3, 0)
        Me.panelTotales.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Me.panelTotales.Location = New Point(22, 106)
        Me.panelTotales.Name = "panelTotales"
        Me.panelTotales.Size = New Size(1076, 106)
        Me.panelTotales.TabIndex = 1
        Me.panelTotales.ColumnCount = 4
        Me.panelTotales.RowCount = 1
        Me.panelTotales.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 22!))
        Me.panelTotales.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 22!))
        Me.panelTotales.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 22!))
        Me.panelTotales.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 34!))
        Me.panelTotales.RowStyles.Add(New RowStyle(SizeType.Percent, 100!))
        ' pnlProductos
        Me.pnlProductos.Controls.Add(Me.lblTitProductos)
        Me.pnlProductos.Controls.Add(Me.lblProductos)
        Me.pnlProductos.BackColor = Color.FromArgb(255, 255, 255)
        Me.pnlProductos.Location = New Point(6, 6)
        Me.pnlProductos.Name = "pnlProductos"
        Me.pnlProductos.Size = New Size(224, 94)
        Me.pnlProductos.TabIndex = 0
        Me.pnlProductos.Dock = DockStyle.Fill
        Me.pnlProductos.Margin = New Padding(6)
        ' lblTitProductos
        Me.lblTitProductos.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Me.lblTitProductos.ForeColor = Color.FromArgb(82, 104, 121)
        Me.lblTitProductos.TextAlign = ContentAlignment.MiddleLeft
        Me.lblTitProductos.Text = "Productos"
        Me.lblTitProductos.Location = New Point(17, 10)
        Me.lblTitProductos.Name = "lblTitProductos"
        Me.lblTitProductos.Size = New Size(194, 26)
        Me.lblTitProductos.TabIndex = 0
        ' lblProductos
        Me.lblProductos.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Me.lblProductos.ForeColor = Color.FromArgb(23, 47, 66)
        Me.lblProductos.Font = New Font("Segoe UI", 19!, FontStyle.Bold)
        Me.lblProductos.TextAlign = ContentAlignment.MiddleLeft
        Me.lblProductos.Text = "—"
        Me.lblProductos.Location = New Point(15, 36)
        Me.lblProductos.Name = "lblProductos"
        Me.lblProductos.Size = New Size(198, 45)
        Me.lblProductos.TabIndex = 1
        ' pnlUnidades
        Me.pnlUnidades.Controls.Add(Me.lblTitUnidades)
        Me.pnlUnidades.Controls.Add(Me.lblUnidades)
        Me.pnlUnidades.BackColor = Color.FromArgb(255, 255, 255)
        Me.pnlUnidades.Location = New Point(242, 6)
        Me.pnlUnidades.Name = "pnlUnidades"
        Me.pnlUnidades.Size = New Size(224, 94)
        Me.pnlUnidades.TabIndex = 1
        Me.pnlUnidades.Dock = DockStyle.Fill
        Me.pnlUnidades.Margin = New Padding(6)
        ' lblTitUnidades
        Me.lblTitUnidades.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Me.lblTitUnidades.ForeColor = Color.FromArgb(82, 104, 121)
        Me.lblTitUnidades.TextAlign = ContentAlignment.MiddleLeft
        Me.lblTitUnidades.Text = "Unidades en stock"
        Me.lblTitUnidades.Location = New Point(17, 10)
        Me.lblTitUnidades.Name = "lblTitUnidades"
        Me.lblTitUnidades.Size = New Size(194, 26)
        Me.lblTitUnidades.TabIndex = 0
        ' lblUnidades
        Me.lblUnidades.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Me.lblUnidades.ForeColor = Color.FromArgb(23, 47, 66)
        Me.lblUnidades.Font = New Font("Segoe UI", 19!, FontStyle.Bold)
        Me.lblUnidades.TextAlign = ContentAlignment.MiddleLeft
        Me.lblUnidades.Text = "—"
        Me.lblUnidades.Location = New Point(15, 36)
        Me.lblUnidades.Name = "lblUnidades"
        Me.lblUnidades.Size = New Size(198, 45)
        Me.lblUnidades.TabIndex = 1
        ' pnlReposicion
        Me.pnlReposicion.Controls.Add(Me.lblTitReposicion)
        Me.pnlReposicion.Controls.Add(Me.lblReposicion)
        Me.pnlReposicion.BackColor = Color.FromArgb(255, 255, 255)
        Me.pnlReposicion.Location = New Point(478, 6)
        Me.pnlReposicion.Name = "pnlReposicion"
        Me.pnlReposicion.Size = New Size(224, 94)
        Me.pnlReposicion.TabIndex = 2
        Me.pnlReposicion.Dock = DockStyle.Fill
        Me.pnlReposicion.Margin = New Padding(6)
        ' lblTitReposicion
        Me.lblTitReposicion.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Me.lblTitReposicion.ForeColor = Color.FromArgb(82, 104, 121)
        Me.lblTitReposicion.TextAlign = ContentAlignment.MiddleLeft
        Me.lblTitReposicion.Text = "Por reponer"
        Me.lblTitReposicion.Location = New Point(17, 10)
        Me.lblTitReposicion.Name = "lblTitReposicion"
        Me.lblTitReposicion.Size = New Size(194, 26)
        Me.lblTitReposicion.TabIndex = 0
        ' lblReposicion
        Me.lblReposicion.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Me.lblReposicion.ForeColor = Color.FromArgb(171, 89, 11)
        Me.lblReposicion.Font = New Font("Segoe UI", 19!, FontStyle.Bold)
        Me.lblReposicion.TextAlign = ContentAlignment.MiddleLeft
        Me.lblReposicion.Text = "—"
        Me.lblReposicion.Location = New Point(15, 36)
        Me.lblReposicion.Name = "lblReposicion"
        Me.lblReposicion.Size = New Size(198, 45)
        Me.lblReposicion.TabIndex = 1
        ' pnlValor
        Me.pnlValor.Controls.Add(Me.lblTitValor)
        Me.pnlValor.Controls.Add(Me.lblValor)
        Me.pnlValor.BackColor = Color.FromArgb(255, 255, 255)
        Me.pnlValor.Location = New Point(714, 6)
        Me.pnlValor.Name = "pnlValor"
        Me.pnlValor.Size = New Size(354, 94)
        Me.pnlValor.TabIndex = 3
        Me.pnlValor.Dock = DockStyle.Fill
        Me.pnlValor.Margin = New Padding(6)
        ' lblTitValor
        Me.lblTitValor.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Me.lblTitValor.ForeColor = Color.FromArgb(82, 104, 121)
        Me.lblTitValor.TextAlign = ContentAlignment.MiddleLeft
        Me.lblTitValor.Text = "Valor en stock"
        Me.lblTitValor.Location = New Point(17, 10)
        Me.lblTitValor.Name = "lblTitValor"
        Me.lblTitValor.Size = New Size(324, 26)
        Me.lblTitValor.TabIndex = 0
        ' lblValor
        Me.lblValor.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Me.lblValor.ForeColor = Color.FromArgb(8, 119, 105)
        Me.lblValor.Font = New Font("Segoe UI", 17!, FontStyle.Bold)
        Me.lblValor.TextAlign = ContentAlignment.MiddleLeft
        Me.lblValor.Text = "—"
        Me.lblValor.Location = New Point(15, 36)
        Me.lblValor.Name = "lblValor"
        Me.lblValor.Size = New Size(328, 45)
        Me.lblValor.TabIndex = 1
        ' pnlLista
        Me.pnlLista.Controls.Add(Me.lblBusqueda)
        Me.pnlLista.Controls.Add(Me.txtFiltro)
        Me.pnlLista.Controls.Add(Me.btnBuscar)
        Me.pnlLista.Controls.Add(Me.btnLimpiar)
        Me.pnlLista.Controls.Add(Me.chkBajo)
        Me.pnlLista.Controls.Add(Me.btnActualizar)
        Me.pnlLista.Controls.Add(Me.grdProductos)
        Me.pnlLista.Controls.Add(Me.lblEstado)
        Me.pnlLista.Controls.Add(Me.btnEditar)
        Me.pnlLista.Controls.Add(Me.btnEliminar)
        Me.pnlLista.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom
        Me.pnlLista.BackColor = Color.FromArgb(255, 255, 255)
        Me.pnlLista.Location = New Point(28, 226)
        Me.pnlLista.Name = "pnlLista"
        Me.pnlLista.Size = New Size(1064, 456)
        Me.pnlLista.TabIndex = 2
        ' lblBusqueda
        Me.lblBusqueda.ForeColor = Color.FromArgb(82, 104, 121)
        Me.lblBusqueda.Font = New Font("Segoe UI", 9!, FontStyle.Bold)
        Me.lblBusqueda.TextAlign = ContentAlignment.MiddleLeft
        Me.lblBusqueda.Text = "Código, nombre o categoría"
        Me.lblBusqueda.Location = New Point(20, 9)
        Me.lblBusqueda.Name = "lblBusqueda"
        Me.lblBusqueda.Size = New Size(400, 24)
        Me.lblBusqueda.TabIndex = 0
        ' txtFiltro
        Me.txtFiltro.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Me.txtFiltro.Font = New Font("Segoe UI", 12!, FontStyle.Regular)
        Me.txtFiltro.BorderStyle = BorderStyle.FixedSingle
        Me.txtFiltro.Location = New Point(20, 36)
        Me.txtFiltro.Name = "txtFiltro"
        Me.txtFiltro.Size = New Size(435, 30)
        Me.txtFiltro.TabIndex = 1
        Me.txtFiltro.MaxLength = 100
        Me.txtFiltro.AccessibleName = "Buscar por código, nombre o categoría"
        ' btnBuscar
        Me.btnBuscar.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Me.btnBuscar.BackColor = Color.FromArgb(8, 119, 105)
        Me.btnBuscar.ForeColor = Color.FromArgb(255, 255, 255)
        Me.btnBuscar.Font = New Font("Segoe UI", 10!, FontStyle.Bold)
        Me.btnBuscar.FlatStyle = FlatStyle.Flat
        Me.btnBuscar.FlatAppearance.BorderSize = 0
        Me.btnBuscar.UseVisualStyleBackColor = False
        Me.btnBuscar.Cursor = Cursors.Hand
        Me.btnBuscar.Text = "Buscar"
        Me.btnBuscar.Location = New Point(467, 31)
        Me.btnBuscar.Name = "btnBuscar"
        Me.btnBuscar.Size = New Size(95, 38)
        Me.btnBuscar.TabIndex = 2
        ' btnLimpiar
        Me.btnLimpiar.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Me.btnLimpiar.BackColor = Color.FromArgb(241, 245, 248)
        Me.btnLimpiar.ForeColor = Color.FromArgb(23, 47, 66)
        Me.btnLimpiar.Font = New Font("Segoe UI", 10!, FontStyle.Bold)
        Me.btnLimpiar.FlatStyle = FlatStyle.Flat
        Me.btnLimpiar.FlatAppearance.BorderSize = 0
        Me.btnLimpiar.UseVisualStyleBackColor = False
        Me.btnLimpiar.Cursor = Cursors.Hand
        Me.btnLimpiar.Text = "Limpiar"
        Me.btnLimpiar.Location = New Point(570, 31)
        Me.btnLimpiar.Name = "btnLimpiar"
        Me.btnLimpiar.Size = New Size(90, 38)
        Me.btnLimpiar.TabIndex = 3
        ' chkBajo
        Me.chkBajo.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Me.chkBajo.ForeColor = Color.FromArgb(23, 47, 66)
        Me.chkBajo.Text = "Solo por reponer"
        Me.chkBajo.Location = New Point(694, 30)
        Me.chkBajo.Name = "chkBajo"
        Me.chkBajo.Size = New Size(198, 40)
        Me.chkBajo.TabIndex = 4
        ' btnActualizar
        Me.btnActualizar.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        Me.btnActualizar.BackColor = Color.FromArgb(241, 245, 248)
        Me.btnActualizar.ForeColor = Color.FromArgb(23, 47, 66)
        Me.btnActualizar.Font = New Font("Segoe UI", 10!, FontStyle.Bold)
        Me.btnActualizar.FlatStyle = FlatStyle.Flat
        Me.btnActualizar.FlatAppearance.BorderSize = 0
        Me.btnActualizar.UseVisualStyleBackColor = False
        Me.btnActualizar.Cursor = Cursors.Hand
        Me.btnActualizar.Text = "Actualizar"
        Me.btnActualizar.Location = New Point(914, 31)
        Me.btnActualizar.Name = "btnActualizar"
        Me.btnActualizar.Size = New Size(130, 38)
        Me.btnActualizar.TabIndex = 5
        ' grdProductos
        Me.grdProductos.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right Or AnchorStyles.Bottom
        Me.grdProductos.BackColor = Color.FromArgb(255, 255, 255)
        Me.grdProductos.Location = New Point(0, 86)
        Me.grdProductos.Name = "grdProductos"
        Me.grdProductos.Size = New Size(1064, 300)
        Me.grdProductos.TabIndex = 6
        Me.grdProductos.AllowUserToAddRows = False
        Me.grdProductos.AllowUserToDeleteRows = False
        Me.grdProductos.AllowUserToResizeRows = False
        Me.grdProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Me.grdProductos.BorderStyle = BorderStyle.None
        Me.grdProductos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        Me.grdProductos.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
        Me.grdProductos.ColumnHeadersHeight = 42
        Me.grdProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.grdProductos.EnableHeadersVisualStyles = False
        Me.grdProductos.GridColor = Color.FromArgb(229, 237, 241)
        Me.grdProductos.MultiSelect = False
        Me.grdProductos.ReadOnly = True
        Me.grdProductos.RowHeadersVisible = False
        Me.grdProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        Me.grdProductos.AccessibleName = "Productos del inventario"
        ' lblEstado
        Me.lblEstado.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        Me.lblEstado.ForeColor = Color.FromArgb(82, 104, 121)
        Me.lblEstado.TextAlign = ContentAlignment.MiddleLeft
        Me.lblEstado.Text = "Abriendo el inventario…"
        Me.lblEstado.Location = New Point(20, 395)
        Me.lblEstado.Name = "lblEstado"
        Me.lblEstado.Size = New Size(770, 50)
        Me.lblEstado.TabIndex = 7
        Me.lblEstado.UseMnemonic = False
        ' btnEditar
        Me.btnEditar.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        Me.btnEditar.BackColor = Color.FromArgb(227, 243, 239)
        Me.btnEditar.ForeColor = Color.FromArgb(8, 119, 105)
        Me.btnEditar.Font = New Font("Segoe UI", 10!, FontStyle.Bold)
        Me.btnEditar.FlatStyle = FlatStyle.Flat
        Me.btnEditar.FlatAppearance.BorderSize = 0
        Me.btnEditar.UseVisualStyleBackColor = False
        Me.btnEditar.Cursor = Cursors.Hand
        Me.btnEditar.Text = "Editar"
        Me.btnEditar.Location = New Point(812, 401)
        Me.btnEditar.Name = "btnEditar"
        Me.btnEditar.Size = New Size(108, 40)
        Me.btnEditar.TabIndex = 8
        ' btnEliminar
        Me.btnEliminar.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        Me.btnEliminar.BackColor = Color.FromArgb(254, 240, 238)
        Me.btnEliminar.ForeColor = Color.FromArgb(172, 58, 60)
        Me.btnEliminar.Font = New Font("Segoe UI", 10!, FontStyle.Bold)
        Me.btnEliminar.FlatStyle = FlatStyle.Flat
        Me.btnEliminar.FlatAppearance.BorderSize = 0
        Me.btnEliminar.UseVisualStyleBackColor = False
        Me.btnEliminar.Cursor = Cursors.Hand
        Me.btnEliminar.Text = "Eliminar"
        Me.btnEliminar.Location = New Point(932, 401)
        Me.btnEliminar.Name = "btnEliminar"
        Me.btnEliminar.Size = New Size(112, 40)
        Me.btnEliminar.TabIndex = 9
        ' FrmInventario
        Me.AutoScaleDimensions = New SizeF(96!, 96!)
        Me.AutoScaleMode = AutoScaleMode.Dpi
        Me.BackColor = Color.FromArgb(241, 245, 248)
        Me.ClientSize = New Size(1120, 708)
        Me.Controls.Add(Me.pnlCabecera)
        Me.Controls.Add(Me.panelTotales)
        Me.Controls.Add(Me.pnlLista)
        Me.Font = New Font("Segoe UI", 10!, FontStyle.Regular)
        Me.ForeColor = Color.FromArgb(23, 47, 66)
        Me.Name = "FrmInventario"
        Me.Text = "Almacén  |  Inventario de productos"
        Me.MinimumSize = New Size(960, 620)
        Me.StartPosition = FormStartPosition.CenterScreen
        CType(Me.grdProductos, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlLista.ResumeLayout(False)
        Me.pnlLista.PerformLayout()
        Me.pnlValor.ResumeLayout(False)
        Me.pnlReposicion.ResumeLayout(False)
        Me.pnlUnidades.ResumeLayout(False)
        Me.pnlProductos.ResumeLayout(False)
        Me.panelTotales.ResumeLayout(False)
        Me.pnlCabecera.ResumeLayout(False)
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents pnlCabecera As Panel
    Friend WithEvents pnlIcono As Panel
    Friend WithEvents lblTitulo As Label
    Friend WithEvents lblSubtitulo As Label
    Friend WithEvents btnCategorias As Button
    Friend WithEvents btnNuevo As Button
    Friend WithEvents panelTotales As TableLayoutPanel
    Friend WithEvents pnlProductos As Panel
    Friend WithEvents lblTitProductos As Label
    Friend WithEvents lblProductos As Label
    Friend WithEvents pnlUnidades As Panel
    Friend WithEvents lblTitUnidades As Label
    Friend WithEvents lblUnidades As Label
    Friend WithEvents pnlReposicion As Panel
    Friend WithEvents lblTitReposicion As Label
    Friend WithEvents lblReposicion As Label
    Friend WithEvents pnlValor As Panel
    Friend WithEvents lblTitValor As Label
    Friend WithEvents lblValor As Label
    Friend WithEvents pnlLista As Panel
    Friend WithEvents lblBusqueda As Label
    Friend WithEvents txtFiltro As TextBox
    Friend WithEvents btnBuscar As Button
    Friend WithEvents btnLimpiar As Button
    Friend WithEvents chkBajo As CheckBox
    Friend WithEvents btnActualizar As Button
    Friend WithEvents grdProductos As DataGridView
    Friend WithEvents lblEstado As Label
    Friend WithEvents btnEditar As Button
    Friend WithEvents btnEliminar As Button
End Class
