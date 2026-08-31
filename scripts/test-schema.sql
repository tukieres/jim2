/* ============================================================================
   Esquema de PRUEBA para jojosInventory (LocalDB)

   NO es un dump de producción. Está derivado del SQL de Data/DbSingleton.cs:
   de los INSERT sin lista de columnas (que fijan el orden) y de los índices
   con que la UI lee los DataRow. Sirve para ejercitar la aritmética de
   inventario contra el código real; los tipos exactos, nullabilidad, defaults
   y las columnas que el código nunca nombra son aproximaciones.

   Las columnas que ningún query referencia van como ColN NULL, solo para
   mantener el ORDEN posicional que los INSERT sin lista de columnas asumen.

   Uso: sqlcmd -S "(localdb)\MSSQLLocalDB" -i scripts\test-schema.sql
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

-- INSERT INTO RawMaterial VALUES (Name, Sku, DueDate, CurrentAmount, 0, 0)
CREATE TABLE dbo.RawMaterial (
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    Name          NVARCHAR(200) NULL,
    Sku           NVARCHAR(100) NULL,
    DueDate       DATE          NULL,
    CurrentAmount INT           NOT NULL DEFAULT 0,
    AmountLocked  INT           NOT NULL DEFAULT 0,
    IsDelete      BIT           NOT NULL DEFAULT 0
);

-- INSERT INTO Product VALUES (Name, Sku, ShortDescription, FullDescription,
--                             StockQuantity, NULL, City, NULL x5, IsDeleted)
-- Índices confirmados en PrintedProductsEdit_Load: 1=Name 2=Sku 3=ShortDesc
-- 4=FullDesc 5=StockQuantity 7=City
CREATE TABLE dbo.Product (
    Id               INT IDENTITY(1,1) PRIMARY KEY,
    Name             NVARCHAR(200) NULL,
    Sku              NVARCHAR(100) NULL,
    ShortDescription NVARCHAR(400) NULL,
    FullDescription  NVARCHAR(MAX) NULL,
    StockQuantity    INT           NOT NULL DEFAULT 0,
    Col6             NVARCHAR(100) NULL,
    City             NVARCHAR(100) NULL,
    Col8             NVARCHAR(100) NULL,
    Col9             NVARCHAR(100) NULL,
    Col10            NVARCHAR(100) NULL,
    Col11            NVARCHAR(100) NULL,
    Col12            NVARCHAR(100) NULL,
    IsDeleted        BIT           NOT NULL DEFAULT 0
);

-- INSERT INTO ProductDefinition VALUES (IdProduct, IdRawMaterial, Quantity)
CREATE TABLE dbo.ProductDefinition (
    IdProduct     INT NOT NULL,
    IdRawMaterial INT NOT NULL,
    Quantity      INT NOT NULL
);

-- INSERT INTO ManufacturingOrder VALUES (IdUser, IdProduct, Date, Status,
--                                        NULL, Quantity, 0)
CREATE TABLE dbo.ManufacturingOrder (
    Id         INT IDENTITY(1,1) PRIMARY KEY,
    IdUser     INT      NULL,
    IdProduct  INT      NOT NULL,
    [Date]     DATE     NULL,
    [Status]   INT      NOT NULL,
    FinishDate DATE     NULL,
    Quantity   INT      NOT NULL,
    IsDeleted  BIT      NOT NULL DEFAULT 0
);

-- Snapshot de lo reservado (scripts/001-crear-manufacturingordermaterial.sql).
-- Se replica aquí para que la base de prueba nazca completa.
CREATE TABLE dbo.ManufacturingOrderMaterial (
    Id                   INT IDENTITY(1,1) PRIMARY KEY,
    IdManufacturingOrder INT NOT NULL,
    IdRawMaterial        INT NOT NULL,
    QtyReserved          INT NOT NULL,
    CONSTRAINT UQ_ManufacturingOrderMaterial UNIQUE (IdManufacturingOrder, IdRawMaterial)
);
CREATE INDEX IX_ManufacturingOrderMaterial_Raw
    ON dbo.ManufacturingOrderMaterial (IdRawMaterial);

-- INSERT INTO Order_ManufacturingOrder_Mapping VALUES (IdOrder, IdManufacturingOrder, IdProduct)
CREATE TABLE dbo.Order_ManufacturingOrder_Mapping (
    IdOrder              INT NOT NULL,
    IdManufacturingOrder INT NOT NULL,
    IdProduct            INT NOT NULL
);

-- ------------------------------------------------------------ ordenes cliente

-- INSERT INTO [Order] VALUES (CustomerId, OrderNumber, ExternalId, 0, Date,
--                             Status, NULL, Comments, IdUser)
-- Índices confirmados en CustomerOrderEdit: 1=CustomerId 3=ExternalId 5=Date
-- 6=Status 8=Comments
CREATE TABLE dbo.[Order] (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    CustomerId  INT           NULL,
    OrderNumber NVARCHAR(100) NULL,
    ExternalId  NVARCHAR(200) NULL,
    IsDelete    BIT           NOT NULL DEFAULT 0,
    [Date]      DATE          NULL,
    [Status]    INT           NOT NULL DEFAULT 1,
    Col7        NVARCHAR(100) NULL,
    Comments    NVARCHAR(MAX) NULL,
    IdUser      INT           NULL
);

CREATE TABLE dbo.OrderItems (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    IdOrder   INT NOT NULL,
    IdProduct INT NOT NULL,
    Quantity  INT NOT NULL,
    [Status]  INT NOT NULL
);

-- ------------------------------------------------------------------- mermas

CREATE TABLE dbo.LostRawMaterial (
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    IdRawMaterial INT NOT NULL,
    Quantity      INT NOT NULL,
    IdUser        INT NULL,
    [Date]        DATE NULL,
    Comments      NVARCHAR(MAX) NULL
);

CREATE TABLE dbo.LostProducts (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    IdProduct INT NOT NULL,
    Quantity  INT NOT NULL,
    IdUser    INT NULL,
    [Date]    DATE NULL,
    Comments  NVARCHAR(MAX) NULL
);

-- ------------------------------------------------------------------ lookups

CREATE TABLE dbo.ManufacturingOrdersStatusType (
    Id       INT PRIMARY KEY,
    [Status] NVARCHAR(50) NOT NULL
);
INSERT INTO dbo.ManufacturingOrdersStatusType (Id, [Status]) VALUES
    (2, 'Received'), (3, 'Processing'), (4, 'Finished'), (6, 'Cancelled');

CREATE TABLE dbo.OrderItemsStatusType (
    Id   INT PRIMARY KEY,
    Name NVARCHAR(50) NOT NULL
);
INSERT INTO dbo.OrderItemsStatusType (Id, Name) VALUES
    (1, 'Pending'), (2, 'In process'), (3, 'Completed');

CREATE TABLE dbo.OrderStatusType (
    Id       INT PRIMARY KEY,
    [Status] NVARCHAR(50) NOT NULL,
    IsDelete BIT NOT NULL DEFAULT 0
);
INSERT INTO dbo.OrderStatusType (Id, [Status], IsDelete) VALUES
    (1, 'Pending', 0), (2, 'In process', 0), (3, 'Completed', 0);

-- -------------------------------------------------------- usuarios / clientes

CREATE TABLE dbo.Users (
    Id                     INT IDENTITY(1,1) PRIMARY KEY,
    UserName               NVARCHAR(100) NULL,
    [Password]             NVARCHAR(200) NULL,
    Email                  NVARCHAR(200) NULL,
    IsActive               BIT NOT NULL DEFAULT 1,
    IsDelete               BIT NOT NULL DEFAULT 0,
    ResetPasswordRequired  BIT NOT NULL DEFAULT 0,
    code                   NVARCHAR(50) NULL
);
SET IDENTITY_INSERT dbo.Users ON;
-- Contraseña 'test'. Guardada como el MD5 en mayúsculas que produce UtilityClass.CreateMD5,
-- para poder ejercitar el login real del arnés.
INSERT INTO dbo.Users (Id, UserName, [Password], Email)
VALUES (1, 'test', '098F6BCD4621D373CADE4E832627B4F6', 't@t.com');
SET IDENTITY_INSERT dbo.Users OFF;

CREATE TABLE dbo.Roles (
    Id       INT IDENTITY(1,1) PRIMARY KEY,
    RoleName NVARCHAR(100) NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    IsDelete BIT NOT NULL DEFAULT 0
);

CREATE TABLE dbo.User_Role_Mapping (
    IdUser INT NOT NULL,
    IdRole INT NOT NULL
);

-- ACL y Roles_ACL_Mapping no estaban en el repo: el vocabulario solo existía en producción.
-- Estos son los 9 códigos y los 2 roles reales, consultados el 2026-08-31.
-- Los usa la subconsulta de DbSingleton.Login para derivar el ACL del usuario.
CREATE TABLE dbo.ACL (
    Id   INT PRIMARY KEY,
    Code NVARCHAR(20) NOT NULL
);
INSERT INTO dbo.ACL (Id, Code) VALUES
    (1,'Au'), (2,'Bm'), (3,'Pp'), (4,'Dm'), (5,'Mo'), (6,'Co'), (7,'Cc'), (8,'Cu'), (9,'Rp');

CREATE TABLE dbo.Roles_ACL_Mapping (
    IdRole INT NOT NULL,
    IdACL  INT NOT NULL
);
SET IDENTITY_INSERT dbo.Roles ON;
INSERT INTO dbo.Roles (Id, RoleName) VALUES (1, 'Administrator'), (2, 'Sales');
SET IDENTITY_INSERT dbo.Roles OFF;
-- Administrator: los 9. Sales: Mo, Co, Cc.
INSERT INTO dbo.Roles_ACL_Mapping (IdRole, IdACL) VALUES
    (1,1),(1,2),(1,3),(1,4),(1,5),(1,6),(1,7),(1,8),(1,9),
    (2,5),(2,6),(2,7);
INSERT INTO dbo.User_Role_Mapping (IdUser, IdRole) VALUES (1, 1);

-- INSERT INTO [dbo].[Customers] ([store],[Email],[IsDelete],[City])
CREATE TABLE dbo.Customers (
    Id       INT IDENTITY(1,1) PRIMARY KEY,
    store    NVARCHAR(200) NULL,
    Email    NVARCHAR(200) NULL,
    IsDelete BIT NOT NULL DEFAULT 0,
    City     NVARCHAR(100) NULL
);
SET IDENTITY_INSERT dbo.Customers ON;
INSERT INTO dbo.Customers (Id, store, Email, City) VALUES (1, 'Test Store', 'c@c.com', 'Test City');
SET IDENTITY_INSERT dbo.Customers OFF;

-- INSERT INTO RawCategories VALUES (Name, Sku)  -- 2 columnas, sin Id
CREATE TABLE dbo.RawCategories (
    Name NVARCHAR(200) NULL,
    Sku  NVARCHAR(100) NULL
);

-- INSERT INTO Cities VALUES (City)  -- 1 columna
CREATE TABLE dbo.Cities (
    City NVARCHAR(100) NULL
);
INSERT INTO dbo.Cities (City) VALUES ('Test City');
GO

PRINT 'Esquema de prueba creado.';

-- Segundo usuario con el rol Sales (Mo, Co, Cc). Contraseña 'test'.
-- En producción nadie tiene ese rol, así que la autorización parcial nunca se ha ejercitado.
SET IDENTITY_INSERT dbo.Users ON;
INSERT INTO dbo.Users (Id, UserName, [Password], Email)
VALUES (2, 'sales', '098F6BCD4621D373CADE4E832627B4F6', 'sales@t.com');
SET IDENTITY_INSERT dbo.Users OFF;
INSERT INTO dbo.User_Role_Mapping (IdUser, IdRole) VALUES (2, 2);
GO
