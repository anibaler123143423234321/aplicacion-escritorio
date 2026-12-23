# 5 · ¿Por qué aparece tantas veces _conexion.Crear()?

[Temario](Temario.md) · [Glosario](Glosario.md)

**La respuesta corta.** `Crear` es un nombre que elegimos en este proyecto. Visual Studio es el entorno donde editas y depuras. Visual Basic es el lenguaje. ADO.NET es el conjunto de herramientas de .NET que usamos para trabajar con los datos. La clase `SqlConnection` pertenece a esas herramientas.

## Hay dos nombres casi iguales

Abre [ProductoRepositorio.vb](../src/Almacen.Datos/ProductoRepositorio.vb) y busca `Using conexion = _conexion.Crear()`. Para entenderlo, mira primero estas dos líneas del repositorio.

```vb
Private ReadOnly _conexion As ConexionSql
```

```vb
_conexion = New ConexionSql(cadena)
```

La primera declara un campo de la clase. La segunda, dentro del constructor, crea el objeto auxiliar que conserva la cadena de conexión. El guion bajo es una costumbre para distinguir campos privados de variables locales.

Ahora abre [ConexionSql.vb](../src/Almacen.Datos/ConexionSql.vb). Esto es lo que hace `Crear`.

```vb
Public Function Crear() As SqlConnection
    Return New SqlConnection(_cadena)
End Function
```

| Nombre | Qué es | Cuánto dura |
| --- | --- | --- |
| `_cadena` | Texto con servidor, base y opciones, leído desde [App.config](../src/Almacen.Escritorio/App.config). | Se conserva dentro de `ConexionSql`. |
| `_conexion` | Un objeto de nuestra clase `ConexionSql` que conoce esa configuración. | El tiempo que exista el repositorio que lo conserva. |
| `conexion` | Un objeto `SqlConnection` recién construido y todavía cerrado. | Una operación, dentro del bloque `Using`. |
| `comando` | Un objeto `SqlCommand` que reúne el SQL, sus parámetros y la conexión que usará. | La ejecución de esa consulta. |

## Sigue una operación completa

Este es el método `Eliminar` del repositorio, con su explicación debajo. **Léelo como ejemplo. No necesitas borrar ningún producto para entenderlo.**

```vb
Public Function Eliminar(id As Integer, version As Integer) As Boolean
    Const sql As String = "DELETE FROM dbo.Productos WHERE Id = @id AND VersionFila = @version;"
    Using conexion = _conexion.Crear(), comando As New SqlCommand(sql, conexion)
        AgregarClave(comando, id, version)
        conexion.Open()
        Return comando.ExecuteNonQuery() = 1
    End Using
End Function
```

1. `Const sql` guarda la instrucción. Los marcadores `@id` y `@version` esperan los valores.
2. `_conexion.Crear()` construye la conexión. En este punto todavía no se ha solicitado acceso al servidor.
3. `New SqlCommand(sql, conexion)` indica qué ejecutar y por qué conexión.
4. `AgregarClave` agrega los dos números con el tipo `SqlDbType.Int`.
5. `Open()` solicita una conexión disponible con esa configuración.
6. `ExecuteNonQuery()` ejecuta el cambio. El `= 1` compara las filas afectadas con uno. Devuelve `True` si se eliminó la fila esperada.
7. Al salir de `Using` se liberan el comando y la conexión. Ocurre también al ejecutar `Return` dentro del bloque o si se produce una excepción.

### Si ya existe una conexión, ¿por qué crear otra?

Al abrir la pantalla se consulta la lista. En ese momento termina una operación. Puedes pasar diez minutos mirando la pantalla antes de editar. Durante esos diez minutos, la tabla se conserva en memoria y el programa no necesita mantener una conexión abierta para mostrarla.

Cuando eliges **Editar**, `Obtener` realiza otra operación y pide su propio objeto de conexión. Al pulsar **Guardar**, `Actualizar` pide otro. Luego `Listar` vuelve a consultar la tabla.

**Pooling** significa que el proveedor mantiene un grupo de conexiones físicas reutilizables. Con `Pooling=True`, al cerrar una conexión apta para reutilización se devuelve al grupo. Un `Open()` posterior con la misma configuración puede aprovecharla. Crear tres objetos `SqlConnection` en VB no implica abrir tres conexiones físicas nuevas. Tampoco significa que el programa cree tres bases de datos.

> Para explicarlo en clase puedes decir «Cada método toma una conexión durante el tiempo que la necesita. Crear construye el objeto, Open pide acceso, el comando ejecuta la consulta y Using libera los recursos».

## Qué método usar según la respuesta esperada

**CRUD** resume cuatro operaciones. Las letras provienen de *Create*, *Read*, *Update* y *Delete*.

| Quiero… | SQL del inventario | Herramienta | Qué recibo |
| --- | --- | --- | --- |
| Registrar | `INSERT … OUTPUT INSERTED.Id` | `ExecuteScalar` | El primer valor de la primera fila, aquí el Id nuevo. |
| Leer un producto | `SELECT … WHERE Id = @id` | `ExecuteReader` | Un lector. `Read()` intenta avanzar a la fila. |
| Llenar la cuadrícula | `SELECT … INNER JOIN …` | `SqlDataAdapter.Fill` | Filas copiadas a un `DataTable`. |
| Actualizar | `UPDATE … WHERE Id = @id AND VersionFila = @version` | `ExecuteNonQuery` | Cantidad de filas afectadas en este método. |
| Eliminar | `DELETE … WHERE …` | `ExecuteNonQuery` | Cantidad de filas afectadas en este método. |

¿Por qué aparecen números en `lector.GetInt32(2)`? Las posiciones comienzan en cero. En `Obtener`, la consulta devuelve primero `Codigo`, luego `Nombre` y después `CategoriaId`. El 2 indica la tercera columna. Si cambias el orden del `SELECT` debes revisar también el lector.

[CategoriaRepositorio.vb](../src/Almacen.Datos/CategoriaRepositorio.vb) usa `While lector.Read()` porque necesita recorrer varias categorías. Crea un objeto por fila y lo agrega a `List(Of Categoria)`.

## Cómo estudiar esto sin memorizarlo

Abre el método `Insertar`. Pulsa **F12** en `Crear` y después vuelve a `Insertar`. Busca `AgregarDatos` y, dentro de ese método, localiza `@categoriaId`. Predice qué valor tendrá si registras un cable en Conectividad con la base recién instalada.

<details>
<summary>Ver la respuesta</summary>

El parámetro lleva el entero 3. El nombre «Conectividad» se obtiene después mediante el `JOIN` al listar. Al ejecutar `ExecuteScalar` se recupera el Id del nuevo **producto**, que es un dato distinto.

</details>

[Siguiente · Errores y pruebas →](06-Errores.md)
