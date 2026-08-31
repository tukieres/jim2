/* ============================================================================
   Datos de ejemplo para la base de prueba.

   Va aparte de test-schema.sql a propósito: tools/VerifyInventory vacía las tablas
   de inventario al empezar cada escenario, así que sembrar dentro del esquema haría
   que las pantallas quedaran vacías después de correr el arnés.

   Uso:
     sqlcmd -S "(localdb)\MSSQLLocalDB" -i scripts\test-schema.sql
     sqlcmd -S "(localdb)\MSSQLLocalDB" -i scripts\test-seed.sql
   ============================================================================ */

USE jojosInventory;
GO

DELETE FROM dbo.LostRawMaterial;
DELETE FROM dbo.LostProducts;
DELETE FROM dbo.ManufacturingOrderMaterial;
DELETE FROM dbo.Order_ManufacturingOrder_Mapping;
DELETE FROM dbo.ManufacturingOrder;
DELETE FROM dbo.OrderItems;
DELETE FROM dbo.[Order];
DELETE FROM dbo.ProductDefinition;
DELETE FROM dbo.Product;
DELETE FROM dbo.RawMaterial;
GO

-- Materia prima
INSERT INTO dbo.RawMaterial (Name, Sku, CurrentAmount, AmountLocked, DueDate) VALUES
    ('MAGNETS',           'CGN-03',  499, 0, NULL),
    ('MAGNETS',           'CGN-06',   64, 0, NULL),
    ('MAGNETS',           'GBO-01',  372, 0, '2027-03-31'),
    ('BASE',              'FM307-00', 1582, 0, NULL),
    ('STICKERS IMPRESOS', 'SSFM-01', 336, 0, NULL),
    ('MIRROR BASE',       'ZFM-00',  1935, 0, '2026-12-31');

-- Productos, uno por ciudad como en producción
INSERT INTO dbo.Product (Name, Sku, ShortDescription, FullDescription, StockQuantity, City) VALUES
    ('NAIL CLIPPER', 'ZNC-03', N'Cortaunas', N'Cortaunas con iman', 24, 'FORT LAUDERDALE'),
    ('NAIL CLIPPER', 'ZNC-03', N'Cortaunas', N'Cortaunas con iman', 72, 'HOLLYWOOD'),
    ('MAGNET SET',   'GBO-01', N'Set de imanes', N'Set de seis imanes', 140, 'MIAMI'),
    ('MIRROR',       'ZFM-01', 'Espejo', N'Espejo de bolsillo', 88, 'KEY WEST');
GO

-- Recetas
INSERT INTO dbo.ProductDefinition (IdProduct, IdRawMaterial, Quantity)
SELECT P.Id, RM.Id, 2 FROM dbo.Product P, dbo.RawMaterial RM
WHERE P.Sku = 'ZNC-03' AND RM.Sku = 'CGN-03';
INSERT INTO dbo.ProductDefinition (IdProduct, IdRawMaterial, Quantity)
SELECT P.Id, RM.Id, 3 FROM dbo.Product P, dbo.RawMaterial RM
WHERE P.Sku = 'ZNC-03' AND RM.Sku = 'SSFM-01';
INSERT INTO dbo.ProductDefinition (IdProduct, IdRawMaterial, Quantity)
SELECT P.Id, RM.Id, 1 FROM dbo.Product P, dbo.RawMaterial RM
WHERE P.Sku = 'GBO-01' AND RM.Sku = 'GBO-01';
GO

-- Clientes y órdenes
INSERT INTO dbo.Customers (Store, email, City) VALUES
    ('OCEAN GIFTS', 'ocean@example.com', 'MIAMI'),
    ('SBJ 18 INC',  'sbj@example.com',   'KEY WEST');
GO

INSERT INTO dbo.[Order] (CustomerId, OrderNumber, ExternalId, [Date], [Status], Comments, IdUser)
SELECT TOP 1 C.Id, '50465', '14-12942', '2026-08-27', 3, N'Entregado', 1 FROM dbo.Customers C WHERE C.store = 'OCEAN GIFTS';
INSERT INTO dbo.[Order] (CustomerId, OrderNumber, ExternalId, [Date], [Status], Comments, IdUser)
SELECT TOP 1 C.Id, '50466', '14-12943', '2026-08-28', 1, N'Pendiente', 1 FROM dbo.Customers C WHERE C.store = 'SBJ 18 INC';
GO

INSERT INTO dbo.OrderItems (IdOrder, IdProduct, Quantity, [Status])
SELECT O.Id, P.Id, 12, 1 FROM dbo.[Order] O, dbo.Product P
WHERE O.OrderNumber = '50466' AND P.Sku = 'ZNC-03' AND P.City = 'FORT LAUDERDALE';
GO

-- Mermas, para las dos pantallas de "Damaged"
INSERT INTO dbo.LostRawMaterial (IdRawMaterial, Quantity, IdUser, [Date], Comments)
SELECT RM.Id, 12, 1, DATEADD(day, -5, CAST(GETDATE() AS DATE)), N'Caja mojada'
FROM dbo.RawMaterial RM WHERE RM.Sku = 'CGN-03';
INSERT INTO dbo.LostRawMaterial (IdRawMaterial, Quantity, IdUser, [Date], Comments)
SELECT RM.Id, 3, 1, DATEADD(day, -12, CAST(GETDATE() AS DATE)), N'Rotas en transporte'
FROM dbo.RawMaterial RM WHERE RM.Sku = 'GBO-01';

INSERT INTO dbo.LostProducts (IdProduct, Quantity, IdUser, [Date], Comments)
SELECT TOP 1 P.Id, 4, 1, DATEADD(day, -3, CAST(GETDATE() AS DATE)), N'Impresion defectuosa'
FROM dbo.Product P WHERE P.Sku = 'ZNC-03';
GO

PRINT 'Datos de ejemplo cargados.';
