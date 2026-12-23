# 7 · Laboratorio de depuración y autoexamen

[Temario](Temario.md) · [Glosario](Glosario.md)

**Meta.** Explicar cómo viaja un producto desde la ventana hasta la base. Utiliza una copia de práctica y códigos que no existan todavía. Si ya tienes datos personales en el inventario, consérvalos y usa otro código libre.

## Primero aprende cuatro teclas

| Tecla en Visual Studio | Acción |
| --- | --- |
| F9 | Coloca o quita un punto de interrupción en la línea actual. |
| F5 | Inicia la depuración o continúa hasta la siguiente pausa. |
| F10 | Ejecuta la línea sin entrar en el método que llama. |
| F11 | Entra en el método llamado cuando hay código disponible. |

Una línea amarilla señala la instrucción que está a punto de ejecutarse. Coloca el puntero sobre una variable o abre **Depurar → Ventanas → Variables locales**. Cuando quieras ver el resultado de una asignación, avanza con F10.

## Práctica 1 · Seguir un registro

Pulsa **Nuevo producto**. Introduce los datos y coloca los puntos de interrupción antes de pulsar **Guardar**.

| Código | Nombre | Categoría | Precio | Stock | Mínimo |
| --- | --- | --- | ---: | ---: | ---: |
| demo-01 | Cable de carga | Conectividad | 25.50 | 2 | 3 |

| Pausa | Busca esta instrucción | Qué inspeccionar |
| --- | --- | --- |
| 1. [FrmProducto](../src/Almacen.Escritorio/FrmProducto.vb) | `Dim datos = LeerFormulario()` | Después de F10, `datos.Codigo` vale DEMO-01. `datos.Id` vale 0. |
| 2. [InventarioServicio](../src/Almacen.Negocio/InventarioServicio.vb) | `Validar(producto)` | Entra con F11. Comprueba `Precio`, `Stock` y `StockMinimo`. |
| 3. [ProductoRepositorio](../src/Almacen.Datos/ProductoRepositorio.vb) | `AgregarDatos(comando, producto)` dentro de `Insertar` | Entra en `AgregarDatos` y encuentra la asignación de `@categoriaId`. En la base inicial recibe 3. |
| 4. [ProductoRepositorio](../src/Almacen.Datos/ProductoRepositorio.vb) | `conexion.Open()` dentro de `Insertar` | Antes de F10, `conexion.State` vale `Closed`. Después vale `Open` si la conexión tuvo éxito. |
| 5. [FrmProducto](../src/Almacen.Escritorio/FrmProducto.vb) | `DialogResult = DialogResult.OK` | `IdGuardado` ya es positivo. No presupongas que será 9, porque un identificador puede saltarse. |

Pulsa F5 y busca `DEMO-01`. Deberías obtener una fila, **S/ 51.00** de valor y el estado **Stock bajo**. Quita los puntos de interrupción después del ejercicio.

## Práctica 2 · Verificar la relación 1 a muchos

1. Crea una categoría con un nombre de prueba, por ejemplo `Taller-01`.
2. Edita solo tu cable de prueba y asígnalo a `Taller-01`.
3. Renombra la categoría a `Taller-02`. Busca ese texto. El mismo cable debe aparecer.
4. Intenta eliminar esa categoría de prueba mientras el cable la usa. Tras confirmar, se mostrará el aviso de categoría en uso.
5. Devuelve el cable a Conectividad. Ahora podrás eliminar la categoría vacía.

¿Qué dato permaneció igual durante el paso 3? Compruébalo antes y después de renombrar en una ventana nueva de SSMS. Esta consulta solo lee.

```sql
SELECT p.Id, p.Codigo, p.CategoriaId, c.Nombre AS Categoria
FROM AlmacenCristian.dbo.Productos AS p
INNER JOIN AlmacenCristian.dbo.Categorias AS c ON c.Id = p.CategoriaId
WHERE p.Codigo = N'DEMO-01';
```

## Práctica 3 · Provocar un error controlado

Abre tu cable e intenta guardar precio cero. Observa que el formulario sigue disponible y conserva lo escrito. Corrige a `25.50`, cambia el stock a 8 y guarda. Busca el código y comprueba que ahora vale **S/ 204.00** en total. Al finalizar, elimina únicamente tu producto de práctica.

## Autoexamen de diez puntos

Contesta sin mirar el código. Cada respuesta correcta y explicada con un ejemplo vale un punto.

1. ¿Qué diferencia hay entre Visual Studio, Visual Basic y Windows Forms?
2. ¿Qué valor recibe `CategoriaId` si seleccionas Conectividad tras la instalación?
3. ¿Cómo decide el servicio entre insertar y actualizar?
4. ¿Por qué aparece `_conexion.Crear()` en varios métodos?
5. ¿Qué diferencia hay entre `ExecuteScalar` y `ExecuteNonQuery`?
6. ¿Cómo sigue visible la tabla cuando se cierra la conexión?
7. ¿Para qué sirven `@codigo` y `@nombre`?
8. ¿Quién impide eliminar una categoría con productos?
9. Si el precio vale cero, ¿qué procedimiento evita llegar al repositorio?
10. ¿Qué indica que un `UPDATE` por Id y versión afectó cero filas?

<details>
<summary>Ver respuestas razonadas</summary>

1. Visual Studio es el entorno para programar, Visual Basic el lenguaje y Windows Forms la biblioteca de ventanas y controles.
2. Recibe 3 en la instalación inicial. El desplegable muestra el nombre y entrega el identificador.
3. Un producto con `Id = 0` se inserta. Si tiene Id existente, se intenta actualizar esa fila y su versión.
4. Cada operación construye su objeto de conexión, lo abre mientras lo necesita y lo libera al salir de `Using`. El proveedor puede reutilizar conexiones físicas.
5. El primero devuelve el primer valor del resultado, como el Id generado. El segundo devuelve en nuestro CRUD cuántas filas se modificaron.
6. `SqlDataAdapter.Fill` copió las filas a un `DataTable` en memoria.
7. Son parámetros que separan los datos del texto de la consulta.
8. La clave foránea en SQL Server. El servicio traduce el error a un aviso de reasignación.
9. `ReglasProducto.Validar`. Es un procedimiento `Sub` que lanza una excepción si el precio es inválido.
10. Ya no existe esa fila con esa versión. Puede haberse editado o eliminado desde otra ventana.

</details>

Si dudas en las preguntas 1 a 3, repasa las sesiones 1 a 3. Para las preguntas 4 a 7, vuelve a [Conexiones](05-Conexiones.md). Para las últimas tres, consulta [Categorías](04-Categorias.md) y [Errores](06-Errores.md).

[Preparar la exposición →](Exposicion.md)
