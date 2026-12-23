# Temario de Cristian · Cómo leer el inventario desde cero

Empieza con una sola pregunta. **¿Qué ocurre cuando pulso Guardar?** Al final de este recorrido podrás contestarla siguiendo el código en Visual Studio, incluso si hoy todavía no sabes qué significa `Dim`.

Si ahora mismo tienes abierto el repositorio y te desconcierta `_conexion.Crear()`, ve directamente a [la explicación de esas tres líneas](05-Conexiones.md). Para una palabra suelta, usa **Ctrl + F** en el [glosario](Glosario.md).

## Plan de siete sesiones

En cada sesión lee el ejemplo, localízalo con **Ctrl + F** en el archivo indicado y predice un resultado antes de ejecutarlo. Cierra la guía e intenta explicarlo en voz alta.

| Sesión | Tiempo sugerido | Qué aprenderás | Señal de que puedes avanzar |
| --- | ---: | --- | --- |
| 1 | 20 min | [Leer una línea de VB](01-Leer-VB.md) | Puedes distinguir una variable, un tipo, una condición y un valor devuelto. |
| 2 | 25 min | [Clases, objetos y capas](02-Clases.md) | Construyes un producto en papel y distingues sus dos identificadores. |
| 3 | 25 min | [Formularios, eventos y controles](03-Formularios.md) | Encuentras el método que se ejecuta al pulsar un botón. |
| 4 | 25 min | [SQL y categorías](04-Categorias.md) | Sabes explicar por qué tres productos comparten una misma categoría. |
| 5 | 30 min | [Conexiones, ADO.NET y CRUD](05-Conexiones.md) | Distingues crear, abrir, ejecutar y liberar una conexión. |
| 6 | 25 min | [Validación, errores y pruebas](06-Errores.md) | Explicas qué se evita si el precio vale cero o se repite el código. |
| 7 | 30 min | [Laboratorio y autoexamen](07-Practica.md) | Puedes seguir un alta con el depurador y defenderla sin leer. |

**Si mañana expones**, estudia el ejemplo de la sesión 2, el recorrido de la 5 y la [demostración de cinco minutos](Exposicion.md).

## Cómo orientarte en Visual Studio

Abre [Almacen.sln](../Almacen.sln). Una **solución** agrupa proyectos. Cada **proyecto** agrupa archivos que colaboran para producir una aplicación o biblioteca. Un archivo **.vb** contiene código escrito en Visual Basic.

En el explorador de soluciones, selecciona un formulario y pulsa **F7** para ver el código. Si haces doble clic y aparece una ventana con botones, estás en el diseñador. Con **Shift + F7** puedes volver a verlo. Usa **F12** sobre el nombre de un método para abrir su definición.

## Mapa de los 17 archivos VB

Lee primero la tercera columna. Los archivos de diseño se pueden dejar para el final.

| Archivo | Busca | Pregunta que responde |
| --- | --- | --- |
| [Programa.vb](../src/Almacen.Escritorio/Programa.vb) | `Main` | ¿Qué ventana aparece al iniciar? |
| [FrmInventario.vb](../src/Almacen.Escritorio/FrmInventario.vb) | `CargarAsync` y `MostrarTotales` | ¿Quién llena la tabla y suma el stock? |
| [FrmProducto.vb](../src/Almacen.Escritorio/FrmProducto.vb) | `LeerFormulario` y `Guardar` | ¿Cómo pasan las cajas de texto a un objeto? |
| [FrmCategorias.vb](../src/Almacen.Escritorio/FrmCategorias.vb) | `MostrarSeleccion` | ¿Cuándo el botón dice Crear y cuándo Renombrar? |
| [Producto.vb](../src/Almacen.Entidades/Producto.vb) | `Sub New` | ¿Qué información guarda un producto? |
| [Categoria.vb](../src/Almacen.Entidades/Categoria.vb) | `Id` y `Nombre` | ¿Qué dos datos necesita la lista desplegable? |
| [ReglasProducto.vb](../src/Almacen.Negocio/ReglasProducto.vb) | `Validar` y `EstadoStock` | ¿Cómo se decide si faltan unidades? |
| [InventarioServicio.vb](../src/Almacen.Negocio/InventarioServicio.vb) | `Guardar` | ¿Cómo elige entre registrar y actualizar? |
| [ConexionSql.vb](../src/Almacen.Datos/ConexionSql.vb) | `Crear` | ¿De dónde sale cada conexión? |
| [ProductoRepositorio.vb](../src/Almacen.Datos/ProductoRepositorio.vb) | `Insertar` y `Listar` | ¿Dónde se ejecuta SQL? |
| [CategoriaRepositorio.vb](../src/Almacen.Datos/CategoriaRepositorio.vb) | `Renombrar` | ¿Cómo cambia un nombre sin modificar los productos? |
| [Mensajes.vb](../src/Almacen.Escritorio/Mensajes.vb) | `ParaUsuario` | ¿Cómo se muestra un error comprensible? |
| [FrmInventario.Estilo.vb](../src/Almacen.Escritorio/FrmInventario.Estilo.vb) | `PintarEstado` | ¿Quién elige el color de Agotado? |
| [FrmInventario.Designer.vb](../src/Almacen.Escritorio/FrmInventario.Designer.vb) | `grdProductos` | ¿Dónde se crea la cuadrícula? |
| [FrmProducto.Designer.vb](../src/Almacen.Escritorio/FrmProducto.Designer.vb) | `cboCategoria` | ¿Qué impide escribir una categoría inexistente? |
| [FrmCategorias.Designer.vb](../src/Almacen.Escritorio/FrmCategorias.Designer.vb) | `lstCategorias` | ¿Dónde se declara la lista de categorías? |
| [Pruebas.vb](../pruebas/Almacen.Pruebas/Pruebas.vb) | `ProbarReglas` y `ProbarSql` | ¿Cómo se comprueba el comportamiento sin revisar todas las filas a mano? |

Completa el mapa con [App.config](../src/Almacen.Escritorio/App.config), que indica el servidor, y [Almacen.sql](../sql/Almacen.sql), que prepara las tablas. **Lee el SQL sin ejecutarlo de nuevo** si ya instalaste el inventario.

[Empezar la primera sesión →](01-Leer-VB.md)
