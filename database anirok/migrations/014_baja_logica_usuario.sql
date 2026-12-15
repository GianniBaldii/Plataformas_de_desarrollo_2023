-- Permite conservar usuarios referenciados por ventas, historial y envíos.
IF COL_LENGTH(N'dbo.usuario', N'esta_activo') IS NULL
BEGIN
    ALTER TABLE dbo.usuario ADD esta_activo BIT NOT NULL CONSTRAINT DF_usuario_esta_activo DEFAULT (1);
END
GO
