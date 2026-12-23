# Almacén · Inventario de productos

Aplicación de escritorio en **Visual Basic .NET, Windows Forms y SQL Server**. Permite registrar productos, consultar existencias, modificar precios y cantidades, eliminar con confirmación y saber qué productos necesitan reposición.

El proyecto corresponde al temario de Cristian Primo Velásquez. La [guía para la exposición](docs/Exposicion.md) relaciona cada punto con el código e incluye una demostración paso a paso.

## Si ya usabas el inventario anterior

1. Cierra la aplicación y haz una copia de seguridad de **AlmacenCristian**. En SSMS, usa el menú de la base, **Tareas → Copia de seguridad**.
2. Conéctate a `.\SQLEXPRESS` con tu cuenta de Windows. Ejecuta completo [03_NormalizarCategorias.sql](sql/03_NormalizarCategorias.sql). El archivo ya comienza con `USE [AlmacenCristian]`. Solo la versión anterior con la columna de texto `Productos.Categoria` necesita esta migración.
3. Ejecuta [04_VerificarRelacion.sql](sql/04_VerificarRelacion.sql). Comprueba tus productos, el total por categoría, cero productos sin categoría y una clave foránea con `is_disabled = 0` e `is_not_trusted = 0`.
4. Abre la nueva solución y recompila. Si usas el ZIP compilado, extrae el paquete completo en una carpeta nueva antes de iniciar el programa.

La actualización reúne nombres que solo difieren en mayúsculas o espacios exteriores. Conserva los acentos. La columna de texto se retira una vez comprobados los vínculos. El script no modifica precios, cantidades, códigos, identificadores ni versiones. Si hay una estructura personalizada incompatible, detente y revisa el mensaje de SQL Server.

## Instalar desde cero en Windows con SQL Server Express

La conexión predeterminada usa **`.\SQLEXPRESS`**, la base **`AlmacenCristian`** y **autenticación de Windows**. Para ejecutar la aplicación en esta instancia no necesitas LocalDB.

1. Abre SQL Server Management Studio (SSMS) y conéctate a `.\SQLEXPRESS` con autenticación de Windows.
2. Ejecuta [01_CrearBase.sql](sql/01_CrearBase.sql) en `master`.
3. Abre [02_Productos.sql](sql/02_Productos.sql). En **esa misma ventana**, selecciona **AlmacenCristian** en la lista de bases de datos y ejecuta todo el script. También puedes ejecutar primero `USE [AlmacenCristian];` en esa ventana. Los datos de ejemplo se insertan solo al crear la tabla.
4. Comprueba el acceso con la misma cuenta de Windows que usas en Visual Studio.

```sql
SELECT @@SERVERNAME AS Servidor, COUNT(*) AS Productos
FROM [AlmacenCristian].[dbo].[Productos] AS p
INNER JOIN [AlmacenCristian].[dbo].[Categorias] AS c ON c.Id = p.CategoriaId;
```

5. En Visual Studio 2022 con **Desarrollo de escritorio de .NET** y el paquete de destino de **.NET Framework 4.8**, abre [Almacen.sln](Almacen.sln). Establece **Almacen.Escritorio** como proyecto de inicio y pulsa **F5**.

Con los datos iniciales verás **8 productos**, **99 unidades**, **3 productos por reponer** y **S/ 4,365.30** en existencias.

> Si descargaste el paquete compilado, extrae toda la carpeta, prepara la base con los scripts de `sql` y abre `Almacen.Escritorio.exe`. Conserva las DLL y el archivo `.exe.config` junto al ejecutable. Necesitas Windows y .NET Framework 4.8.

## Categorías y productos

```mermaid
erDiagram
    CATEGORIAS ||--o{ PRODUCTOS : agrupa
    CATEGORIAS {
        int Id PK
        nvarchar Nombre UK
    }
    PRODUCTOS {
        int Id PK
        nvarchar Codigo UK
        nvarchar Nombre
        int CategoriaId FK
        decimal Precio
        int Stock
        int StockMinimo
        int VersionFila
    }
```

Cada producto pertenece a una categoría. En **Categorías** puedes crear, renombrar y eliminar categorías vacías. Un cambio de nombre se refleja en todos los productos vinculados. Para eliminar una categoría en uso, primero reasigna sus productos.

## Usar el inventario

| Acción | Cómo se realiza |
| --- | --- |
| Registrar | Pulsa **Nuevo producto**, completa los campos y elige una categoría. El botón **…** abre el catálogo sin perder lo escrito. Pulsa **Guardar**. |
| Buscar | Escribe parte del código, nombre o categoría y pulsa **Enter**. **Esc** limpia los filtros. |
| Revisar faltantes | Marca **Solo por reponer**. Incluye los productos agotados y los que llegaron al mínimo. |
| Editar | Haz doble clic sobre una fila o selecciónala y pulsa **Editar**. |
| Eliminar | Selecciona una fila, pulsa **Eliminar** y confirma el código y el nombre. |
| Volver a consultar | Pulsa **Actualizar** para ver cambios hechos desde otra ventana. |

