using JoJosInventory.Classes;
using System.Data;
using System.Data.SqlClient;

namespace JoJosInventory.Data
{
    public class DbSingleton
    {
        private static DbSingleton instance = null;
        private SqlConnection connection;
        private string connectionStringLocal;

        //********** LookUp Queries **********************************************
        public Base RawCategoryGetList()
        {            
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            List<string> resultListCategories = new List<string>();
            List<string> resultListSku = new List<string>();
            List<string> resultListCities = new List<string>();
            Dictionary<int, string> resultDictionaryOrderStatusType = new Dictionary<int, string>();
            Dictionary<int, string> resultDictionaryCustomers = new Dictionary<int, string>();
            Dictionary<int, string> resultDictionaryOrders = new Dictionary<int, string>();
            Dictionary<int, string> resultDictionaryOrdersItemsStatus = new Dictionary<int, string>();
            Dictionary<int, string> resultDictionaryManufacturingOrdersStatusType = new Dictionary<int, string>();
            Dictionary<int, string> resultDictionaryRoles = new Dictionary<int, string>();

            try
            {
                string sql = string.Format("SELECT * FROM[jojosInventory].[dbo].[RawCategories]");
                SqlCommand cmd = NewCommand(sql);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        resultListCategories.Add(reader.GetString(1));
                        //resultListSku.Add(reader.GetString(2));
                    }
                    
                }

