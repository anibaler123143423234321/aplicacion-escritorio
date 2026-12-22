-- Ejecutar primero en master. No se reemplaza una base existente.
IF DB_ID(N'AlmacenCristian') IS NULL
BEGIN
    CREATE DATABASE [AlmacenCristian];
END;
