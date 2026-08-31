# Scripts de base de datos

Se ejecutan a mano contra SQL Server (SSMS). Ninguno corre solo desde la aplicación.

Todos están escritos por pasos, con una consulta de diagnóstico antes del cambio y las
escrituras dentro de una transacción **sin `COMMIT` automático**: se revisa el resultado y se
decide confirmar o revertir.

## Orden de ejecución

| # | Script | Cuándo |
|---|---|---|
| 1 | `001-crear-manufacturingordermaterial.sql` | **Antes** de desplegar el código que lo usa |
| 2 | `reparar-amountlocked.sql` | **Después** de desplegar |

Ese orden no es opcional.

**El script 1 va primero** porque el código de reserva de materia prima referencia la tabla
`ManufacturingOrderMaterial`. Desplegar sin haberla creado rompe el flujo de manufactura.

**El script 2 va al final** porque repara datos ya corruptos: `RawMaterial.AmountLocked` quedó
en negativo en 189 materiales. Si se corre antes de desplegar, los bugs que lo causaron lo
vuelven a corromper.

## Pendiente

`reparar-amountlocked.sql` solo recalcula reservas (`AmountLocked`). **No toca el stock físico
(`CurrentAmount`)**, que también quedó negativo en algunos materiales — `ZNC-03` en −36, y
varios con stock 0 y reserva negativa. Para eso no hay fuente de verdad reconstruible desde la
base: hay que decidir con el cliente si se ajusta a 0 o al último conteo físico.
