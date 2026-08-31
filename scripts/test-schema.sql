/* ============================================================================
   Esquema de PRUEBA para jojosInventory (LocalDB)

   Los tipos y el orden de columnas están tomados de sys.columns de PRODUCCIÓN
   (consultado el 2026-08-31), no inferidos del código. Nombres, tipos, longitudes,
   nulabilidad e identidad coinciden con la base real.

   Incluye las claves primarias y únicas reales (importan: sin ellas las tablas son
   heaps y un UPDATE por Id bloquea la tabla entera). NO reproduce claves foráneas ni
   triggers.
   Sirve para ejercitar el comportamiento de la aplicación, no para validar el esquema.

   Uso: sqlcmd -S "(localdb)\MSSQLLocalDB" -i scripts\test-schema.sql
        sqlcmd -S "(localdb)\MSSQLLocalDB" -i scripts\test-seed.sql   (datos de ejemplo)
   ============================================================================ */

IF DB_ID('jojosInventory') IS NOT NULL
BEGIN
    ALTER DATABASE jojosInventory SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE jojosInventory;
END
GO
CREATE DATABASE jojosInventory;
GO
USE jojosInventory;
GO

-- ---------------------------------------------------------------- inventario

-- OJO: CurrentAmount y AmountLocked son REAL en producción, no enteros. Las cantidades
-- de inventario son coma flotante.
CREATE TABLE dbo.RawMaterial (
    Id            BIGINT IDENTITY(1,1) NOT NULL,
    Name          NVARCHAR(MAX)  NOT NULL,
    Sku           NVARCHAR(MAX)  NULL,
    DueDate       DATETIME2      NULL,
    CurrentAmount REAL           NOT NULL,
    AmountLocked  REAL           NOT NULL,
    isDelete      BIT            NOT NULL DEFAULT 0,
    CONSTRAINT PK_RawMaterial PRIMARY KEY CLUSTERED (Id)
);

CREATE TABLE dbo.Product (
    Id               BIGINT IDENTITY(1,1) NOT NULL,
    Name             NVARCHAR(400) NULL,
    Sku              NVARCHAR(400) NOT NULL,
    ShortDescription NVARCHAR(400) NULL,
    FullDescription  NVARCHAR(400) NULL,
    StockQuantity    INT           NOT NULL,
    ExternalId       INT           NULL,
    City             NVARCHAR(400) NULL,
    Typography       NVARCHAR(400) NULL,
    PlateStatus      NVARCHAR(400) NULL,
    MouldLocation    NVARCHAR(400) NULL,
    MouldStatus      NVARCHAR(400) NULL,
    ImpresionPad     NVARCHAR(400) NULL,
    IsDeleted        BIT           NOT NULL DEFAULT 0,
    CONSTRAINT PK_Product PRIMARY KEY CLUSTERED (Id)
);

CREATE TABLE dbo.ProductDefinition (
    IdProduct     BIGINT NOT NULL,
    IdRawMaterial BIGINT NOT NULL,
    Quantity      INT    NOT NULL,
    -- La PK compuesta hace imposibles las recetas duplicadas. Así está en producción.
    CONSTRAINT PK_ProductDefinition PRIMARY KEY CLUSTERED (IdProduct, IdRawMaterial)
);

CREATE TABLE dbo.ManufacturingOrder (
    Id         BIGINT IDENTITY(1,1) NOT NULL,
    IdUser     BIGINT    NOT NULL,
    IdProduct  BIGINT    NOT NULL,
    [Date]     DATETIME2 NOT NULL,
    [Status]   BIGINT    NOT NULL,
    FinishDate DATETIME2 NULL,
    Quantity   INT       NOT NULL,
    IsDeleted  BIT       NOT NULL DEFAULT 0,
    CONSTRAINT PK_ManufacturingOrder PRIMARY KEY CLUSTERED (Id)
);

-- Snapshot de lo reservado (scripts/001-crear-manufacturingordermaterial.sql).
-- Nota: se creó con INT mientras que los Id de las demás tablas son BIGINT.
CREATE TABLE dbo.ManufacturingOrderMaterial (
    Id                   INT IDENTITY(1,1) NOT NULL,
    IdManufacturingOrder INT NOT NULL,
    IdRawMaterial        INT NOT NULL,
    QtyReserved          INT NOT NULL,
    CONSTRAINT PK_ManufacturingOrderMaterial PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT UQ_ManufacturingOrderMaterial UNIQUE (IdManufacturingOrder, IdRawMaterial)
);
CREATE INDEX IX_ManufacturingOrderMaterial_Raw ON dbo.ManufacturingOrderMaterial (IdRawMaterial);

CREATE TABLE dbo.Order_ManufacturingOrder_Mapping (
    IdOrder              BIGINT NOT NULL,
    IdManufacturingOrder BIGINT NOT NULL,
    IdProduct            BIGINT NOT NULL,
    CONSTRAINT PK_Order_ManufacturingOrder_Mapping PRIMARY KEY CLUSTERED (IdOrder, IdManufacturingOrder)
);

