-- Solo lectura. Sirve tanto después de instalar como después de migrar.
USE [AlmacenCristian];

-- 1. ¿A qué categoría pertenece cada producto?
SELECT p.Id, p.Codigo, p.Nombre, p.CategoriaId, c.Nombre AS Categoria,
       p.Precio, p.Stock, p.StockMinimo, p.VersionFila
FROM dbo.Productos AS p
INNER JOIN dbo.Categorias AS c ON c.Id = p.CategoriaId
ORDER BY p.Codigo;

-- 2. ¿Cuántos productos tiene cada categoría? Se incluyen las que están vacías.
SELECT c.Id, c.Nombre, COUNT(p.Id) AS Productos, COALESCE(SUM(CONVERT(BIGINT, p.Stock)), 0) AS Unidades
FROM dbo.Categorias AS c
LEFT JOIN dbo.Productos AS p ON p.CategoriaId = c.Id
GROUP BY c.Id, c.Nombre
ORDER BY c.Nombre;

-- 3. Debe devolver cero.
SELECT COUNT(*) AS ProductosSinCategoria
FROM dbo.Productos AS p
LEFT JOIN dbo.Categorias AS c ON c.Id = p.CategoriaId
WHERE c.Id IS NULL;

-- 4. Debe aparecer la clave foránea activa, validada y sin borrado en cascada.
SELECT name, is_disabled, is_not_trusted, delete_referential_action_desc
FROM sys.foreign_keys
WHERE parent_object_id = OBJECT_ID(N'dbo.Productos')
  AND referenced_object_id = OBJECT_ID(N'dbo.Categorias');
