Imports System.Collections.Generic
Imports System.Data
Imports System.Data.SqlClient
Imports Almacen.Datos
Imports Almacen.Entidades

Public NotInheritable Class InventarioServicio
    Private ReadOnly _productos As ProductoRepositorio
    Private ReadOnly _categorias As CategoriaRepositorio
    Private Const Conflicto As String =
        "El producto cambió o ya se eliminó. Actualiza la lista antes de continuar."

    Public Sub New(cadena As String)
        _productos = New ProductoRepositorio(cadena)
        _categorias = New CategoriaRepositorio(cadena)
    End Sub

    Public Sub PrepararLocalDB()
        _productos.PrepararLocalDB()
    End Sub

    Public Function Listar(Optional filtro As String = "", Optional soloBajo As Boolean = False) As DataTable
        filtro = If(filtro, "").Trim()
        If filtro.Length > 100 Then Throw New ArgumentException("La búsqueda admite hasta 100 caracteres.")
        Dim tabla = _productos.Listar(filtro, soloBajo)
        tabla.Columns.Add("Estado", GetType(String))
        For Each fila As DataRow In tabla.Rows
            fila("Estado") = EstadoStock(CInt(fila("Stock")), CInt(fila("StockMinimo")))
        Next
        Return tabla
    End Function

    Public Function Obtener(id As Integer) As Producto
        If id <= 0 Then Throw New ArgumentException("Selecciona un producto válido.")
        Dim actual = _productos.Obtener(id)
        If actual Is Nothing Then Throw New InvalidOperationException(Conflicto)
        Return actual
    End Function

    Public Function Guardar(producto As Producto) As Integer
        Validar(producto)
        Try
            If producto.Id = 0 Then Return _productos.Insertar(producto)
            If Not _productos.Actualizar(producto) Then Throw New InvalidOperationException(Conflicto)
            Return producto.Id
        Catch ex As SqlException When ex.Number = 2601 OrElse ex.Number = 2627
            ' La restricción UNIQUE también protege dos inserciones simultáneas.
            Throw New ArgumentException("El código ya está registrado. Escribe otro.", NameOf(producto.Codigo), ex)
        Catch ex As SqlException When ex.Number = 547
            Throw New ArgumentException("La categoría ya no está disponible. Actualiza la lista.", NameOf(producto.CategoriaId), ex)
        End Try
    End Function

    Public Sub Eliminar(id As Integer, version As Integer)
        If id <= 0 OrElse version <= 0 Then Throw New ArgumentException("Selecciona un producto válido.")
        If Not _productos.Eliminar(id, version) Then Throw New InvalidOperationException(Conflicto)
    End Sub

    Public Function ListarCategorias() As List(Of Categoria)
        Return _categorias.Listar()
    End Function

    Public Function GuardarCategoria(nombre As String, Optional original As Categoria = Nothing) As Integer
        Dim valor = ValidarNombreCategoria(nombre)
        Try
            If original Is Nothing Then Return _categorias.Insertar(valor)
            If Not _categorias.Renombrar(original, valor) Then
                Throw New InvalidOperationException("La categoría cambió. Vuelve a abrir la lista.")
            End If
            Return original.Id
        Catch ex As SqlException When ex.Number = 2601 OrElse ex.Number = 2627
            Throw New ArgumentException("Ya existe una categoría con ese nombre.", NameOf(nombre), ex)
        End Try
    End Function

    Public Sub EliminarCategoria(original As Categoria)
        If original Is Nothing Then Throw New ArgumentException("Selecciona una categoría.")
        Try
            If Not _categorias.Eliminar(original) Then
                Throw New InvalidOperationException("La categoría cambió. Vuelve a abrir la lista.")
            End If
        Catch ex As SqlException When ex.Number = 547
            Throw New InvalidOperationException("Hay productos en esta categoría. Reasígnalos antes de eliminarla.", ex)
        End Try
    End Sub
End Class
