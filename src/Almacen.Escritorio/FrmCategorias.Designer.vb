Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmCategorias
    Inherits Form

    <Global.System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.lblTitulo = New Label()
        Me.lblAyuda = New Label()
        Me.lstCategorias = New ListBox()
        Me.btnNueva = New Button()
        Me.btnEliminar = New Button()
        Me.lblAccion = New Label()
        Me.txtNombre = New TextBox()
        Me.btnGuardar = New Button()
        Me.lblEstado = New Label()
        Me.btnCerrar = New Button()
        Me.SuspendLayout()
        Me.lblTitulo.BackColor = Color.FromArgb(18, 41, 62)
        Me.lblTitulo.ForeColor = Color.White
        Me.lblTitulo.Font = New Font("Segoe UI", 16!, FontStyle.Bold)
        Me.lblTitulo.Location = New Point(0, 0)
        Me.lblTitulo.Size = New Size(552, 68)
        Me.lblTitulo.TextAlign = ContentAlignment.MiddleLeft
        Me.lblTitulo.Padding = New Padding(22, 0, 0, 0)
        Me.lblTitulo.Text = "Categorías"
        Me.lblAyuda.Location = New Point(24, 77)
        Me.lblAyuda.Size = New Size(504, 44)
        Me.lblAyuda.Text = "Selecciona una categoría para cambiar su nombre en todos sus productos. Solo se pueden eliminar categorías vacías."
        Me.lstCategorias.Location = New Point(26, 128)
        Me.lstCategorias.Size = New Size(350, 166)
        Me.lstCategorias.Name = "lstCategorias"
        Me.lstCategorias.AccessibleName = "Categorías del inventario"
        Me.lstCategorias.Font = New Font("Segoe UI", 12!)
        Me.lstCategorias.BorderStyle = BorderStyle.FixedSingle
        Me.lstCategorias.IntegralHeight = False
        Me.lstCategorias.HorizontalScrollbar = True
        Me.lstCategorias.TabIndex = 0
        Me.btnNueva.Location = New Point(392, 128)
        Me.btnNueva.Size = New Size(134, 40)
        Me.btnNueva.Text = "+  Nueva"
        Me.btnNueva.BackColor = Color.FromArgb(227, 243, 239)
        Me.btnNueva.ForeColor = Color.FromArgb(8, 119, 105)
        Me.btnNueva.FlatStyle = FlatStyle.Flat
        Me.btnNueva.FlatAppearance.BorderSize = 0
        Me.btnNueva.TabIndex = 1
        Me.btnEliminar.Location = New Point(392, 178)
        Me.btnEliminar.Size = New Size(134, 40)
        Me.btnEliminar.Text = "Eliminar"
        Me.btnEliminar.BackColor = Color.FromArgb(254, 240, 238)
        Me.btnEliminar.ForeColor = Color.FromArgb(172, 58, 60)
        Me.btnEliminar.FlatStyle = FlatStyle.Flat
        Me.btnEliminar.FlatAppearance.BorderSize = 0
        Me.btnEliminar.Enabled = False
        Me.btnEliminar.TabIndex = 2
        Me.lblAccion.Location = New Point(24, 310)
        Me.lblAccion.Size = New Size(500, 24)
        Me.lblAccion.Font = New Font("Segoe UI", 10!, FontStyle.Bold)
        Me.lblAccion.Text = "Nombre de la nueva categoría"
        Me.txtNombre.Location = New Point(26, 343)
        Me.txtNombre.Size = New Size(350, 30)
        Me.txtNombre.Font = New Font("Segoe UI", 12!)
        Me.txtNombre.MaxLength = 50
        Me.txtNombre.Name = "txtNombre"
        Me.txtNombre.AccessibleName = "Nombre de categoría"
        Me.txtNombre.TabIndex = 3
        Me.btnGuardar.Location = New Point(392, 337)
        Me.btnGuardar.Size = New Size(134, 40)
        Me.btnGuardar.BackColor = Color.FromArgb(8, 119, 105)
        Me.btnGuardar.ForeColor = Color.White
        Me.btnGuardar.FlatStyle = FlatStyle.Flat
        Me.btnGuardar.FlatAppearance.BorderSize = 0
        Me.btnGuardar.Text = "Crear"
        Me.btnGuardar.TabIndex = 4
        Me.lblEstado.Location = New Point(24, 390)
        Me.lblEstado.Size = New Size(350, 70)
        Me.lblEstado.UseMnemonic = False
        Me.btnCerrar.Location = New Point(392, 396)
        Me.btnCerrar.Size = New Size(134, 40)
        Me.btnCerrar.Text = "Cerrar"
        Me.btnCerrar.DialogResult = DialogResult.OK
        Me.btnCerrar.TabIndex = 5
        Me.AutoScaleDimensions = New SizeF(96!, 96!)
        Me.AutoScaleMode = AutoScaleMode.Dpi
        Me.BackColor = Color.White
        Me.ForeColor = Color.FromArgb(23, 47, 66)
        Me.ClientSize = New Size(552, 466)
        Me.Controls.Add(Me.lblTitulo)
        Me.Controls.Add(Me.lblAyuda)
        Me.Controls.Add(Me.lstCategorias)
        Me.Controls.Add(Me.btnNueva)
        Me.Controls.Add(Me.btnEliminar)
        Me.Controls.Add(Me.lblAccion)
        Me.Controls.Add(Me.txtNombre)
        Me.Controls.Add(Me.btnGuardar)
        Me.Controls.Add(Me.lblEstado)
        Me.Controls.Add(Me.btnCerrar)
        Me.Font = New Font("Segoe UI", 10!)
        Me.Name = "FrmCategorias"
        Me.Text = "Categorías"
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.ShowInTaskbar = False
        Me.StartPosition = FormStartPosition.CenterParent
        Me.AcceptButton = Me.btnGuardar
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

    Friend WithEvents lblTitulo As Label
    Friend WithEvents lblAyuda As Label
    Friend WithEvents lstCategorias As ListBox
    Friend WithEvents btnNueva As Button
    Friend WithEvents btnEliminar As Button
    Friend WithEvents lblAccion As Label
    Friend WithEvents txtNombre As TextBox
    Friend WithEvents btnGuardar As Button
    Friend WithEvents lblEstado As Label
    Friend WithEvents btnCerrar As Button
End Class
