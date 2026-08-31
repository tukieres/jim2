# VerifyInventory

Ejercita la aritmética de inventario (`RawMaterial.AmountLocked`, `CurrentAmount`,
`Product.StockQuantity`) contra una base LocalDB desechable.

No reimplementa nada: llama a los mismos métodos de `BcManufactureOrder` / `BcRaw` /
`BcPrinted` que llaman los modales, en el mismo orden.

## Correrlo

```bash
# 1. crear la base de prueba (la borra y la recrea)
sqlcmd -S "(localdb)\MSSQLLocalDB" -i scripts\test-schema.sql

# 2. ejecutar
dotnet run --project tools\VerifyInventory
```

Sale con código 0 si todo pasa. Si LocalDB no está arrancado:
`SqlLocalDB start MSSQLLocalDB`.

## Qué cubre

| # | Escenario |
|---|---|
| 1 | Crear orden reserva `Quantity x ProductDefinition.Quantity` por material y registra el snapshot |
| 2 | Editar la cantidad ajusta el delta y reescribe el snapshot |
| 3 | Finalizar consume stock, suelta la reserva y sube el stock del producto |
| 4 | Cancelar suelta la reserva sin consumir |
| 5 | **Regresión**: borrar la orden libera lo de cada material, no la suma de todos |
| 6 | **T4**: cambiar la receta entre crear y cerrar no descuadra |
| 7 | **T0-1**: borrar una orden no revierte items ya completados |
| 8 | La merma descuenta en relativo y no pisa cambios concurrentes |
| 9 | La unidad de trabajo revierte la secuencia entera |
| 10 | Un status no soportado se rechaza en vez de fallar en silencio |

El escenario 5 se validó contra el código de `6a5f8b7` (antes de los arreglos): ahí produce
`A=-30, B=-20` en vez de `0, 0`, que es la misma firma vista en producción — 18 materiales
del mismo producto todos en `-852`. Es decir, el test detecta el bug real, no solo confirma
lo que hace el código actual.

## Limitaciones

- `scripts\test-schema.sql` **no es un dump de producción**. Está derivado de los `INSERT`
  sin lista de columnas de `DbSingleton.cs` y de los índices con que la UI lee los
  `DataRow`. Los tipos, la nullabilidad, los defaults y las columnas que ningún query
  nombra son aproximaciones. Sirve para validar la aritmética; no sustituye una prueba
  contra un respaldo real.
- No pasa por la UI, así que no cubre las validaciones que viven en los `MessageBox`
  (merma mayor al stock, faltante de material). Esas siguen necesitando prueba manual.
- Un solo hilo: no cubre concurrencia.