-- ------------------------------------------------------------ ordenes cliente

CREATE TABLE dbo.[Order] (
    Id          BIGINT IDENTITY(1,1) NOT NULL,
    CustomerId  BIGINT        NOT NULL,
    OrderNumber NVARCHAR(100) NOT NULL,
    ExternalId  NVARCHAR(100) NULL,
    IsDelete    BIT           NOT NULL DEFAULT 0,
    [Date]      DATETIME2     NOT NULL,
    [Status]    BIGINT        NOT NULL,
    FinishDate  DATETIME2     NULL,
    Comments    NVARCHAR(MAX) NULL,
    IdUser      BIGINT        NOT NULL,
    CONSTRAINT PK_Order PRIMARY KEY CLUSTERED (Id)
);

CREATE TABLE dbo.OrderItems (
    Id        BIGINT IDENTITY(1,1) NOT NULL,
    IdOrder   BIGINT NOT NULL,
    IdProduct BIGINT NOT NULL,
    Quantity  INT    NOT NULL,
    [Status]  BIGINT NOT NULL,
    CONSTRAINT PK_OrderItems PRIMARY KEY CLUSTERED (Id)
);

-- ------------------------------------------------------------------- mermas

CREATE TABLE dbo.LostRawMaterial (
    Id            BIGINT IDENTITY(1,1) NOT NULL,
    IdRawMaterial BIGINT        NOT NULL,
    Quantity      INT           NOT NULL,
    IdUser        BIGINT        NOT NULL,
    [Date]        DATETIME2     NOT NULL,
    Comments      NVARCHAR(600) NOT NULL,
    CONSTRAINT PK_LostRawMaterial PRIMARY KEY CLUSTERED (Id)
);

CREATE TABLE dbo.LostProducts (
    Id        BIGINT IDENTITY(1,1) NOT NULL,
    IdProduct BIGINT        NOT NULL,
    Quantity  INT           NOT NULL,
    IdUser    BIGINT        NOT NULL,
    [Date]    DATETIME2     NOT NULL,
    Comments  NVARCHAR(500) NOT NULL,
    CONSTRAINT PK_LostProducts PRIMARY KEY CLUSTERED (Id)
);

-- ------------------------------------------------------------------ lookups
-- Los Id son BIGINT: DbSingleton los lee con reader.GetInt64(0).

CREATE TABLE dbo.ManufacturingOrdersStatusType (
    Id             BIGINT IDENTITY(1,1) NOT NULL,
    [Status]       NVARCHAR(50) NOT NULL,
    IsActive       BIT NOT NULL DEFAULT 1,
    IsSatisfactory BIT NOT NULL DEFAULT 1,
    CONSTRAINT PK_ManufacturingOrdersStatusType PRIMARY KEY CLUSTERED (Id)
);
SET IDENTITY_INSERT dbo.ManufacturingOrdersStatusType ON;
INSERT INTO dbo.ManufacturingOrdersStatusType (Id, [Status]) VALUES
    (2, 'Received'), (3, 'Processing'), (4, 'Finished'), (6, 'Cancelled');
SET IDENTITY_INSERT dbo.ManufacturingOrdersStatusType OFF;

CREATE TABLE dbo.OrderItemsStatusType (
    Id   BIGINT IDENTITY(1,1) NOT NULL,
    Name NVARCHAR(50) NOT NULL,
    CONSTRAINT PK_OrderItemsStatusType PRIMARY KEY CLUSTERED (Id)
);
SET IDENTITY_INSERT dbo.OrderItemsStatusType ON;
INSERT INTO dbo.OrderItemsStatusType (Id, Name) VALUES
    (1, 'Pending'), (2, 'In process'), (3, 'Completed');
SET IDENTITY_INSERT dbo.OrderItemsStatusType OFF;

-- IsActive es NVARCHAR aquí, no BIT. Así está en producción.
CREATE TABLE dbo.OrderStatusType (
    Id       BIGINT IDENTITY(1,1) NOT NULL,
    [Status] NVARCHAR(50) NOT NULL,
    IsActive NVARCHAR(50) NOT NULL DEFAULT '1',
    IsDelete BIT          NOT NULL DEFAULT 0,
    CONSTRAINT PK_OrderStatusType PRIMARY KEY CLUSTERED (Id)
);
SET IDENTITY_INSERT dbo.OrderStatusType ON;
INSERT INTO dbo.OrderStatusType (Id, [Status]) VALUES
    (1, 'Pending'), (2, 'In process'), (3, 'Completed');
SET IDENTITY_INSERT dbo.OrderStatusType OFF;

-- -------------------------------------------------------- usuarios / clientes

