Imports System.Data.SqlClient
Imports Almacen.Entidades
Imports Almacen.Negocio

Friend Module Pruebas
    Private _comprobaciones As Integer

    Public Function Main(args As String()) As Integer
        Try
            ProbarReglas()
            If args.Length = 1 AndAlso args(0) = "--sql" Then
                ProbarSql()
            ElseIf args.Length <> 0 Then
                Throw New ArgumentException("Uso: Almacen.Pruebas.exe [--sql]")
            End If
            Console.WriteLine($"{_comprobaciones} comprobaciones correctas.")
            Return 0
        Catch ex As Exception
            Console.Error.WriteLine(ex.ToString())
            Return 1
        End Try
    End Function

    Private Sub Verificar(condicion As Boolean, caso As String)
        If Not condicion Then Throw New Exception("Falló la prueba de " & caso)
        _comprobaciones += 1
        Console.WriteLine("OK  " & caso)
    End Sub

    Private Sub EsperarError(Of T As Exception)(operacion As Action, caso As String)
        Try
            operacion()
        Catch ex As Exception When TypeOf ex Is T
            Verificar(True, caso)
            Return
        End Try
        Throw New Exception("No se rechazó el caso de " & caso)
    End Sub

    Private Sub ProbarReglas()
        Dim normal = New Producto("  usb-01 ", "  Memoria ", 3, 29.9D, 7, 3)
        Validar(normal)
        Verificar(normal.Codigo = "USB-01" AndAlso normal.Nombre = "Memoria" AndAlso
                  normal.CategoriaId = 3, "normalización")
        Verificar(normal.Id = 0 AndAlso normal.VersionFila = 0, "identidad de un producto nuevo")
        Validar(New Producto("A", "B", 1, PrecioMaximo, 0, 0))
        Verificar(EstadoStock(0, 0) = "Agotado", "sin existencias")
        Verificar(EstadoStock(5, 5) = "Stock bajo", "límite de reposición")
        Verificar(EstadoStock(1, 5) = "Stock bajo", "por debajo del mínimo")
        Verificar(EstadoStock(6, 5) = "Disponible", "existencias suficientes")
        Rechazar(New Producto(Nothing, "A", 1, 1D, 0, 0), "código vacío")
        Rechazar(New Producto("XX 01", "A", 1, 1D, 0, 0), "código con espacios")
        Rechazar(New Producto(New String("A"c, 21), "A", 1, 1D, 0, 0), "código largo")
        Rechazar(New Producto("A", " ", 1, 1D, 0, 0), "nombre vacío")
        Rechazar(New Producto("A", New String("A"c, 101), 1, 1D, 0, 0), "nombre largo")
        Rechazar(New Producto("A", "B", 0, 1D, 0, 0), "falta la categoría")
        Rechazar(New Producto("A", "B", -1, 1D, 0, 0), "identificador de categoría negativo")
        Verificar(ValidarNombreCategoria("  Audio  ") = "Audio", "espacios del nombre")
        EsperarError(Of ArgumentException)(Sub() ValidarNombreCategoria("   "), "categoría vacía")
        EsperarError(Of ArgumentException)(Sub() ValidarNombreCategoria(New String("A"c, 51)), "categoría larga")
        Rechazar(New Producto("A", "B", 1, 0D, 0, 0), "precio cero")
        Rechazar(New Producto("A", "B", 1, -1D, 0, 0), "precio negativo")
        Rechazar(New Producto("A", "B", 1, 1.001D, 0, 0), "exceso de decimales")
        Rechazar(New Producto("A", "B", 1, PrecioMaximo + 0.01D, 0, 0), "desbordamiento de precio")
        Rechazar(New Producto("A", "B", 1, 2D, -1, 0), "stock negativo")
        Rechazar(New Producto("A", "B", 1, 2D, 1, -1), "mínimo negativo")
        Rechazar(New Producto("A", "B", 1, 2D, 1, 1, 8, 0), "edición sin versión")
    End Sub

    Private Sub Rechazar(producto As Producto, caso As String)
        EsperarError(Of ArgumentException)(Sub() Validar(producto), caso)
    End Sub

    Private Sub ProbarSql()
        ' Se reserva otra base para que las pruebas nunca cambien los productos del estudiante.
        Const servidor As String = "Data Source=(localdb)\MSSQLLocalDB;Integrated Security=True;Pooling=True;Connect Timeout=30;"
        Const crear As String = "IF DB_ID(N'AlmacenCristianPruebas') IS NULL CREATE DATABASE [AlmacenCristianPruebas];"
        Using conexion As New SqlConnection(servidor & "Initial Catalog=master"),
              comando As New SqlCommand(crear, conexion)
            conexion.Open()
            comando.ExecuteNonQuery()
        End Using
        Dim servicio As New InventarioServicio(servidor & "Initial Catalog=AlmacenCristianPruebas")
        servicio.PrepararLocalDB()
        Dim iniciales = servicio.Listar().Rows.Count
        servicio.PrepararLocalDB()
        Verificar(servicio.Listar().Rows.Count = iniciales, "instalación repetible")

        Dim codigo = "T-" & Guid.NewGuid().ToString("N").Substring(0, 12).ToUpperInvariant()
        Dim nombreCategoria = "Categoría " & codigo
        Dim categoriaId = servicio.GuardarCategoria(nombreCategoria)
        Dim id As Integer = 0
        Try
            Dim categoria = servicio.ListarCategorias().Find(Function(c) c.Id = categoriaId)
            Verificar(categoria IsNot Nothing AndAlso categoria.Nombre = nombreCategoria, "alta y lectura de categoría")
            EsperarError(Of ArgumentException)(Sub() servicio.GuardarCategoria(nombreCategoria.ToLowerInvariant()),
                                               "categoría duplicada con otras mayúsculas")
            Dim producto As New Producto(codigo, "Adaptador D'Ávila 50%_[]", categoriaId, 19.95D, 2, 2)
            id = servicio.Guardar(producto)
            Verificar(id > 0, "alta con identidad")
            Dim leido = servicio.Obtener(id)
            Verificar(leido.Nombre = producto.Nombre AndAlso leido.Precio = producto.Precio AndAlso
                      leido.VersionFila = 1, "lectura de texto y precio")
            Verificar(servicio.Listar(codigo, True).Rows.Count = 1, "filtro de reposición")
            Verificar(servicio.Listar("D'Ávila 50%_[]").Rows.Count >= 1, "búsqueda literal")
            Verificar(servicio.Listar("' OR 1=1 --").Rows.Count = 0, "entrada tratada como texto")
            EsperarError(Of ArgumentException)(Sub() servicio.Guardar(producto), "código duplicado")

            Verificar(leido.CategoriaId = categoriaId, "lectura de la clave foránea")
            EsperarError(Of InvalidOperationException)(Sub() servicio.EliminarCategoria(categoria),
                                                       "protección de categoría con productos")
            Dim nuevoNombre = "Grupo " & codigo
            Verificar(servicio.GuardarCategoria(nuevoNombre, categoria) = categoriaId, "renombrar sin cambiar el Id")
            Dim filas = servicio.Listar(nuevoNombre)
            Verificar(filas.Rows.Count = 1 AndAlso CStr(filas.Rows(0)("Categoria")) = nuevoNombre,
                      "búsqueda por la categoría renombrada mediante JOIN")
            Dim otra = servicio.ListarCategorias().Find(Function(c) c.Id <> categoriaId)
            Dim cambio As New Producto(codigo, "Actualizado", otra.Id, 21D, 8, 2, id, leido.VersionFila)
            Verificar(servicio.Guardar(cambio) = id, "modificación")
            Dim actualizado = servicio.Obtener(id)
            Verificar(actualizado.Stock = 8 AndAlso actualizado.VersionFila = 2 AndAlso
                      actualizado.Nombre = "Actualizado", "persistencia del cambio")
            Verificar(actualizado.CategoriaId = otra.Id, "reasignación de categoría")
            servicio.EliminarCategoria(New Categoria(categoriaId, nuevoNombre))
            Verificar(Not servicio.ListarCategorias().Exists(Function(c) c.Id = categoriaId), "borrado de categoría vacía")
            EsperarError(Of ArgumentException)(Sub() servicio.Guardar(
                New Producto(codigo & "-X", "Otro", categoriaId, 1D, 1, 1)), "referencia inexistente")
            Verificar(servicio.Listar(codigo, True).Rows.Count = 0, "salida de reposición")
            EsperarError(Of InvalidOperationException)(Sub() servicio.Guardar(cambio), "edición desactualizada")
            EsperarError(Of InvalidOperationException)(Sub() servicio.Eliminar(id, 1), "borrado desactualizado")
            servicio.Eliminar(id, actualizado.VersionFila)
            Verificar(servicio.Listar(codigo).Rows.Count = 0, "eliminación")
            EsperarError(Of InvalidOperationException)(Sub() servicio.Obtener(id), "lectura de registro eliminado")
        Finally
            ' Si se interrumpió una comprobación solo se limpia el alta de esta ejecución.
            For Each fila As System.Data.DataRow In servicio.Listar(codigo).Rows
                If CInt(fila("Id")) = id Then servicio.Eliminar(id, CInt(fila("VersionFila")))
            Next
            Dim restante = servicio.ListarCategorias().Find(Function(c) c.Id = categoriaId)
            If restante IsNot Nothing Then servicio.EliminarCategoria(restante)
        End Try
    End Sub
End Module
