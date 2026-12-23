# Guía de exposición · Cristian Primo Velásquez

[Temario](Temario.md) · [Glosario](Glosario.md) · [Autoexamen](07-Practica.md)

**Una forma de empezar en voz alta**

> Desarrollé un inventario de escritorio en Visual Basic. Voy a registrar un cable y mostrar cómo llega a SQL Server. El formulario recoge los datos, las reglas comprueban que sean válidos y el repositorio ejecuta la consulta. Cada producto guarda el identificador de su categoría. Así puedo cambiar el nombre de una categoría una sola vez y verlo actualizado en todos sus productos.

El objetivo es mostrar cómo un producto pasa del formulario a SQL Server y vuelve a la tabla de la pantalla. Conviene abrir la solución y esta guía en paralelo.

## Dónde se demuestra cada punto del temario

| Tema | Qué mostrar | Código |
| --- | --- | --- |
| Visual Studio, Windows Forms y arquitectura en capas | El explorador de la solución, los tres formularios y las referencias entre proyectos. | [Solución](../Almacen.sln) y [punto de entrada](../src/Almacen.Escritorio/Programa.vb) |
| Controles y eventos | `TextBox`, `Button`, `CheckBox`, `DataGridView`, eventos `Click`, `KeyDown`, `CellDoubleClick` y `Shown`. | [FrmInventario](../src/Almacen.Escritorio/FrmInventario.vb) y [diseñador](../src/Almacen.Escritorio/FrmInventario.Designer.vb) |
| Clases y encapsulamiento | El constructor de `Producto` normaliza el código y sus propiedades son de solo lectura. El repositorio mantiene la conexión fuera de los formularios. | [Producto](../src/Almacen.Entidades/Producto.vb) y [servicio](../src/Almacen.Negocio/InventarioServicio.vb) |
| Excepciones | `Try` intenta guardar, `Catch` conserva la entrada y explica el error, `Finally` vuelve a habilitar los controles. | [FrmProducto.Guardar](../src/Almacen.Escritorio/FrmProducto.vb) y [FrmInventario.EjecutarAsync](../src/Almacen.Escritorio/FrmInventario.vb) |
| ADO.NET, conexión y pooling | La cadena se lee de configuración. Se crea un `SqlConnection` por operación. Con `Pooling=True`, al salir de `Using` la conexión queda disponible para reutilizarse. | [Configuración](../src/Almacen.Escritorio/App.config) y [ConexionSql](../src/Almacen.Datos/ConexionSql.vb) |
| Seguridad y validación | Los valores van en `SqlParameter` tipados. La base exige código único, precio positivo y cantidades válidas. | [ReglasProducto](../src/Almacen.Negocio/ReglasProducto.vb), [repositorio](../src/Almacen.Datos/ProductoRepositorio.vb) y [tabla](../sql/Almacen.sql) |

### Cómo demostrar la relación de categorías

Abre [FrmProducto.vb](../src/Almacen.Escritorio/FrmProducto.vb) y busca `DisplayMember` y `ValueMember`. El usuario ve el nombre de la categoría. El programa guarda el número de esa categoría en `Productos.CategoriaId`. Abre [CategoriaRepositorio.vb](../src/Almacen.Datos/CategoriaRepositorio.vb) y muestra que `Renombrar` actualiza únicamente la tabla de categorías.

En SSMS usa una consulta nueva para la demostración. **No ejecutes de nuevo el instalador**, porque reemplaza los productos y las categorías.

### Cómo funciona el CRUD

Abre [ProductoRepositorio.vb](../src/Almacen.Datos/ProductoRepositorio.vb). Los cinco métodos usan `SqlCommand` y liberan sus recursos dentro de bloques `Using`.

