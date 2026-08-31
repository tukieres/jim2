/* ============================================================================
   T4 - Snapshot de material reservado por orden de manufactura

   PROBLEMA
   ManufacturingOrder guarda (IdUser, IdProduct, Date, Status, FinishDate,
   Quantity, IsDeleted) y nada más. Tanto la reserva como la liberación de
   materia prima se recalculan desde el ProductDefinition VIGENTE en ese
   momento, y PrintedProductsEdit borra y reinserta esa definición entera.

   Si la receta cambia entre crear y cerrar una orden:
     - material quitado de la receta  -> su reserva no se libera nunca (fuga)
     - material agregado              -> se libera sin haberse reservado
                                         -> AmountLocked negativo
     - cantidad modificada            -> la diferencia queda como descuadre

   Esto produce reservas negativas sin ningún error del usuario.

   SOLUCIÓN
   Registrar en el momento de reservar cuánto se reservó de cada material, y
   liberar exactamente eso. La existencia de una fila en esta tabla ES el
   registro de una reserva pendiente.

   ORDEN DE DESPLIEGUE - IMPORTANTE
   Este script va PRIMERO. El código que lo usa referencia la tabla, así que
   desplegarlo antes de correr esta migración rompe el flujo de manufactura.
   ============================================================================ */


/* ---------------------------------------------------------------------------
   PASO 1 - Crear la tabla
   --------------------------------------------------------------------------- */

IF OBJECT_ID('dbo.ManufacturingOrderMaterial', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ManufacturingOrderMaterial
    (
        Id                    INT IDENTITY(1,1) NOT NULL,
        IdManufacturingOrder  INT NOT NULL,
        IdRawMaterial         INT NOT NULL,
        QtyReserved           INT NOT NULL,
        CONSTRAINT PK_ManufacturingOrderMaterial PRIMARY KEY (Id),
        CONSTRAINT UQ_ManufacturingOrderMaterial
            UNIQUE (IdManufacturingOrder, IdRawMaterial)
    );

    -- El borrado y la liberación filtran por orden; la reparación por material.
    CREATE INDEX IX_ManufacturingOrderMaterial_Raw
        ON dbo.ManufacturingOrderMaterial (IdRawMaterial);

    PRINT 'Tabla ManufacturingOrderMaterial creada.';
END
ELSE
BEGIN
    PRINT 'La tabla ya existe, no se toca.';
END
GO


/* ---------------------------------------------------------------------------
   PASO 2 - Backfill de las órdenes abiertas

   Solo status 2 (Recibida) y 3 (En Proceso): son las únicas que mantienen
   material reservado. Las finalizadas y canceladas ya lo liberaron.

   LIMITACIÓN: para las órdenes que ya existen no hay forma de saber con qué
   receta se reservaron — esa información nunca se guardó. Se usa la receta
   actual, que es la mejor aproximación disponible y es exactamente lo que el
   código hacía hasta ahora. A partir de aquí las órdenes nuevas sí quedan
   registradas con su valor real.

   Ejecutar dentro de transacción y revisar antes de confirmar.
   --------------------------------------------------------------------------- */

BEGIN TRANSACTION;

    INSERT INTO dbo.ManufacturingOrderMaterial (IdManufacturingOrder, IdRawMaterial, QtyReserved)
    SELECT  M.Id,
            PD.IdRawMaterial,
            SUM(M.Quantity * PD.Quantity)
    FROM    dbo.ManufacturingOrder M
    JOIN    dbo.ProductDefinition PD ON PD.IdProduct = M.IdProduct
    WHERE   M.Status IN (2, 3)
      AND   M.IsDeleted = 0
      AND   PD.IdRawMaterial IS NOT NULL
      AND   NOT EXISTS (SELECT 1 FROM dbo.ManufacturingOrderMaterial X
                        WHERE X.IdManufacturingOrder = M.Id
                          AND X.IdRawMaterial = PD.IdRawMaterial)
    GROUP BY M.Id, PD.IdRawMaterial;

    PRINT 'Filas insertadas: ' + CAST(@@ROWCOUNT AS VARCHAR(10));

    -- Verificación: lo reservado según el snapshot vs. AmountLocked actual.
    -- Si ya corriste reparar-amountlocked.sql, la diferencia debería ser 0 en
    -- todos. Si no, esta consulta muestra el mismo descuadre que ya conocías.
    SELECT  RM.Sku,
            RM.AmountLocked                     AS Reserv_Actual,
            ISNULL(SNAP.Total, 0)               AS Reserv_Snapshot,
            RM.AmountLocked - ISNULL(SNAP.Total, 0) AS Diferencia
    FROM    dbo.RawMaterial RM
    OUTER APPLY (
            SELECT SUM(MOM.QtyReserved) AS Total
            FROM   dbo.ManufacturingOrderMaterial MOM
            WHERE  MOM.IdRawMaterial = RM.Id
    ) SNAP
    WHERE   RM.IsDelete = 0
      AND   RM.AmountLocked <> ISNULL(SNAP.Total, 0)
    ORDER BY Diferencia;

-- Si el conteo y la verificación se ven bien:
--     COMMIT TRANSACTION;
-- Si no:
--     ROLLBACK TRANSACTION;
