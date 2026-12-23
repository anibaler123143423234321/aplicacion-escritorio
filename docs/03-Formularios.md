# 3 · Qué sucede al pulsar un botón

[Temario](Temario.md) · [Glosario](Glosario.md)

**Meta.** Pasar de un botón visible a la línea que ejecuta su trabajo. Un **formulario** es una ventana. Un **control** es un elemento como un botón, una lista o una etiqueta. Un **evento** avisa de que algo sucedió.

## Desde F5 hasta la primera tabla

1. En [Programa.vb](../src/Almacen.Escritorio/Programa.vb), `Main` establece la cultura peruana `es-PE`. `Application.Run(New FrmInventario())` muestra el inventario y permite que Windows despache eventos.
2. Al construir [FrmInventario.vb](../src/Almacen.Escritorio/FrmInventario.vb), `InitializeComponent()` crea los controles definidos en [FrmInventario.Designer.vb](../src/Almacen.Escritorio/FrmInventario.Designer.vb).
3. `Handles MyBase.Shown` conecta el evento que avisa que la ventana ya se mostró con el método `Abrir`.
4. `ConfigurarTabla` prepara columnas y colores en [FrmInventario.Estilo.vb](../src/Almacen.Escritorio/FrmInventario.Estilo.vb). `CargarAsync` pide los datos al servicio.
5. `grdProductos.DataSource = tabla` muestra las filas. `MostrarTotales` suma cantidades y multiplica stock por precio para obtener el valor acumulado.

¿Por qué tres archivos para una ventana? `Partial Class` permite repartir una clase entre archivos. El diseñador define el tamaño y posición de los controles, el archivo de estilo define su apariencia y el archivo principal responde a las acciones. Para averiguar qué hace un botón, empieza por el principal.

## Encuentra el clic de Guardar

Busca `Handles btnGuardar.Click` en [FrmProducto.vb](../src/Almacen.Escritorio/FrmProducto.vb). Verás esta cabecera.

```vb
Private Async Sub Guardar(sender As Object, e As EventArgs) Handles btnGuardar.Click
```

| Fragmento | Qué significa en esta línea |
| --- | --- |
| `Private` | Este método se usa dentro de la clase. |
| `Async` | Puede esperar operaciones mediante `Await`. |
| `Sub Guardar` | Este procedimiento responde al evento. |
| `sender As Object` | El control que originó el evento. Aquí es el botón. |
| `e As EventArgs` | Información del evento. En un clic sencillo no se necesitan detalles adicionales. |
| `Handles btnGuardar.Click` | Al hacer clic en ese botón, ejecuta este método. |

Si buscas el mismo texto en [FrmCategorias.vb](../src/Almacen.Escritorio/FrmCategorias.vb), encontrarás otro `Guardar`. Cada ventana tiene su propio botón y su propia clase.

### Cómo se forma el producto

En `LeerFormulario`, el programa lee `txtPrecio.Text`. La propiedad `Text` contiene texto aunque en pantalla veas dígitos. `Replace(","c, "."c)` permite escribir `25,50` o `25.50`. `Decimal.TryParse` intenta convertirlo. Si el texto no es válido, la pantalla explica el problema antes de llamar al servicio.

La lista de categorías es un `ComboBox`. Estas líneas determinan qué ve el usuario y qué número recibe el programa.

```vb
cboCategoria.DisplayMember = NameOf(Categoria.Nombre)
cboCategoria.ValueMember = NameOf(Categoria.Id)
cboCategoria.DataSource = lista
```

- `DisplayMember` indica qué propiedad mostrar. Ves **Conectividad**.
- `ValueMember` indica qué propiedad se usará como valor. Con los datos iniciales vale **3**.
- `DataSource` suministra la lista de objetos.
- `CInt(cboCategoria.SelectedValue)` toma el valor elegido y lo convierte en entero. `SelectedIndex = -1` significa que todavía no hay una selección.

En [FrmProducto.Designer.vb](../src/Almacen.Escritorio/FrmProducto.Designer.vb), `DropDownList` hace que solo puedas elegir una opción existente. El botón **…** abre el catálogo. Allí, `lstCategorias.SelectedItem` recupera el objeto seleccionado. Sin selección, **Crear** guarda una categoría nueva. Con selección, **Renombrar** conserva su Id.

### Cómo esperar sin bloquear la ventana

```vb
IdGuardado = Await Task.Run(Function() _servicio.Guardar(datos))
```

Lee de dentro hacia fuera. `_servicio.Guardar(datos)` es el trabajo. `Function()` crea una función breve que lo ejecutará. `Task.Run` programa ese trabajo en otro hilo. `Await` cede el control mientras termina y después recoge el identificador. Durante la espera se deshabilita la edición para evitar dos envíos.

## Práctica en Visual Studio

Con los datos iniciales, busca `Conectividad`. En `FrmInventario.MostrarTotales` coloca un punto de interrupción con **F9** en `lblProductos.Text = tabla.Rows.Count.ToString("N0")`. Pulsa **F5** y ejecuta la búsqueda. Si el depurador se detiene durante el arranque, pulsa F5 para continuar hasta poder buscar.

<details>
<summary>¿Qué valores deberías ver después de buscar?</summary>

La tabla contiene 2 filas y 39 unidades. El cable aporta 36 × 18.50 = 666.00. El adaptador aporta 3 × 39.90 = 119.70. El total es **S/ 785.70** y hay **1** producto por reponer.

</details>

[Siguiente · SQL y categorías →](04-Categorias.md)
