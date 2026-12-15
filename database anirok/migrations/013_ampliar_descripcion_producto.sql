-- La validación del formulario permite descripciones de hasta 500 caracteres.
IF COL_LENGTH(N'dbo.producto', N'descripción') IS NOT NULL
BEGIN
    ALTER TABLE dbo.producto ALTER COLUMN [descripción] VARCHAR(500) NULL;
END
GO
