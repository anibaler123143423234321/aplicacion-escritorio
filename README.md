# Almacén · Inventario de productos

Aplicación de escritorio en **Visual Basic .NET, Windows Forms y SQL Server**. Permite registrar productos, consultar existencias, modificar precios y cantidades, eliminar con confirmación y saber qué productos necesitan reposición.

El proyecto corresponde al temario de Cristian Primo Velásquez. La [guía para la exposición](docs/Exposicion.md) relaciona cada punto con el código e incluye una demostración paso a paso.

## Ejecutar en Windows

1. En **Visual Studio Installer**, instala Visual Studio 2022 con **Desarrollo de escritorio de .NET**, el SDK y el paquete de destino de **.NET Framework 4.8**, y **SQL Server Express LocalDB**. Puedes agregar LocalDB desde *Componentes individuales*.
2. Clona el repositorio o descarga el ZIP del código y extráelo. Abre [Almacen.sln](Almacen.sln) en Visual Studio.
3. Si se solicita un proyecto de inicio, elige **Almacen.Escritorio**. Pulsa **F5**.

La primera ejecución crea la base `AlmacenCristian` en `(localdb)\MSSQLLocalDB` mediante autenticación de Windows. Los dos scripts SQL vienen incluidos en la DLL de datos. No hace falta copiarlos ni introducir una contraseña.

Con los datos iniciales verás **8 productos**, **99 unidades**, **3 productos por reponer** y **S/ 4,365.30** en existencias. Las siguientes ejecuciones conservan los cambios, incluso si eliminas todos los productos.

> La aplicación requiere Windows. Si ya tienes los archivos compilados, extrae toda la carpeta y abre `Almacen.Escritorio.exe` junto con sus DLL y su archivo `.exe.config`. Para esta opción basta con .NET Framework 4.8 y SQL Server Express LocalDB.

## Usar el inventario

| Acción | Cómo se realiza |
| --- | --- |
| Registrar | Pulsa **Nuevo producto**, completa los seis campos y elige **Guardar**. |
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
| [Almacen.Entidades](src/Almacen.Entidades) | Clase `Producto` con propiedades de solo lectura. |
| [Almacen.Pruebas](pruebas/Almacen.Pruebas) | Comprobaciones de las reglas de negocio y pruebas de integración. |

## Usar SQL Server Express u otra instancia

Con la configuración predeterminada de LocalDB puedes omitir este apartado. Para otro servidor, abre SQL Server Management Studio con una cuenta autorizada y sigue estos pasos.

1. Ejecuta [01_CrearBase.sql](sql/01_CrearBase.sql) en `master`.
2. Selecciona **AlmacenCristian** en la lista de bases y ejecuta [02_Productos.sql](sql/02_Productos.sql).
3. En [App.config](src/Almacen.Escritorio/App.config), cambia `PrepararLocalDB` a `false` y reemplaza el servidor de la cadena `Almacen`. Para una instancia local llamada SQLEXPRESS puedes usar lo siguiente.

```xml
<add name="Almacen" providerName="System.Data.SqlClient"
     connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=AlmacenCristian;Integrated Security=True;Pooling=True;Max Pool Size=30;Connect Timeout=15" />
```

4. Concede a la cuenta de Windows de la aplicación permisos de lectura, inserción, actualización y eliminación sobre `dbo.Productos`. Recompila el proyecto. Si utilizas la versión compilada, realiza los cambios en `Almacen.Escritorio.exe.config`.

Mantén las credenciales fuera del repositorio. Los scripts conservan la tabla existente y solo insertan los ejemplos al crearla.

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

El [flujo de GitHub Actions](.github/workflows/windows.yml) compila en Windows, ejecuta las pruebas y comprueba el arranque del formulario. Después de una ejecución correcta, el paquete **Almacen-Windows** queda disponible en la sección *Artifacts* de esa ejecución.

## Problemas frecuentes

- **No aparece el formulario al pulsar F5.** Haz clic derecho en `Almacen.Escritorio` y selecciona *Establecer como proyecto de inicio*.
- **No se encuentra la instancia.** Ejecuta `sqllocaldb info`. Si falta el comando, instala LocalDB. Si la instancia está detenida, ejecuta `sqllocaldb start MSSQLLocalDB` y pulsa **Actualizar**.
- **Faltan las referencias de .NET Framework 4.8.** Instala el paquete de destino desde Visual Studio Installer y vuelve a abrir la solución.
- **El producto cambió desde otra ventana.** Cierra el editor, pulsa **Actualizar** y revisa el registro antes de volver a modificarlo.
