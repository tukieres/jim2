using System.Data;
using System.Data.SqlClient;
using JoJosInventory.Classes;
using JoJosInventory.Data;

// Ejercita los métodos reales de DbSingleton/Bc contra una base LocalDB de prueba.
// No reimplementa la lógica: llama exactamente lo que llaman los modales de la UI.

const string Conn = @"Server=(localdb)\MSSQLLocalDB;Database=jojosInventory;Integrated Security=true;TrustServerCertificate=true;";

var db = DbSingleton.Instance;
db.CreateConnection(Conn);

var morder = BcManufactureOrder.Instance;
var raw = BcRaw.Instance;
var printed = BcPrinted.Instance;
var corder = BcCustomerOrder.Instance;

int pass = 0, fail = 0;

void Check(string name, bool ok, string detail = "")
{
    if (ok) { pass++; Console.WriteLine($"  PASS  {name}"); }
    else { fail++; Console.WriteLine($"  FAIL  {name}   {detail}"); }
}

void Section(string s) => Console.WriteLine($"\n=== {s} ===");

// ---------------------------------------------------------------- utilidades

int Scalar(string sql)
{
    using var c = new SqlCommand(sql, new SqlConnection(Conn));
    c.CommandTimeout = 5;   // que un bloqueo falle rápido en vez de colgar el arnés 30s
    c.Connection.Open();
    var o = c.ExecuteScalar();
    c.Connection.Close();
    return o == null || o == DBNull.Value ? 0 : Convert.ToInt32(o);
}

void Exec(string sql)
{
    using var c = new SqlCommand(sql, new SqlConnection(Conn));
    c.Connection.Open();
    c.ExecuteNonQuery();
    c.Connection.Close();
}

int Locked(int rawId) => Scalar($"SELECT AmountLocked FROM RawMaterial WHERE Id={rawId}");

// Lectura sucia: para mirar una fila que otra conexión tiene bloqueada con una transacción
// abierta. Una lectura normal se quedaría esperando al lock.
int LockedDirty(int rawId) => Scalar($"SELECT AmountLocked FROM RawMaterial WITH (NOLOCK) WHERE Id={rawId}");
int OnHand(int rawId) => Scalar($"SELECT CurrentAmount FROM RawMaterial WHERE Id={rawId}");
int Stock(int prodId) => Scalar($"SELECT StockQuantity FROM Product WHERE Id={prodId}");
int Snap(int mo, int rawId) => Scalar($"SELECT ISNULL(SUM(QtyReserved),0) FROM ManufacturingOrderMaterial WHERE IdManufacturingOrder={mo} AND IdRawMaterial={rawId}");

