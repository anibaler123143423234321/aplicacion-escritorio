# 4 · SQL y la relación entre productos y categorías

[Temario](Temario.md) · [Glosario](Glosario.md)

**Meta.** Leer una consulta que une dos tablas y poder dibujar la relación.

> [!WARNING]
> Para estudiar, abre [Almacen.sql](../sql/Almacen.sql) como texto. Ejecutarlo completo borra las dos tablas y repone los ejemplos. Las consultas de esta lección solo leen datos. Pruébalas en una consulta nueva de SSMS con la base **AlmacenCristian** seleccionada.

## Dos tablas pequeñas

Una **tabla** organiza datos en columnas y filas. Una columna describe una característica. Una fila representa un elemento. Mira este recorte de los ejemplos iniciales.

**Categorias**

| Id | Nombre |
| ---: | --- |
| 1 | Accesorios |
| 2 | Audio |
| 3 | Conectividad |
| 4 | Almacenamiento |

**Productos**

| Codigo | Nombre | CategoriaId |
| --- | --- | ---: |
| ACC-001 | Mouse inalámbrico | 1 |
| ACC-002 | Teclado compacto | 1 |
| ACC-003 | Soporte para laptop | 1 |
| CAB-001 | Cable USB-C 1 m | 3 |

Encuentra el **3** de la última fila. Busca el mismo número en la primera tabla. Acabas de hacer a mano lo que hará el `JOIN`. El cable pertenece a **Conectividad**.

### Por qué separamos las categorías

Antes el nombre «Accesorios» se escribía en cada producto. Al cambiarlo, era posible dejar algunos con el nombre anterior. **Normalizar** en este caso consiste en guardar el nombre una vez en `Categorias` y referirlo mediante `Productos.CategoriaId`.

| Término | En este inventario |
| --- | --- |
| Clave primaria, PK | `Categorias.Id` identifica una categoría sin repetirla. `Productos.Id` cumple el mismo papel para los productos. |
| Clave foránea, FK | `Productos.CategoriaId` debe apuntar a un `Categorias.Id` existente. |
| Relación uno a muchos | Una categoría puede tener cero, uno o muchos productos. Cada producto pertenece a una sola categoría. |
| Integridad referencial | SQL Server impide dejar un producto apuntando a una categoría inexistente. |
| `NOT NULL` | El producto necesita un valor para `CategoriaId`. |
| `UNIQUE` | Evita dos categorías con el mismo nombre. También evita repetir códigos de producto. |

Con `ON DELETE NO ACTION`, si intentas eliminar «Accesorios» mientras un producto la usa, SQL Server rechaza el borrado. Para poder eliminarla debes reasignar antes esos productos.

## Aprende a leer el único archivo SQL

| Paso del archivo | Léelo así |
| --- | --- |
| 1. `USE` y `CREATE DATABASE` | Elige la base. Si falta, la crea. `GO` separa bloques que SSMS envía al servidor. |
| 2. `DROP TABLE IF EXISTS` | Elimina por completo las tablas indicadas. Primero van los productos porque dependen de las categorías. |
| 3. `CREATE TABLE dbo.Categorias` | Define los nombres de categoría. `IDENTITY(1,1)` genera identificadores desde 1 en incrementos de 1. |
| 4. `CREATE TABLE dbo.Productos` | Define los campos y las restricciones. `CHECK` impide, por ejemplo, guardar precios negativos. |
| 5. `INSERT INTO` | Agrega cuatro categorías y ocho productos. `COMMIT` confirma el cambio. |
| 6. `SELECT` | Muestra los productos acompañados por el nombre de su categoría. |

`dbo` es el esquema, una forma de agrupar objetos dentro de la base. `BEGIN TRANSACTION` inicia un conjunto de cambios. `SET XACT_ABORT ON` hace que SQL Server revierta la transacción ante errores de ejecución que la abortan. **Una vez confirmado el reinicio, los datos anteriores solo se recuperan si dispones de un respaldo.**

## Consulta 1 · Ver a qué categoría pertenece cada producto

```sql
SELECT p.Codigo, p.Nombre, p.CategoriaId, c.Nombre AS Categoria
FROM dbo.Productos AS p
INNER JOIN dbo.Categorias AS c ON c.Id = p.CategoriaId
ORDER BY p.Codigo;
```

Empieza por `FROM`. Llamamos `p` a Productos y `c` a Categorias para abreviar. `ON` explica qué números deben coincidir. `SELECT` elige las columnas visibles. `AS Categoria` le pone un título a la columna resultante. Ese título explica por qué ves «Categoría» en la cuadrícula aunque en Productos solo se guarde el Id.

## Consulta 2 · Contar hasta las categorías vacías

```sql
SELECT c.Nombre, COUNT(p.Id) AS Cantidad
FROM dbo.Categorias AS c
LEFT JOIN dbo.Productos AS p ON p.CategoriaId = c.Id
GROUP BY c.Id, c.Nombre
ORDER BY c.Nombre;
```

`LEFT JOIN` conserva las categorías de la izquierda aunque no haya productos asociados. `COUNT(p.Id)` cuenta los identificadores de productos encontrados. `GROUP BY` reúne las filas que corresponden a la misma categoría.

**Práctica.** Crea «Papelería» en la ventana Categorías, sin agregar productos. Ejecuta solo las dos consultas de esta lección. ¿Dónde aparecerá Papelería?

<details>
<summary>Ver respuesta y cantidades de control</summary>

La primera consulta muestra productos, así que Papelería no aparece. La segunda la muestra con **0**. Los datos de ejemplo restantes son Accesorios 3, Almacenamiento 2, Audio 1 y Conectividad 2. Puedes eliminar la categoría vacía al terminar la práctica.

</details>

[Siguiente · Por qué se repite _conexion.Crear() →](05-Conexiones.md)
