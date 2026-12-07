USE anirok2;
GO

IF COL_LENGTH('dbo.categoria', 'usa_talle') IS NULL
    ALTER TABLE dbo.categoria ADD usa_talle BIT NOT NULL CONSTRAINT DF_categoria_usa_talle DEFAULT (0);
GO

IF COL_LENGTH('dbo.categoria', 'usa_subcategoria') IS NULL
    ALTER TABLE dbo.categoria ADD usa_subcategoria BIT NOT NULL CONSTRAINT DF_categoria_usa_subcategoria DEFAULT (1);
GO

-- El catálogo actual trabaja con subcategorías, pero ninguna categoría de
-- prueba utiliza talles. Estos valores pueden modificarse desde el ABM.
UPDATE dbo.categoria SET usa_talle = 0 WHERE usa_talle IS NULL;
UPDATE dbo.categoria SET usa_subcategoria = 1 WHERE usa_subcategoria IS NULL;
GO

-- "No tiene" era un registro ficticio usado para representar ausencia de
-- subcategoría. Se conserva por compatibilidad histórica; los nuevos
-- productos deben usar NULL cuando la categoría no utiliza subcategorías.
IF COL_LENGTH('dbo.producto', 'subcategoria_id') IS NOT NULL
BEGIN
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.producto') AND name = 'subcategoria_id' AND is_nullable = 0)
        ALTER TABLE dbo.producto ALTER COLUMN subcategoria_id INT NULL;
END;
GO

IF COL_LENGTH('dbo.producto', 'talle') IS NOT NULL
BEGIN
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.producto') AND name = 'talle' AND is_nullable = 0)
        ALTER TABLE dbo.producto ALTER COLUMN talle VARCHAR(45) NULL;
END;
GO