| Operación | Método | Resultado |
| --- | --- | --- |
| Crear | `Insertar` usa `ExecuteScalar` | `OUTPUT INSERTED.Id` devuelve el identificador generado por SQL Server. |
| Leer una fila | `Obtener` usa `ExecuteReader` | El lector recupera las columnas y construye un objeto `Producto` para editarlo. |
| Listar y buscar | `Listar` usa `SqlDataAdapter.Fill` | Un `DataTable` conserva las filas y se enlaza al `DataGridView` después de cerrar la conexión. |
| Actualizar | `Actualizar` usa `ExecuteNonQuery` | Cambia una fila si coinciden su identificador y su versión. Incrementa `VersionFila`. |
| Eliminar | `Eliminar` usa `ExecuteNonQuery` | Comprueba la versión y devuelve si se eliminó exactamente una fila. |

## Demostración de cinco minutos

1. **Inicio.** Pulsa F5. Muestra los indicadores de existencias y marca **Solo por reponer**. Con los datos iniciales aparecen el teclado, los audífonos y el adaptador HDMI.
2. **Alta.** Pulsa **Nuevo producto**. Completa el formulario con los datos de abajo y guarda. El código aparecerá en mayúsculas y el estado será **Stock bajo**.
3. **Lectura.** Escribe `demo-01` en la búsqueda y pulsa Enter. Las dos unidades valen S/ 51.00 en total. Abre el producto con doble clic.
4. **Validación y edición.** Prueba un precio de cero. Explica por qué se conserva el formulario. Corrige el precio a 25.50, cambia el stock a 8 y guarda. Ahora figura como **Disponible**.
5. **Duplicado.** Intenta crear otro producto con el mismo código y campos válidos. Muestra la restricción `UNIQUE` y cómo el servicio transforma el error en un mensaje comprensible. Cancela.
6. **Eliminación.** Selecciona `DEMO-01`, pulsa **Eliminar** y revisa el nombre antes de confirmar. Vuelve a buscar el código para comprobar el resultado.

| Código | Nombre | Categoría | Precio | Stock | Stock mínimo |
| --- | --- | --- | ---: | ---: | ---: |
| demo-01 | Cable de carga | Conectividad | 25.50 | 2 | 3 |

Para verificar los cambios desde SQL Server Management Studio, conecta a `.\SQLEXPRESS` con autenticación de Windows y ejecuta esta consulta antes y después de editar.

```sql
USE [AlmacenCristian];
SELECT p.Id, p.Codigo, p.Nombre, p.CategoriaId, c.Nombre AS Categoria, p.Precio, p.Stock, p.StockMinimo, p.VersionFila
FROM dbo.Productos AS p
INNER JOIN dbo.Categorias AS c ON c.Id = p.CategoriaId
WHERE p.Codigo = N'DEMO-01';
```

## Preguntas para practicar

**¿Es obligatorio escribir `_conexion.Crear()` en Visual Basic?** Es el método auxiliar que definimos en `ConexionSql.vb`. Construye el objeto cerrado. Cada operación usa `Open()` cuando necesita la base y `Using` libera los recursos al terminar.

**¿Qué impide que un producto quede sin categoría?** La columna `CategoriaId` es obligatoria. La clave foránea impide asignar una categoría inexistente o borrar una que todavía está en uso.

**¿Qué pasa si el nombre contiene una comilla?** El parámetro de tipo `NVarChar` lleva el nombre como dato. El texto de la consulta permanece igual.

**¿Por qué se validan los datos dos veces?** El formulario convierte el texto en números, la capa de negocio comprueba los rangos y la tabla protege los datos aunque otra aplicación intente escribir directamente.

**¿Qué diferencia hay entre `Finally` y `Using`?** En esta aplicación, `Finally` restablece el estado visual. `Using` llama a `Dispose` en la conexión, el comando, el lector o el adaptador al salir del bloque, incluso si ocurre un error.

**¿Qué ocurre si dos personas editan el mismo producto?** Cada una lee una versión. La primera actualización la incrementa. La segunda encuentra cero filas con la versión anterior y el servicio pide actualizar los datos.