void Reset()
{
    Exec(@"DELETE FROM ManufacturingOrderMaterial;
           DELETE FROM Order_ManufacturingOrder_Mapping;
           DELETE FROM ManufacturingOrder;
           DELETE FROM OrderItems;
           DELETE FROM [Order];
           DELETE FROM ProductDefinition;
           DELETE FROM LostRawMaterial;
           DELETE FROM LostProducts;
           DELETE FROM Product;
           DELETE FROM RawMaterial;
           DBCC CHECKIDENT('ManufacturingOrder', RESEED, 0) WITH NO_INFOMSGS;
           DBCC CHECKIDENT('Product', RESEED, 0) WITH NO_INFOMSGS;
           DBCC CHECKIDENT('RawMaterial', RESEED, 0) WITH NO_INFOMSGS;
           DBCC CHECKIDENT('[Order]', RESEED, 0) WITH NO_INFOMSGS;
           DBCC CHECKIDENT('OrderItems', RESEED, 0) WITH NO_INFOMSGS;");
}

// Producto con receta de 2 materiales: A x2, B x3. Devuelve (productId, rawA, rawB).
(int prod, int a, int b) SeedProduct(int stockA = 1000, int stockB = 1000)
{
    Exec($@"INSERT INTO RawMaterial (Name,Sku,CurrentAmount,AmountLocked) VALUES ('MAT A','A-01',{stockA},0);
            INSERT INTO RawMaterial (Name,Sku,CurrentAmount,AmountLocked) VALUES ('MAT B','B-01',{stockB},0);
            INSERT INTO Product (Name,Sku,StockQuantity,City) VALUES ('PROD','P-01',0,'Test City');");
    int a = Scalar("SELECT Id FROM RawMaterial WHERE Sku='A-01'");
    int b = Scalar("SELECT Id FROM RawMaterial WHERE Sku='B-01'");
    int p = Scalar("SELECT Id FROM Product WHERE Sku='P-01'");
    Exec($@"INSERT INTO ProductDefinition VALUES ({p},{a},2);
            INSERT INTO ProductDefinition VALUES ({p},{b},3);");
    return (p, a, b);
}

// Replica lo que hace el modal de creación: crea la orden y reserva por material.
int CreateOrder(int prod, int qty, int a, int b, int qa = 2, int qb = 3)
{
    var bs = morder.ManufactureOrderCreate("1", prod.ToString(), "2026-08-31", "2", qty.ToString());
    if (bs.error) throw new Exception("create: " + bs.message);
    int mo = Convert.ToInt32(((DataTable)bs.objet).Rows[0][0]);
    var r1 = morder.ManufactureOrder_RawMaterialReserve(mo.ToString(), a.ToString(), (qty * qa).ToString());
    var r2 = morder.ManufactureOrder_RawMaterialReserve(mo.ToString(), b.ToString(), (qty * qb).ToString());
    if (r1.error || r2.error) throw new Exception("reserve: " + r1.message + r2.message);
    return mo;
}

Console.WriteLine("Verificación de inventario contra LocalDB\n" + new string('-', 60));

// =========================================================== 1. reservar
Section("1. Crear orden reserva la cantidad correcta por material");
Reset();
{
    var (p, a, b) = SeedProduct();
    int mo = CreateOrder(p, 10, a, b);
    Check("AmountLocked A = 10x2 = 20", Locked(a) == 20, $"fue {Locked(a)}");
    Check("AmountLocked B = 10x3 = 30", Locked(b) == 30, $"fue {Locked(b)}");
    Check("snapshot A = 20", Snap(mo, a) == 20, $"fue {Snap(mo, a)}");
    Check("snapshot B = 30", Snap(mo, b) == 30, $"fue {Snap(mo, b)}");
}

// =========================================================== 2. editar cantidad
Section("2. Editar la cantidad ajusta el delta");
Reset();
{
    var (p, a, b) = SeedProduct();
    int mo = CreateOrder(p, 10, a, b);
    // el modal persiste el status y luego ajusta cada material con la cantidad nueva
    morder.ManufactureOrderUpdate("1", "2026-08-31", null, "2", "25", mo.ToString());
    morder.ManufactureOrder_RawMaterialUpdate(mo.ToString(), a.ToString(), (25 * 2).ToString(), "2");
    morder.ManufactureOrder_RawMaterialUpdate(mo.ToString(), b.ToString(), (25 * 3).ToString(), "2");
    Check("AmountLocked A = 25x2 = 50", Locked(a) == 50, $"fue {Locked(a)}");
    Check("AmountLocked B = 25x3 = 75", Locked(b) == 75, $"fue {Locked(b)}");
    Check("snapshot A actualizado a 50", Snap(mo, a) == 50, $"fue {Snap(mo, a)}");
}

// =========================================================== 3. finalizar
Section("3. Finalizar consume stock y suelta la reserva");
Reset();
{
    var (p, a, b) = SeedProduct();
    int mo = CreateOrder(p, 10, a, b);
    morder.ManufactureOrder_RawMaterialUpdate(mo.ToString(), a.ToString(), "20", "4");
    morder.ManufactureOrder_RawMaterialUpdate(mo.ToString(), b.ToString(), "30", "4");
    printed.PrintedProductsIncreaseOrdecrease(p, "10", "+");
    Check("CurrentAmount A = 1000-20 = 980", OnHand(a) == 980, $"fue {OnHand(a)}");
    Check("AmountLocked A vuelve a 0", Locked(a) == 0, $"fue {Locked(a)}");
    Check("AmountLocked B vuelve a 0", Locked(b) == 0, $"fue {Locked(b)}");
    Check("StockQuantity producto = 10", Stock(p) == 10, $"fue {Stock(p)}");
    Check("snapshot borrado", Snap(mo, a) == 0 && Snap(mo, b) == 0);
}

// =========================================================== 4. cancelar
Section("4. Cancelar suelta la reserva sin consumir");
Reset();
{
    var (p, a, b) = SeedProduct();
    int mo = CreateOrder(p, 10, a, b);
    morder.ManufactureOrder_RawMaterialUpdate(mo.ToString(), a.ToString(), "20", "6");
    morder.ManufactureOrder_RawMaterialUpdate(mo.ToString(), b.ToString(), "30", "6");
    Check("AmountLocked A = 0", Locked(a) == 0, $"fue {Locked(a)}");
    Check("CurrentAmount A intacto = 1000", OnHand(a) == 1000, $"fue {OnHand(a)}");
}

// ============================================ 5. REGRESIÓN del bug original
Section("5. REGRESIÓN: borrar orden libera por material, no la suma de todos");
Reset();
{
    var (p, a, b) = SeedProduct();
    int mo = CreateOrder(p, 10, a, b);   // A=20, B=30
    var del = morder.ManufactureOrdersDelete2($"({mo})");
    Check("borrado sin error", !del.error, del.message);
    // El bug original restaba SUM(20+30)=50 a CADA material -> A=-30, B=-20
    Check("AmountLocked A = 0 (no -30)", Locked(a) == 0, $"fue {Locked(a)}");
    Check("AmountLocked B = 0 (no -20)", Locked(b) == 0, $"fue {Locked(b)}");
    Check("ningún material en negativo", Scalar("SELECT COUNT(*) FROM RawMaterial WHERE AmountLocked < 0") == 0);
}

// ============================================ 6. T4: receta cambiada
Section("6. T4: cambiar la receta entre crear y cerrar no descuadra");
Reset();
{
    var (p, a, b) = SeedProduct();
    int mo = CreateOrder(p, 10, a, b);   // reserva A=20, B=30 con la receta vieja
    // el usuario edita la receta: A pasa de x2 a x5, y B se elimina del producto
    Exec($"DELETE FROM ProductDefinition WHERE IdProduct={p}; INSERT INTO ProductDefinition VALUES ({p},{a},5);");
    // ahora se cancela la orden. Solo queda la fila de A en el grid, pero el
    // snapshot sabe que también hay 30 reservados de B.
    morder.ManufactureOrder_RawMaterialUpdate(mo.ToString(), a.ToString(), "50", "6");
    Check("A liberado por lo reservado (20), no por la receta nueva", Locked(a) == 0, $"fue {Locked(a)}");
    // B ya no está en la receta: su reserva quedaría colgada. El borrado la limpia.
    Check("B sigue reservado (fuga detectable)", Locked(b) == 30, $"fue {Locked(b)}");
    var del = morder.ManufactureOrdersDelete2($"({mo})");
    Check("borrar la orden libera también el material que salió de la receta", Locked(b) == 0, $"fue {Locked(b)}");
    Check("sin negativos", Scalar("SELECT COUNT(*) FROM RawMaterial WHERE AmountLocked < 0") == 0);
}

// ============================================ 7. T0-1 items completados
Section("7. T0-1: borrar una orden no revierte items ya completados");
Reset();
{
    var (p, a, b) = SeedProduct();
    Exec($@"INSERT INTO [Order] (CustomerId,OrderNumber,[Date],[Status],IdUser) VALUES (1,'ORD-1','2026-08-31',1,1);");
    int ord = Scalar("SELECT Id FROM [Order] WHERE OrderNumber='ORD-1'");
    Exec($"INSERT INTO OrderItems (IdOrder,IdProduct,Quantity,[Status]) VALUES ({ord},{p},5,3);"); // completado
    int mo = CreateOrder(p, 10, a, b);
    Exec($"INSERT INTO Order_ManufacturingOrder_Mapping VALUES ({ord},{mo},{p});");
    morder.ManufactureOrdersDelete2($"({mo})");
    int st = Scalar($"SELECT [Status] FROM OrderItems WHERE IdOrder={ord} AND IdProduct={p}");
    Check("el item completado sigue en status 3 (no vuelve a 1)", st == 3, $"fue {st}");
}

// ============================================ 8. merma relativa
Section("8. Merma de materia prima descuenta en relativo");
Reset();
{
    var (p, a, b) = SeedProduct();
    // simula que otro usuario consumió stock despues de abrir el formulario
    int antes = OnHand(a);
    Exec($"UPDATE RawMaterial SET CurrentAmount = CurrentAmount - 100 WHERE Id={a}");
    var r = raw.BaseMaterialIncreaseOrdecrease(a, "10", "-");
    Check("merma aplicada sin error", !r.error, r.message);
    Check("stock = 1000-100-10 = 890 (no pisa el cambio concurrente)", OnHand(a) == 890, $"fue {OnHand(a)}");
    // el bug viejo escribia (valorLeidoAlAbrir - merma) = 990, perdiendo los 100
    Check("no quedó en 990", OnHand(a) != 990);
}

// ============================================ 9. unidad de trabajo
Section("9. Unidad de trabajo: rollback deshace toda la secuencia");
Reset();
{
    var (p, a, b) = SeedProduct();
    int lockedAntes = Locked(a);
    var w = morder.BeginWork();
    Check("BeginWork sin error", !w.error, w.message);
    var bs = morder.ManufactureOrderCreate("1", p.ToString(), "2026-08-31", "2", "10");
    int mo = Convert.ToInt32(((DataTable)bs.objet).Rows[0][0]);
    morder.ManufactureOrder_RawMaterialReserve(mo.ToString(), a.ToString(), "20");
    morder.RollbackWork();
    Check("la orden no quedó creada", Scalar($"SELECT COUNT(*) FROM ManufacturingOrder WHERE Id={mo}") == 0);
    Check("AmountLocked sin cambios tras rollback", Locked(a) == lockedAntes, $"fue {Locked(a)}");
    Check("snapshot sin filas", Scalar("SELECT COUNT(*) FROM ManufacturingOrderMaterial") == 0);
}

// ============================================ 10. status no soportado
Section("10. Status no soportado se rechaza explícitamente");
Reset();
{
    var (p, a, b) = SeedProduct();
    int mo = CreateOrder(p, 10, a, b);
    var r = morder.ManufactureOrder_RawMaterialUpdate(mo.ToString(), a.ToString(), "20", "5");
    Check("devuelve error", r.error, "no devolvió error");
    Check("mensaje explica el status", r.message.Contains("Unsupported"), r.message);
    Check("AmountLocked intacto en 20", Locked(a) == 20, $"fue {Locked(a)}");
}

// ==================== 11. aislamiento entre instancias (prerrequisito web)
// En un servidor cada peticion recibe su propia instancia. Antes esto era imposible:
// DbSingleton tenia constructor privado, una sola conexion de proceso y una transaccion
// ambiental compartida, y DbSingleton.Login escribia la identidad en BcLogin.Instance.
Section("11. Dos instancias no comparten conexion, transaccion ni identidad");
Reset();
{
    var (p, a, b) = SeedProduct();

    // Dos "peticiones" independientes, cada una con su conexion.
    var dbA = new DbSingleton(Conn);
    var dbB = new DbSingleton(Conn);
    var morderA = new BcManufactureOrder(dbA);
    var morderB = new BcManufactureOrder(dbB);

    // A abre una unidad de trabajo y reserva sin confirmar.
    Check("A abre unidad de trabajo", !morderA.BeginWork().error);
    var resA = morderA.ManufactureOrder_RawMaterialReserve("999", a.ToString(), "50");
    Check("A reserva dentro de su transaccion", !resA.error, resA.message);

    // B, en paralelo, tiene que poder trabajar. Con la conexion compartida de antes esto
    // fallaba: un comando sin enlistar en la transaccion pendiente lanza.
    var resB = morderB.ManufactureOrder_RawMaterialReserve("998", b.ToString(), "7");
    Check("B escribe mientras A tiene una transaccion abierta", !resB.error, resB.message);
    Check("B ve su propio cambio (7)", Locked(b) == 7, $"fue {Locked(b)}");

    // La fila de A esta bloqueada por su transaccion, asi que una lectura normal desde otra
    // conexion se quedaria esperando. Lectura sucia para observar que el cambio esta pendiente
    // pero no confirmado.
    Check("el cambio de A esta pendiente en su transaccion (50)", LockedDirty(a) == 50, $"fue {LockedDirty(a)}");

    // A revierte: solo debe desaparecer lo suyo.
    morderA.RollbackWork();
    Check("tras revertir A, su reserva no quedo", Locked(a) == 0, $"fue {Locked(a)}");
    Check("lo de B sobrevive al rollback de A", Locked(b) == 7, $"fue {Locked(b)}");

    // Identidad: dos sesiones distintas sobre la misma base.
    var loginA = new BcLogin(dbA);
    var loginB = new BcLogin(dbB);
    loginA.Id = "1"; loginA.Username = "usuarioA";
    loginB.Id = "2"; loginB.Username = "usuarioB";
    Check("cada BcLogin guarda su propia identidad",
          loginA.Username == "usuarioA" && loginB.Username == "usuarioB",
          $"A={loginA.Username} B={loginB.Username}");

    // Autenticar no debe tocar la sesion de proceso.
    string antes = BcLogin.Instance.Username;
    dbA.Login("noexiste", "noexiste");
    Check("autenticar no escribe BcLogin.Instance", BcLogin.Instance.Username == antes,
          $"paso de '{antes}' a '{BcLogin.Instance.Username}'");
}

// ================================= 12. login y derivacion de ACL
// El usuario 'test' del esquema de prueba tiene rol Administrator, que da los 9 codigos.
Section("12. Login devuelve identidad y ACL, y resiste inyeccion");
{
    var dbAuth = new DbSingleton(Conn);

    var ok = dbAuth.Login("test", "test");
    Check("credenciales correctas autentican", ok != null, "devolvio null");
    if (ok != null)
    {
        Check("trae el usuario", ok.Username == "test", $"fue '{ok.Username}'");
        Check("trae el email", ok.Email == "t@t.com", $"fue '{ok.Email}'");
        Check("deriva los 9 codigos ACL", ok.AclCodes.Count() == 9, $"fueron {ok.AclCodes.Count()}: {ok.ACLs}");
        Check("los codigos son tokens, no una subcadena suelta",
              ok.AclCodes.OrderBy(c => c).SequenceEqual(new[] { "Au","Bm","Cc","Co","Cu","Dm","Mo","Pp","Rp" }),
              ok.ACLs);
    }

    Check("contrasena incorrecta no autentica", dbAuth.Login("test", "malo") == null);

    // El usuario iba interpolado en el WHERE: esto entraba como cualquiera.
    Check("inyeccion clasica en el usuario no autentica",
          dbAuth.Login("test' OR '1'='1", "loquesea") == null, "la inyeccion funciono");
    Check("inyeccion cerrando la consulta no autentica",
          dbAuth.Login("' OR 1=1 --", "loquesea") == null, "la inyeccion funciono");
}

// ============================ 13. busquedas con filtro (WHERE faltante)
// CitySearch y CategorySearch armaban "SELECT ... FROM tabla" y le concatenaban " AND ...",
// asi que cualquier filtro producia SQL invalido. No se notaba porque las pantallas de
// escritorio siempre llaman con cadena vacia y filtran en memoria.
Section("13. Buscar con filtro no rompe la consulta");
{
    var dbF = new DbSingleton(Conn);
    var lookupF = new LookUp(dbF);
    var crud = new BcCrud(dbF, lookupF);
    var custBc = new BcCustomers(dbF, lookupF);

    Exec(@"DELETE FROM Cities; DELETE FROM RawCategories; DELETE FROM Customers;
           INSERT INTO Cities (Name) VALUES ('MIAMI'), ('ORLANDO');
           INSERT INTO RawCategories (Category, Sku) VALUES ('MAGNETS','CGN'), ('TRAYS','ZT');
           INSERT INTO Customers (Store, email, City) VALUES ('ACME','a@a.com','MIAMI'), ('OTRO','o@o.com','ORLANDO');");

    var ciudades = crud.CitySearch("MIA");
    Check("CitySearch con filtro no da error", !ciudades.error, ciudades.message);
    Check("CitySearch filtra (1 de 2)", (ciudades.objet as DataTable)?.Rows.Count == 1,
          $"fueron {(ciudades.objet as DataTable)?.Rows.Count}");

    var cats = crud.CategorySearch("MAGN", "");
    Check("CategorySearch con filtro no da error", !cats.error, cats.message);
    Check("CategorySearch filtra (1 de 2)", (cats.objet as DataTable)?.Rows.Count == 1,
          $"fueron {(cats.objet as DataTable)?.Rows.Count}");

    var clientes = custBc.CustomerSearch("", "", "ORLANDO");
    Check("CustomerSearch filtra por ciudad", (clientes.objet as DataTable)?.Rows.Count == 1,
          $"fueron {(clientes.objet as DataTable)?.Rows.Count}");

    // Los filtros ahora van parametrizados.
    var inyeccion = custBc.CustomerSearch("' OR 1=1 --", "", "");
    Check("una comilla en el filtro no rompe ni amplia el resultado",
          !inyeccion.error && (inyeccion.objet as DataTable)?.Rows.Count == 0,
          inyeccion.error ? inyeccion.message : $"devolvio {(inyeccion.objet as DataTable)?.Rows.Count} filas");
}

// ================================================ 14. reportes
// Cuatro de los cinco arman el pivote y los totales en C# sobre un DataTable, generando una
// columna por ciudad o por mes. La pagina web no declara columnas: las toma del DataTable.
Section("14. Reportes: pivote, columnas dinamicas y totales");
Reset();
{
    var dbR = new DbSingleton(Conn);
    var lookupR = new LookUp(dbR);
    var reportes = new BcReports(dbR, lookupR);

    Exec(@"DELETE FROM LostRawMaterial; DELETE FROM Product; DELETE FROM RawMaterial;
           INSERT INTO Product (Name, Sku, StockQuantity, City, IsDeleted) VALUES
             ('CLIP','P-01', 10, 'MIAMI', 0),
             ('CLIP','P-01', 25, 'ORLANDO', 0),
             ('ESPEJO','P-02', 7, 'MIAMI', 0);
           INSERT INTO RawMaterial (Name, Sku, CurrentAmount, AmountLocked, isDelete) VALUES
             ('BASE','R-01', 100, 0, 0);");

    // Pivote por ciudad: una columna por ciudad presente, mas Total, mas fila de totales.
    var qpoh = reportes.QuantityPrintedOnHand();
    Check("QuantityPrintedOnHand sin error", !qpoh.error, qpoh.message);
    if (qpoh.objet is DataTable t1)
    {
        var cols = t1.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToList();
        Check("crea una columna por ciudad", cols.Contains("MIAMI") && cols.Contains("ORLANDO"),
              string.Join(",", cols));
        Check("agrega columna Total", cols.Contains("Total"), string.Join(",", cols));
        // 2 productos distintos + la fila de totales
        Check("agrega la fila de total general", t1.Rows.Count == 3, $"fueron {t1.Rows.Count} filas");

        DataRow total = t1.Rows[t1.Rows.Count - 1];
        Check("el total general suma 42 (10+25+7)", Convert.ToInt32(total["Total"]) == 42,
              $"fue {total["Total"]}");
    }

    // El plano es el unico sin post-proceso: pasa el SELECT tal cual.
    var qloh = reportes.QuantityPlainOnHand();
    Check("QuantityPlainOnHand sin error", !qloh.error, qloh.message);
    Check("QuantityPlainOnHand devuelve la materia prima", (qloh.objet as DataTable)?.Rows.Count == 1,
          $"fueron {(qloh.objet as DataTable)?.Rows.Count}");

    // Pivote por mes: la web normaliza el periodo del primer dia del mes 'desde' al ultimo
    // minuto del mes 'hasta', igual que el escritorio.
    DateTime d = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-2);
    DateTime h = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
    string from = d.ToString();
    string to = h.AddMonths(1).AddMinutes(-1).ToString();

    var qdbp = reportes.QuantityDamagebyPeriod(from, to);
    Check("QuantityDamagebyPeriod sin error", !qdbp.error, qdbp.message);
    if (qdbp.objet is DataTable t2)
    {
        var cols = t2.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToList();
        // 3 meses en el rango, cada uno su columna
        int columnasMes = cols.Count(c => DateTime.TryParseExact(
            c, "MMM yyyy", System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.None, out _));
        Check("crea una columna por mes del rango (3)", columnasMes == 3,
              $"fueron {columnasMes}: {string.Join(",", cols)}");
    }

    var qsbp = reportes.QuantitySoldByPeriod(from, to);
    Check("QuantitySoldByPeriod sin error", !qsbp.error, qsbp.message);
}

// ============ 15. guardado completo de orden de manufactura (los 7 pasos)
// Replica la secuencia del modal de escritorio: limpiar mapeo, actualizar la orden, remapear
// las ordenes de cliente marcadas, mover sus OrderItems, ajustar materia prima y, si se
// finaliza, mover el stock del producto. Todo dentro de una unidad de trabajo.
// Se escribe ANTES que la pantalla web, para programar contra esto y no al reves.
Section("15. Guardado completo de orden de manufactura");
Reset();
{
    var (p, a, b) = SeedProduct();

    // Orden de cliente con una linea pendiente del producto
    Exec($@"INSERT INTO [Order] (CustomerId,OrderNumber,ExternalId,[Date],[Status],Comments,IdUser)
            VALUES (1,'ORD-9','X-9','2026-08-31',1,'',1);");
    int ord = Scalar("SELECT Id FROM [Order] WHERE OrderNumber='ORD-9'");
    Exec($"INSERT INTO OrderItems (IdOrder,IdProduct,Quantity,[Status]) VALUES ({ord},{p},10,1);");
    int itemId = Scalar($"SELECT Id FROM OrderItems WHERE IdOrder={ord} AND IdProduct={p}");

    int stockAntes = Stock(p);

    // ---- crear la orden y reservar (lo que hace el modal Add) ----
    Check("BeginWork", !morder.BeginWork().error);
    var creada = morder.ManufactureOrderCreate("1", p.ToString(), "2026-08-31", "2", "10");
    int mo = Convert.ToInt32(((DataTable)creada.objet).Rows[0][0]);
    morder.ManufactureOrder_MappingCreate(ord.ToString(), mo.ToString(), p.ToString());
    morder.ManufactureOrder_OrderItemUpdate(ord.ToString(), p.ToString());   // item -> en proceso
    morder.ManufactureOrder_RawMaterialReserve(mo.ToString(), a.ToString(), "20");
    morder.ManufactureOrder_RawMaterialReserve(mo.ToString(), b.ToString(), "30");
    Check("CommitWork del alta", !morder.CommitWork().error);

    Check("reserva A = 20", Locked(a) == 20, $"fue {Locked(a)}");
    Check("reserva B = 30", Locked(b) == 30, $"fue {Locked(b)}");
    Check("el mapeo quedo", Scalar($"SELECT COUNT(1) FROM Order_ManufacturingOrder_Mapping WHERE IdManufacturingOrder={mo}") == 1);

    // ---- finalizar (los 7 pasos del modal Edit) ----
    Check("BeginWork del cierre", !morder.BeginWork().error);
    morder.ManufactureOrder_MappingClear(mo.ToString());                                   // 1
    morder.ManufactureOrderUpdate("1", "2026-08-31", "2026-08-31", "4", "10", mo.ToString()); // 2
    morder.ManufactureOrder_MappingCreate(ord.ToString(), mo.ToString(), p.ToString());     // 3
    morder.ManufactureOrder_OrderItemUpdate(itemId.ToString(), 3);                          // 4  status 4-1
    printed.PrintedProductsIncreaseOrdecrease(p, "10", "-");                                // 5  descuenta lo vendido
    morder.ManufactureOrder_RawMaterialUpdate(mo.ToString(), a.ToString(), "20", "4");      // 6
    morder.ManufactureOrder_RawMaterialUpdate(mo.ToString(), b.ToString(), "30", "4");
    printed.PrintedProductsIncreaseOrdecrease(p, "10", "+");                                // 7  suma lo fabricado
    Check("CommitWork del cierre", !morder.CommitWork().error);

    Check("consume A: 1000-20 = 980", OnHand(a) == 980, $"fue {OnHand(a)}");
    Check("suelta la reserva de A", Locked(a) == 0, $"fue {Locked(a)}");
    Check("suelta la reserva de B", Locked(b) == 0, $"fue {Locked(b)}");
    Check("snapshot de la orden vacio", Scalar($"SELECT COUNT(1) FROM ManufacturingOrderMaterial WHERE IdManufacturingOrder={mo}") == 0);
    Check("el order item quedo completado (3)", Scalar($"SELECT [Status] FROM OrderItems WHERE Id={itemId}") == 3);
    // -10 vendido +10 fabricado sobre el stock inicial
    Check("stock del producto sin cambio neto", Stock(p) == stockAntes, $"fue {Stock(p)} y antes {stockAntes}");
}

// ============ 16. el guardado es todo o nada
Section("16. Si un paso del guardado falla, no queda nada aplicado");
Reset();
{
    var (p, a, b) = SeedProduct();
    int lockedAntes = Locked(a);
    int ordenesAntes = Scalar("SELECT COUNT(1) FROM ManufacturingOrder");

    morder.BeginWork();
    var creada = morder.ManufactureOrderCreate("1", p.ToString(), "2026-08-31", "2", "10");
    int mo = Convert.ToInt32(((DataTable)creada.objet).Rows[0][0]);
    morder.ManufactureOrder_RawMaterialReserve(mo.ToString(), a.ToString(), "20");

    // Un status no soportado: la pantalla debe abortar en vez de seguir.
    var falla = morder.ManufactureOrder_RawMaterialUpdate(mo.ToString(), b.ToString(), "30", "99");
    Check("el status invalido devuelve error", falla.error, "no devolvio error");

    morder.RollbackWork();   // lo que hace el finally de la pantalla

    Check("la orden no quedo creada", Scalar("SELECT COUNT(1) FROM ManufacturingOrder") == ordenesAntes,
          $"hay {Scalar("SELECT COUNT(1) FROM ManufacturingOrder")}");
    Check("la reserva no quedo aplicada", Locked(a) == lockedAntes, $"fue {Locked(a)}");
    Check("no quedaron filas de snapshot", Scalar("SELECT COUNT(1) FROM ManufacturingOrderMaterial") == 0);
}

// ============ 17. guardado de orden de cliente
// CustomerOrdersEdit borra las lineas no completadas y las reinserta, descontando stock de
// las que pasan a completadas. Todo eso ahora va dentro de una transaccion.
Section("17. Guardar una orden de cliente");
Reset();
{
    var (p, a, b) = SeedProduct();
    Exec($@"INSERT INTO [Order] (CustomerId,OrderNumber,ExternalId,[Date],[Status],Comments,IdUser)
            VALUES (1,'ORD-7','X-7','2026-08-31',1,'',1);");
    int ord = Scalar("SELECT Id FROM [Order] WHERE OrderNumber='ORD-7'");
    int stockAntes = Stock(p);

    // El formato de 'lista' es "(idItem,idProducto,cantidad,status) ,(...)"
    var guardado = corder.CustomerOrdersEdit(ord.ToString(), "X-7", "2026-08-31", "1", "sin acentos",
                                             "1", $"(0,{p},4,1)", "1");
    Check("guardar la orden sin error", !guardado.error, guardado.message);
    Check("la linea quedo insertada", Scalar($"SELECT COUNT(1) FROM OrderItems WHERE IdOrder={ord}") == 1,
          $"hay {Scalar($"SELECT COUNT(1) FROM OrderItems WHERE IdOrder={ord}")}");
    Check("una linea pendiente no descuenta stock", Stock(p) == stockAntes, $"fue {Stock(p)}");

    // Ahora la misma linea como completada (status 3): ahi si descuenta.
    var completado = corder.CustomerOrdersEdit(ord.ToString(), "X-7", "2026-08-31", "3", "sin acentos",
                                               "1", $"(0,{p},4,3)", "1");
    Check("completar sin error", !completado.error, completado.message);
    Check("completar descuenta 4 del stock", Stock(p) == stockAntes - 4, $"fue {Stock(p)}");

    // Repetir el guardado no debe volver a descontar: el guard busca una linea en status 3.
    corder.CustomerOrdersEdit(ord.ToString(), "X-7", "2026-08-31", "3", "sin acentos",
                              "1", $"(0,{p},4,3)", "1");
    Check("guardar de nuevo NO descuenta otra vez", Stock(p) == stockAntes - 4, $"fue {Stock(p)}");

    // Un apostrofo en los comentarios ya no rompe el guardado (va parametrizado).
    var conComilla = corder.CustomerOrdersEdit(ord.ToString(), "X-7", "2026-08-31", "3", "cliente d'Angelo",
                                               "1", $"(0,{p},4,3)", "1");
    Check("un apostrofo en comentarios no rompe el guardado", !conComilla.error, conComilla.message);
}

Console.WriteLine("\n" + new string('-', 60));
Console.WriteLine($"PASS: {pass}   FAIL: {fail}");
return fail == 0 ? 0 : 1;
