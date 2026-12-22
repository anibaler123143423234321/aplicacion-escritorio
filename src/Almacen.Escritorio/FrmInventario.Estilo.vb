Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Partial Public Class FrmInventario
    Private Sub ConfigurarTabla()
        Dim escala As Single = DeviceDpi / 96.0F
        Dim tinta = Color.FromArgb(23, 47, 66)
        With grdProductos
            .AutoGenerateColumns = False
            .RowTemplate.Height = CInt(41 * escala)
            .ColumnHeadersHeight = CInt(42 * escala)
            .ColumnHeadersDefaultCellStyle = New DataGridViewCellStyle With {
                .BackColor = Color.FromArgb(233, 240, 245), .ForeColor = tinta,
                .SelectionBackColor = Color.FromArgb(233, 240, 245), .SelectionForeColor = tinta,
                .Padding = New Padding(9, 0, 5, 0), .Font = lblBusqueda.Font
            }
            .DefaultCellStyle = New DataGridViewCellStyle With {
                .BackColor = Color.White, .ForeColor = tinta, .Padding = New Padding(9, 0, 5, 0),
                .SelectionBackColor = Color.FromArgb(219, 243, 238), .SelectionForeColor = tinta
            }
            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 251, 253)
        End With
        Columna("Codigo", "Código", 13)
        Columna("Nombre", "Producto", 26)
        Columna("Categoria", "Categoría", 17)
        Columna("Precio", "Precio (S/)", 13, "N2")
        Columna("Stock", "Stock", 9, "N0")
        Columna("StockMinimo", "Mínimo", 10, "N0")
        Columna("Estado", "Estado", 14)
    End Sub

    Private Sub Columna(campo As String, titulo As String, peso As Single, Optional formato As String = "")
        Dim columnaTexto As New DataGridViewTextBoxColumn With {
            .DataPropertyName = campo, .Name = campo, .HeaderText = titulo, .FillWeight = peso,
            .SortMode = DataGridViewColumnSortMode.Automatic
        }
        If formato <> "" Then
            columnaTexto.DefaultCellStyle.Format = formato
            columnaTexto.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            columnaTexto.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight
        End If
        grdProductos.Columns.Add(columnaTexto)
    End Sub

    Private Sub PintarEstado(sender As Object, e As DataGridViewCellFormattingEventArgs) Handles grdProductos.CellFormatting
        If e.ColumnIndex < 0 OrElse grdProductos.Columns(e.ColumnIndex).Name <> "Estado" Then Return
        Dim colorEstado As Color
        Select Case TryCast(e.Value, String)
            Case "Agotado"
                colorEstado = Color.FromArgb(160, 43, 51)
            Case "Stock bajo"
                colorEstado = Color.FromArgb(146, 76, 5)
            Case Else
                colorEstado = Color.FromArgb(6, 105, 83)
        End Select
        e.CellStyle.ForeColor = colorEstado
        e.CellStyle.SelectionForeColor = colorEstado
        e.CellStyle.Font = lblBusqueda.Font
    End Sub

    Private Sub DibujarCaja(sender As Object, e As PaintEventArgs) Handles pnlIcono.Paint
        Dim g = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.ScaleTransform(pnlIcono.Width / 50.0F, pnlIcono.Height / 50.0F)
        Using superior As New SolidBrush(Color.FromArgb(115, 238, 205)),
              izquierda As New SolidBrush(Color.FromArgb(48, 183, 157)),
              derecha As New SolidBrush(Color.FromArgb(17, 133, 125))
            g.FillPolygon(superior, {New Point(25, 2), New Point(47, 13), New Point(25, 24), New Point(3, 13)})
            g.FillPolygon(izquierda, {New Point(3, 15), New Point(24, 26), New Point(24, 48), New Point(3, 37)})
            g.FillPolygon(derecha, {New Point(26, 26), New Point(47, 15), New Point(47, 37), New Point(26, 48)})
        End Using
    End Sub
End Class
