-- Baja lógica de productos.
-- Conserva ventas, detalles e historial de precios y evita eliminar referencias.
IF COL_LENGTH(N'dbo.producto', N'esta_activo') IS NULL
BEGIN
    ALTER TABLE dbo.producto
        ADD esta_activo BIT NOT NULL
            CONSTRAINT DF_producto_esta_activo DEFAULT (1);
END;
GO

-- Los productos existentes se consideran activos al incorporar la columna.
UPDATE dbo.producto SET esta_activo = 1 WHERE esta_activo IS NULL;
GO
