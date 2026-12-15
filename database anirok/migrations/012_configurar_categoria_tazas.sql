-- Tazas no utiliza subcategorías ni talles.
UPDATE dbo.categoria
SET usa_subcategoria = 0,
    usa_talle = 0
WHERE nombre = N'Tazas';
GO
