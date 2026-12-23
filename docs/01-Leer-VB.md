# 1 · Cómo leer una línea de Visual Basic

[Temario](Temario.md) · [Glosario](Glosario.md)

**Meta.** Poder explicar una función de principio a fin. Abre [ReglasProducto.vb](../src/Almacen.Negocio/ReglasProducto.vb) y busca `EstadoStock`.

```vb
Public Function EstadoStock(stock As Integer, minimo As Integer) As String
    If stock = 0 Then Return "Agotado"
    If stock <= minimo Then Return "Stock bajo"
    Return "Disponible"
End Function
```

Lee la primera línea como una oración. «Hay una función llamada EstadoStock. Le doy dos números enteros y me devuelve un texto».

| Fragmento | Cómo leerlo |
| --- | --- |
| `Public` | Otras partes del programa pueden usarla. |
| `Function` | Un bloque de instrucciones que devuelve un resultado. |
| `EstadoStock` | El nombre que elegimos para encontrarlo e invocarlo. |
| `stock As Integer` | El primer dato de entrada es una cantidad entera. |
| `minimo As Integer` | El segundo dato es el límite de reposición. |
| `As String` después del paréntesis | El resultado será texto. |
| `If … Then` | Si se cumple la condición, haz lo que sigue. |
| `Return` | Entrega el resultado y termina la función de inmediato. |
| `End Function` | Aquí acaba la definición. |

## Sigue el recorrido a mano

Llama a la función con `EstadoStock(2, 3)`. La primera condición pregunta si 2 es 0. Es falsa, así que sigue. La segunda pregunta si 2 es menor o igual que 3. Es verdadera. Devuelve **Stock bajo** y termina.

¿Por qué se comprueba el cero primero? Si comprobáramos antes `stock <= minimo`, un producto con cero unidades y mínimo de cinco aparecería como «Stock bajo». El orden cambia el resultado.

## De dónde salen las variables

Este ejemplo corto usa la misma función. Puedes leerlo sin modificar el proyecto.

```vb
Dim unidades As Integer = 2
Dim minimo As Integer = 3
Dim precio As Decimal = 25.50D
Dim valor = unidades * precio
Dim estado = EstadoStock(unidades, minimo)
```

- `Dim` declara una variable, un nombre que permite usar un dato dentro del programa.
- `As` indica el tipo. Un `Integer` cuenta unidades. Un `Decimal` representa importes. La letra `D` identifica el literal decimal.
- A `valor` le corresponde **51.00**. Visual Basic deduce que es un decimal porque el cálculo incluye `precio`. En este proyecto `Option Infer` está activado.
- A `estado` le corresponde el texto **Stock bajo**. Las comillas señalan dónde empieza y termina un texto escrito en el código.

El signo `=` puede cumplir dos papeles. En `Dim unidades = 2` asigna un valor. En `If unidades = 2 Then` compara y produce un `Boolean`, que admite `True` o `False`.

## Cómo interpretar paréntesis y puntos

| Expresión | Qué hace |
| --- | --- |
| `txtNombre.Text` | Lee la propiedad Text del control llamado txtNombre. |
| `txtNombre.Text.Trim()` | Al texto leído le aplica una operación que elimina espacios exteriores. |
| `EstadoStock(2, 3)` | Llama a la función entregándole dos argumentos. |
| `fila("Stock")` | Accede a la columna llamada Stock de una fila. |

En `stock As Integer`, **stock** es un parámetro, el nombre que recibe un dato dentro de la función. En `EstadoStock(2, 3)`, **2** es el argumento concreto que ocupará ese lugar.

## ¿Cuándo se usa Sub?

En [FrmInventario.vb](../src/Almacen.Escritorio/FrmInventario.vb), `MostrarTotales` es un `Sub`. Actualiza etiquetas en la pantalla. En cambio, `EstadoStock` es una `Function` porque el código que la llama necesita recibir el texto del estado.

## Comprueba lo aprendido

Predice los resultados de `EstadoStock(0, 0)`, `EstadoStock(5, 5)` y `EstadoStock(6, 5)`. Después explica qué ocurriría si reemplazaras `<=` por `<`.

<details>
<summary>Ver la solución</summary>

Los resultados son **Agotado**, **Stock bajo** y **Disponible**. Con `<`, el segundo pasaría a **Disponible** al llegar exactamente al mínimo. La regla de negocio dejaría de coincidir con el filtro SQL.

</details>

[Siguiente · Clases y capas →](02-Clases.md)
