# Glosario de bolsillo · Visual Basic y SQL

[Volver al temario](Temario.md)

Usa **Ctrl + F** y escribe una palabra que veas en el editor. Si buscas `_conexion.Crear()`, tienes un [ejemplo explicado línea por línea](05-Conexiones.md).

## Nombres elegidos por quien programó

| Nombre o prefijo | Cómo interpretarlo |
| --- | --- |
| `Frm` | Formulario o ventana. `FrmProducto` contiene la ficha del producto. |
| `txt` | Caja de texto. `txtPrecio` contiene lo que escribes. |
| `btn` | Botón. `btnGuardar` recibe un clic. |
| `lbl` | Etiqueta. `lblError` muestra un mensaje. |
| `cbo` | Lista desplegable. `cboCategoria` permite elegir una categoría. |
| `lst` | Lista visible. `lstCategorias` muestra las categorías. |
| `chk` | Casilla de verificación. `chkBajo.Checked` indica si está marcada. |
| `grd` | Cuadrícula de filas y columnas. `grdProductos` muestra el inventario. |
| `pnl` | Panel que reúne varios controles. |
| `_servicio` | Campo que conserva el objeto encargado de aplicar las reglas de la aplicación. |
| `_conexion` | Campo del repositorio con la configuración necesaria para construir conexiones. |
| `Crear` | Nombre de nuestra función auxiliar para fabricar un `SqlConnection` cerrado. |
| `Async` al final de un nombre | Convención para indicar que una operación se puede esperar. Por ejemplo, `CargarAsync`. |

## Leer la estructura de un archivo VB

| Término | Significado práctico |
| --- | --- |
| `Imports` | Permite escribir nombres cortos. Al importar `System.Data.SqlClient` puedes escribir `SqlCommand`. |
| Espacio de nombres | Agrupación lógica de tipos. Un ejemplo es `Almacen.Entidades`. |
| `Class` | Define un tipo de objeto con datos y comportamiento. |
| Objeto o instancia | Ejemplar concreto de una clase. Dos cables pueden ser instancias distintas de Producto. |
| `Module` | Agrupa métodos y datos que se usan sin crear un objeto del módulo. Ejemplo, `ReglasProducto`. |
| `Partial` | Permite definir la misma clase en varios archivos. |
| `Inherits Form` | La clase obtiene las capacidades de una ventana de Windows Forms. |
| `NotInheritable` | Impide crear otra clase que herede de esta. |
| `Public` | Accesible desde otras partes que puedan ver el tipo. |
| `Private` | Solo se usa dentro del tipo que lo declara. |
| `Friend` | Visible dentro del mismo ensamblado, por ejemplo dentro de la misma DLL. |
| `Shared` | El miembro pertenece a la clase y se usa sin crear una instancia de ella. |
| `ReadOnly` | Permite leer el valor. Una propiedad automática de solo lectura puede inicializarse en el constructor. |
| `Property` | Dato que una clase expone mediante una propiedad. `Precio` es una propiedad de Producto. |
| `Get` y `Set` | Bloques para leer y asignar el valor de una propiedad. `Private Set` restringe quién puede cambiarla. |
| `Me` | El objeto actual. `Me.Nombre` es su propiedad Nombre. |
| `MyBase` | La clase de la que se heredó. `MyBase.Shown` usa el evento de la ventana base. |
| `New` | Crea un objeto. `Sub New` es el constructor que lo inicializa. |
| `Sub` | Procedimiento sin un valor de retorno. |
| `Function` | Método que produce un resultado. |
| `Return` | Finaliza el procedimiento o entrega el resultado de una función. |
| `Optional` | Permite omitir un argumento para usar su valor predeterminado. |
| `End` | Cierra un bloque cuando aparece en `End If`, `End Sub` o `End Class`. |

## Tipos, operadores y expresiones

