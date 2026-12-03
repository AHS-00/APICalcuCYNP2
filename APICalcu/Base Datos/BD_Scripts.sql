-- =============================================================================
-- Proyecto      : APICalcu - Calculadora de conversiones numericas
-- Archivo       : BD_Scripts.sql
-- Descripcion   : Creacion de la base de datos Calculadora, la tabla de historial,
--                 la tabla de registro de errores, las funciones de conversion y
--                 los procedimientos almacenados del CRUD de HistorialConversiones.
-- Motor         : Microsoft SQL Server 2016 SP1 o superior (usa CREATE OR ALTER)
-- =============================================================================

IF DB_ID('Calculadora') IS NULL
BEGIN
    CREATE DATABASE Calculadora;
END
GO

USE Calculadora;
GO

-- =============================================================================
-- TABLAS
-- =============================================================================

-- -----------------------------------------------------------------------------
-- Tabla: HistorialConversiones
-- Guarda cada conversion realizada junto con sus campos de auditoria.
-- -----------------------------------------------------------------------------
IF OBJECT_ID('dbo.HistorialConversiones', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.HistorialConversiones (
        Id                  INT IDENTITY(1,1) NOT NULL,
        Tipo_Operacion      VARCHAR(100)  NOT NULL,
        Valor_Entrada       VARCHAR(64)   NOT NULL,
        Valor_Salida        VARCHAR(64)   NOT NULL,
        Fecha_Adicion       DATETIME      NOT NULL CONSTRAINT DF_HistorialConversiones_Fecha_Adicion DEFAULT GETDATE(),
        Creado_Por          NVARCHAR(50)  NOT NULL,
        Fecha_Modificacion  DATETIME      NULL,
        Modificado_Por      NVARCHAR(50)  NULL,
        CONSTRAINT PK_HistorialConversiones PRIMARY KEY (Id)
    );

    CREATE INDEX idx_tipo_operacion ON dbo.HistorialConversiones (Tipo_Operacion);
END
GO

-- -----------------------------------------------------------------------------
-- Tabla: RegistroErrores
-- Bitacora de los errores capturados en los bloques CATCH de los procedimientos.
-- -----------------------------------------------------------------------------
IF OBJECT_ID('dbo.RegistroErrores', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.RegistroErrores (
        Id              INT IDENTITY(1,1) NOT NULL,
        Procedimiento   NVARCHAR(128)  NULL,
        Numero_Error    INT            NULL,
        Severidad       INT            NULL,
        Estado          INT            NULL,
        Linea           INT            NULL,
        Mensaje_Error   NVARCHAR(4000) NULL,
        Fecha_Adicion   DATETIME       NOT NULL CONSTRAINT DF_RegistroErrores_Fecha_Adicion DEFAULT GETDATE(),
        CONSTRAINT PK_RegistroErrores PRIMARY KEY (Id)
    );
END
GO

-- =============================================================================
-- FUNCIONES DE CONVERSION
-- Todas reciben el valor como texto y devuelven el resultado como texto.
-- Si el valor de entrada no es valido para la base indicada devuelven NULL,
-- porque las funciones de SQL Server no permiten TRY...CATCH ni RAISERROR;
-- la validacion del NULL se hace en la capa del API.
-- Se usa BIGINT para soportar valores mayores que INT.
-- =============================================================================

-- -----------------------------------------------------------------------------
-- 1. Decimal a binario
-- -----------------------------------------------------------------------------
CREATE OR ALTER FUNCTION dbo.fn_DecimalABinario (@Valor VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    DECLARE @Decimal BIGINT = TRY_CAST(LTRIM(RTRIM(@Valor)) AS BIGINT);
    DECLARE @Binario VARCHAR(64) = '';

    -- Validacion: debe ser un numero entero no negativo
    IF @Decimal IS NULL OR @Decimal < 0
        RETURN NULL;

    IF @Decimal = 0
        RETURN '0';

    WHILE @Decimal > 0
    BEGIN
        SET @Binario = CAST(@Decimal % 2 AS VARCHAR(1)) + @Binario;
        SET @Decimal = @Decimal / 2;
    END

    RETURN @Binario;
END;
GO

-- -----------------------------------------------------------------------------
-- 2. Binario a decimal
-- -----------------------------------------------------------------------------
CREATE OR ALTER FUNCTION dbo.fn_BinarioADecimal (@Valor VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    DECLARE @Binario VARCHAR(64) = LTRIM(RTRIM(@Valor));
    DECLARE @Decimal BIGINT = 0;
    DECLARE @Posicion INT = 1;
    DECLARE @Longitud INT = LEN(@Binario);

    -- Validacion: solo digitos 0 y 1, y maximo 62 digitos para no desbordar BIGINT
    IF @Binario IS NULL OR @Longitud = 0 OR @Longitud > 62 OR @Binario LIKE '%[^01]%'
        RETURN NULL;

    WHILE @Posicion <= @Longitud
    BEGIN
        SET @Decimal = @Decimal * 2 + CAST(SUBSTRING(@Binario, @Posicion, 1) AS BIGINT);
        SET @Posicion = @Posicion + 1;
    END

    RETURN CAST(@Decimal AS VARCHAR(64));
END;
GO

-- -----------------------------------------------------------------------------
-- 3. Decimal a octal
-- -----------------------------------------------------------------------------
CREATE OR ALTER FUNCTION dbo.fn_DecimalAOctal (@Valor VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    DECLARE @Decimal BIGINT = TRY_CAST(LTRIM(RTRIM(@Valor)) AS BIGINT);
    DECLARE @Octal VARCHAR(64) = '';

    IF @Decimal IS NULL OR @Decimal < 0
        RETURN NULL;

    IF @Decimal = 0
        RETURN '0';

    WHILE @Decimal > 0
    BEGIN
        SET @Octal = CAST(@Decimal % 8 AS VARCHAR(1)) + @Octal;
        SET @Decimal = @Decimal / 8;
    END

    RETURN @Octal;
END;
GO

-- -----------------------------------------------------------------------------
-- 4. Octal a decimal
-- -----------------------------------------------------------------------------
CREATE OR ALTER FUNCTION dbo.fn_OctalADecimal (@Valor VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    DECLARE @Octal VARCHAR(64) = LTRIM(RTRIM(@Valor));
    DECLARE @Decimal BIGINT = 0;
    DECLARE @Posicion INT = 1;
    DECLARE @Longitud INT = LEN(@Octal);

    -- Validacion: solo digitos del 0 al 7, maximo 20 digitos
    IF @Octal IS NULL OR @Longitud = 0 OR @Longitud > 20 OR @Octal LIKE '%[^0-7]%'
        RETURN NULL;

    WHILE @Posicion <= @Longitud
    BEGIN
        SET @Decimal = @Decimal * 8 + CAST(SUBSTRING(@Octal, @Posicion, 1) AS BIGINT);
        SET @Posicion = @Posicion + 1;
    END

    RETURN CAST(@Decimal AS VARCHAR(64));
END;
GO

-- -----------------------------------------------------------------------------
-- 5. Decimal a hexadecimal
-- -----------------------------------------------------------------------------
CREATE OR ALTER FUNCTION dbo.fn_DecimalAHexadecimal (@Valor VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    DECLARE @Decimal BIGINT = TRY_CAST(LTRIM(RTRIM(@Valor)) AS BIGINT);
    DECLARE @Hexadecimal VARCHAR(64) = '';
    DECLARE @Digitos CHAR(16) = '0123456789ABCDEF';

    IF @Decimal IS NULL OR @Decimal < 0
        RETURN NULL;

    IF @Decimal = 0
        RETURN '0';

    WHILE @Decimal > 0
    BEGIN
        SET @Hexadecimal = SUBSTRING(@Digitos, CAST(@Decimal % 16 AS INT) + 1, 1) + @Hexadecimal;
        SET @Decimal = @Decimal / 16;
    END

    RETURN @Hexadecimal;
END;
GO

-- -----------------------------------------------------------------------------
-- 6. Hexadecimal a decimal
-- Se calcula digito por digito para aceptar cualquier longitud (par o impar).
-- -----------------------------------------------------------------------------
CREATE OR ALTER FUNCTION dbo.fn_HexadecimalADecimal (@Valor VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    DECLARE @Hexadecimal VARCHAR(64) = UPPER(LTRIM(RTRIM(@Valor)));
    DECLARE @Decimal BIGINT = 0;
    DECLARE @Posicion INT = 1;
    DECLARE @Longitud INT = LEN(@Hexadecimal);
    DECLARE @Digitos CHAR(16) = '0123456789ABCDEF';

    -- Validacion: solo 0-9 y A-F, maximo 15 digitos para no desbordar BIGINT
    IF @Hexadecimal IS NULL OR @Longitud = 0 OR @Longitud > 15 OR @Hexadecimal LIKE '%[^0-9A-F]%'
        RETURN NULL;

    WHILE @Posicion <= @Longitud
    BEGIN
        SET @Decimal = @Decimal * 16 + CHARINDEX(SUBSTRING(@Hexadecimal, @Posicion, 1), @Digitos) - 1;
        SET @Posicion = @Posicion + 1;
    END

    RETURN CAST(@Decimal AS VARCHAR(64));
END;
GO

-- -----------------------------------------------------------------------------
-- 7. Binario a hexadecimal
-- -----------------------------------------------------------------------------
CREATE OR ALTER FUNCTION dbo.fn_BinarioAHexadecimal (@Valor VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    RETURN dbo.fn_DecimalAHexadecimal(dbo.fn_BinarioADecimal(@Valor));
END;
GO

-- -----------------------------------------------------------------------------
-- 8. Hexadecimal a binario
-- -----------------------------------------------------------------------------
CREATE OR ALTER FUNCTION dbo.fn_HexadecimalABinario (@Valor VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    RETURN dbo.fn_DecimalABinario(dbo.fn_HexadecimalADecimal(@Valor));
END;
GO

-- -----------------------------------------------------------------------------
-- 9. Binario a octal
-- -----------------------------------------------------------------------------
CREATE OR ALTER FUNCTION dbo.fn_BinarioAOctal (@Valor VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    RETURN dbo.fn_DecimalAOctal(dbo.fn_BinarioADecimal(@Valor));
END;
GO

-- -----------------------------------------------------------------------------
-- 10. Octal a binario
-- -----------------------------------------------------------------------------
CREATE OR ALTER FUNCTION dbo.fn_OctalABinario (@Valor VARCHAR(64))
RETURNS VARCHAR(64)
AS
BEGIN
    RETURN dbo.fn_DecimalABinario(dbo.fn_OctalADecimal(@Valor));
END;
GO

-- =============================================================================
-- PROCEDIMIENTOS ALMACENADOS - CRUD DE HistorialConversiones
-- Cada procedimiento usa TRY...CATCH; los que modifican datos usan transacciones.
-- En el CATCH se revierte la transaccion, se guarda el error en RegistroErrores
-- y se relanza el error para que el API lo reciba.
-- =============================================================================

-- -----------------------------------------------------------------------------
-- Crear: inserta una conversion y devuelve el Id generado en @Id
-- -----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.sp_CrearHistorialConversion
    @Tipo_Operacion VARCHAR(100),
    @Valor_Entrada  VARCHAR(64),
    @Valor_Salida   VARCHAR(64),
    @Creado_Por     NVARCHAR(50),
    @Id             INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF LTRIM(RTRIM(ISNULL(@Tipo_Operacion, ''))) = ''
           OR LTRIM(RTRIM(ISNULL(@Valor_Entrada, ''))) = ''
           OR LTRIM(RTRIM(ISNULL(@Valor_Salida, ''))) = ''
           OR LTRIM(RTRIM(ISNULL(@Creado_Por, ''))) = ''
        BEGIN
            RAISERROR('El tipo de operacion, los valores de entrada y salida y el usuario creador son obligatorios.', 16, 1);
        END

        BEGIN TRANSACTION;

        INSERT INTO dbo.HistorialConversiones (Tipo_Operacion, Valor_Entrada, Valor_Salida, Fecha_Adicion, Creado_Por)
        VALUES (@Tipo_Operacion, @Valor_Entrada, @Valor_Salida, GETDATE(), @Creado_Por);

        SET @Id = CAST(SCOPE_IDENTITY() AS INT);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        DECLARE @MensajeError NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @Severidad INT = ERROR_SEVERITY();
        DECLARE @Estado INT = ERROR_STATE();

        INSERT INTO dbo.RegistroErrores (Procedimiento, Numero_Error, Severidad, Estado, Linea, Mensaje_Error)
        VALUES (ERROR_PROCEDURE(), ERROR_NUMBER(), @Severidad, @Estado, ERROR_LINE(), @MensajeError);

        RAISERROR(@MensajeError, @Severidad, @Estado);
    END CATCH
END;
GO

-- -----------------------------------------------------------------------------
-- Leer: devuelve todo el historial, del mas reciente al mas antiguo
-- -----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.sp_LeerHistorialConversiones
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        SELECT Id, Tipo_Operacion, Valor_Entrada, Valor_Salida,
               Fecha_Adicion, Creado_Por, Fecha_Modificacion, Modificado_Por
        FROM dbo.HistorialConversiones
        ORDER BY Id DESC;
    END TRY
    BEGIN CATCH
        DECLARE @MensajeError NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @Severidad INT = ERROR_SEVERITY();
        DECLARE @Estado INT = ERROR_STATE();

        INSERT INTO dbo.RegistroErrores (Procedimiento, Numero_Error, Severidad, Estado, Linea, Mensaje_Error)
        VALUES (ERROR_PROCEDURE(), ERROR_NUMBER(), @Severidad, @Estado, ERROR_LINE(), @MensajeError);

        RAISERROR(@MensajeError, @Severidad, @Estado);
    END CATCH
END;
GO

-- -----------------------------------------------------------------------------
-- Buscar por Id: devuelve un registro especifico (cero filas si no existe)
-- -----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.sp_BuscarHistorialConversionPorId
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        SELECT Id, Tipo_Operacion, Valor_Entrada, Valor_Salida,
               Fecha_Adicion, Creado_Por, Fecha_Modificacion, Modificado_Por
        FROM dbo.HistorialConversiones
        WHERE Id = @Id;
    END TRY
    BEGIN CATCH
        DECLARE @MensajeError NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @Severidad INT = ERROR_SEVERITY();
        DECLARE @Estado INT = ERROR_STATE();

        INSERT INTO dbo.RegistroErrores (Procedimiento, Numero_Error, Severidad, Estado, Linea, Mensaje_Error)
        VALUES (ERROR_PROCEDURE(), ERROR_NUMBER(), @Severidad, @Estado, ERROR_LINE(), @MensajeError);

        RAISERROR(@MensajeError, @Severidad, @Estado);
    END CATCH
END;
GO

-- -----------------------------------------------------------------------------
-- Buscar por tipo de operacion: busqueda parcial con LIKE
-- -----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.sp_BuscarHistorialConversionPorTipo
    @Tipo_Operacion VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        SELECT Id, Tipo_Operacion, Valor_Entrada, Valor_Salida,
               Fecha_Adicion, Creado_Por, Fecha_Modificacion, Modificado_Por
        FROM dbo.HistorialConversiones
        WHERE Tipo_Operacion LIKE '%' + @Tipo_Operacion + '%'
        ORDER BY Id DESC;
    END TRY
    BEGIN CATCH
        DECLARE @MensajeError NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @Severidad INT = ERROR_SEVERITY();
        DECLARE @Estado INT = ERROR_STATE();

        INSERT INTO dbo.RegistroErrores (Procedimiento, Numero_Error, Severidad, Estado, Linea, Mensaje_Error)
        VALUES (ERROR_PROCEDURE(), ERROR_NUMBER(), @Severidad, @Estado, ERROR_LINE(), @MensajeError);

        RAISERROR(@MensajeError, @Severidad, @Estado);
    END CATCH
END;
GO

-- -----------------------------------------------------------------------------
-- Modificar: actualiza un registro y sus campos de auditoria
-- -----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.sp_ModificarHistorialConversion
    @Id             INT,
    @Tipo_Operacion VARCHAR(100),
    @Valor_Entrada  VARCHAR(64),
    @Valor_Salida   VARCHAR(64),
    @Modificado_Por NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.HistorialConversiones WHERE Id = @Id)
        BEGIN
            RAISERROR('No existe un registro de historial con el Id indicado.', 16, 1);
        END

        IF LTRIM(RTRIM(ISNULL(@Tipo_Operacion, ''))) = ''
           OR LTRIM(RTRIM(ISNULL(@Valor_Entrada, ''))) = ''
           OR LTRIM(RTRIM(ISNULL(@Valor_Salida, ''))) = ''
           OR LTRIM(RTRIM(ISNULL(@Modificado_Por, ''))) = ''
        BEGIN
            RAISERROR('El tipo de operacion, los valores de entrada y salida y el usuario modificador son obligatorios.', 16, 1);
        END

        BEGIN TRANSACTION;

        UPDATE dbo.HistorialConversiones
        SET Tipo_Operacion     = @Tipo_Operacion,
            Valor_Entrada      = @Valor_Entrada,
            Valor_Salida       = @Valor_Salida,
            Fecha_Modificacion = GETDATE(),
            Modificado_Por     = @Modificado_Por
        WHERE Id = @Id;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        DECLARE @MensajeError NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @Severidad INT = ERROR_SEVERITY();
        DECLARE @Estado INT = ERROR_STATE();

        INSERT INTO dbo.RegistroErrores (Procedimiento, Numero_Error, Severidad, Estado, Linea, Mensaje_Error)
        VALUES (ERROR_PROCEDURE(), ERROR_NUMBER(), @Severidad, @Estado, ERROR_LINE(), @MensajeError);

        RAISERROR(@MensajeError, @Severidad, @Estado);
    END CATCH
END;
GO

-- -----------------------------------------------------------------------------
-- Eliminar: borra un registro por su Id
-- -----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.sp_EliminarHistorialConversion
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM dbo.HistorialConversiones WHERE Id = @Id)
        BEGIN
            RAISERROR('No existe un registro de historial con el Id indicado.', 16, 1);
        END

        BEGIN TRANSACTION;

        DELETE FROM dbo.HistorialConversiones
        WHERE Id = @Id;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        DECLARE @MensajeError NVARCHAR(4000) = ERROR_MESSAGE();
        DECLARE @Severidad INT = ERROR_SEVERITY();
        DECLARE @Estado INT = ERROR_STATE();

        INSERT INTO dbo.RegistroErrores (Procedimiento, Numero_Error, Severidad, Estado, Linea, Mensaje_Error)
        VALUES (ERROR_PROCEDURE(), ERROR_NUMBER(), @Severidad, @Estado, ERROR_LINE(), @MensajeError);

        RAISERROR(@MensajeError, @Severidad, @Estado);
    END CATCH
END;
GO

-- =============================================================================
-- PRUEBAS RAPIDAS (descomentar para ejecutar en SSMS)
-- =============================================================================
-- SELECT dbo.fn_BinarioADecimal('1100')          AS Resultado; -- 12
-- SELECT dbo.fn_BinarioAHexadecimal('101010')    AS Resultado; -- 2A
-- SELECT dbo.fn_BinarioAOctal('1111')            AS Resultado; -- 17
-- SELECT dbo.fn_DecimalABinario('1500')          AS Resultado; -- 10111011100
-- SELECT dbo.fn_DecimalAHexadecimal('3456')      AS Resultado; -- D80
-- SELECT dbo.fn_DecimalAOctal('3520')            AS Resultado; -- 6700
-- SELECT dbo.fn_HexadecimalABinario('1616')      AS Resultado; -- 1011000010110
-- SELECT dbo.fn_HexadecimalADecimal('25')        AS Resultado; -- 37
-- SELECT dbo.fn_OctalABinario('34')              AS Resultado; -- 11100
-- SELECT dbo.fn_OctalADecimal('500')             AS Resultado; -- 320
