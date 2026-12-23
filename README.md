# Almacén · Inventario en Visual Basic .NET

Proyecto de escritorio para el temario de **Cristian Primo Velásquez**. Usa Windows Forms, ADO.NET y SQL Server para administrar productos y categorías.

## Estudiar el código desde cero

Empieza por el **[temario de siete sesiones](docs/Temario.md)**. Incluye un mapa de los 17 archivos VB con el método que conviene buscar en cada uno.

- [¿Por qué se repite `_conexion.Crear()`?](docs/05-Conexiones.md) explica qué hace cada línea al consultar la base.
- [Categorías y productos](docs/04-Categorias.md) enseña a unir dos tablas a mano antes de escribir SQL.
- [Glosario](docs/Glosario.md) traduce las palabras del editor a ejemplos concretos.
- [Laboratorio y autoexamen](docs/07-Practica.md) y [guion de exposición](docs/Exposicion.md) permiten practicar la sustentación.

## Cómo abrirlo en tu PC

> [!WARNING]
> **El archivo [Almacen.sql](sql/Almacen.sql) borra los productos y las categorías anteriores cada vez que lo ejecutas completo.** Guarda una copia de seguridad si necesitas esos datos. Las demás tablas de la base quedan fuera del reinicio.

1. Cierra la aplicación. En SQL Server Management Studio (SSMS) conéctate a **`.\SQLEXPRESS`** con autenticación de Windows.
2. Abre [sql/Almacen.sql](sql/Almacen.sql) en una ventana nueva. Pulsa **F5** sin seleccionar texto. El archivo elige `AlmacenCristian`, crea la base si falta, reemplaza las dos tablas y te muestra ocho productos con sus categorías.
3. Abre [Almacen.sln](Almacen.sln) en Visual Studio, establece **Almacen.Escritorio** como proyecto de inicio y pulsa **F5**.

**En las siguientes sesiones basta con el paso 3.** El programa conserva lo que registres. Nunca ejecuta el archivo de instalación.

Necesitas Windows, SQL Server Express y Visual Studio con *Desarrollo de escritorio de .NET* y el paquete de destino de .NET Framework 4.8. Si tienes el paquete compilado, extrae todos los archivos, completa los pasos 1 y 2 una sola vez y abre `Almacen.Escritorio.exe` con sus DLL y su archivo `.exe.config` en la misma carpeta.

## Qué puedes probar

| Acción | Resultado |
| --- | --- |
| Abre el inventario recién instalado | 8 productos, 99 unidades, 3 por reponer y S/ 4,365.30 en stock. |
| Busca `Conectividad` y pulsa Enter | Aparecen el cable y el adaptador. Esc limpia el filtro. |
| Pulsa **Categorías** | Crea, renombra o elimina categorías vacías. |
| Pulsa **Nuevo producto** | Elige una categoría. El botón **…** permite crear otra sin perder lo escrito. |
| Haz doble clic en una fila | Cambia precio, stock o categoría. |
| Marca **Solo por reponer** | Los indicadores se recalculan para los productos visibles. |
| Pulsa **Eliminar** | El programa pide confirmar el producto seleccionado. |

## Cómo se relacionan los datos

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

Cada producto guarda un `CategoriaId`. El nombre vive en una sola fila de `Categorias`. Renombrar una categoría actualiza lo que muestran todos sus productos en la siguiente consulta. La clave foránea impide borrar una categoría en uso.

## Si algo falla

- **Error 52 de LocalDB.** Verifica que [App.config](src/Almacen.Escritorio/App.config) use `Data Source=.\SQLEXPRESS` e `Initial Catalog=AlmacenCristian`. Recompila y abre el ejecutable nuevo. LocalDB se utiliza en las pruebas automatizadas.
- **Servidor inaccesible.** Prueba la misma instancia y la misma cuenta de Windows en SSMS. Si tu instancia tiene otro nombre, modifica `Data Source` en la configuración.
- **Tabla o columna inexistente.** Revisa si ves `dbo.Categorias` y `dbo.Productos.CategoriaId` en la base correcta. Antes de decidir si necesitas reiniciar, consulta únicamente el último `SELECT` del archivo SQL.
- **El formulario no abre.** Revisa el proyecto de inicio y que tengas el paquete de destino de .NET Framework 4.8.

## Pruebas

En PowerShell, desde la carpeta de la solución y con las herramientas de desarrollo de .NET instaladas, ejecuta las reglas sin acceder a SQL Server.

```powershell
dotnet build Almacen.sln -c Release
.\pruebas\Almacen.Pruebas\bin\Release\net48\Almacen.Pruebas.exe
```

El [flujo de GitHub Actions](.github/workflows/windows.yml) usa una base de pruebas de LocalDB llamada `AlmacenCristianPruebas`. Allí comprueba la instalación sobre una estructura anterior, el reinicio, el CRUD y la apertura del inventario. La aplicación descargable mantiene la conexión a `.\SQLEXPRESS`. El paquete **Almacen-Windows** aparece en *Artifacts* cuando termina correctamente.
