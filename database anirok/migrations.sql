SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

-- Los índices filtrados exigían SET QUOTED_IDENTIFIER ON en cada conexión.
-- Entity Framework no lo garantiza al insertar, por eso se usan índices
-- únicos normales y se mantiene la compatibilidad con los datos actuales.
IF EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'UX_usuario_nombre'
      AND object_id = OBJECT_ID(N'dbo.usuario')
      AND filter_definition IS NOT NULL
)
    DROP INDEX UX_usuario_nombre ON dbo.usuario;
GO

IF EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = N'UX_usuario_mail'
      AND object_id = OBJECT_ID(N'dbo.usuario')
      AND filter_definition IS NOT NULL
)
    DROP INDEX UX_usuario_mail ON dbo.usuario;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_usuario_nombre' AND object_id = OBJECT_ID(N'dbo.usuario'))
    CREATE UNIQUE INDEX UX_usuario_nombre ON dbo.usuario(nombre);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_usuario_mail' AND object_id = OBJECT_ID(N'dbo.usuario'))
    CREATE UNIQUE INDEX UX_usuario_mail ON dbo.usuario(mail);
GO

IF COL_LENGTH(N'dbo.detalle_venta', N'precio_unitario') IS NULL
    ALTER TABLE dbo.detalle_venta ADD precio_unitario REAL NULL;
GO

UPDATE detalle
SET precio_unitario = producto.precio
FROM dbo.detalle_venta AS detalle
INNER JOIN dbo.producto AS producto ON producto.id = detalle.producto_id
WHERE detalle.precio_unitario IS NULL;
GO

IF EXISTS (
    SELECT 1
    FROM sys.columns
    WHERE object_id = OBJECT_ID(N'dbo.detalle_venta')
      AND name = N'precio_unitario'
      AND is_nullable = 1
)
    ALTER TABLE dbo.detalle_venta ALTER COLUMN precio_unitario REAL NOT NULL;
GO

-- Configuración funcional de categorías:
-- cada categoría define si sus productos requieren talle y/o subcategoría.
-- Los productos pueden quedar sin esos datos cuando la categoría no los utiliza.
IF COL_LENGTH(N'dbo.categoria', N'usa_talle') IS NULL
    ALTER TABLE dbo.categoria ADD usa_talle BIT NOT NULL CONSTRAINT DF_categoria_usa_talle DEFAULT (0);
GO

IF COL_LENGTH(N'dbo.categoria', N'usa_subcategoria') IS NULL
    ALTER TABLE dbo.categoria ADD usa_subcategoria BIT NOT NULL CONSTRAINT DF_categoria_usa_subcategoria DEFAULT (1);
GO

IF COL_LENGTH(N'dbo.producto', N'subcategoria_id') IS NOT NULL
   AND EXISTS (
       SELECT 1 FROM sys.columns
       WHERE object_id = OBJECT_ID(N'dbo.producto')
         AND name = N'subcategoria_id'
         AND is_nullable = 0
   )
    ALTER TABLE dbo.producto ALTER COLUMN subcategoria_id INT NULL;
GO

IF COL_LENGTH(N'dbo.producto', N'talle') IS NOT NULL
   AND EXISTS (
       SELECT 1 FROM sys.columns
       WHERE object_id = OBJECT_ID(N'dbo.producto')
         AND name = N'talle'
         AND is_nullable = 0
   )
    ALTER TABLE dbo.producto ALTER COLUMN talle VARCHAR(45) NULL;
GO

-- Baja lógica de productos: se conserva la trazabilidad de ventas e historiales.
IF COL_LENGTH(N'dbo.producto', N'esta_activo') IS NULL
BEGIN
    ALTER TABLE dbo.producto
        ADD esta_activo BIT NOT NULL
            CONSTRAINT DF_producto_esta_activo DEFAULT (1);
END
GO
