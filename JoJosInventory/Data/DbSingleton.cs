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
                SqlCommand cmd = new SqlCommand(sql, connection);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        resultListCategories.Add(reader.GetString(1));
                        //resultListSku.Add(reader.GetString(2));
                    }
                    
                }

                sql = string.Format("SELECT * FROM[jojosInventory].[dbo].[RawMaterial]");
                cmd = new SqlCommand(sql, connection);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        //resultListCategories.Add(reader.GetString(1));
                        resultListSku.Add(reader.GetString(2));
                    }

                }


                sql = string.Format("SELECT *  FROM [jojosInventory].[dbo].[Cities]");
                cmd = new SqlCommand(sql, connection);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        resultListCities.Add(reader.GetString(1));                        
                    }
                }                

                sql = string.Format("SELECT * FROM[jojosInventory].[dbo].[OrderStatusType] WHERE IsDelete = 0");
                cmd = new SqlCommand(sql, connection);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        resultDictionaryOrderStatusType.Add((int)reader.GetInt64(0), reader.GetString(1));
                    }
                }

                sql = string.Format("SELECT [Id],[Store],[City] FROM [jojosInventory].[dbo].[Customers] WHERE IsDelete = 0 ORDER BY Store");
                cmd = new SqlCommand(sql, connection);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        resultDictionaryCustomers.Add((int)reader.GetInt64(0), reader.GetString(1) + " " + reader.GetString(2));
                    }
                }

                sql = string.Format("SELECT TOP 1500 Id, CAST(Id AS NVARCHAR(MAX)) AS Idi FROM [Order] WHERE IsDelete = 0 AND CustomerId IN (SELECT Id FROM Customers WHERE IsDelete =0) ORDER BY ID DESC");
                cmd = new SqlCommand(sql, connection);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        resultDictionaryOrders.Add((int)reader.GetInt64(0), reader.GetString(1));
                    }
                }

                sql = string.Format("SELECT[Id],[Name] FROM[jojosInventory].[dbo].[OrderItemsStatusType]");
                cmd = new SqlCommand(sql, connection);
                resultDictionaryOrdersItemsStatus.Add(-1, "Select");
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        resultDictionaryOrdersItemsStatus.Add((int)reader.GetInt64(0), reader.GetString(1));
                    }
                }

                sql = string.Format("SELECT Id, Status FROM ManufacturingOrdersStatusType");
                cmd = new SqlCommand(sql, connection);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        resultDictionaryManufacturingOrdersStatusType.Add((int)reader.GetInt64(0), reader.GetString(1));
                    }
                }

                sql = string.Format("SELECT [Id],[RoleName] FROM [jojosInventory].[dbo].[Roles] WHERE IsActive = 1 AND IsDelete = 0");
                cmd = new SqlCommand(sql, connection);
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
                SqlCommand cmd = new SqlCommand(sql, connection);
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
                SqlCommand cmd = new SqlCommand(sql, connection);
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
                SqlCommand cmd = new SqlCommand(sql, connection);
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
                SqlCommand cmd = new SqlCommand(sql, connection);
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
                SqlCommand cmd = new SqlCommand(sql, connection);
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
                
                string sql = string.Format("INSERT INTO [dbo].[LostRawMaterial] ([IdRawMaterial], [Quantity], [IdUser], [Date], [Comments]) VALUES ({0} ,{1} ,{2} ,'{3}', '{4}')", IdRaw, LostQty, IdUser, dDate, Comments);

                using (SqlCommand cmd = new SqlCommand(sql, connection))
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
        public Base LostBaseMaterialSearch(DateOnly FromDate, DateOnly ToDate)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {

                string sql = string.Format(@"SELECT LR.Id,RM.Name AS RawMaterialName,U.UserName,LR.Quantity,LR.Date,LR.Comments FROM LostRawMaterial LR JOIN RawMaterial RM ON LR.IdRawMaterial = RM.Id JOIN Users U ON LR.IdUser = U.Id WHERE LR.Date BETWEEN '{0}' AND '{1}' ORDER BY Date;", FromDate,ToDate);

                SqlCommand cmd = new SqlCommand(sql, connection);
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

                SqlCommand cmd = new SqlCommand(sql, connection);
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

                SqlCommand cmd = new SqlCommand(sql, connection);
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

                SqlCommand cmd = new SqlCommand(sql, connection);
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
            SqlTransaction transaction = null; // Para una transacción en caso de que sea necesario

            try
            {
                // Comienza una transacción para garantizar la integridad de los datos                
                transaction = connection.BeginTransaction();

                // Dividir la cadena en una lista de valores
                string[] idValues = list.Trim('(', ')').Split(',');                

                // Construir la cadena de parámetros para SQL
                string parameterString = string.Join(",", idValues.Select((s, i) => "@id" + i));

                string updateOrderItemsSql = $"UPDATE OrderItems SET Status = 1 FROM OrderItems INNER JOIN ( SELECT omo.IdProduct, omo.IdOrder FROM ManufacturingOrder mo INNER JOIN Order_ManufacturingOrder_Mapping omo ON mo.Id = omo.IdManufacturingOrder WHERE mo.Id IN ({parameterString})) AS Subquery ON OrderItems.IdOrder = Subquery.IdOrder AND OrderItems.IdProduct = Subquery.IdProduct;";
                string deleteManufacturingOrderSql = $"DELETE FROM [jojosInventory].[dbo].[Order_ManufacturingOrder_Mapping] WHERE IdManufacturingOrder IN ({parameterString})";
                string deleteProductDefinitionSql = $"DELETE FROM [jojosInventory].[dbo].[ManufacturingOrder] WHERE Id IN ({parameterString})";

                // Actualiza la cantidad de materia prima en RawMaterial
                // Solo restar AmountLocked para órdenes en status 2 (Recibida) o 3 (En Proceso),
                // ya que las órdenes Finalizadas (4) o Canceladas (6) ya decrementaron AmountLocked al cambiar de status.
                // El subquery debe correlacionarse con la fila que se actualiza (PD.IdRawMaterial = RM.Id);
                // sin eso se le resta a cada material la suma de TODOS los materiales del producto.
                string updateRawMaterialSql = @"UPDATE RM
                                SET AmountLocked = RM.AmountLocked - ISNULL((SELECT SUM(M.Quantity * PD.Quantity)
                                                                  FROM [jojosInventory].[dbo].[ManufacturingOrder] M
                                                                  JOIN [jojosInventory].[dbo].[ProductDefinition] PD ON M.IdProduct = PD.IdProduct
                                                                  WHERE M.Id IN (" + parameterString + @") AND M.Status IN (2, 3)
                                                                    AND PD.IdRawMaterial = RM.Id), 0)
                                FROM [jojosInventory].[dbo].[RawMaterial] RM
                                WHERE RM.Id IN (SELECT PD.IdRawMaterial
                                                       FROM [jojosInventory].[dbo].[ManufacturingOrder] M
                                                       JOIN [jojosInventory].[dbo].[ProductDefinition] PD ON M.IdProduct = PD.IdProduct
                                                       WHERE M.Id IN (" + parameterString + @") AND M.Status IN (2, 3))";

                using (SqlCommand cmdUpdateOrderItems = new SqlCommand(updateOrderItemsSql, connection, transaction))
                {
                    for (int i = 0; i < idValues.Length; i++)
                    {
                        cmdUpdateOrderItems.Parameters.AddWithValue("@id" + i, idValues[i]);
                    }
                    cmdUpdateOrderItems.ExecuteNonQuery();
                }


                using (SqlCommand cmdUpdateRawMaterial = new SqlCommand(updateRawMaterialSql, connection, transaction))
                {
                    for (int i = 0; i < idValues.Length; i++)
                    {
                        cmdUpdateRawMaterial.Parameters.AddWithValue("@id" + i, idValues[i]);
                    }
                    cmdUpdateRawMaterial.ExecuteNonQuery();
                }

                // Elimina los registros relacionados en Order_ManufacturingOrder_Mapping
                using (SqlCommand cmdDeleteMapping = new SqlCommand(deleteManufacturingOrderSql, connection, transaction))
                {
                    for (int i = 0; i < idValues.Length; i++)
                    {
                        cmdDeleteMapping.Parameters.AddWithValue("@id" + i, idValues[i]);
                    }
                    cmdDeleteMapping.ExecuteNonQuery();
                }

                // Elimina los registros de ManufacturingOrder
                using (SqlCommand cmdDeleteManufacturingOrder = new SqlCommand(deleteProductDefinitionSql, connection, transaction))
                {
                    for (int i = 0; i < idValues.Length; i++)
                    {
                        cmdDeleteManufacturingOrder.Parameters.AddWithValue("@id" + i, idValues[i]);
                    }
                    cmdDeleteManufacturingOrder.ExecuteNonQuery();
                }

                // Confirmar la transacción
                transaction.Commit();
            }
            catch (Exception ex)
            {
                // Si hay un error, hacer rollback de la transacción
                if (transaction != null)
                    transaction.Rollback();

                bs.error = true;
                bs.message = ex.Message;
            }
            finally
            {
                /*if (connection.State == ConnectionState.Open)
                    connection.Close();*/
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
                using (SqlCommand cmd = new SqlCommand(sql, connection))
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
                string topH, finished, received, dates;
                if (!String.IsNullOrEmpty(topCount)) { topH = "TOP " + topCount; } else { topH = "TOP 100"; }
                if (!String.IsNullOrEmpty(Received)) { received = " AND Received >= '" + Received + "'"; } else { received = ""; }
                if (!String.IsNullOrEmpty(Finished)) { finished = " AND Finished <= '" + Finished + "'"; } else { finished = ""; }

                dates = received + finished;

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
Category LIKE '%{1}%' AND
SKU LIKE '%{2}%' AND
CITY LIKE '%{3}%' AND
StatusM LIKE '%{4}%' {5}
ORDER BY MoID DESC", topH, Category, SKU, CITY, StatusM, dates);

                SqlCommand cmd = new SqlCommand(sql, connection);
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
                sql = sql + " SELECT MAX(Id) as Id FROM ManufacturingOrder;";
                SqlCommand cmd = new SqlCommand(sql, connection);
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
                SqlCommand cmd = new SqlCommand(sql, connection);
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

                using (SqlCommand cmd = new SqlCommand(sql, connection))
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

                using (SqlCommand cmd = new SqlCommand(sql, connection))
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

        //specific --is used for what ever
        public Base ManufactureOrder_RawMaterialUpdate(string IdRaw, string Valor, string action, string ValoO)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            string sql="";
            
            switch (action)
            {
                case "4"://finished
                    // Se consume la cantidad nueva (Valor) pero se libera la que quedó reservada (ValoO).
                    // Usar Valor para liberar deja AmountLocked negativo si la cantidad subió al finalizar.
                    sql = string.Format("UPDATE RawMaterial SET CurrentAmount = CurrentAmount - {0}, AmountLocked = AmountLocked - {2} WHERE Id = {1}", Valor, IdRaw, ValoO);
                    break;
                case "2"://Pending
                    sql = string.Format("UPDATE RawMaterial SET AmountLocked = AmountLocked - {2} + {0} WHERE Id = {1}", Valor, IdRaw, ValoO);
                    break;
                case "3"://Processing
                    sql = string.Format("UPDATE RawMaterial SET AmountLocked = AmountLocked - {2} + {0} WHERE Id = {1}", Valor, IdRaw, ValoO);
                    break;
                case "6"://Canceled
                    sql = string.Format("UPDATE RawMaterial SET AmountLocked = AmountLocked - {2} WHERE Id = {1}", Valor, IdRaw, ValoO);
                    break;


                default:
                    break;
            }

            try
            {
                
                using (SqlCommand cmd = new SqlCommand(sql, connection))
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

        //general -- is used when is created the ,amufacture order
        public Base ManufactureOrder_RawMaterialUpdate(string IdRaw, string Valor)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql;
                sql = string.Format("UPDATE RawMaterial SET AmountLocked = AmountLocked + {0} WHERE Id = {1}", Valor, IdRaw);
                using (SqlCommand cmd = new SqlCommand(sql, connection))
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
        public Base ManufactureOrder_OrderItemUpdate(string OrderId, string ProdcutId)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql;
                sql = string.Format("UPDATE OrderItems SET Status = 2 WHERE IdOrder = {0} AND IdProduct = {1};", OrderId, ProdcutId);
                using (SqlCommand cmd = new SqlCommand(sql, connection))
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
                using (SqlCommand cmd = new SqlCommand(sql, connection))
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
                SqlCommand cmd = new SqlCommand(sql, connection);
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
                SqlCommand cmd = new SqlCommand(sql, connection);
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

            try
            {
                string deleteQuery = "DELETE FROM OrderItems WHERE Status <> 3 AND IdOrder = " + OrderId + ";";
                using (SqlCommand cmd = new SqlCommand(deleteQuery, connection))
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
                            using (SqlCommand cmdInsert = new SqlCommand(insertQuery, connection))
                            {
                                cmdInsert.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            // Verificar si el OrderItem completado ya existe en la base de datos
                            string checkCompletedItemQuery = string.Format("SELECT COUNT(*) FROM OrderItems WHERE IdOrder = {0} AND IdProduct = {1} AND Status = 3;", OrderId, productId);
                            using (SqlCommand cmdCheckCompletedItem = new SqlCommand(checkCompletedItemQuery, connection))
                            {
                                int existingCount = (int)cmdCheckCompletedItem.ExecuteScalar();
                                if (existingCount == 0)
                                {
                                    // Si no existe, entonces descontar del stock de Product y hacer el insert
                                    string updateProductQuery = string.Format("UPDATE Product SET StockQuantity = StockQuantity - {0} WHERE Id = {1};", quantity, productId);
                                    using (SqlCommand cmdUpdateProduct = new SqlCommand(updateProductQuery, connection))
                                    {
                                        cmdUpdateProduct.ExecuteNonQuery();
                                    }

                                    string insertCompletedQuery = string.Format("INSERT INTO OrderItems (IdOrder, IdProduct, Quantity, Status) VALUES ({0}, {1}, {2}, 3);", OrderId, productId, quantity);
                                    using (SqlCommand cmdInsertCompleted = new SqlCommand(insertCompletedQuery, connection))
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
                    string updateOrderQuery = string.Format("UPDATE [Order] SET ExternalId = '{0}', Date = '{1}', Status = {2}, Comments = '{3}', IdUser = {4}, CustomerId = '{5}' WHERE Id = {6};", ExternalId, Date, StatusId, Comments, UserId, CustomerId, OrderId);
                    using (SqlCommand cmdUpdateOrder = new SqlCommand(updateOrderQuery, connection))
                    {
                        cmdUpdateOrder.ExecuteNonQuery();
                    }
                }

                bs.message = "Operación exitosa";
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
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
                SqlCommand cmd = new SqlCommand(sql, connection);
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
                SqlCommand cmd = new SqlCommand(sql, connection);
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
                sql = sql + " SELECT MAX(Id) as Id FROM [Order];";
                
                /*using (SqlCommand cmd = new SqlCommand(sql, connection))
                {
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        insertedId = Convert.ToInt32(result);
                    }
                }*/
                //****************
                SqlCommand cmd = new SqlCommand(sql, connection);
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
                using (SqlCommand cmd = new SqlCommand(sql, connection))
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

                if (!String.IsNullOrEmpty(email)) { sql = sql + " AND email like '%" + email + "%'"; }
                if (!String.IsNullOrEmpty(date)) { sql = sql + " AND [Order].Date = '" + date + "'"; }


                sql = sql + " ORDER BY [Order].Id DESC";
                SqlCommand cmd = new SqlCommand(sql, connection);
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

                string sql = string.Format("INSERT INTO [dbo].[LostProducts] ([IdProduct], [Quantity], [IdUser], [Date], [Comments]) VALUES ({0} ,{1} ,{2} ,'{3}', '{4}')", IdProduct, LostQty, IdUser, dDate, Comments);

                using (SqlCommand cmd = new SqlCommand(sql, connection))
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
        public Base LostPrintedSearch(DateOnly FromDate, DateOnly ToDate)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {

                string sql = string.Format(@"SELECT LP.Id AS LostProductId, P.Name AS ProductName, U.UserName, LP.Quantity, LP.Date, LP.Comments FROM LostProducts LP JOIN Users U ON LP.IdUser = U.Id JOIN Product P ON LP.IdProduct = P.Id WHERE LP.Date BETWEEN '{0}' AND '{1}' ORDER BY Date;", FromDate, ToDate);

                SqlCommand cmd = new SqlCommand(sql, connection);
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
                using (SqlCommand cmd = new SqlCommand(sql, connection))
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

        public Base PrintedProductsEdit(int id, string name, string sku, string shortDescription, string fullDescription, string qty, string city,string lista)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql;
                sql = string.Format("UPDATE Product SET Name ='{0}', Sku='{1}', ShortDescription = '{2}', FullDescription = '{3}', StockQuantity = {4}, City = '{5}'  WHERE Id ={6};",name,sku,shortDescription,fullDescription,qty,city,id);

                string sql2;
                sql2 = " DELETE FROM ProductDefinition WHERE IdProduct = " + id + ";";
                string sql3 = String.Empty;
                if (lista.Length > 0) { sql3 = " INSERT INTO ProductDefinition VALUES " + lista + ";"; }

                sql = sql + sql2 + sql3;

                using (SqlCommand cmd = new SqlCommand(sql, connection))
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

                using (SqlCommand cmd = new SqlCommand(sql, connection))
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
                using (SqlCommand cmd = new SqlCommand(sql, connection))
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
                SqlCommand cmd = new SqlCommand(sql, connection);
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
                SqlCommand cmd = new SqlCommand(sql, connection);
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
                string sql = string.Format("SELECT [Id],[Name],[Sku],[City],[StockQuantity],[FullDescription] FROM [jojosInventory].[dbo].[Product] WHERE IsDeleted = 0");
                if (!String.IsNullOrEmpty(category)) { sql = sql + " AND Name like '%" + category + "%'"; }
                if (!String.IsNullOrEmpty(SKU)) { sql = sql + " AND Sku like '%" + SKU + "%'"; }
                if (!String.IsNullOrEmpty(city)) { sql = sql + " AND City like '%" + city + "%'"; }
                if (!String.IsNullOrEmpty(description)) { sql = sql + " AND FullDescription like '%" + description + "%'"; }

                SqlCommand cmd = new SqlCommand(sql, connection);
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
        public Base BaseMaterialEdit(int Id, string name, string sku, DateOnly? dueDate, string qty)
        {
            Base bs = new Base();
            bs.error = false;
            bs.message = "";
            try
            {
                string sql;
                if (dueDate == null)
                {
                    sql = string.Format("UPDATE [jojosInventory].[dbo].[RawMaterial] SET Name = '{0}', Sku = '{1}', DueDate = null, CurrentAmount = {2} WHERE Id = {3}", name, sku, qty, Id);
                }
                else
                {
                    string dd = dueDate.Value.Year.ToString() + "-" + dueDate.Value.Month.ToString() + "-" + dueDate.Value.Day.ToString();
                    sql = string.Format("UPDATE [jojosInventory].[dbo].[RawMaterial] SET Name = '{0}', Sku = '{1}', DueDate = '{2}', CurrentAmount = {3} WHERE Id = {4}", name, sku, dueDate.Value, qty, Id);
                }

                using (SqlCommand cmd = new SqlCommand(sql, connection))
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
                
                using (SqlCommand cmd = new SqlCommand(sql, connection))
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
                using (SqlCommand cmd = new SqlCommand(sql, connection))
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
                string sql = string.Format("SELECT Id, Name, Sku, DueDate, CurrentAmount, AmountLocked, (CurrentAmount - AmountLocked) AS QtyAvailable  FROM [jojosInventory].[dbo].[RawMaterial] WHERE IsDelete = 0");
                if (!String.IsNullOrEmpty(category)) { sql = sql + " AND Name like '%" + category + "%'"; }
                if (!(Duedate == null)) { sql = sql + " AND Duedate = '" + Duedate.Value + "'"; }
                if (!String.IsNullOrEmpty(SKU)) { sql = sql + " AND Sku like '%" + SKU + "%'"; }

                SqlCommand cmd = new SqlCommand(sql, connection);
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

                SqlCommand cmd = new SqlCommand(sql, connection);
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
                string sql = string.Format("SELECT *  FROM [jojosInventory].[dbo].[Customers] WHERE IsDelete = 0");
                if (!String.IsNullOrEmpty(store)) { sql = sql + " AND store like '%" + store + "%'"; }
                if (!String.IsNullOrEmpty(email)) { sql = sql + " AND Email like '%" + email + "%'"; }
                if (!String.IsNullOrEmpty(city)) { sql = sql + " AND City like '%" + city + "%'"; }

                SqlCommand cmd = new SqlCommand(sql, connection);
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
                using (SqlCommand cmd = new SqlCommand(sql, connection))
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
                using (SqlCommand cmd = new SqlCommand(sql, connection))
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

            SqlTransaction transaction = connection.BeginTransaction();

            try
            {
                string sqlUser = "INSERT INTO [dbo].[Customers] ([store],[Email], [IsDelete], [City]) VALUES (@store, @Email, 0, @City);";
                using (SqlCommand cmdUser = new SqlCommand(sqlUser, connection, transaction))
                {
                    cmdUser.Parameters.AddWithValue("@store", store);
                    cmdUser.Parameters.AddWithValue("@Email", email);
                    cmdUser.Parameters.AddWithValue("@City", city);
                    cmdUser.ExecuteNonQuery();
                }

                transaction.Commit();
                return bs;
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message = ex.Message;
                transaction.Rollback();
                return bs;
            }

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

                SqlCommand cmd = new SqlCommand(sql, connection);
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
                string sql = string.Format("SELECT [Id],[UserName],[Password],[Email],[IsActive],[IsDelete],[ResetPasswordRequired],[code]  FROM [jojosInventory].[dbo].[Users] WHERE IsDelete = 0");
                if (!String.IsNullOrEmpty(username)) { sql = sql + " AND Username like '%" + username + "%'"; }
                if (!String.IsNullOrEmpty(email)) { sql = sql + " AND Email like '%" + email + "%'"; }

                SqlCommand cmd = new SqlCommand(sql, connection);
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
                using (SqlCommand cmd = new SqlCommand(sql, connection))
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
                using (SqlCommand cmd = new SqlCommand(sql, connection))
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

            SqlTransaction transaction = connection.BeginTransaction();

            try
            {
                string sqlUser = "INSERT INTO [dbo].[Users] ([UserName],[Password],[Email],[IsActive],[IsDelete],[ResetPasswordRequired],[code]) VALUES (@UserName, @Password, @Email, @IsActive, 0, 0, '');";
                using (SqlCommand cmdUser = new SqlCommand(sqlUser, connection, transaction))
                {
                    cmdUser.Parameters.AddWithValue("@UserName", userName);
                    cmdUser.Parameters.AddWithValue("@Password", password);
                    cmdUser.Parameters.AddWithValue("@Email", email);
                    cmdUser.Parameters.AddWithValue("@IsActive", isActive ? 1 : 0);
                    cmdUser.ExecuteNonQuery();
                }

                string sqlIdentity = "SELECT MAX(Id) as ID FROM Users;";
                int newUserId;
                using (SqlCommand cmdIdentity = new SqlCommand(sqlIdentity, connection, transaction))
                {
                    newUserId = Convert.ToInt32(cmdIdentity.ExecuteScalar());
                }

                string sqlRoleMapping = "INSERT INTO [dbo].[User_Role_Mapping] ([IdUser],[IdRole]) VALUES (@NewUserID, @RoleId);";
                using (SqlCommand cmdRoleMapping = new SqlCommand(sqlRoleMapping, connection, transaction))
                {
                    cmdRoleMapping.Parameters.AddWithValue("@NewUserID", newUserId);
                    cmdRoleMapping.Parameters.AddWithValue("@RoleId", roleId);
                    cmdRoleMapping.ExecuteNonQuery();
                }

                transaction.Commit();
                return bs;
            }
            catch (Exception ex)
            {
                bs.error = true;
                bs.message =ex.Message;
                transaction.Rollback();                
                return bs;
            }
            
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
                using (SqlCommand cmd = new SqlCommand(sql, connection))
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
                using (SqlCommand cmd = new SqlCommand(sql, connection))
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
                string sql = string.Format("SELECT [Id],[Name] FROM [jojosInventory].[dbo].[Cities]");
                if (!String.IsNullOrEmpty(city)) { sql = sql + " AND name like '%" + city + "%'"; }


                SqlCommand cmd = new SqlCommand(sql, connection);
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
                using (SqlCommand cmd = new SqlCommand(sql, connection))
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
                using (SqlCommand cmd = new SqlCommand(sql, connection))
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
                string sql = string.Format("SELECT [Id],[category],[sku] FROM [jojosInventory].[dbo].[RawCategories]");
                if (!String.IsNullOrEmpty(category)) { sql = sql + " AND category like '%" + category + "%'"; }
                if (!String.IsNullOrEmpty(sku)) { sql = sql + " AND sku like '%" + sku + "%'"; }

                SqlCommand cmd = new SqlCommand(sql, connection);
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
                using (SqlCommand cmd = new SqlCommand(sql, connection))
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
                using (SqlCommand cmd = new SqlCommand(sql, connection))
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
            SqlCommand command = new SqlCommand(query, connection);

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
            SqlCommand command = new SqlCommand(query, connection);
            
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
                using (SqlCommand cmd = new SqlCommand(sql, connection))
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

        public bool Login(string user, string password)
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
    AND UserName = '{0}'
    AND Password = '{1}';",user,password);
            SqlCommand command = new SqlCommand(query, connection);
            try
            {
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        BcLogin login = BcLogin.Instance;
                        login.Id = reader[0].ToString();
                        login.Username = reader[1].ToString();
                        login.Email = reader[3].ToString();
                        login.ACLs = reader[8].ToString();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                
                Console.WriteLine(ex.Message);                
            }
            return false;

        }
        //************************** Instance & connections *******************************************
        private DbSingleton()
        {
        }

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
