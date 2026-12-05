IF DB_ID(N'PuntoDeVenta') IS NULL
BEGIN
    CREATE DATABASE PuntoDeVenta;
    PRINT 'Base de datos PuntoDeVenta creada correctamente.';
END
ELSE
BEGIN
    PRINT 'La base de datos PuntoDeVenta ya existe.';
END;
GO