                sql = string.Format("SELECT * FROM[jojosInventory].[dbo].[RawMaterial]");
                cmd = NewCommand(sql);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        //resultListCategories.Add(reader.GetString(1));
                        resultListSku.Add(reader.GetString(2));
                    }

                }


                sql = string.Format("SELECT *  FROM [jojosInventory].[dbo].[Cities]");
                cmd = NewCommand(sql);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        resultListCities.Add(reader.GetString(1));                        
                    }
                }                

                sql = string.Format("SELECT * FROM[jojosInventory].[dbo].[OrderStatusType] WHERE IsDelete = 0");
                cmd = NewCommand(sql);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        resultDictionaryOrderStatusType.Add((int)reader.GetInt64(0), reader.GetString(1));
                    }
                }

                sql = string.Format("SELECT [Id],[Store],[City] FROM [jojosInventory].[dbo].[Customers] WHERE IsDelete = 0 ORDER BY Store");
                cmd = NewCommand(sql);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        resultDictionaryCustomers.Add((int)reader.GetInt64(0), reader.GetString(1) + " " + reader.GetString(2));
                    }
                }

                sql = string.Format("SELECT TOP 1500 Id, CAST(Id AS NVARCHAR(MAX)) AS Idi FROM [Order] WHERE IsDelete = 0 AND CustomerId IN (SELECT Id FROM Customers WHERE IsDelete =0) ORDER BY ID DESC");
                cmd = NewCommand(sql);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        resultDictionaryOrders.Add((int)reader.GetInt64(0), reader.GetString(1));
                    }
                }

                sql = string.Format("SELECT[Id],[Name] FROM[jojosInventory].[dbo].[OrderItemsStatusType]");
                cmd = NewCommand(sql);
                resultDictionaryOrdersItemsStatus.Add(-1, "Select");
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        resultDictionaryOrdersItemsStatus.Add((int)reader.GetInt64(0), reader.GetString(1));
                    }
                }

                sql = string.Format("SELECT Id, Status FROM ManufacturingOrdersStatusType");
                cmd = NewCommand(sql);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        resultDictionaryManufacturingOrdersStatusType.Add((int)reader.GetInt64(0), reader.GetString(1));
                    }
                }

                sql = string.Format("SELECT [Id],[RoleName] FROM [jojosInventory].[dbo].[Roles] WHERE IsActive = 1 AND IsDelete = 0");
                cmd = NewCommand(sql);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        resultDictionaryRoles.Add((int)reader.GetInt64(0), reader.GetString(1));
                    }
                }


                List<object> listMain = new List<object>();
                listMain.Add(resultListCategories);
                listMain.Add(resultListSku);
                listMain.Add(resultListCities);
                listMain.Add(resultDictionaryOrderStatusType);
                listMain.Add(resultDictionaryCustomers);
                listMain.Add(resultDictionaryOrders);
                listMain.Add(resultDictionaryOrdersItemsStatus);
                listMain.Add(resultDictionaryManufacturingOrdersStatusType);
                listMain.Add(resultDictionaryRoles);
                bs.objet = listMain;

            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
                //Console.WriteLine(ex.Message);
            }
            return bs;

        }
        //********** Reports Queries *********************************************
        int deleted = 0; //Para mostrar data de prueba en los reportes                                 
        public Base QuantitySoldByPeriod(string From, string To)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {

                string sql = string.Format(@"SELECT Product.Id, Product.Name AS Category, Product.SKU, Product.City, SUM([OrderItems].Quantity) AS Quantity FROM [OrderItems]
lEFT JOIN Product
ON Product.Id = [OrderItems].IdProduct
LEFT JOIN [Order]
ON [Order].Id = [OrderItems].IdOrder
WHERE [Order].Status = 3 AND [Order].Date BETWEEN '{0}' AND '{1}'
AND [ORDER].IsDelete = {2} AND Product.IsDeleted = {2}
GROUP BY Product.Id, Product.Name, Product.SKU, City
ORDER BY Product.Name, Product.SKU", From, To, deleted);
                SqlCommand cmd = NewCommand(sql);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    bs.objet = dataTable;
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }
        public Base QuantityDamagebyPeriod(string From, string To)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {

                string sql = string.Format(@"SELECT Name, Sku, FD, SUM(Quantity) AS Quantity FROM
(
	SELECT IdRawMaterial, CONVERT(VARCHAR(7), Date, 120) AS FD, Quantity
	FROM LostRawMaterial
	WHERE Date BETWEEN '{0}' AND '{1}' 
) AS CO
LEFT JOIN  RawMaterial
ON CO.IdRawMaterial = RawMaterial.Id
GROUP BY Name, Sku, FD
ORDER BY Name, Sku", From, To);
                SqlCommand cmd = NewCommand(sql);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    bs.objet = dataTable;
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }

        public Base QuantityPrintedbyCityAndPeriod(string From, string To, string City)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {

                string sql = string.Format(@"SELECT Name, Sku, FD, SUM(Quantity) AS Quantity FROM
(
	SELECT IdProduct, CONVERT(VARCHAR(7), FinishDate, 120) AS FD, Quantity
	FROM ManufacturingOrder
	WHERE IsDeleted = {3} AND [Status] = 4
	AND FinishDate BETWEEN '{0}' AND '{1}'
) AS CO
LEFT JOIN  Product
ON CO.IdProduct = Product.Id
WHERE City LIKE '%{2}%'
GROUP BY Name, Sku, FD ORDER BY Name, SKU", From,To,City,deleted);
                SqlCommand cmd = NewCommand(sql);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    bs.objet = dataTable;
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }
        public Base QuantityPlainOnHand()
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {

                string sql = string.Format(@"SELECT Name as Category, Sku as SKU, CurrentAmount AS QtyPlainOnHand FROM RawMaterial WHERE isDelete = 0 ORDER BY Name, Sku");
                SqlCommand cmd = NewCommand(sql);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    bs.objet = dataTable;
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }

        public Base QuantityPrintedOnHand()
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                
                string sql = string.Format(@"SELECT Id, name as Category, SKU, CITY, StockQuantity as OnHand FROM Product WHERE IsDeleted = 0 ORDER BY name, sku");
                SqlCommand cmd = NewCommand(sql);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    bs.objet = dataTable;                    
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }       
        //********** Lost Base Materials Queries ***********************************
        public Base LostBaseMaterialAdd(string IdRaw, string LostQty, string IdUser, DateOnly dDate, string Comments)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                
                // Comments es texto libre: concatenado, un solo apóstrofo abortaba este INSERT
                // después de que el stock ya se había descontado.
                string sql = "INSERT INTO [dbo].[LostRawMaterial] ([IdRawMaterial], [Quantity], [IdUser], [Date], [Comments]) VALUES (@IdRaw, @Qty, @IdUser, @Date, @Comments)";

                using (SqlCommand cmd = NewCommand(sql))
                {
                    cmd.Parameters.AddWithValue("@IdRaw", IdRaw);
                    cmd.Parameters.AddWithValue("@Qty", LostQty);
                    cmd.Parameters.AddWithValue("@IdUser", IdUser);
                    cmd.Parameters.AddWithValue("@Date", dDate.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@Comments", Comments ?? string.Empty);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
                //Console.WriteLine(ex.Message);
            }
            return bs;
        }
        public Base LostBaseMaterialSearch(DateOnly FromDate, DateOnly ToDate)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {

                string sql = string.Format(@"SELECT LR.Id,RM.Name AS RawMaterialName,U.UserName,LR.Quantity,LR.Date,LR.Comments FROM LostRawMaterial LR JOIN RawMaterial RM ON LR.IdRawMaterial = RM.Id JOIN Users U ON LR.IdUser = U.Id WHERE LR.Date BETWEEN '{0}' AND '{1}' ORDER BY Date;", FromDate,ToDate);

                SqlCommand cmd = NewCommand(sql);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    bs.objet = dataTable;
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }

        //********** Manufacture Orders Queries ***********************************
        public Base ManufactureOrderGetOrderById(string ManufactureOrderId)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql = string.Format(@"SELECT 
ManufacturingOrder.Id AS MoID, Product.Id AS PoID, Product.Name AS Category,
Product.Sku AS SKU, Product.City AS City,
ManufacturingOrder.Quantity AS QtyRequired,
Product.StockQuantity AS StockQuantity,
ManufacturingOrder.Status AS MoStatusId,
ManufacturingOrder.Date AS ReceivedDate,
ManufacturingOrder.FinishDate AS FinishDate
FROM ManufacturingOrder
INNER JOIN Product
ON Product.Id = ManufacturingOrder.IdProduct
WHERE ManufacturingOrder.Id = {0}", ManufactureOrderId);

                SqlCommand cmd = NewCommand(sql);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    bs.objet = dataTable;
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }
        public Base ManufactureOrderGetOrderItemsByProduct(string ProductId)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql = string.Format(@"SELECT[Order].Id AS OrderId, OrderItems.Id AS OrderItemsId, Customers.Id AS CustomerId,
                [Order].ExternalId AS OrderSource, [Order].Date AS OrderDate,
                OrderItems.Quantity AS Quantity,
                Order_ManufacturingOrder_Mapping.IdOrder as omom,
                Customers.email
                FROM[Order]
                LEFT JOIN
                OrderItems ON[Order].Id = OrderItems.IdOrder
                LEFT JOIN
                Order_ManufacturingOrder_Mapping ON Order_ManufacturingOrder_Mapping.IdOrder = [Order].Id AND Order_ManufacturingOrder_Mapping.IdProduct = OrderItems.IdProduct
                LEFT JOIN
                Customers on[Order].CustomerId = Customers.Id
                WHERE
                [ORDER].Status < 3  AND[Order].IsDelete = 0 AND OrderItems.IdProduct = {0} AND OrderItems.Status < 3 AND Order_ManufacturingOrder_Mapping.IdOrder IS NULL
                ", ProductId);

                SqlCommand cmd = NewCommand(sql);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    bs.objet = dataTable;
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }
        public Base ManufactureOrderGetOrderItemsByProductEdit(string ProductId,string ManufactureId,string Sstatus)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";

            // Siempre buscar órdenes pendientes (Status < 3), la condición OR en el WHERE
            // ya incluye las que están mapeadas a esta manufactura específica
            string Symbol = "<";
            try
            {
                string sql = string.Format(@"SELECT[Order].Id AS OrderId, OrderItems.Id AS OrderItemsId, Customers.Id AS CustomerId,
                [Order].ExternalId AS OrderSource, [Order].Date AS OrderDate,
                OrderItems.Quantity AS Quantity,
                Order_ManufacturingOrder_Mapping.IdManufacturingOrder as omom,
                Customers.email
                FROM[Order]
                LEFT JOIN
                OrderItems ON[Order].Id = OrderItems.IdOrder
                LEFT JOIN
                Order_ManufacturingOrder_Mapping ON Order_ManufacturingOrder_Mapping.IdOrder = [Order].Id AND Order_ManufacturingOrder_Mapping.IdProduct = OrderItems.IdProduct
                LEFT JOIN
                Customers on[Order].CustomerId = Customers.Id
                WHERE
                [ORDER].Status < 3  AND[Order].IsDelete = 0 AND OrderItems.IdProduct = {0} AND OrderItems.Status {2} 3 AND (Order_ManufacturingOrder_Mapping.IdManufacturingOrder IS NULL OR Order_ManufacturingOrder_Mapping.IdManufacturingOrder = {1})
                ", ProductId,ManufactureId,Symbol);

                SqlCommand cmd = NewCommand(sql);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    bs.objet = dataTable;
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }
        public Base ManufactureOrdersDelete2(string list)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            SqlTransaction? transaction = null; // Para una transacción en caso de que sea necesario

            try
            {
                // Comienza una transacción para garantizar la integridad de los datos                
                transaction = BeginLocalTransaction();

                // Dividir la cadena en una lista de valores
                string[] idValues = list.Trim('(', ')').Split(',');                

                // Construir la cadena de parámetros para SQL
                string parameterString = string.Join(",", idValues.Select((s, i) => "@id" + i));

                // No revertir items ya completados (Status 3): su cantidad ya se descontó de
                // Product.StockQuantity al finalizar la orden, y nada la restaura. Devolverlos a
                // Status 1 borra la fila que CustomerOrdersEdit usa como guard contra el doble
                // descuento, de modo que completar la orden después vuelve a restar el stock.
                string updateOrderItemsSql = $"UPDATE OrderItems SET Status = 1 FROM OrderItems INNER JOIN ( SELECT omo.IdProduct, omo.IdOrder FROM ManufacturingOrder mo INNER JOIN Order_ManufacturingOrder_Mapping omo ON mo.Id = omo.IdManufacturingOrder WHERE mo.Id IN ({parameterString})) AS Subquery ON OrderItems.IdOrder = Subquery.IdOrder AND OrderItems.IdProduct = Subquery.IdProduct WHERE OrderItems.Status <> 3;";
                string deleteManufacturingOrderSql = $"DELETE FROM [jojosInventory].[dbo].[Order_ManufacturingOrder_Mapping] WHERE IdManufacturingOrder IN ({parameterString})";
                string deleteProductDefinitionSql = $"DELETE FROM [jojosInventory].[dbo].[ManufacturingOrder] WHERE Id IN ({parameterString})";

                // Libera exactamente lo que estas órdenes tenían reservado, según el snapshot.
                // Ya no hace falta filtrar por status: las órdenes finalizadas o canceladas
                // borraron sus filas al cambiar de status, así que solo quedan las que siguen
                // reteniendo material. Tampoco hace falta recalcular desde ProductDefinition,
                // que podía haber cambiado desde que se creó la orden.
                string updateRawMaterialSql = @"UPDATE RM
                                SET AmountLocked = RM.AmountLocked - ISNULL((SELECT SUM(MOM.QtyReserved)
                                                                  FROM [jojosInventory].[dbo].[ManufacturingOrderMaterial] MOM
                                                                  WHERE MOM.IdManufacturingOrder IN (" + parameterString + @")
                                                                    AND MOM.IdRawMaterial = RM.Id), 0)
                                FROM [jojosInventory].[dbo].[RawMaterial] RM
                                WHERE RM.Id IN (SELECT MOM.IdRawMaterial
                                                       FROM [jojosInventory].[dbo].[ManufacturingOrderMaterial] MOM
                                                       WHERE MOM.IdManufacturingOrder IN (" + parameterString + @"))";

                string deleteReservationSql = $"DELETE FROM [jojosInventory].[dbo].[ManufacturingOrderMaterial] WHERE IdManufacturingOrder IN ({parameterString})";

                using (SqlCommand cmdUpdateOrderItems = NewCommandIn(updateOrderItemsSql, transaction))
                {
                    for (int i = 0; i < idValues.Length; i++)
                    {
                        cmdUpdateOrderItems.Parameters.AddWithValue("@id" + i, idValues[i]);
                    }
                    cmdUpdateOrderItems.ExecuteNonQuery();
                }


                using (SqlCommand cmdUpdateRawMaterial = NewCommandIn(updateRawMaterialSql, transaction))
                {
                    for (int i = 0; i < idValues.Length; i++)
                    {
                        cmdUpdateRawMaterial.Parameters.AddWithValue("@id" + i, idValues[i]);
                    }
                    cmdUpdateRawMaterial.ExecuteNonQuery();
                }

                // Las reservas ya se soltaron arriba; borrar las filas para no liberarlas dos veces.
                using (SqlCommand cmdDeleteReservation = NewCommandIn(deleteReservationSql, transaction))
                {
                    for (int i = 0; i < idValues.Length; i++)
                    {
                        cmdDeleteReservation.Parameters.AddWithValue("@id" + i, idValues[i]);
                    }
                    cmdDeleteReservation.ExecuteNonQuery();
                }

                // Elimina los registros relacionados en Order_ManufacturingOrder_Mapping
                using (SqlCommand cmdDeleteMapping = NewCommandIn(deleteManufacturingOrderSql, transaction))
                {
                    for (int i = 0; i < idValues.Length; i++)
                    {
                        cmdDeleteMapping.Parameters.AddWithValue("@id" + i, idValues[i]);
                    }
                    cmdDeleteMapping.ExecuteNonQuery();
                }

                // Elimina los registros de ManufacturingOrder
                using (SqlCommand cmdDeleteManufacturingOrder = NewCommandIn(deleteProductDefinitionSql, transaction))
                {
                    for (int i = 0; i < idValues.Length; i++)
                    {
                        cmdDeleteManufacturingOrder.Parameters.AddWithValue("@id" + i, idValues[i]);
                    }
                    cmdDeleteManufacturingOrder.ExecuteNonQuery();
                }

                // Confirmar la transacción
                if (transaction != null) { transaction.Commit(); }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
                // Rollback protegido: sin la guarda, si Rollback() lanza (conexión rota o
                // transacción ya abortada por el servidor) la excepción escapa del catch y llega
                // sin manejar a la UI, y bs nunca se devuelve.
                SafeRollback(transaction, bs);
            }
            finally
            {
                // Sin Dispose, una transacción que quede viva sobre la conexión compartida hace
                // fallar todas las llamadas posteriores de la aplicación.
                if (transaction != null) { transaction.Dispose(); }
            }

            return bs;
        }

        public Base ManufactureOrdersDelete(string list)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql = string.Format("UPDATE [jojosInventory].[dbo].[ManufacturingOrder] SET IsDeleted = 1 WHERE Id in {0}", list);
                using (SqlCommand cmd = NewCommand(sql))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }

            return bs;
        }

        public Base ManufactureOrdersSearch(string? topCount, string Category, string SKU, string CITY, string StatusM, string? Received, string? Finished)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                // topCount se valida como número antes de concatenarse: TOP no admite parámetro
                // en esta forma, así que es lo único que sigue interpolado.
                string topH = int.TryParse(topCount, out int n) && n > 0 ? "TOP " + n : "TOP 100";
                string received = String.IsNullOrEmpty(Received) ? "" : " AND Received >= @received";
                string finished = String.IsNullOrEmpty(Finished) ? "" : " AND Finished <= @finished";
                string dates = received + finished;

                string sql = string.Format(@"SELECT * FROM
(
SELECT {0}
ManufacturingOrder.Id AS MoID, Product.Id AS PrId, ManufacturingOrdersStatusType.Id AS StatusId,
Product.Name as Category, Product.Sku AS SKU, Product.City, ManufacturingOrder.Date AS Received, ManufacturingOrder.FinishDate AS Finished, 
ManufacturingOrdersStatusType.Status as StatusM, ManufacturingOrder.Quantity
FROM ManufacturingOrder
LEFT JOIN
ManufacturingOrdersStatusType
ON ManufacturingOrdersStatusType.Id = ManufacturingOrder.Status AND ManufacturingOrder.IsDeleted = 0 
LEFT JOIN
Product
ON Product.Id = ManufacturingOrder.IdProduct
ORDER BY MoID DESC
) AS CO
WHERE
ISNULL(Category,'') LIKE @category AND
ISNULL(SKU,'') LIKE @sku AND
ISNULL(CITY,'') LIKE @city AND
ISNULL(StatusM,'') LIKE @statusM {1}
ORDER BY MoID DESC", topH, dates);

                SqlCommand cmd = NewCommand(sql);
                cmd.Parameters.AddWithValue("@category", "%" + (Category ?? string.Empty) + "%");
                cmd.Parameters.AddWithValue("@sku", "%" + (SKU ?? string.Empty) + "%");
                cmd.Parameters.AddWithValue("@city", "%" + (CITY ?? string.Empty) + "%");
                cmd.Parameters.AddWithValue("@statusM", "%" + (StatusM ?? string.Empty) + "%");
                if (!String.IsNullOrEmpty(Received)) { cmd.Parameters.AddWithValue("@received", Received); }
                if (!String.IsNullOrEmpty(Finished)) { cmd.Parameters.AddWithValue("@finished", Finished); }
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    bs.objet = dataTable;
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }

        public Base ManufactureOrderCreate(string UserId, string ProductId, string Date, string StatusId, string Quantity)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";            
            try
            {
                string sql;
                sql = string.Format("INSERT INTO ManufacturingOrder VALUES ({0},{1},'{2}',{3}, NULL, {4}, 0);", UserId, ProductId, Date, StatusId, Quantity);
                // SCOPE_IDENTITY() devuelve el id insertado por ESTA conexión y ámbito.
                // MAX(Id) puede devolver la fila de otro usuario si inserta entre medias,
                // y ese id se usa después para escribir mapeos y reservas de materia prima.
                sql = sql + " SELECT CAST(SCOPE_IDENTITY() AS INT) as Id;";
                SqlCommand cmd = NewCommand(sql);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    int g = dataTable.Rows.Count;
                    bs.objet = dataTable;
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }

        public Base ManufactureOrderUpdate(string UserId, string Date, string? FinishDate, string StatusId, string Quantity, string MOrderId)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            if (FinishDate == null) { FinishDate = "[FinishDate] = NULL"; }else { FinishDate = "[FinishDate] = '" + FinishDate + "'"; }
            try
            {
                string sql;
                sql = string.Format("UPDATE [dbo].[ManufacturingOrder] SET [IdUser] = {1}, [Date] = '{2}', [Status] = {3}, {4}, [Quantity] = {5} WHERE Id = {0};", MOrderId, UserId, Date, StatusId, FinishDate, Quantity);
                SqlCommand cmd = NewCommand(sql);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    int g = dataTable.Rows.Count;
                    bs.objet = dataTable;
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }

        public Base ManufactureOrder_MappingClear(string ManufactureOrderId)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql;
                sql = string.Format("DELETE FROM Order_ManufacturingOrder_Mapping  WHERE IdManufacturingOrder = {0}", ManufactureOrderId);

                using (SqlCommand cmd = NewCommand(sql))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }

        public Base ManufactureOrder_MappingCreate(string IdOrder, string ManufactureOrderId, string ProductId)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql;
                sql = string.Format("INSERT INTO Order_ManufacturingOrder_Mapping VALUES({0}, {1}, {2})", IdOrder, ManufactureOrderId, ProductId);

                using (SqlCommand cmd = NewCommand(sql))
                {
                    cmd.ExecuteNonQuery();                    
                }                
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }

        // ============ Reserva de materia prima por orden de manufactura ============
        //
        // Lo reservado se registra en ManufacturingOrderMaterial en el momento de reservarlo, y
        // se libera exactamente eso. Antes, reserva y liberación se recalculaban por separado
        // desde el ProductDefinition vigente en cada momento, y PrintedProductsEdit borra y
        // reinserta esa definición entera: si la receta cambiaba entre crear y cerrar la orden,
        // un material quitado no se liberaba nunca y uno agregado se liberaba sin haberse
        // reservado, dejando AmountLocked negativo sin ningún error del usuario.
        //
        // La existencia de una fila en ManufacturingOrderMaterial ES el registro de una reserva
        // pendiente: al finalizar, cancelar o borrar la orden, la fila se elimina. Por eso las
        // liberaciones ya no necesitan filtrar por status.

        /// <summary>
        /// Reserva materia prima al crear la orden: sube AmountLocked y registra cuánto.
        /// Si la fila ya existe (una orden con líneas duplicadas del mismo producto) acumula,
        /// para que lo liberado siga coincidiendo con lo reservado.
        /// </summary>
        public Base ManufactureOrder_RawMaterialReserve(string MOrderId, string IdRaw, string Valor)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql = @"