Los indicadores resumen las filas visibles. El valor en stock es la suma del precio de cada producto multiplicado por sus unidades. Al guardar se quitan los filtros y se selecciona el producto guardado.

## Organización de la solución

```mermaid
flowchart LR
    UI["Escritorio<br/>Windows Forms"] --> N["Negocio<br/>Validaciones y operaciones"]
    N --> D["Datos<br/>ADO.NET"]
    D --> SQL[("SQL Server")]
    UI --> E["Entidades<br/>Producto"]
    N --> E
    D --> E
```

| Proyecto | Responsabilidad |
| --- | --- |
| [Almacen.Escritorio](src/Almacen.Escritorio) | Formularios, eventos, filtros, totales y mensajes para el usuario. |
| [Almacen.Negocio](src/Almacen.Negocio) | Reglas del producto, decisiones de alta o edición y tratamiento de conflictos. |
| [Almacen.Datos](src/Almacen.Datos) | Conexiones y consultas parametrizadas mediante `System.Data.SqlClient`. |
| [Almacen.Entidades](src/Almacen.Entidades) | Clases `Producto` y `Categoria` con propiedades de solo lectura. |
| [Almacen.Pruebas](pruebas/Almacen.Pruebas) | Comprobaciones de las reglas de negocio y pruebas de integración. |

## Cambiar de instancia o actualizar una copia anterior

Detén la depuración con **Shift + F5**. Edita [App.config](src/Almacen.Escritorio/App.config) en **Almacen.Escritorio**, guarda y vuelve a compilar. Si usas el ejecutable, edita `Almacen.Escritorio.exe.config` y reinicia la aplicación.

| Servidor | `Data Source` | `PrepararLocalDB` |
| --- | --- | --- |
| SQL Server Express local con la base instalada | `.\SQLEXPRESS` | `false` |
| Otra instancia con la base instalada | El mismo nombre que usas en SSMS | `false` |
| SQL Server Express LocalDB con creación automática | `(localdb)\MSSQLLocalDB` | `true` |

Conserva `Initial Catalog=AlmacenCristian` e `Integrated Security=True`. La cuenta de Windows necesita leer, insertar, actualizar y eliminar en `dbo.Productos`. Cada instancia mantiene sus propios datos. Cambiar el servidor no traslada una base de datos a otra instancia.

## Compilar y probar desde PowerShell

En Windows, abre una terminal en la carpeta de la solución con el SDK de .NET y las herramientas de desarrollo instaladas.

```powershell
dotnet build Almacen.sln -c Release
.\pruebas\Almacen.Pruebas\bin\Release\net48\Almacen.Pruebas.exe
```

Para añadir la prueba del CRUD real, usa LocalDB. Se crea una base independiente llamada `AlmacenCristianPruebas`. Cada prueba identifica su producto por un código aleatorio y lo retira al finalizar.

```powershell
sqllocaldb start MSSQLLocalDB
.\pruebas\Almacen.Pruebas\bin\Release\net48\Almacen.Pruebas.exe --sql
```

El [flujo de GitHub Actions](.github/workflows/windows.yml) compila en Windows, verifica que el paquete apunte a `.\SQLEXPRESS` y prueba el formulario en una copia conectada a la base de integración de LocalDB. Después de una ejecución correcta, el paquete **Almacen-Windows** queda disponible en la sección *Artifacts* de esa ejecución.

## Problemas frecuentes

- **No aparece el formulario al pulsar F5.** Haz clic derecho en `Almacen.Escritorio` y selecciona *Establecer como proyecto de inicio*.
- **Error 52 de LocalDB al usar SQLEXPRESS.** Comprueba que `PrepararLocalDB` esté en `false` y que la cadena `Almacen` use `Data Source=.\SQLEXPRESS`. Recompila y revisa el archivo `.exe.config` junto al programa que estás ejecutando.
- **No se encuentra la instancia.** Verifica que el servicio `SQL Server (SQLEXPRESS)` esté iniciado y prueba la conexión desde SSMS con la misma cuenta de Windows.
- **Falta la base o la tabla.** Revisa el nombre del servidor y ejecuta en SSMS la consulta del paso 4. Si ya existe la versión anterior, usa el script 03. Para una instalación nueva usa 01 y 02.
- **Faltan las referencias de .NET Framework 4.8.** Instala el paquete de destino desde Visual Studio Installer y vuelve a abrir la solución.
- **El producto cambió desde otra ventana.** Cierra el editor, pulsa **Actualizar** y revisa el registro antes de volver a modificarlo.
