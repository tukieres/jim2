/* ============================================================================
   Reparación de RawMaterial.AmountLocked (reservas negativas)

   Causa: el UPDATE de borrado de órdenes de manufactura (DbSingleton.cs:492)
   usaba un subquery NO correlacionado, y le restaba a cada materia prima la
   suma de TODAS las materias primas del producto. Ya corregido en código.

   Este script NO corrige el código: repara los datos que quedaron dañados.

   La fuente de verdad es: la reserva de un material = suma de
   (cantidad de la orden x cantidad por unidad en ProductDefinition)
   de todas las órdenes de manufactura ABIERTAS (status 2 Recibida / 3 En Proceso).

   USO: ejecutar por PASOS en SSMS. El paso 2 está dentro de una transacción
   que NO hace COMMIT sola: revisas el resultado y decides.
   ============================================================================ */


/* ---------------------------------------------------------------------------
   PASO 1 - DIAGNÓSTICO (solo lectura, no cambia nada)
   Compara lo reservado hoy contra lo que debería estar reservado.
   --------------------------------------------------------------------------- */

SELECT  RM.Sku,
        RM.Name,
        RM.CurrentAmount                        AS OnHand,
        RM.AmountLocked                         AS Reserv_Actual,
        ISNULL(CALC.Reserv_Correcto, 0)         AS Reserv_Correcto,
        RM.AmountLocked - ISNULL(CALC.Reserv_Correcto, 0) AS Diferencia,
        RM.CurrentAmount - RM.AmountLocked      AS Disp_Mostrado_Hoy,
        RM.CurrentAmount - ISNULL(CALC.Reserv_Correcto, 0) AS Disp_Correcto
FROM    RawMaterial RM
OUTER APPLY (
        SELECT SUM(M.Quantity * PD.Quantity) AS Reserv_Correcto
        FROM   ManufacturingOrder M
        JOIN   ProductDefinition PD ON M.IdProduct = PD.IdProduct
        WHERE  PD.IdRawMaterial = RM.Id
          AND  M.Status IN (2, 3)
          AND  M.IsDeleted = 0
) CALC
WHERE   RM.IsDelete = 0
  AND   RM.AmountLocked <> ISNULL(CALC.Reserv_Correcto, 0)
ORDER BY Diferencia;

-- Los 4 SKUs reportados por el cliente deberían aparecer arriba:
-- CGN-03, CGN-06, GBO-01, GBO-06


/* ---------------------------------------------------------------------------
   PASO 2 - REPARACIÓN (dentro de transacción, sin COMMIT automático)
   Recalcula AmountLocked desde las órdenes abiertas.
   --------------------------------------------------------------------------- */

BEGIN TRANSACTION;

    -- respaldo de los valores actuales, por si hay que volver atrás
    SELECT Id, Sku, CurrentAmount, AmountLocked
    INTO   #Backup_AmountLocked
    FROM   RawMaterial
    WHERE  IsDelete = 0;

    UPDATE  RM
    SET     AmountLocked = ISNULL(CALC.Reserv_Correcto, 0)
    FROM    RawMaterial RM
    OUTER APPLY (
            SELECT SUM(M.Quantity * PD.Quantity) AS Reserv_Correcto
            FROM   ManufacturingOrder M
            JOIN   ProductDefinition PD ON M.IdProduct = PD.IdProduct
            WHERE  PD.IdRawMaterial = RM.Id
              AND  M.Status IN (2, 3)
              AND  M.IsDeleted = 0
    ) CALC
    WHERE   RM.IsDelete = 0
      AND   RM.AmountLocked <> ISNULL(CALC.Reserv_Correcto, 0);

    PRINT 'Filas corregidas: ' + CAST(@@ROWCOUNT AS VARCHAR(10));

    -- verificación: no debe quedar ninguna reserva negativa
    SELECT COUNT(*) AS Negativas_Restantes
    FROM   RawMaterial
    WHERE  IsDelete = 0 AND AmountLocked < 0;

    -- comparar antes/después
    SELECT  B.Sku, B.AmountLocked AS Antes, RM.AmountLocked AS Despues
    FROM    #Backup_AmountLocked B
    JOIN    RawMaterial RM ON RM.Id = B.Id
    WHERE   B.AmountLocked <> RM.AmountLocked
    ORDER BY B.Sku;

-- Si "Negativas_Restantes" = 0 y el antes/después se ve bien:
--     COMMIT TRANSACTION;
-- Si algo no cuadra:
--     ROLLBACK TRANSACTION;

-- DROP TABLE #Backup_AmountLocked;