UPDATE RawMaterial SET AmountLocked = AmountLocked + @Qty WHERE Id = @Raw;

IF EXISTS (SELECT 1 FROM ManufacturingOrderMaterial WHERE IdManufacturingOrder = @MO AND IdRawMaterial = @Raw)
    UPDATE ManufacturingOrderMaterial SET QtyReserved = QtyReserved + @Qty
    WHERE IdManufacturingOrder = @MO AND IdRawMaterial = @Raw;
ELSE
    INSERT INTO ManufacturingOrderMaterial (IdManufacturingOrder, IdRawMaterial, QtyReserved)
    VALUES (@MO, @Raw, @Qty);";

                using (SqlCommand cmd = NewCommand(sql))
                {
                    // Tipados como enteros: las columnas lo son, y pasarlos como texto obliga a
                    // SQL Server a convertir en cada comparación.
                    cmd.Parameters.Add("@MO", SqlDbType.Int).Value = int.Parse(MOrderId);
                    cmd.Parameters.Add("@Raw", SqlDbType.Int).Value = int.Parse(IdRaw);
                    cmd.Parameters.Add("@Qty", SqlDbType.Int).Value = int.Parse(Valor);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }

        /// <summary>
        /// Ajusta la materia prima al cambiar el status de la orden. Lo que se libera sale
        /// siempre del snapshot, no de un recálculo: ya no hace falta que el llamador pase la
        /// cantidad original, que además leía de un valor capturado al abrir el formulario.
        /// </summary>
        /// <param name="Valor">Cantidad requerida ahora (nueva cantidad x receta actual).</param>
        public Base ManufactureOrder_RawMaterialUpdate(string MOrderId, string IdRaw, string Valor, string action)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";

            // @old = lo efectivamente reservado por esta orden para este material.
            const string readSnapshot = @"
DECLARE @old INT = ISNULL((SELECT QtyReserved FROM ManufacturingOrderMaterial
                           WHERE IdManufacturingOrder = @MO AND IdRawMaterial = @Raw), 0);
