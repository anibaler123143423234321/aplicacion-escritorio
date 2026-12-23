Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmProducto
    Inherits Form

    <Global.System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.pnlCabecera = New Panel()
        Me.lblTitulo = New Label()
        Me.lblCodigo = New Label()
        Me.txtCodigo = New TextBox()
        Me.lblCategoria = New Label()
        Me.cboCategoria = New ComboBox()
        Me.btnCatalogo = New Button()
        Me.lblNombre = New Label()
        Me.txtNombre = New TextBox()
        Me.lblPrecio = New Label()
        Me.txtPrecio = New TextBox()
        Me.lblStock = New Label()
        Me.txtStock = New TextBox()
        Me.lblMinimo = New Label()
        Me.txtMinimo = New TextBox()
        Me.lblAyuda = New Label()
        Me.lblError = New Label()
        Me.pnlPie = New Panel()
        Me.btnCancelar = New Button()
        Me.btnGuardar = New Button()
        Me.pnlCabecera.SuspendLayout()
        Me.pnlPie.SuspendLayout()
        Me.SuspendLayout()
        ' pnlCabecera
        Me.pnlCabecera.Controls.Add(Me.lblTitulo)
        Me.pnlCabecera.BackColor = Color.FromArgb(18, 41, 62)
        Me.pnlCabecera.Location = New Point(0, 0)
        Me.pnlCabecera.Name = "pnlCabecera"
        Me.pnlCabecera.Size = New Size(534, 74)
        Me.pnlCabecera.TabIndex = 0
        ' lblTitulo
        Me.lblTitulo.ForeColor = Color.FromArgb(255, 255, 255)
        Me.lblTitulo.Font = New Font("Segoe UI", 16!, FontStyle.Bold)
        Me.lblTitulo.TextAlign = ContentAlignment.MiddleLeft
        Me.lblTitulo.Text = "Nuevo producto"
        Me.lblTitulo.Location = New Point(24, 14)
        Me.lblTitulo.Name = "lblTitulo"
        Me.lblTitulo.Size = New Size(480, 44)
        Me.lblTitulo.TabIndex = 0
        ' lblCodigo
        Me.lblCodigo.ForeColor = Color.FromArgb(23, 47, 66)
        Me.lblCodigo.Font = New Font("Segoe UI", 10!, FontStyle.Bold)
        Me.lblCodigo.TextAlign = ContentAlignment.MiddleLeft
        Me.lblCodigo.Text = "Código"
        Me.lblCodigo.Location = New Point(28, 91)
        Me.lblCodigo.Name = "lblCodigo"
        Me.lblCodigo.Size = New Size(206, 26)
        Me.lblCodigo.TabIndex = 1
        ' txtCodigo
        Me.txtCodigo.Font = New Font("Segoe UI", 12!, FontStyle.Regular)
        Me.txtCodigo.BorderStyle = BorderStyle.FixedSingle
        Me.txtCodigo.Location = New Point(28, 121)
        Me.txtCodigo.Name = "txtCodigo"
        Me.txtCodigo.Size = New Size(206, 30)
        Me.txtCodigo.TabIndex = 2
        Me.txtCodigo.MaxLength = 20
        Me.txtCodigo.AccessibleName = "Código"
        Me.txtCodigo.CharacterCasing = CharacterCasing.Upper
        ' lblCategoria
        Me.lblCategoria.ForeColor = Color.FromArgb(23, 47, 66)
        Me.lblCategoria.Font = New Font("Segoe UI", 10!, FontStyle.Bold)
        Me.lblCategoria.TextAlign = ContentAlignment.MiddleLeft
        Me.lblCategoria.Text = "Categoría"
        Me.lblCategoria.Location = New Point(252, 91)
        Me.lblCategoria.Name = "lblCategoria"
        Me.lblCategoria.Size = New Size(254, 26)
        Me.lblCategoria.TabIndex = 3
        ' cboCategoria
        Me.cboCategoria.Font = New Font("Segoe UI", 12!, FontStyle.Regular)
        Me.cboCategoria.DropDownStyle = ComboBoxStyle.DropDownList
        Me.cboCategoria.DropDownWidth = 375
        Me.cboCategoria.Location = New Point(252, 121)
        Me.cboCategoria.Name = "cboCategoria"
        Me.cboCategoria.Size = New Size(206, 30)
        Me.cboCategoria.TabIndex = 4
        Me.cboCategoria.AccessibleName = "Categoría"
        Me.btnCatalogo.Name = "btnCatalogo"
        Me.btnCatalogo.AccessibleName = "Administrar categorías"
        Me.btnCatalogo.Text = "…"
        Me.btnCatalogo.Location = New Point(464, 118)
        Me.btnCatalogo.Size = New Size(42, 34)
        Me.btnCatalogo.TabIndex = 5
        Me.btnCatalogo.BackColor = Color.FromArgb(227, 243, 239)
        Me.btnCatalogo.ForeColor = Color.FromArgb(8, 119, 105)
        Me.btnCatalogo.FlatStyle = FlatStyle.Flat
        Me.btnCatalogo.FlatAppearance.BorderSize = 0
        ' lblNombre
        Me.lblNombre.ForeColor = Color.FromArgb(23, 47, 66)
        Me.lblNombre.Font = New Font("Segoe UI", 10!, FontStyle.Bold)
        Me.lblNombre.TextAlign = ContentAlignment.MiddleLeft
        Me.lblNombre.Text = "Nombre del producto"
        Me.lblNombre.Location = New Point(28, 168)
        Me.lblNombre.Name = "lblNombre"
        Me.lblNombre.Size = New Size(478, 26)
        Me.lblNombre.TabIndex = 5
        ' txtNombre
        Me.txtNombre.Font = New Font("Segoe UI", 12!, FontStyle.Regular)
        Me.txtNombre.BorderStyle = BorderStyle.FixedSingle
        Me.txtNombre.Location = New Point(28, 198)
        Me.txtNombre.Name = "txtNombre"
        Me.txtNombre.Size = New Size(478, 30)
        Me.txtNombre.TabIndex = 6
        Me.txtNombre.MaxLength = 100
        Me.txtNombre.AccessibleName = "Nombre del producto"
        ' lblPrecio
        Me.lblPrecio.ForeColor = Color.FromArgb(23, 47, 66)
        Me.lblPrecio.Font = New Font("Segoe UI", 10!, FontStyle.Bold)
        Me.lblPrecio.TextAlign = ContentAlignment.MiddleLeft
        Me.lblPrecio.Text = "Precio (S/)"
        Me.lblPrecio.Location = New Point(28, 245)
        Me.lblPrecio.Name = "lblPrecio"
        Me.lblPrecio.Size = New Size(168, 26)
        Me.lblPrecio.TabIndex = 7
        ' txtPrecio
        Me.txtPrecio.Font = New Font("Segoe UI", 12!, FontStyle.Regular)
        Me.txtPrecio.BorderStyle = BorderStyle.FixedSingle
        Me.txtPrecio.Location = New Point(28, 275)
        Me.txtPrecio.Name = "txtPrecio"
        Me.txtPrecio.Size = New Size(168, 30)
        Me.txtPrecio.TabIndex = 8
        Me.txtPrecio.MaxLength = 12
        Me.txtPrecio.AccessibleName = "Precio (S/)"
        ' lblStock
        Me.lblStock.ForeColor = Color.FromArgb(23, 47, 66)
        Me.lblStock.Font = New Font("Segoe UI", 10!, FontStyle.Bold)
        Me.lblStock.TextAlign = ContentAlignment.MiddleLeft
        Me.lblStock.Text = "Stock actual"
        Me.lblStock.Location = New Point(212, 245)
        Me.lblStock.Name = "lblStock"
        Me.lblStock.Size = New Size(138, 26)
        Me.lblStock.TabIndex = 9
        ' txtStock
        Me.txtStock.Font = New Font("Segoe UI", 12!, FontStyle.Regular)
        Me.txtStock.BorderStyle = BorderStyle.FixedSingle
        Me.txtStock.Location = New Point(212, 275)
        Me.txtStock.Name = "txtStock"
        Me.txtStock.Size = New Size(138, 30)
        Me.txtStock.TabIndex = 10
        Me.txtStock.MaxLength = 10
        Me.txtStock.AccessibleName = "Stock actual"
        ' lblMinimo
        Me.lblMinimo.ForeColor = Color.FromArgb(23, 47, 66)
        Me.lblMinimo.Font = New Font("Segoe UI", 10!, FontStyle.Bold)
        Me.lblMinimo.TextAlign = ContentAlignment.MiddleLeft
        Me.lblMinimo.Text = "Stock mínimo"
        Me.lblMinimo.Location = New Point(366, 245)
        Me.lblMinimo.Name = "lblMinimo"
        Me.lblMinimo.Size = New Size(140, 26)
        Me.lblMinimo.TabIndex = 11
        ' txtMinimo
        Me.txtMinimo.Font = New Font("Segoe UI", 12!, FontStyle.Regular)
        Me.txtMinimo.BorderStyle = BorderStyle.FixedSingle
        Me.txtMinimo.Location = New Point(366, 275)
        Me.txtMinimo.Name = "txtMinimo"
        Me.txtMinimo.Size = New Size(140, 30)
        Me.txtMinimo.TabIndex = 12
        Me.txtMinimo.MaxLength = 10
        Me.txtMinimo.AccessibleName = "Stock mínimo"
        ' lblAyuda
        Me.lblAyuda.ForeColor = Color.FromArgb(82, 104, 121)
        Me.lblAyuda.TextAlign = ContentAlignment.MiddleLeft
        Me.lblAyuda.Text = "El aviso de reposición aparece al llegar al stock mínimo."
        Me.lblAyuda.Location = New Point(28, 316)
        Me.lblAyuda.Name = "lblAyuda"
        Me.lblAyuda.Size = New Size(480, 30)
        Me.lblAyuda.TabIndex = 13
        ' lblError
        Me.lblError.ForeColor = Color.FromArgb(172, 58, 60)
        Me.lblError.TextAlign = ContentAlignment.MiddleLeft
        Me.lblError.Text = ""
        Me.lblError.Location = New Point(28, 350)
        Me.lblError.Name = "lblError"
        Me.lblError.Size = New Size(478, 70)
        Me.lblError.TabIndex = 14
        Me.lblError.UseMnemonic = False
        ' pnlPie
        Me.pnlPie.Controls.Add(Me.btnCancelar)
        Me.pnlPie.Controls.Add(Me.btnGuardar)
        Me.pnlPie.BackColor = Color.FromArgb(241, 245, 248)
        Me.pnlPie.Location = New Point(0, 426)
        Me.pnlPie.Name = "pnlPie"
        Me.pnlPie.Size = New Size(534, 82)
        Me.pnlPie.TabIndex = 15
        ' btnCancelar
        Me.btnCancelar.BackColor = Color.FromArgb(255, 255, 255)
        Me.btnCancelar.ForeColor = Color.FromArgb(23, 47, 66)
        Me.btnCancelar.Font = New Font("Segoe UI", 10!, FontStyle.Bold)
        Me.btnCancelar.FlatStyle = FlatStyle.Flat
        Me.btnCancelar.FlatAppearance.BorderSize = 0
        Me.btnCancelar.UseVisualStyleBackColor = False
        Me.btnCancelar.Cursor = Cursors.Hand
        Me.btnCancelar.Text = "Cancelar"
        Me.btnCancelar.Location = New Point(218, 19)
        Me.btnCancelar.Name = "btnCancelar"
        Me.btnCancelar.Size = New Size(120, 44)
        Me.btnCancelar.TabIndex = 0
        Me.btnCancelar.DialogResult = DialogResult.Cancel
        ' btnGuardar
        Me.btnGuardar.BackColor = Color.FromArgb(8, 119, 105)
        Me.btnGuardar.ForeColor = Color.FromArgb(255, 255, 255)
        Me.btnGuardar.Font = New Font("Segoe UI", 10!, FontStyle.Bold)
        Me.btnGuardar.FlatStyle = FlatStyle.Flat
        Me.btnGuardar.FlatAppearance.BorderSize = 0
        Me.btnGuardar.UseVisualStyleBackColor = False
        Me.btnGuardar.Cursor = Cursors.Hand
        Me.btnGuardar.Text = "Guardar"
        Me.btnGuardar.Location = New Point(350, 19)
        Me.btnGuardar.Name = "btnGuardar"
        Me.btnGuardar.Size = New Size(156, 44)
        Me.btnGuardar.TabIndex = 1
        ' FrmProducto
        Me.AutoScaleDimensions = New SizeF(96!, 96!)
        Me.AutoScaleMode = AutoScaleMode.Dpi
        Me.BackColor = Color.FromArgb(255, 255, 255)
        Me.ClientSize = New Size(534, 508)
        Me.Controls.Add(Me.pnlCabecera)
        Me.Controls.Add(Me.lblCodigo)
        Me.Controls.Add(Me.txtCodigo)
        Me.Controls.Add(Me.lblCategoria)
        Me.Controls.Add(Me.cboCategoria)
        Me.Controls.Add(Me.btnCatalogo)
        Me.Controls.Add(Me.lblNombre)
        Me.Controls.Add(Me.txtNombre)
        Me.Controls.Add(Me.lblPrecio)
        Me.Controls.Add(Me.txtPrecio)
        Me.Controls.Add(Me.lblStock)
        Me.Controls.Add(Me.txtStock)
        Me.Controls.Add(Me.lblMinimo)
        Me.Controls.Add(Me.txtMinimo)
        Me.Controls.Add(Me.lblAyuda)
        Me.Controls.Add(Me.lblError)
        Me.Controls.Add(Me.pnlPie)
        Me.Font = New Font("Segoe UI", 10!, FontStyle.Regular)
        Me.ForeColor = Color.FromArgb(23, 47, 66)
        Me.Name = "FrmProducto"
        Me.Text = "Nuevo producto"
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.ShowInTaskbar = False
        Me.StartPosition = FormStartPosition.CenterParent
        Me.AcceptButton = Me.btnGuardar
        Me.CancelButton = Me.btnCancelar
        Me.pnlPie.ResumeLayout(False)
        Me.pnlCabecera.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents pnlCabecera As Panel
    Friend WithEvents lblTitulo As Label
    Friend WithEvents lblCodigo As Label
    Friend WithEvents txtCodigo As TextBox
    Friend WithEvents lblCategoria As Label
    Friend WithEvents cboCategoria As ComboBox
    Friend WithEvents btnCatalogo As Button
    Friend WithEvents lblNombre As Label
    Friend WithEvents txtNombre As TextBox
    Friend WithEvents lblPrecio As Label
    Friend WithEvents txtPrecio As TextBox
    Friend WithEvents lblStock As Label
    Friend WithEvents txtStock As TextBox
    Friend WithEvents lblMinimo As Label
    Friend WithEvents txtMinimo As TextBox
    Friend WithEvents lblAyuda As Label
    Friend WithEvents lblError As Label
    Friend WithEvents pnlPie As Panel
    Friend WithEvents btnCancelar As Button
    Friend WithEvents btnGuardar As Button
End Class