| Término | Significado práctico |
| --- | --- |
| `Dim`, `As` | Declaran una variable e indican su tipo. `Dim stock As Integer`. |
| `Const` | Valor que permanece fijo, como el texto de una consulta SQL. |
| `String` y `Char` | Una cadena de texto y un carácter. `"A"c` representa un carácter. |
| `Integer` y `Long` | Enteros de 32 y 64 bits. Usamos Long al sumar muchas unidades. |
| `Decimal` | Número decimal apropiado para importes. `25.50D` es un ejemplo. |
| `Boolean` | Admite `True` o `False`. |
| `Nothing` | En una referencia indica ausencia de objeto. En un entero normal equivale al valor predeterminado, cero. |
| `If … Then … Else` | Elige qué instrucciones ejecutar según una condición. |
| `If(valor, alternativa)` | Si la referencia o valor anulable está ausente, usa la alternativa. |
| `If(condición, a, b)` | Devuelve `a` si se cumple la condición o `b` si falla. Solo evalúa la opción elegida. |
| `?.` | Accede al miembro solo si el objeto existe. `_original?.Id` evita intentar leer un objeto ausente. |
| `Is Nothing` y `IsNot Nothing` | Comprueban si existe una referencia a un objeto. |
| `=`, `<>`, `<=` y `>=` | En condiciones significan igual, distinto, menor o igual y mayor o igual. |
| `Not` | Invierte el resultado lógico. |
| `AndAlso` | Requiere dos condiciones verdaderas. Si la primera falla, omite la segunda. |
| `OrElse` | Basta una condición verdadera. Si la primera se cumple, omite la segunda. |
| `&` | Une dos textos. |
| `$"…{valor}…"` | Inserta el valor en un texto. Se usa en los mensajes de la interfaz. |
| `For Each … Next` | Recorre los elementos de una colección, por ejemplo las filas de una tabla. |
| `While … End While` | Repite mientras se mantenga una condición, como `lector.Read()`. |
| `Select Case` | Elige entre varios casos. Se usa al colorear el estado del stock. |
| `With … End With` | Permite escribir `.Add` varias veces sin repetir el objeto de la izquierda. |
| `CInt`, `CDec`, `CStr` | Convierten un valor a entero, decimal o texto. |
| `TryParse` | Intenta convertir texto y devuelve si lo consiguió. |
| `TryCast` | Trata una referencia como otro tipo compatible. Si no encaja, devuelve `Nothing`. |
| `DirectCast` | Convierte entre tipos compatibles cuando se conoce el tipo esperado. Puede fallar si es incorrecto. |
| `NameOf` y `GetType` | El primero obtiene el nombre en texto. El segundo obtiene información del tipo. |
| `Trim`, `Length`, `Replace` | Quitan espacios exteriores, indican longitud o sustituyen caracteres. |
| `Regex.IsMatch` | Comprueba si un texto sigue un patrón. Aquí se aplica al código de producto. |
| `List(Of Categoria)` | Colección de objetos de tipo Categoria. |
| `'` | Inicia un comentario de Visual Basic que explica el código. |

## Ventanas y ejecución

| Término | Significado práctico |
| --- | --- |
| `InitializeComponent` | Crea y configura los controles de una ventana. |
| `WithEvents` y `Handles` | Declaran un objeto cuyos eventos se pueden manejar y vinculan el método que responderá. |
| `Click`, `Shown`, `KeyDown` | Un clic, la primera aparición del formulario o una tecla presionada. |
| `sender` y `e` | Origen del evento e información recibida sobre él. |
| `DataSource` | Colección o tabla que proporciona los datos a un control. |
| `DisplayMember` y `ValueMember` | Propiedad que se muestra y propiedad que aporta el valor de la selección. |
| `SelectedItem` y `SelectedValue` | El objeto seleccionado y el valor asociado. Aquí pueden ser una categoría entera y su Id. |
| `ShowDialog` | Abre una ventana modal. La ventana que la abrió espera a que se cierre. |
| `DialogResult.OK` | Resultado usado para indicar que se aceptó el diálogo. |
| `Enabled` | Determina si se puede interactuar con un control o ventana. |
| `Async` y `Await` | Permiten esperar una operación sin mantener ocupado el hilo de la pantalla. |
| `Task.Run` | Programa un trabajo en el grupo de hilos de .NET. Aquí se usa para las operaciones de datos. |
| `Function() …` | Función breve sin nombre. Se puede pasar como trabajo a `Task.Run`. |
| `Try`, `Catch`, `Finally` | Intenta una operación, maneja el error y ejecuta la limpieza. |
| `Throw` | Lanza una excepción para que el código que llamó pueda manejarla. |
| `When` | Condición que filtra los errores que atenderá un `Catch`. |

## ADO.NET y SQL Server

| Término | Significado práctico |
| --- | --- |
| SSMS | SQL Server Management Studio, programa para conectarse al servidor y ejecutar SQL. |
| Instancia | Motor de SQL Server al que se conecta la aplicación. El punto en `.\SQLEXPRESS` indica el equipo local. |
| Cadena de conexión | Configuración de servidor, base, acceso y opciones. |
| `Initial Catalog` | Base seleccionada al abrir la conexión. |
| `Integrated Security=True` | Usa la identidad de Windows. |
| `SqlConnection` y `Open` | Objeto de conexión y método que solicita acceso. |
| `Pooling` | Reutilización de conexiones físicas disponibles. |
| `SqlCommand` | Instrucción SQL con sus parámetros y su conexión. |
| `SqlParameter` | Dato tipado que se proporciona por separado a una instrucción. |
| `ExecuteScalar` | Lee el primer valor del resultado. |
| `ExecuteReader` | Entrega un lector para recorrer filas. |
| `ExecuteNonQuery` | Ejecuta la instrucción y, en nuestro CRUD, informa las filas afectadas. |
| `SqlDataAdapter.Fill` | Copia el resultado de la consulta a una tabla en memoria. |
| `DataTable`, `DataRow`, `DataRowView` | Tabla en memoria, una de sus filas y la representación de esa fila en la vista enlazada. |
| `Using` y `Dispose` | El bloque organiza la liberación del recurso y llama a su método de limpieza al salir. |
| `PK` y `FK` | Clave primaria para identificar una fila y clave foránea para enlazarla con otra tabla. |
| `INNER JOIN` | Combina filas que cumplen la condición de relación. |
| `WHERE` | Determina qué filas leer o modificar. |
| `GO` | Separador de bloques que interpreta SSMS. |
| `DROP TABLE` | Elimina una tabla, incluidos sus datos. Está en el instalador para reiniciar el inventario. |

[Volver al temario](Temario.md) · [Practicar para el examen](07-Practica.md)