";
            string sql;

            switch (action)
            {
                case "2"://Pending
                case "3"://Processing
                    // Sigue abierta: libera lo viejo, reserva lo nuevo y reescribe el snapshot.
                    sql = readSnapshot + @"
UPDATE RawMaterial SET AmountLocked = AmountLocked - @old + @Qty WHERE Id = @Raw;

IF EXISTS (SELECT 1 FROM ManufacturingOrderMaterial WHERE IdManufacturingOrder = @MO AND IdRawMaterial = @Raw)
    UPDATE ManufacturingOrderMaterial SET QtyReserved = @Qty
    WHERE IdManufacturingOrder = @MO AND IdRawMaterial = @Raw;
ELSE
    INSERT INTO ManufacturingOrderMaterial (IdManufacturingOrder, IdRawMaterial, QtyReserved)
    VALUES (@MO, @Raw, @Qty);";
                    break;

                case "4"://finished
                    // Se consume lo que realmente se fabricó (@Qty) y se libera lo que estaba
                    // reservado (@old). La reserva deja de existir.
                    sql = readSnapshot + @"
UPDATE RawMaterial SET CurrentAmount = CurrentAmount - @Qty, AmountLocked = AmountLocked - @old WHERE Id = @Raw;
DELETE FROM ManufacturingOrderMaterial WHERE IdManufacturingOrder = @MO AND IdRawMaterial = @Raw;";
                    break;

                case "6"://Canceled
                    // No se consume nada, solo se suelta la reserva.
                    sql = readSnapshot + @"
UPDATE RawMaterial SET AmountLocked = AmountLocked - @old WHERE Id = @Raw;
DELETE FROM ManufacturingOrderMaterial WHERE IdManufacturingOrder = @MO AND IdRawMaterial = @Raw;";
                    break;

                default:
                    // Un status no soportado dejaba sql vacío: ExecuteNonQuery lanzaba, el error se
                    // perdía, y la orden quedaba en ese status con la reserva sin ajustar.
                    bs.error = true;
                    bs.message = string.Format("Unsupported manufacturing order status '{0}'. Raw material was not adjusted.", action);
                    return bs;
            }

            try
            {
                using (SqlCommand cmd = NewCommand(sql))
                {
                    cmd.Parameters.Add("@MO", SqlDbType.Int).Value = int.Parse(MOrderId);
                    cmd.Parameters.Add("@Raw", SqlDbType.Int).Value = int.Parse(IdRaw);
                    cmd.Parameters.Add("@Qty", SqlDbType.Int).Value = int.Parse(Valor);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }
        public Base ManufactureOrder_OrderItemUpdate(string OrderId, string ProdcutId)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql;
                sql = string.Format("UPDATE OrderItems SET Status = 2 WHERE IdOrder = {0} AND IdProduct = {1};", OrderId, ProdcutId);
                using (SqlCommand cmd = NewCommand(sql))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }
        public Base ManufactureOrder_OrderItemUpdate(string OrderItemId, int UpdateTo)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql;
                sql = string.Format("UPDATE OrderItems SET Status = {1} WHERE Id = {0};", OrderItemId, UpdateTo);
                using (SqlCommand cmd = NewCommand(sql))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }
        public Base ManufactureCustomerOrderCalculator(string ProductId)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql = string.Format(@"SELECT 
Product.Id AS ProductId, RawMaterial.Id AS RawId,
Product.Name, Product.Sku, Product.City, Product.StockQuantity, 
RawMaterial.Sku AS RawSKU, RawMaterial.Name AS RawName, RawMaterial.CurrentAmount - RawMaterial.AmountLocked AS RawCurrentAmount, ProductDefinition.Quantity AS RawQty, 0 AS TotalRaw, 0 AS ToManufacture
FROM product
LEFT JOIN
ProductDefinition
ON ProductDefinition.IdProduct = Product.Id
LEFT JOIN
RawMaterial
ON RawMaterial.Id = ProductDefinition.IdRawMaterial
WHERE Product.Id = {0}
", ProductId);
                SqlCommand cmd = NewCommand(sql);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    int g = dataTable.Rows.Count;
                    bs.objet = dataTable;
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }

        public Base ManufactureCustomerOrderCalculator(string ProductId, string OrderID)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql = string.Format(@"SELECT 
[Order].Id AS OrderId, Product.Id AS ProductId, RawMaterial.Id AS RawId,
Product.Name, Product.Sku, Product.City, OrderItems.Quantity, Product.StockQuantity, (Product.StockQuantity - OrderItems.Quantity) AS Diffe,
RawMaterial.Sku AS RawSKU, RawMaterial.Name AS RawName, RawMaterial.CurrentAmount - RawMaterial.AmountLocked AS RawCurrentAmount, ProductDefinition.Quantity AS RawQty, ProductDefinition.Quantity * OrderItems.Quantity * 0 as TotalRaw, 0 AS ToManufacture
FROM product
INNER JOIN
[Order] 
ON Product.Id = {0} AND [Order].Id = {1}
LEFT JOIN
ProductDefinition
ON ProductDefinition.IdProduct = Product.Id
LEFT JOIN
RawMaterial
ON RawMaterial.Id = ProductDefinition.IdRawMaterial
LEFT JOIN
OrderItems
ON OrderItems.IdOrder = [Order].Id AND OrderItems.IdProduct = Product.Id
", ProductId, OrderID);
                SqlCommand cmd = NewCommand(sql);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    int g = dataTable.Rows.Count;
                    bs.objet = dataTable;
                }                
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }

        //********** Customer Orders Queries ***********************************************
        public Base CustomerOrdersEdit(string OrderId, string ExternalId, string Date, string StatusId, string Comments, string UserId, string lista, string CustomerId)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";

            SqlTransaction? transaction = null;
            try
            {
                // Todo el bloque tiene que ser atómico: el DELETE de abajo borra las líneas de la
                // orden para reinsertarlas, así que un fallo posterior (por ejemplo un apóstrofo
                // en Comments) las perdía definitivamente, y el descuento de stock podía haberse
                // aplicado a unos productos y a otros no.
                transaction = BeginLocalTransaction();

                string deleteQuery = "DELETE FROM OrderItems WHERE Status <> 3 AND IdOrder = " + OrderId + ";";
                using (SqlCommand cmd = NewCommandIn(deleteQuery, transaction))
                {
                    cmd.ExecuteNonQuery();
                }

                if (!string.IsNullOrEmpty(lista))
                {
                    string cleanList = lista.Replace(") ,(", ";");
                    cleanList = cleanList.Replace("(", "").Replace(")", "");
                    string[] orderItems = cleanList.Split(';');
                    foreach (string orderItem in orderItems)
                    {
                        string[] itemDetails = orderItem.Split(',');
                        string productId = itemDetails[1];
                        string quantity = itemDetails[2];
                        string status = itemDetails[3];


                        if (status != "3")
                        {
                            string insertQuery = string.Format("INSERT INTO OrderItems (IdOrder, IdProduct, Quantity, Status) VALUES ({0}, {1}, {2}, {3});", OrderId, productId, quantity, status);
                            using (SqlCommand cmdInsert = NewCommandIn(insertQuery, transaction))
                            {
                                cmdInsert.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            // Verificar si el OrderItem completado ya existe en la base de datos
                            string checkCompletedItemQuery = string.Format("SELECT COUNT(*) FROM OrderItems WHERE IdOrder = {0} AND IdProduct = {1} AND Status = 3;", OrderId, productId);
                            using (SqlCommand cmdCheckCompletedItem = NewCommandIn(checkCompletedItemQuery, transaction))
                            {
                                int existingCount = (int)cmdCheckCompletedItem.ExecuteScalar();
                                if (existingCount == 0)
                                {
                                    // Si no existe, entonces descontar del stock de Product y hacer el insert
                                    string updateProductQuery = string.Format("UPDATE Product SET StockQuantity = StockQuantity - {0} WHERE Id = {1};", quantity, productId);
                                    using (SqlCommand cmdUpdateProduct = NewCommandIn(updateProductQuery, transaction))
                                    {
                                        cmdUpdateProduct.ExecuteNonQuery();
                                    }

                                    string insertCompletedQuery = string.Format("INSERT INTO OrderItems (IdOrder, IdProduct, Quantity, Status) VALUES ({0}, {1}, {2}, 3);", OrderId, productId, quantity);
                                    using (SqlCommand cmdInsertCompleted = NewCommandIn(insertCompletedQuery, transaction))
                                    {
                                        cmdInsertCompleted.ExecuteNonQuery();
                                    }
                                }
                            }
                        }
                    }
                }

                // Actualizar la orden si es necesario
                if (!string.IsNullOrEmpty(ExternalId) || !string.IsNullOrEmpty(Date) || !string.IsNullOrEmpty(StatusId) || !string.IsNullOrEmpty(Comments) || !string.IsNullOrEmpty(UserId) || !string.IsNullOrEmpty(CustomerId))
                {
                    // ExternalId y Comments son texto libre: concatenados, un apóstrofo abortaba
                    // este UPDATE después de que las líneas de la orden ya se habían borrado y
                    // reinsertado, y de que el stock ya se había descontado.
                    string updateOrderQuery = "UPDATE [Order] SET ExternalId = @ExternalId, Date = @Date, Status = @Status, Comments = @Comments, IdUser = @IdUser, CustomerId = @CustomerId WHERE Id = @OrderId;";
                    using (SqlCommand cmdUpdateOrder = NewCommandIn(updateOrderQuery, transaction))
                    {
                        cmdUpdateOrder.Parameters.AddWithValue("@ExternalId", ExternalId ?? string.Empty);
                        cmdUpdateOrder.Parameters.AddWithValue("@Date", Date);
                        cmdUpdateOrder.Parameters.AddWithValue("@Status", StatusId);
                        cmdUpdateOrder.Parameters.AddWithValue("@Comments", Comments ?? string.Empty);
                        cmdUpdateOrder.Parameters.AddWithValue("@IdUser", UserId);
                        cmdUpdateOrder.Parameters.AddWithValue("@CustomerId", CustomerId);
                        cmdUpdateOrder.Parameters.AddWithValue("@OrderId", OrderId);
                        cmdUpdateOrder.ExecuteNonQuery();
                    }
                }

                if (transaction != null) { transaction.Commit(); }
                bs.message = "Operación exitosa";
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
                SafeRollback(transaction, bs);
            }
            finally
            {
                if (transaction != null) { transaction.Dispose(); }
            }

            return bs;
        }

        public Base CustomerOrderDefinition(int id)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql = string.Format(@"SELECT * FROM
(
	SELECT 
	Product.Id AS ProductId, OrderItems.Id AS OrderItemId, Product.Sku, 
    Product.Name AS Category, Product.City, OrderItems.Quantity AS Required, Product.StockQuantity AS OnHand, 
	OrderItems.Status AS StatusId, OrderItemsStatusType.Name, IsDeleted                                                
	FROM  
	Product LEFT JOIN OrderItems ON Product.Id = OrderItems.IdProduct AND 
    Product.IsDeleted = 0 AND OrderItems.IdOrder = {0} LEFT JOIN 
    OrderItemsStatusType ON OrderItemsStatusType.Id = OrderItems.Status 
) AS Co  WHERE IsDeleted = 0
ORDER BY StatusId DESC
", id);
                SqlCommand cmd = NewCommand(sql);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    int g = dataTable.Rows.Count;
                    bs.objet = dataTable;
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }
        public Base CustomerOrderId(int id)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql = string.Format("SELECT * FROM [jojosInventory].[dbo].[Order] WHERE IsDelete = 0 AND Id = " + id);
                SqlCommand cmd = NewCommand(sql);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    bs.objet = dataTable;
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }

        public Base CustomerOrderAdd(string CustomerId, string OrderNumber, string? ExternalId, string Date, string StatusId, string Comments, string UserId)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            //int insertedId = 0; // Variable para almacenar el ID insertado
            try
            {
                string sql;
                sql = string.Format("INSERT INTO [Order] VALUES ({0},'{1}','{2}',0,'{3}',{4},NULL,'{5}','{6}');", CustomerId, OrderNumber, ExternalId, Date, StatusId, Comments, UserId);
                // Ver nota en ManufactureOrderCreate: MAX(Id) es una lectura de identidad insegura.
                sql = sql + " SELECT CAST(SCOPE_IDENTITY() AS INT) as Id;";
                
                /*using (SqlCommand cmd = NewCommand(sql))
                {
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        insertedId = Convert.ToInt32(result);
                    }
                }*/
                //****************
                SqlCommand cmd = NewCommand(sql);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    int g = dataTable.Rows.Count;
                    bs.objet = dataTable;
                }
                //***********

                //bs.objet = insertedId;
                //bs.message = "Inserted ID: " + insertedId;
            }



            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }

        public Base CustomerOrdersDelete(string list)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql = string.Format("UPDATE [jojosInventory].[dbo].[Order] SET IsDelete = 1 WHERE Id in {0}", list);
                using (SqlCommand cmd = NewCommand(sql))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;                
            }
            return bs;
        }
        public Base CustomerOrdersSearch(string? topCount, string? email, string? date, string? status, string? Order, string? Source )
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string h;
                if (!String.IsNullOrEmpty(topCount)) { h = "TOP " + topCount; } else { h = "TOP 100";}
                string sql = string.Format(@"SELECT {0} [Order].Id, email, [Order].Id as OrderNumber, [Order].ExternalId, [Order].Date, [Order].FinishDate, OrderStatusType.Status, [Order].Comments, [Customers].Store + ' ' + [Customers].City AS CustName FROM Customers 
                                                INNER JOIN
                                                [Order] ON [Order].CustomerId = Customers.Id
                                                INNER JOIN
                                                OrderStatusType ON [Order].Status = OrderStatusType.Id
                                                WHERE [Order].IsDelete = 0 AND Customers.IsDelete = 0", h);

                // status, Order y Source se recibían como parámetros y se descartaban: la
                // pantalla de escritorio los filtraba en memoria sobre el resultado completo.
                // Al filtrar en servidor tienen que aplicarse aquí.
                if (!String.IsNullOrEmpty(email)) { sql += " AND email LIKE @email"; }
                if (!String.IsNullOrEmpty(date)) { sql += " AND CAST([Order].Date AS DATE) = @date"; }
                if (!String.IsNullOrEmpty(status)) { sql += " AND [Order].Status = @status"; }
                if (!String.IsNullOrEmpty(Order)) { sql += " AND CAST([Order].Id AS NVARCHAR(50)) LIKE @order"; }
                if (!String.IsNullOrEmpty(Source)) { sql += " AND [Order].ExternalId LIKE @source"; }

                sql = sql + " ORDER BY [Order].Id DESC";
                SqlCommand cmd = NewCommand(sql);
                if (!String.IsNullOrEmpty(email)) { cmd.Parameters.AddWithValue("@email", "%" + email + "%"); }
                if (!String.IsNullOrEmpty(date)) { cmd.Parameters.AddWithValue("@date", date); }
                if (!String.IsNullOrEmpty(status)) { cmd.Parameters.AddWithValue("@status", status); }
                if (!String.IsNullOrEmpty(Order)) { cmd.Parameters.AddWithValue("@order", "%" + Order + "%"); }
                if (!String.IsNullOrEmpty(Source)) { cmd.Parameters.AddWithValue("@source", "%" + Source + "%"); }
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    bs.objet = dataTable;
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }
        //********** Lost Printed Products Queries *****************************************
        public Base LostPrintedProductsAdd(string IdProduct, string LostQty, string IdUser, DateOnly dDate, string Comments)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {

                // Comments es texto libre: ver la nota en LostBaseMaterialAdd.
                string sql = "INSERT INTO [dbo].[LostProducts] ([IdProduct], [Quantity], [IdUser], [Date], [Comments]) VALUES (@IdProduct, @Qty, @IdUser, @Date, @Comments)";

                using (SqlCommand cmd = NewCommand(sql))
                {
                    cmd.Parameters.AddWithValue("@IdProduct", IdProduct);
                    cmd.Parameters.AddWithValue("@Qty", LostQty);
                    cmd.Parameters.AddWithValue("@IdUser", IdUser);
                    cmd.Parameters.AddWithValue("@Date", dDate.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@Comments", Comments ?? string.Empty);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
                //Console.WriteLine(ex.Message);
            }
            return bs;
        }
        public Base LostPrintedSearch(DateOnly FromDate, DateOnly ToDate)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {

                string sql = string.Format(@"SELECT LP.Id AS LostProductId, P.Name AS ProductName, U.UserName, LP.Quantity, LP.Date, LP.Comments FROM LostProducts LP JOIN Users U ON LP.IdUser = U.Id JOIN Product P ON LP.IdProduct = P.Id WHERE LP.Date BETWEEN '{0}' AND '{1}' ORDER BY Date;", FromDate, ToDate);

                SqlCommand cmd = NewCommand(sql);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    bs.objet = dataTable;
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }

        //********** Printed Products Queries **********************************************        
        public Base PrintedProductsIncreaseOrdecrease(int id, string value, string symbol)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql;
                sql = string.Format("UPDATE Product SET StockQuantity = StockQuantity {2} {1} WHERE Id ={0};", id, value, symbol);
                using (SqlCommand cmd = NewCommand(sql))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
                //Console.WriteLine(ex.Message);
            }
            return bs;
        }

        /// <param name="updateQty">
        /// Escribir StockQuantity en valor absoluto. Pasar false cuando el usuario no tocó la
        /// cantidad: este método se invoca en cada cambio de la lista de materiales, y reescribir
        /// el stock leído al abrir la pantalla revierte los movimientos ocurridos mientras tanto.
        /// </param>
        public Base PrintedProductsEdit(int id, string name, string sku, string shortDescription, string fullDescription, string qty, string city,string lista, bool updateQty = true)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            SqlTransaction? transaction = null;
            try
            {
                // Las tres sentencias tienen que ir juntas: concatenarlas en un batch NO es una
                // transacción, así que un fallo en el INSERT dejaba el UPDATE y el DELETE
                // aplicados, es decir el producto sin su lista de materiales.
                transaction = BeginLocalTransaction();

                string qtyClause = updateQty ? string.Format(", StockQuantity = {0}", qty) : string.Empty;
                string sql;
                sql = string.Format("UPDATE Product SET Name ='{0}', Sku='{1}', ShortDescription = '{2}', FullDescription = '{3}'{4}, City = '{5}'  WHERE Id ={6};",name,sku,shortDescription,fullDescription,qtyClause,city,id);

                string sql2;
                sql2 = " DELETE FROM ProductDefinition WHERE IdProduct = " + id + ";";
                string sql3 = String.Empty;
                if (lista.Length > 0) { sql3 = " INSERT INTO ProductDefinition VALUES " + lista + ";"; }

                sql = sql + sql2 + sql3;

                using (SqlCommand cmd = NewCommandIn(sql, transaction))
                {
                    cmd.ExecuteNonQuery();
                }

                if (transaction != null) { transaction.Commit(); }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
                SafeRollback(transaction, bs);
            }
            finally
            {
                if (transaction != null) { transaction.Dispose(); }
            }
            return bs;
        }

        public Base PrintedProductsAdd(string name, string sku, string? shortD, string description, string qty, string city)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            int insertedId = 0; // Variable para almacenar el ID insertado
            try
            {
                string sql;
                if (shortD == null)
                {
                    sql = string.Format("INSERT INTO [jojosInventory].[dbo].[Product] VALUES ('{0}','{1}',NULL,'{2}', {3}, NULL,'{4}', NULL, NULL, NULL, NULL, NULL,0); SELECT SCOPE_IDENTITY();", name, sku, description, qty, city);
                }
                else
                {
                    sql = string.Format("INSERT INTO [jojosInventory].[dbo].[Product] VALUES ('{0}','{1}','{2}','{3}', {4}, NULL,'{5}', NULL, NULL, NULL, NULL, NULL,0); SELECT SCOPE_IDENTITY();", name, sku, shortD, description, qty, city);
                }

                using (SqlCommand cmd = NewCommand(sql))
                {                    
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        insertedId = Convert.ToInt32(result);
                    }
                }
                bs.objet = insertedId;
                bs.message = "Inserted ID: " + insertedId;
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }
        public Base PrintedProductsDelete(string list)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql = string.Format("UPDATE [jojosInventory].[dbo].[Product] SET IsDeleted = 1 WHERE Id in {0}", list);
                using (SqlCommand cmd = NewCommand(sql))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
                //Console.WriteLine(ex.Message);
            }
            return bs;
        }
        public Base PrintedProductsDefinition(int id)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql = string.Format("SELECT RawSMaterial.Id as RawId, RawSMaterial.Name, RawSMaterial.Sku, COALESCE(ProductDefinition.Quantity, 0) AS Quantity, CASE WHEN ProductDefinition.Quantity > 0 THEN 'True' ELSE 'False' END as Required FROM (Select * FROM RawMaterial WHERE isDelete = 0) as RawsMaterial LEFT JOIN ProductDefinition ON RawSMaterial.Id = ProductDefinition.IdRawMaterial AND ProductDefinition.IdProduct = " + id);
                SqlCommand cmd = NewCommand(sql);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    bs.objet = dataTable;
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }
        public Base PrintedProductsId(int id)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql = string.Format("SELECT * FROM [jojosInventory].[dbo].[Product] WHERE IsDeleted = 0 AND Id = " + id);
                SqlCommand cmd = NewCommand(sql);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    bs.objet = dataTable;
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }

        public Base PrintedProductsSearch(string? category, string? city, string? SKU, string? description)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                // Parametrizado: la web filtra en servidor con lo que teclea el usuario.
                string sql = "SELECT [Id],[Name],[Sku],[City],[StockQuantity],[FullDescription] FROM [jojosInventory].[dbo].[Product] WHERE IsDeleted = 0";
                if (!String.IsNullOrEmpty(category)) { sql += " AND Name LIKE @category"; }
                if (!String.IsNullOrEmpty(SKU)) { sql += " AND Sku LIKE @sku"; }
                if (!String.IsNullOrEmpty(city)) { sql += " AND City LIKE @city"; }
                if (!String.IsNullOrEmpty(description)) { sql += " AND FullDescription LIKE @description"; }
                sql += " ORDER BY Name, Sku, City";

                SqlCommand cmd = NewCommand(sql);
                if (!String.IsNullOrEmpty(category)) { cmd.Parameters.AddWithValue("@category", "%" + category + "%"); }
                if (!String.IsNullOrEmpty(SKU)) { cmd.Parameters.AddWithValue("@sku", "%" + SKU + "%"); }
                if (!String.IsNullOrEmpty(city)) { cmd.Parameters.AddWithValue("@city", "%" + city + "%"); }
                if (!String.IsNullOrEmpty(description)) { cmd.Parameters.AddWithValue("@description", "%" + description + "%"); }
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    bs.objet = dataTable;
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }
        //********** Base material Queries **********************************************

        /// <summary>
        /// Aplica un delta relativo a RawMaterial.CurrentAmount. Equivalente para materia prima
        /// de PrintedProductsIncreaseOrdecrease. Usar esto en vez de BaseMaterialEdit para
        /// mover stock: la aritmética la resuelve SQL, así que no se pisan cambios concurrentes.
        /// </summary>
        public Base BaseMaterialIncreaseOrdecrease(int id, string value, string symbol)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql = string.Format("UPDATE RawMaterial SET CurrentAmount = CurrentAmount {2} {1} WHERE Id = {0};", id, value, symbol);
                using (SqlCommand cmd = NewCommand(sql))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }

        /// <param name="updateQty">
        /// Escribir CurrentAmount en valor absoluto. Pasar false cuando el usuario no tocó la
        /// cantidad: si no, guardar cualquier otro campo revierte los movimientos de stock
        /// ocurridos desde que se abrió el formulario. Para mover stock usar
        /// BaseMaterialIncreaseOrdecrease, que aplica el delta en SQL.
        /// </param>
        public Base BaseMaterialEdit(int Id, string name, string sku, DateOnly? dueDate, string qty, bool updateQty = true)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string qtyClause = updateQty ? string.Format(", CurrentAmount = {0}", qty) : string.Empty;
                string sql;
                if (dueDate == null)
                {
                    sql = string.Format("UPDATE [jojosInventory].[dbo].[RawMaterial] SET Name = '{0}', Sku = '{1}', DueDate = null{2} WHERE Id = {3}", name, sku, qtyClause, Id);
                }
                else
                {
                    sql = string.Format("UPDATE [jojosInventory].[dbo].[RawMaterial] SET Name = '{0}', Sku = '{1}', DueDate = '{2}'{3} WHERE Id = {4}", name, sku, dueDate.Value, qtyClause, Id);
                }

                using (SqlCommand cmd = NewCommand(sql))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
                //Console.WriteLine(ex.Message);
            }
            return bs;
        }
        public Base BaseMaterialAdd(string name, string sku, DateOnly? dueDate, string qty)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql;
                if (dueDate == null)
                {
                    sql = string.Format("INSERT INTO [jojosInventory].[dbo].[RawMaterial] VALUES ('{0}','{1}',null,{2},0,0)", name, sku, qty);
                }else
                {
                    sql = string.Format("INSERT INTO [jojosInventory].[dbo].[RawMaterial] VALUES ('{0}','{1}','{2}',{3},0,0)", name, sku, dueDate.Value, qty);
                }
                
                using (SqlCommand cmd = NewCommand(sql))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
                //Console.WriteLine(ex.Message);
            }
            return bs;
        }
        public Base BaseMaterialDelete(string list)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql = string.Format("UPDATE [jojosInventory].[dbo].[RawMaterial] SET IsDelete = 1 WHERE Id in {0}",list);
                using (SqlCommand cmd = NewCommand(sql))
                {
                    cmd.ExecuteNonQuery();
                }                
            }
            catch (Exception ex)
            {
                bs.error = true; 
                bs.message=ex.Message;
                //Console.WriteLine(ex.Message);
            }
            return bs;
        }
        public Base BaseMaterialSearch(string? category, DateOnly? Duedate, string? SKU)
        {
            Base bs = new Base();            
            bs.error = false;
            bs.message = "";
            try
            {
                // Parametrizado: la web filtra en servidor con lo que teclea el usuario.
                // El filtro por fecha además se comparaba contra DueDate completo, que es
                // datetime2, así que un material con hora distinta de medianoche no aparecía.
                string sql = "SELECT Id, Name, Sku, DueDate, CurrentAmount, AmountLocked, (CurrentAmount - AmountLocked) AS QtyAvailable  FROM [jojosInventory].[dbo].[RawMaterial] WHERE IsDelete = 0";
                if (!String.IsNullOrEmpty(category)) { sql += " AND Name LIKE @category"; }
                if (Duedate != null) { sql += " AND CAST(DueDate AS DATE) = @dueDate"; }
                if (!String.IsNullOrEmpty(SKU)) { sql += " AND Sku LIKE @sku"; }
                sql += " ORDER BY Name, Sku";

                SqlCommand cmd = NewCommand(sql);
                if (!String.IsNullOrEmpty(category)) { cmd.Parameters.AddWithValue("@category", "%" + category + "%"); }
                if (Duedate != null) { cmd.Parameters.AddWithValue("@dueDate", Duedate.Value.ToString("yyyy-MM-dd")); }
                if (!String.IsNullOrEmpty(SKU)) { cmd.Parameters.AddWithValue("@sku", "%" + SKU + "%"); }
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    bs.objet = dataTable;
                }               
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
                //Console.WriteLine(ex.Message);
            }
            return bs;

        }
        //********** Customers Queries **********************************************
        public Base CustomerById(string id)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql = string.Format(@"SELECT *  FROM [jojosInventory].[dbo].[Customers] WHERE Id = {0}", id);

                SqlCommand cmd = NewCommand(sql);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    bs.objet = dataTable;
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;

        }

        public Base CustomerSearch(string store, string email, string city)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                // Parametrizado: la web filtra en servidor, así que estos valores llegan
                // directamente de lo que teclea el usuario.
                // IsDelete se sigue trayendo aunque el filtro ya lo fija: la grilla de escritorio
                // hace dgv.Columns["IsDelete"].Visible = false y reventaría sin esa columna.
                string sql = "SELECT Id, store, Email, IsDelete, City FROM [jojosInventory].[dbo].[Customers] WHERE IsDelete = 0";
                if (!String.IsNullOrEmpty(store)) { sql += " AND store LIKE @store"; }
                if (!String.IsNullOrEmpty(email)) { sql += " AND Email LIKE @email"; }
                if (!String.IsNullOrEmpty(city)) { sql += " AND City LIKE @city"; }
                sql += " ORDER BY store";

                SqlCommand cmd = NewCommand(sql);
                if (!String.IsNullOrEmpty(store)) { cmd.Parameters.AddWithValue("@store", "%" + store + "%"); }
                if (!String.IsNullOrEmpty(email)) { cmd.Parameters.AddWithValue("@email", "%" + email + "%"); }
                if (!String.IsNullOrEmpty(city)) { cmd.Parameters.AddWithValue("@city", "%" + city + "%"); }
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    bs.objet = dataTable;
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
                //Console.WriteLine(ex.Message);
            }
            return bs;

        }

        public Base CustomerDelete(string list)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql = string.Format("UPDATE [jojosInventory].[dbo].[Customers] SET IsDelete = 1 WHERE Id in {0}", list);
                using (SqlCommand cmd = NewCommand(sql))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }
        public bool CustomerEdit(string store, string Email, string id, string city)
        {
            try
            {
                string sql = string.Format("UPDATE [jojosInventory].[dbo].[Customers] SET store ='{0}', Email = '{1}', City = '{3}' WHERE id = {2};", store, Email, id, city);
                using (SqlCommand cmd = NewCommand(sql))
                {
                    cmd.ExecuteNonQuery();
                }                
                return true;

            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
            return false;

        }

        public Base CustomerAdd(string store, string email, string city)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "Ok";

            // BeginTransaction dentro del try: si la conexión está cerrada o ya tiene una
            // transacción pendiente, lanza, y fuera del try esa excepción escapaba sin manejo.
            SqlTransaction? transaction = null;
            try
            {
                transaction = BeginLocalTransaction();

                string sqlUser = "INSERT INTO [dbo].[Customers] ([store],[Email], [IsDelete], [City]) VALUES (@store, @Email, 0, @City);";
                using (SqlCommand cmdUser = NewCommandIn(sqlUser, transaction))
                {
                    cmdUser.Parameters.AddWithValue("@store", store);
                    cmdUser.Parameters.AddWithValue("@Email", email);
                    cmdUser.Parameters.AddWithValue("@City", city);
                    cmdUser.ExecuteNonQuery();
                }

                if (transaction != null) { transaction.Commit(); }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
                SafeRollback(transaction, bs);
            }
            finally
            {
                if (transaction != null) { transaction.Dispose(); }
            }
            return bs;
        }

        //********** Users Queries **********************************************
        public Base UserById(string id)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql = string.Format(@"SELECT * FROM (
SELECT Users.Id AS UserId, Users.UserName, Users.Email, Users.IsActive, Roles.Id AS RoleId, Roles.RoleName FROM Users
INNER JOIN 
User_Role_Mapping ON Users.Id = User_Role_Mapping.IdUser
INNER JOIN
Roles ON Roles.Id = User_Role_Mapping.IdRole) AS CO WHERE UserId = {0}
",id);

                SqlCommand cmd = NewCommand(sql);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    bs.objet = dataTable;
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;                
            }
            return bs;

        }

        public Base UsersSearch(string username, string email)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                // Ya no se traen [Password] ni [code]. Se seleccionaban para el listado de
                // administración y la grilla se limitaba a ocultarlos, así que el hash de cada
                // usuario y su código de recuperación vivo viajaban a memoria de cliente sin
                // que nadie los necesitara. Las columnas siguen en su orden original para no
                // mover los índices que lee la UI de escritorio.
                string sql = "SELECT [Id],[UserName],[Email],[IsActive],[IsDelete],[ResetPasswordRequired] FROM [jojosInventory].[dbo].[Users] WHERE IsDelete = 0";
                if (!String.IsNullOrEmpty(username)) { sql += " AND UserName LIKE @username"; }
                if (!String.IsNullOrEmpty(email)) { sql += " AND Email LIKE @email"; }
                sql += " ORDER BY UserName";

                SqlCommand cmd = NewCommand(sql);
                if (!String.IsNullOrEmpty(username)) { cmd.Parameters.AddWithValue("@username", "%" + username + "%"); }
                if (!String.IsNullOrEmpty(email)) { cmd.Parameters.AddWithValue("@email", "%" + email + "%"); }
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    bs.objet = dataTable;
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
                //Console.WriteLine(ex.Message);
            }
            return bs;

        }

        public Base UsersDelete(string list)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql = string.Format("UPDATE [jojosInventory].[dbo].[Users] SET IsDelete = 1 WHERE Id in {0}", list);
                using (SqlCommand cmd = NewCommand(sql))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;                
            }
            return bs;
        }
        public bool UserEdit(string UserName, string Email, string IsActive, string RoleId, string id)
        {
            try
            {
                string sql = string.Format("UPDATE [jojosInventory].[dbo].[Users] SET UserName ='{0}', Email = '{1}', IsActive = {2} WHERE id = {3};", UserName, Email, IsActive, id);
                string sql2 = string.Format(" UPDATE User_Role_Mapping SET IdRole = {0} WHERE IdUser = {1};", RoleId, id);
                sql = sql + sql2;                
                using (SqlCommand cmd = NewCommand(sql))
                {
                    cmd.ExecuteNonQuery();
                }
                return true;

            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
            return false;

        }

        public Base UserAdd(string userName, string password, string email, bool isActive, string roleId)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "Ok";

            // BeginTransaction dentro del try: ver la nota en CustomerAdd.
            SqlTransaction? transaction = null;
            try
            {
                transaction = BeginLocalTransaction();

                // SCOPE_IDENTITY() tiene que leerse en el MISMO batch que el INSERT: es por
                // ámbito, y un SqlCommand aparte es otro ámbito (devolvería NULL). Antes esto
                // usaba MAX(Id), que bajo concurrencia puede devolver el usuario de otra sesión.
                string sqlUser = "INSERT INTO [dbo].[Users] ([UserName],[Password],[Email],[IsActive],[IsDelete],[ResetPasswordRequired],[code]) VALUES (@UserName, @Password, @Email, @IsActive, 0, 0, ''); SELECT CAST(SCOPE_IDENTITY() AS INT);";
                int newUserId;
                using (SqlCommand cmdUser = NewCommandIn(sqlUser, transaction))
                {
                    cmdUser.Parameters.AddWithValue("@UserName", userName);
                    cmdUser.Parameters.AddWithValue("@Password", password);
                    cmdUser.Parameters.AddWithValue("@Email", email);
                    cmdUser.Parameters.AddWithValue("@IsActive", isActive ? 1 : 0);
                    newUserId = Convert.ToInt32(cmdUser.ExecuteScalar());
                }

                string sqlRoleMapping = "INSERT INTO [dbo].[User_Role_Mapping] ([IdUser],[IdRole]) VALUES (@NewUserID, @RoleId);";
                using (SqlCommand cmdRoleMapping = NewCommandIn(sqlRoleMapping, transaction))
                {
                    cmdRoleMapping.Parameters.AddWithValue("@NewUserID", newUserId);
                    cmdRoleMapping.Parameters.AddWithValue("@RoleId", roleId);
                    cmdRoleMapping.ExecuteNonQuery();
                }

                if (transaction != null) { transaction.Commit(); }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message =ex.Message;
                SafeRollback(transaction, bs);
            }
            finally
            {
                if (transaction != null) { transaction.Dispose(); }
            }
            return bs;
        }
        //********** Categories and cities Queries **********************************************
        public Base CityAdd(string city)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql = string.Format("INSERT INTO [jojosInventory].[dbo].[Cities] VALUES('{0}')", city);
                using (SqlCommand cmd = NewCommand(sql))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }
        public Base CityDelete(string list)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql = string.Format("DELETE FROM [jojosInventory].[dbo].[Cities] WHERE Id in {0}", list);
                using (SqlCommand cmd = NewCommand(sql))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }

        public Base CitySearch(string city)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                // El WHERE 1=1 no es cosmético: antes esto era "SELECT ... FROM Cities" y le
                // concatenaba " AND name like ...", así que cualquier filtro generaba SQL
                // inválido. No se notaba porque la pantalla de escritorio siempre llama con
                // cadena vacía y filtra en memoria.
                string sql = "SELECT [Id],[Name] FROM [jojosInventory].[dbo].[Cities] WHERE 1=1";
                if (!String.IsNullOrEmpty(city)) { sql += " AND Name LIKE @city"; }
                sql += " ORDER BY Name";

                SqlCommand cmd = NewCommand(sql);
                if (!String.IsNullOrEmpty(city)) { cmd.Parameters.AddWithValue("@city", "%" + city + "%"); }
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    bs.objet = dataTable;
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }

        public Base CategoryAdd(string category,string sku)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql = string.Format("INSERT INTO [jojosInventory].[dbo].[RawCategories] VALUES('{0}','{1}')", category,sku);
                using (SqlCommand cmd = NewCommand(sql))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }
        public Base CategoryDelete(string list)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql = string.Format("DELETE FROM [jojosInventory].[dbo].[RawCategories] WHERE Id in {0}", list);
                using (SqlCommand cmd = NewCommand(sql))
                {
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }

        public Base CategorySearch(string category, string sku)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                // Ver la nota en CitySearch: faltaba el WHERE, así que filtrar rompía la consulta.
                string sql = "SELECT [Id],[category],[sku] FROM [jojosInventory].[dbo].[RawCategories] WHERE 1=1";
                if (!String.IsNullOrEmpty(category)) { sql += " AND category LIKE @category"; }
                if (!String.IsNullOrEmpty(sku)) { sql += " AND sku LIKE @sku"; }
                sql += " ORDER BY category, sku";

                SqlCommand cmd = NewCommand(sql);
                if (!String.IsNullOrEmpty(category)) { cmd.Parameters.AddWithValue("@category", "%" + category + "%"); }
                if (!String.IsNullOrEmpty(sku)) { cmd.Parameters.AddWithValue("@sku", "%" + sku + "%"); }
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    DataTable dataTable = new DataTable();
                    dataTable.Load(reader);
                    bs.objet = dataTable;
                }
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;                
            }
            return bs;

        }


        //********** Login Queries **********************************************
        public bool SetUserNameEmail(string UserName, string Email, string id)
        {
            try
            {                
                string sql = string.Format("UPDATE [jojosInventory].[dbo].[Users] SET UserName ='{0}', Email = '{1}' WHERE id = {2}", UserName, Email, id);
                using (SqlCommand cmd = NewCommand(sql))
                {
                    cmd.ExecuteNonQuery();
                }
                return true;

            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
            return false;

        }

        public bool SetNewPassword(string id, string password)
        {           
            try
            {
                password = UtilityClass.CreateMD5(password);
                string sql = string.Format("UPDATE [jojosInventory].[dbo].[Users] SET Password ='{0}', ResetPasswordRequired = 0 WHERE id = {1}", password, id);
                using (SqlCommand cmd = NewCommand(sql))
                {
                    cmd.ExecuteNonQuery();
                }
                return true;

            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
            return false;

        }

        public string CheckReset(string email, string code)
        {
            string id = "0";
            string query = string.Format("SELECT *  FROM [jojosInventory].[dbo].[Users] WHERE IsActive = 1 AND IsDelete = 0 AND email = '{0}' AND code = '{1}'", email, code);
            SqlCommand command = NewCommand(query);

            try
            {
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {                        
                        return reader[0].ToString();
                    }
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
            return id;
        }
        
        public bool ForgotPassword(string email, string code)
        {
            string id = "0"; 
            string query = string.Format("SELECT id FROM [jojosInventory].[dbo].[Users] WHERE IsActive = 1 AND IsDelete = 0 AND email = '{0}'", email);
            SqlCommand command = NewCommand(query);
            
            try
            {
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        id = reader[0].ToString();
                        break;
                    }
                    if (id == "0") return false;
                }
                string sql = string.Format("UPDATE [jojosInventory].[dbo].[Users] SET code ='{0}', ResetPasswordRequired = 1 WHERE id = {1}",code,id);
                using (SqlCommand cmd = NewCommand(sql))
                {
                    cmd.ExecuteNonQuery();
                }
                return true;

            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
            return false;

        }

        /// <summary>
        /// Valida credenciales y devuelve la identidad, o null si no son válidas.
        /// No guarda sesión en ningún lado: eso lo decide quien llama.
        /// </summary>
        public AuthenticatedUser? Login(string user, string password)
        {
            password = UtilityClass.CreateMD5(password);
            //string query = string.Format("SELECT *  FROM [jojosInventory].[dbo].[Users] WHERE IsActive = 1 AND IsDelete = 0 AND UserName = '{0}' AND Password = '{1}'",user,password);

            string query = string.Format(@"SELECT
    Users.*,
    (
        SELECT DISTINCT STRING_AGG(Code, ',') AS ACL
        FROM ACL
        WHERE Id IN
        (
            SELECT IdACL
            FROM Roles_ACL_Mapping
            WHERE IdRole IN
            (
                SELECT Id
                FROM ROLES
                WHERE Id IN
                (
                    SELECT IdRole
                    FROM User_Role_Mapping
                    WHERE IdUser = Users.Id
                )
                AND IsActive = 1
                AND IsDelete = 0
            )
        )
    ) AS UserACL
FROM
    [jojosInventory].[dbo].[Users]
WHERE
    IsActive = 1
    AND IsDelete = 0
    AND UserName = @UserName
    AND Password = @Password;");
            // El usuario iba interpolado en el WHERE. Era la única puerta de autenticación de
            // la app, así que la inyección permitía entrar como cualquiera. Parametrizado no
            // cambia el esquema de contraseñas: se sigue comparando el MD5 de siempre.
            SqlCommand command = NewCommand(query);
            command.Parameters.Add("@UserName", SqlDbType.NVarChar, 100).Value = user ?? string.Empty;
            command.Parameters.Add("@Password", SqlDbType.NVarChar, 200).Value = password;
            try
            {
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        // Se devuelve la identidad; ya no se escribe BcLogin desde aquí.
                        return new AuthenticatedUser
                        {
                            Id = reader[0].ToString() ?? string.Empty,
                            Username = reader[1].ToString() ?? string.Empty,
                            Email = reader[3].ToString() ?? string.Empty,
                            ACLs = reader[8] == DBNull.Value ? string.Empty : reader[8].ToString() ?? string.Empty,
                        };
                    }
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
            return null;

        }
        //************************** Instance & connections *******************************************
        /// <summary>
        /// Para el escritorio, que crea la instancia vacía y llama a CreateConnection una vez
        /// que descargó y descifró la cadena. Ver Login.Login_Load.
        /// </summary>
        public DbSingleton()
        {
        }

        /// <summary>
        /// Para la web: cada instancia abre su propia conexión, así que puede registrarse
        /// como servicio *scoped* y no se comparte entre peticiones concurrentes.
        /// </summary>
        public DbSingleton(string connectionString)
        {
            CreateConnection(connectionString);
        }

        /// <summary>
        /// Instancia de proceso, para la app de escritorio. La web NO debe usar esto: registra
        /// DbSingleton en el contenedor y recibe una instancia por petición.
        /// </summary>
        public static DbSingleton Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new DbSingleton();
                }
                return instance;
            }
        }

        // ===================== Unidad de trabajo =====================
        // Los flujos de manufactura y de órdenes se orquestan desde la UI: un foreach sobre las
        // filas de un grid llamando un método por fila. Cada llamada era su propia transacción
        // implícita, así que un fallo a mitad dejaba las filas anteriores aplicadas y las
        // siguientes no — exactamente la forma que descuadra AmountLocked entre los materiales
        // de un mismo producto. BeginWork/CommitWork permiten envolver la secuencia entera sin
        // mover toda la orquestación a esta clase.
        //
        // La app es WinForms de un solo hilo sobre una conexión compartida, así que una única
        // transacción ambiental por vez es suficiente. No es reentrante a propósito: anidar
        // indica un error de uso y se reporta como tal.

        private SqlTransaction? ambientTransaction;

        /// <summary>Abre una unidad de trabajo. Todo comando posterior se enlista en ella.</summary>
        public Base BeginWork()
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                if (ambientTransaction != null)
                {
                    bs.error = true;
                    bs.message = "A unit of work is already open.";
                    return bs;
                }
                ambientTransaction = connection.BeginTransaction();
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
            }
            return bs;
        }

        /// <summary>Confirma la unidad de trabajo abierta.</summary>
        public Base CommitWork()
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                if (ambientTransaction == null)
                {
                    bs.error = true;
                    bs.message = "There is no open unit of work to commit.";
                    return bs;
                }
                ambientTransaction.Commit();
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
                SafeRollback(ambientTransaction, bs);
            }
            finally
            {
                if (ambientTransaction != null) { ambientTransaction.Dispose(); }
                ambientTransaction = null;
            }
            return bs;
        }

        /// <summary>
        /// Revierte la unidad de trabajo abierta, si hay alguna. Seguro de llamar siempre, por
        /// ejemplo desde un finally, aunque ya se haya hecho commit.
        /// </summary>
        public void RollbackWork()
        {
            if (ambientTransaction == null) { return; }
            Base discard = new Base();
            SafeRollback(ambientTransaction, discard);
            ambientTransaction.Dispose();
            ambientTransaction = null;
        }

        /// <summary>
        /// Crea un comando enlistado en la unidad de trabajo si hay una abierta. Todos los
        /// métodos de esta clase deben usar esto en vez de construir el SqlCommand a mano: un
        /// comando sin enlistar falla si la conexión tiene una transacción pendiente.
        /// </summary>
        private SqlCommand NewCommand(string sql)
        {
            return new SqlCommand(sql, connection, ambientTransaction);
        }

        /// <summary>
        /// Transacción local para métodos que ya eran atómicos por su cuenta. Si hay una unidad
        /// de trabajo abierta devuelve null y el método se acopla a ella, para no anidar.
        /// </summary>
        private SqlTransaction? BeginLocalTransaction()
        {
            return ambientTransaction == null ? connection.BeginTransaction() : null;
        }

        /// <summary>
        /// Comando para métodos con transacción local: usa la local si la hay, y si no la
        /// ambiental (el caso en que el método corre dentro de una unidad de trabajo mayor).
        /// </summary>
        private SqlCommand NewCommandIn(string sql, SqlTransaction? local)
        {
            return new SqlCommand(sql, connection, local ?? ambientTransaction);
        }

        /// <summary>
        /// Revierte una transacción sin dejar escapar una segunda excepción. Rollback() puede
        /// lanzar (conexión rota, transacción ya abortada por el servidor); si eso ocurre dentro
        /// de un catch, la excepción escapa del método y llega sin manejar a la UI. Y como la
        /// conexión es un singleton compartido, una transacción que quede abierta hace fallar
        /// todas las llamadas posteriores de la aplicación.
        /// </summary>
        private static void SafeRollback(SqlTransaction? transaction, Base bs)
        {
            if (transaction == null) { return; }
            try
            {
                transaction.Rollback();
            }
            catch (Exception rollbackEx)
            {
                bs.message += " | Rollback failed: " + rollbackEx.Message;
            }
        }

        public void CreateConnection(string connectionString)
        {
            connectionStringLocal = connectionString;
            connection = new SqlConnection(connectionStringLocal);
            try
            {
                connection.Open();
            }
            catch (SqlException e)
            {
                Console.WriteLine("Error al conectarse a la base de datos: " + e.Message);
            }            
        }

        public void CloseConnection()
        {       
            if (connection != null) 
            {
                try
                {            
                    if (connection.State.Equals(System.Data.ConnectionState.Open))connection.Close();
                }
                catch (SqlException e)
                {
                    Console.WriteLine("Error al conectarse a la base de datos: " + e.Message);
                }
            }
        }

    }
}
