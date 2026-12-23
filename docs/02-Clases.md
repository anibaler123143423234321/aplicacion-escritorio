# 2 · Qué es un objeto y para qué sirven las capas

[Temario](Temario.md) · [Glosario](Glosario.md)

**Meta.** Seguir los datos del cable que vamos a registrar. Abre [Producto.vb](../src/Almacen.Entidades/Producto.vb).

## Del formulario a un objeto

Una **clase** define qué datos y operaciones tendrá cada elemento de un tipo. Un **objeto** es un ejemplar concreto creado con esa clase. En el código siguiente la clase es `Producto` y la variable `cable` permite acceder al objeto recién creado.

```vb
Dim cable As New Producto(" demo-01 ", "Cable de carga", 3, 25.50D, 2, 3)
```

`New` ejecuta el **constructor**, el bloque llamado `Sub New`. Sigue sus parámetros de izquierda a derecha.

| Argumento | Propiedad que recibe el valor | Qué significa |
| --- | --- | --- |
| `" demo-01 "` | `cable.Codigo` queda en `"DEMO-01"` | Código elegido por la persona que registra el producto. |
| `"Cable de carga"` | `cable.Nombre` | Descripción visible. |
| `3` | `cable.CategoriaId` | Referencia a Conectividad en la instalación de ejemplo. |
| `25.50D` | `cable.Precio` | Precio unitario en soles. |
| `2` | `cable.Stock` | Unidades disponibles. |
| `3` | `cable.StockMinimo` | Límite de reposición. |

Hay dos parámetros más, `id` y `versionFila`. Son `Optional` y toman el valor cero si se omiten. Crear el objeto en memoria todavía **no escribe en la base de datos**.

## Lee esta línea por partes

```vb
Me.Codigo = If(codigo, "").Trim().ToUpperInvariant()
```

1. `codigo` es el dato que recibió el constructor.
2. `If(codigo, "")` usa el texto recibido o una cadena vacía si llegó `Nothing`.
3. `Trim()` quita los espacios de ambos extremos. El resultado es `"demo-01"`.
4. `ToUpperInvariant()` convierte las letras a mayúsculas bajo reglas independientes de la configuración regional.
5. `Me.Codigo` es la propiedad del objeto que se está construyendo. Ahora contiene `"DEMO-01"`.

VB no distingue mayúsculas y minúsculas en los nombres de código. `Me.` permite diferenciar la propiedad del parámetro que lleva el mismo nombre.

### Qué significa encapsular

`Public ReadOnly Property Stock As Integer` permite consultar `cable.Stock`. Una vez creado el objeto, otro método no puede hacer `cable.Stock = -2`. Para editarlo, el formulario prepara otro objeto con los nuevos valores y conserva su identificador y su versión. El servicio valida ese objeto antes de guardarlo.

`ReadOnly` protege de cambios posteriores. Si alguien construye directamente un producto con stock negativo, sigue haciendo falta `Validar` para rechazarlo.

## Dos identificadores con dos funciones

[Categoria.vb](../src/Almacen.Entidades/Categoria.vb) guarda `Id` y `Nombre`. Si un producto tiene `Id = 9` y `CategoriaId = 3`, el 9 identifica al producto y el 3 indica a qué categoría pertenece. Muchos productos pueden llevar ese 3. Para editar uno de ellos se busca su propio `Id`.

## Por qué hay cuatro capas

Imagina que te piden cambiar el precio mínimo permitido. ¿Dónde buscarías? Empieza por la regla en Negocio y comprueba que el límite en SQL siga siendo coherente. Si solo cambia el color de una fila, busca en Escritorio.

| Capa | Trabajo que realiza con el cable | Archivo que conviene abrir |
| --- | --- | --- |
| Escritorio | Recoge el texto y lo convierte en números. | [FrmProducto.vb](../src/Almacen.Escritorio/FrmProducto.vb) |
| Entidades | Mantiene los valores del cable junto a su identificador de categoría. | [Producto.vb](../src/Almacen.Entidades/Producto.vb) |
| Negocio | Revisa los valores y decide si se registra o actualiza. | [InventarioServicio.vb](../src/Almacen.Negocio/InventarioServicio.vb) |
| Datos | Prepara parámetros, ejecuta la instrucción en SQL Server y recibe el resultado. | [ProductoRepositorio.vb](../src/Almacen.Datos/ProductoRepositorio.vb) |

Las entidades las usan las demás capas. El quinto proyecto, **Almacen.Pruebas**, ejecuta comprobaciones.

## El momento de la decisión

En `InventarioServicio.Guardar` encontrarás estas instrucciones dentro de un bloque `Try`.

```vb
If producto.Id = 0 Then Return _productos.Insertar(producto)
If Not _productos.Actualizar(producto) Then Throw New InvalidOperationException(Conflicto)
Return producto.Id
```

Cuando `Id` vale cero, `Insertar` devuelve el nuevo identificador y `Return` termina el método. Para un producto existente, `Actualizar` devuelve si cambió una fila. Si nadie más la modificó, se conserva el mismo identificador.

**Comprueba tu comprensión.** Si el producto 9 cambia de Conectividad a Audio, ¿qué números esperas después de guardarlo?

<details>
<summary>Ver la solución</summary>

`Id` sigue en 9, `CategoriaId` cambia del 3 al 2 con los datos de ejemplo, y `VersionFila` aumenta en uno. La cantidad de productos sigue igual.

</details>

[Siguiente · Formularios y eventos →](03-Formularios.md)
