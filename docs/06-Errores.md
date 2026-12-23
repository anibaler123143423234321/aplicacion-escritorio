# 6 · Validar, manejar errores y probar el código

[Temario](Temario.md) · [Glosario](Glosario.md)

**Meta.** Identificar en qué parte de la aplicación se detiene un dato que no es válido.

## Sigue tres intentos de registrar un precio

| Lo que escribes | Qué ocurre | Dónde mirar |
| --- | --- | --- |
| `hola` | No se puede convertir a decimal. Se muestra un mensaje en el formulario. | [FrmProducto.LeerFormulario](../src/Almacen.Escritorio/FrmProducto.vb) |
| `0` | Se puede convertir, pero incumple la regla de precio positivo. | [ReglasProducto.Validar](../src/Almacen.Negocio/ReglasProducto.vb) |
| `25,50` | El formulario obtiene el decimal 25.50. Con los demás campos válidos, el servicio intenta guardar. | [InventarioServicio.Guardar](../src/Almacen.Negocio/InventarioServicio.vb) |

SQL Server también comprueba `CHECK (Precio > 0)`. Así protege la tabla si otro programa intenta guardar algo inválido.

## Qué significa una excepción

Una excepción es una señal de que una operación no pudo continuar normalmente. En VB, `Throw` lanza esa señal. El programa busca un `Catch` compatible que pueda manejarla.

Este ejemplo abrevia el método `Guardar` de [FrmProducto.vb](../src/Almacen.Escritorio/FrmProducto.vb). Para estudiar, compara estas líneas con el original.

```vb
Try
    Dim datos = LeerFormulario()
    Enabled = False
    IdGuardado = Await Task.Run(Function() _servicio.Guardar(datos))
Catch ex As Exception
    lblError.Text = ParaUsuario(ex)
    Return
Finally
    Enabled = True
End Try
```

- `Try` contiene el trabajo que podría fallar.
- `Catch` recibe el error en la variable `ex`. [Mensajes.ParaUsuario](../src/Almacen.Escritorio/Mensajes.vb) elige el texto que aparece en pantalla.
- `Finally` vuelve a habilitar el formulario incluso cuando el `Catch` termina con `Return`.
- En el repositorio, `Using` se ocupa de liberar los objetos que implementan `Dispose`. Aquí `Finally` se ocupa de recuperar el estado de la ventana.

### Por qué un código repetido se detecta en la base

Dos personas podrían intentar registrar simultáneamente `DEMO-01`. Una consulta previa puede dar vía libre a ambas. La restricción `UNIQUE` es la que impide guardar dos veces el mismo código.

En `InventarioServicio.Guardar` se usa `Catch ex As SqlException When ex.Number = 2601 OrElse ex.Number = 2627`. `When` limita el manejo a esos números de error. El servicio devuelve un mensaje útil e identifica el campo mediante `NameOf(producto.Codigo)`.

### Por qué una comilla no rompe la búsqueda

```vb
comando.Parameters.Add("@filtro", SqlDbType.NVarChar, 100).Value = filtro
```

La consulta ya contiene `@filtro`. El valor se envía como texto Unicode de hasta 100 caracteres. Una búsqueda como `D'Ávila` mantiene la comilla como dato. En [ProductoRepositorio.Listar](../src/Almacen.Datos/ProductoRepositorio.vb), `CHARINDEX` busca el texto dentro del código, producto o categoría.

## Dos ventanas editando el mismo registro

1. Ana y Luis abren el mismo cable con `VersionFila = 1`.
2. Ana cambia el stock y guarda. El `UPDATE` encuentra la versión 1 y la incrementa a 2.
3. Luis intenta guardar su copia. Su condición todavía pide la versión 1.
4. SQL Server modifica cero filas. El servicio pide actualizar la lista para que Luis pueda revisar el cambio.

A esta comprobación se le llama **control de concurrencia optimista**. `VersionFila` es un entero que este proyecto incrementa en el `UPDATE`.

## Cómo se comprueba automáticamente

En [Pruebas.vb](../pruebas/Almacen.Pruebas/Pruebas.vb), empieza por `ProbarReglas`. Lee esta instrucción como una afirmación.

```vb
Verificar(EstadoStock(5, 5) = "Stock bajo", "límite de reposición")
```

La primera parte tiene que dar `True`. Si da `False`, el texto de la segunda parte permite localizar el fallo. `EsperarError` comprueba lo contrario en los casos inválidos, por ejemplo que se rechace una categoría vacía.

`ProbarSql` recorre una operación completa contra otra base. El [flujo de Windows](../.github/workflows/windows.yml) prepara `AlmacenCristianPruebas` en LocalDB, ejecuta el CRUD y comprueba el arranque. En tu uso diario la aplicación apunta a `.\SQLEXPRESS`.

## Si vuelve a aparecer un error en conexion.Open()

Comprueba la instancia de [App.config](../src/Almacen.Escritorio/App.config), la base y la cuenta de Windows. Intenta conectar en SSMS con esos mismos datos. Si SSMS tampoco conecta, revisa el servicio de SQL Server. Si el error menciona la columna `CategoriaId` al ejecutar la consulta, revisa la estructura de la base. **Un error de conexión por sí solo no justifica reiniciar las tablas.**

[Siguiente · Laboratorio y examen →](07-Practica.md)