CREATE TABLE dbo.Users (
    Id                    BIGINT IDENTITY(1,1) NOT NULL,
    UserName              NVARCHAR(255) NOT NULL,
    [Password]            NVARCHAR(MAX) NOT NULL,
    Email                 NVARCHAR(255) NOT NULL,
    IsActive              BIT NOT NULL DEFAULT 1,
    IsDelete              BIT NOT NULL DEFAULT 0,
    ResetPasswordRequired BIT NOT NULL DEFAULT 0,
    code                  NVARCHAR(6) NULL,
    CONSTRAINT PK_Users PRIMARY KEY CLUSTERED (Id),
    CONSTRAINT UQ_UserName UNIQUE (UserName),
    CONSTRAINT UQ_Email UNIQUE (Email)
);
SET IDENTITY_INSERT dbo.Users ON;
-- Contraseña 'test' en ambos, guardada como el MD5 en mayúsculas que produce
-- UtilityClass.CreateMD5, para poder ejercitar el login real.
INSERT INTO dbo.Users (Id, UserName, [Password], Email) VALUES
    (1, 'test',  '098F6BCD4621D373CADE4E832627B4F6', 't@t.com'),
    (2, 'sales', '098F6BCD4621D373CADE4E832627B4F6', 'sales@t.com');
SET IDENTITY_INSERT dbo.Users OFF;

CREATE TABLE dbo.Roles (
    Id       BIGINT IDENTITY(1,1) NOT NULL,
    RoleName NVARCHAR(MAX) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    IsDelete BIT NOT NULL DEFAULT 0,
    CONSTRAINT PK_Roles PRIMARY KEY CLUSTERED (Id)
);
SET IDENTITY_INSERT dbo.Roles ON;
INSERT INTO dbo.Roles (Id, RoleName) VALUES (1, 'Administrator'), (2, 'Sales');
SET IDENTITY_INSERT dbo.Roles OFF;

CREATE TABLE dbo.User_Role_Mapping (
    IdUser BIGINT NOT NULL,
    IdRole BIGINT NOT NULL
);
-- test -> Administrator (los 9 códigos), sales -> Sales (Mo, Co, Cc).
-- En producción nadie tiene el rol Sales, así que la autorización parcial solo se puede
-- ejercitar aquí.
INSERT INTO dbo.User_Role_Mapping (IdUser, IdRole) VALUES (1, 1), (2, 2);

-- ACL y Roles_ACL_Mapping no estaban en el repo: el vocabulario solo existía en producción.
CREATE TABLE dbo.ACL (
    Id      BIGINT IDENTITY(1,1) NOT NULL,
    AclName NVARCHAR(MAX) NOT NULL,
    Code    NVARCHAR(2)   NOT NULL,
    CONSTRAINT PK_ACL PRIMARY KEY CLUSTERED (Id)
);
SET IDENTITY_INSERT dbo.ACL ON;
INSERT INTO dbo.ACL (Id, AclName, Code) VALUES
    (1,'Admin Users','Au'), (2,'Base Materials','Bm'), (3,'Printed Products','Pp'),
    (4,'Damaged','Dm'), (5,'Manufacturing Orders','Mo'), (6,'Customer Orders','Co'),
    (7,'Categories and Cities','Cc'), (8,'Customers','Cu'), (9,'Reports','Rp');
SET IDENTITY_INSERT dbo.ACL OFF;

CREATE TABLE dbo.Roles_ACL_Mapping (
    IdRole BIGINT NOT NULL,
    IdACL  BIGINT NOT NULL
);
INSERT INTO dbo.Roles_ACL_Mapping (IdRole, IdACL) VALUES
    (1,1),(1,2),(1,3),(1,4),(1,5),(1,6),(1,7),(1,8),(1,9),
    (2,5),(2,6),(2,7);

CREATE TABLE dbo.Customers (
    Id       BIGINT IDENTITY(1,1) NOT NULL,
    Store    NVARCHAR(MAX) NULL,
    email    NVARCHAR(MAX) NOT NULL,
    IsDelete BIT           NOT NULL DEFAULT 0,
    City     NVARCHAR(400) NOT NULL,
    CONSTRAINT PK_Customers PRIMARY KEY CLUSTERED (Id)
);

CREATE TABLE dbo.RawCategories (
    Id       BIGINT IDENTITY(1,1) NOT NULL,
    Category NVARCHAR(MAX) NOT NULL,
    Sku      NVARCHAR(MAX) NOT NULL,
    CONSTRAINT PK_RawCategories PRIMARY KEY CLUSTERED (Id)
);
INSERT INTO dbo.RawCategories (Category, Sku) VALUES
    ('MAGNETS', 'CGN'), ('STICKERS IMPRESOS', 'SSFM'), ('BASE', 'FM307');

CREATE TABLE dbo.Cities (
    Id   BIGINT IDENTITY(1,1) NOT NULL,
    Name NVARCHAR(MAX) NOT NULL,
    CONSTRAINT PK_Cities PRIMARY KEY CLUSTERED (Id)
);
INSERT INTO dbo.Cities (Name) VALUES
    ('MIAMI'), ('HOLLYWOOD'), ('KEY WEST'), ('FORT LAUDERDALE'), ('ORLANDO');
GO

PRINT 'Esquema de prueba creado.';
