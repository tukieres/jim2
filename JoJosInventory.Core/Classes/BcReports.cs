using JoJosInventory.Data;
using Microsoft.VisualBasic;
using System.Data;

namespace JoJosInventory.Classes
{
    public class BcReports
    {
        private readonly DbSingleton myDb;
        private readonly LookUp lookup;
        private static BcReports? instance = null;

        public Base QuantityPrintedOnHand()
        {
            Base bc = (Base)myDb.QuantityPrintedOnHand();
            DataTable dinput = (DataTable)bc.objet;

            // Group rows by Category and SKU
            var groupedData = dinput.AsEnumerable()
                .GroupBy(row => new { Category = row["Category"].ToString(), SKU = row["SKU"].ToString() })
                .Select(group => new
                {
                    Category = group.Key.Category,
                    SKU = group.Key.SKU,
                    Cities = group.Select(row => new
                    {
                        City = row["city"].ToString(),
                        StockQuantity = int.Parse(row["OnHand"].ToString())
                    })
                });

            // Create the output DataTable with "Total" column
            var dout = new DataTable();
            dout.Columns.Add("Category", typeof(string));
            dout.Columns.Add("SKU", typeof(string));

            // Get all unique cities (optional)
            var allCities = groupedData.SelectMany(x => x.Cities).Select(x => x.City).Distinct().ToList();

            // Add city columns if needed (optional)
            if (allCities.Count > 0)
            {
                dout.Columns.AddRange(allCities.Select(city => new DataColumn(city, typeof(int))).ToArray());
            }

            // Add "Total" column
            dout.Columns.Add("Total", typeof(int));

            // Loop through grouped data
            foreach (var item in groupedData)
            {
                DataRow newRow = dout.NewRow();
                newRow["Category"] = item.Category;
                newRow["SKU"] = item.SKU;

                int totalQuantity = 0; // Initialize total quantity for this SKU

                // Fill city columns and calculate total
                foreach (var cityData in item.Cities)
                {
                    int cityIndex = dout.Columns.IndexOf(cityData.City);
                    if (cityIndex > -1)
                    {
                        newRow[cityIndex] = cityData.StockQuantity;
                        totalQuantity += cityData.StockQuantity;
                    }
                }

                newRow["Total"] = totalQuantity; // Set the total quantity for this SKU
                dout.Rows.Add(newRow);
            }

            // Add summary row
            DataRow summaryRow = dout.NewRow();
            summaryRow["Category"] = ""; // Empty category
            summaryRow["SKU"] = "Total"; // SKU set to "Total"

            // Calculate and set city totals
            foreach (var city in allCities)
            {
                int cityIndex = dout.Columns.IndexOf(city);
                if (cityIndex > -1)
                {
                    int cityTotal = dout.Rows.Cast<DataRow>()
                        .Sum(row => row.Field<int?>(city) ?? 0);
                    summaryRow[cityIndex] = cityTotal;
                }
            }

            // Set total quantity in summary row
            summaryRow["Total"] = dout.Rows.Cast<DataRow>().Sum(row => row.Field<int?>("Total") ?? 0);
            dout.Rows.Add(summaryRow);

            bc.objet = dout;
            return bc;
        }

        /*public Base QuantityPrintedOnHand()
        {
            Base bc = (Base)myDb.QuantityPrintedOnHand();
            DataTable dinput = (DataTable)bc.objet;

            // Group rows by SKU
            var groupedData = dinput.AsEnumerable()
                .GroupBy(row => row["sku"].ToString())
                .Select(group => new
                {
                    SKU = group.Key,
                    Name = group.First()["Category"].ToString(),
                    Cities = group.Select(row => new { City = row["city"].ToString(), StockQuantity = int.Parse(row["OnHand"].ToString()) })
                });

            // Create the output DataTable with "Total" column
            var dout = new DataTable();
            dout.Columns.Add("Name", typeof(string));
            dout.Columns.Add("SKU", typeof(string));

            // Get all unique cities (optional)
            var allCities = groupedData.SelectMany(x => x.Cities).Select(x => x.City).Distinct().ToList();

            // Add city columns if needed (optional)
            if (allCities.Count > 0)
            {
                dout.Columns.AddRange(allCities.Select(city => new DataColumn(city, typeof(int))).ToArray());
            }

            // Add "Total" column
            dout.Columns.Add("Total", typeof(int));

            // Loop through grouped data
            foreach (var item in groupedData)
            {
                DataRow newRow = dout.NewRow();
                newRow["Name"] = item.Name;
                newRow["SKU"] = item.SKU;

                int totalQuantity = 0; // Initialize total quantity for this SKU

                // Fill city columns and calculate total
                foreach (var cityData in item.Cities)
                {
                    int cityIndex = dout.Columns.IndexOf(cityData.City);
                    if (cityIndex > -1)
                    {
                        newRow[cityIndex] = cityData.StockQuantity;
                        totalQuantity += cityData.StockQuantity;
                    }
                }

                newRow["Total"] = totalQuantity; // Set the total quantity for this SKU
                dout.Rows.Add(newRow);
            }

            // Add summary row
            DataRow summaryRow = dout.NewRow();
            summaryRow["Name"] = ""; // Empty name
            summaryRow["SKU"] = "Total"; // SKU set to "Total"

            // Calculate and set city totals
            foreach (var city in allCities)
            {
                int cityIndex = dout.Columns.IndexOf(city);
                if (cityIndex > -1)
                {
                    int cityTotal = dout.Rows.Cast<DataRow>()
                        .Sum(row => row.Field<int?>(city) ?? 0);
                    summaryRow[cityIndex] = cityTotal;
                }
            }

            // Set total quantity in summary row
            summaryRow["Total"] = dout.Rows.Cast<DataRow>().Sum(row => row.Field<int?>("Total") ?? 0);
            dout.Rows.Add(summaryRow);

            bc.objet = dout;
            return bc;
        }*/
        public Base QuantityPlainOnHand()
        {
            return myDb.QuantityPlainOnHand();
        }
        public Base QuantityPrintedbyCityAndPeriod(string From, string To, string City)
        {
            Base bc = myDb.QuantityPrintedbyCityAndPeriod(From, To, City);
            DataTable dt = (DataTable)bc.objet;

            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("Category");
            dataTable.Columns.Add("SKU");

            DateTime startDate = DateTime.Parse(From);
            DateTime endDate = DateTime.Parse(To);

            for (DateTime date = startDate; date <= endDate; date = date.AddMonths(1))
            {
                string monthColumnName = date.ToString("MMM yyyy");
                dataTable.Columns.Add(monthColumnName);
            }
            dataTable.Columns.Add("Qty Printed");

            foreach (DataRow row in dt.Rows)
            {
                string category = row[0].ToString();
                string sku = row[1].ToString();
                string fd = row[2].ToString();

                DataRow existingRow = dataTable.Rows.Cast<DataRow>()
                    .Where(r => r["Category"].ToString() == category && r["SKU"].ToString() == sku)
                    .FirstOrDefault();

                if (existingRow == null)
                {
                    DataRow newRow = dataTable.NewRow();
                    newRow["Category"] = category;
                    newRow["SKU"] = sku;
                    dataTable.Rows.Add(newRow);
                    existingRow = newRow;
                }

                DateTime parsedDate = DateTime.Parse(fd);
                string formattedDate = parsedDate.ToString("MMM yyyy");
                int monthIndex = dataTable.Columns.IndexOf(formattedDate);

                if (monthIndex >= 0)
                {
                    if (existingRow != null && existingRow[monthIndex] != DBNull.Value)
                    {
                        int currentQuantity = Convert.ToInt32(existingRow[monthIndex]);
                        int updatedQuantity = currentQuantity + Int32.Parse(row[3].ToString());

                        if (updatedQuantity <= short.MaxValue && existingRow[monthIndex].GetType() == typeof(short))
                        {
                            existingRow[monthIndex] = updatedQuantity;
                        }
                        else
                        {
                            Console.WriteLine("Warning: Quantity value exceeds cell capacity for SKU: " + sku + ", Month: " + formattedDate);
                        }
                    }
                    else
                    {
                        existingRow[monthIndex] = Int32.Parse(row[3].ToString());
                    }
                }

                int totalQuantity = 0;
                foreach (DataColumn column in dataTable.Columns)
                {
                    if (column.ColumnName != "Category" && column.ColumnName != "SKU" && column.ColumnName != "Qty Printed")
                    {
                        if (existingRow[column] != DBNull.Value)
                        {
                            totalQuantity += Convert.ToInt32(existingRow[column]);
                        }
                    }
                }

                existingRow["Qty Printed"] = totalQuantity;
            }

            // Crear una nueva fila para el total
            DataRow totalRow = dataTable.NewRow();
            totalRow["SKU"] = "Total";

            for (int i = 2; i < dataTable.Columns.Count; i++) // Empezamos desde la tercera columna (índice 2)
            {
                int sum = 0;
                foreach (DataRow row in dataTable.Rows)
                {
                    if (row[dataTable.Columns[i]] != DBNull.Value)
                    {
                        sum += Convert.ToInt32(row[dataTable.Columns[i]]);
                    }
                }
                totalRow[i] = sum;
            }

            dataTable.Rows.Add(totalRow);

            bc.objet = dataTable;
            return bc;
        }
        public Base QuantityDamagebyPeriod(string From, string To)
        {
            Base bc = myDb.QuantityDamagebyPeriod(From, To);
            DataTable dt = (DataTable)bc.objet;

            DataTable dataTable = new DataTable();
            dataTable.Columns.Add("Category");
            dataTable.Columns.Add("SKU");

            DateTime startDate = DateTime.Parse(From);
            DateTime endDate = DateTime.Parse(To);

            for (DateTime date = startDate; date <= endDate; date = date.AddMonths(1))
            {
                string monthColumnName = date.ToString("MMM yyyy");
                dataTable.Columns.Add(monthColumnName);
            }
            dataTable.Columns.Add("Qty Damaged");

            foreach (DataRow row in dt.Rows)
            {
                string category = row[0].ToString();
                string sku = row[1].ToString();
                string fd = row[2].ToString();

                DataRow existingRow = dataTable.Rows.Cast<DataRow>()
                    .Where(r => r["Category"].ToString() == category && r["SKU"].ToString() == sku)
                    .FirstOrDefault();

                if (existingRow == null)
                {
                    DataRow newRow = dataTable.NewRow();
                    newRow["Category"] = category;
                    newRow["SKU"] = sku;
                    dataTable.Rows.Add(newRow);
                    existingRow = newRow;
                }

                DateTime parsedDate = DateTime.Parse(fd);
                string formattedDate = parsedDate.ToString("MMM yyyy");
                int monthIndex = dataTable.Columns.IndexOf(formattedDate);

                if (monthIndex >= 0)
                {
                    if (existingRow != null && existingRow[monthIndex] != DBNull.Value)
                    {
                        int currentQuantity = Convert.ToInt32(existingRow[monthIndex]);
                        int updatedQuantity = currentQuantity + Int32.Parse(row[3].ToString());

                        if (updatedQuantity <= short.MaxValue && existingRow[monthIndex].GetType() == typeof(short))
                        {
                            existingRow[monthIndex] = updatedQuantity;
                        }
                        else
                        {
                            Console.WriteLine("Warning: Quantity value exceeds cell capacity for SKU: " + sku + ", Month: " + formattedDate);
                        }
                    }
                    else
                    {
                        existingRow[monthIndex] = Int32.Parse(row[3].ToString());
                    }
                }

                int totalQuantity = 0;
                foreach (DataColumn column in dataTable.Columns)
                {
                    if (column.ColumnName != "Category" && column.ColumnName != "SKU" && column.ColumnName != "Qty Damaged")
                    {
                        if (existingRow[column] != DBNull.Value)
                        {
                            totalQuantity += Convert.ToInt32(existingRow[column]);
                        }
                    }
                }

                existingRow["Qty Damaged"] = totalQuantity;
            }

            // Crear una nueva fila para el total
            DataRow totalRow = dataTable.NewRow();
            totalRow["SKU"] = "Total";

            for (int i = 2; i < dataTable.Columns.Count; i++) // Empezamos desde la tercera columna (índice 2)
            {
                int sum = 0;
                foreach (DataRow row in dataTable.Rows)
                {
                    if (row[dataTable.Columns[i]] != DBNull.Value)
                    {
                        sum += Convert.ToInt32(row[dataTable.Columns[i]]);
                    }
                }
                totalRow[i] = sum;
            }

            dataTable.Rows.Add(totalRow);

            bc.objet = dataTable;
            return bc;
        }
        public Base QuantitySoldByPeriod(string From, string To)                    
        {
            Base bc = (Base)myDb.QuantitySoldByPeriod(From, To);
            DataTable dinput = (DataTable)bc.objet;

            // Group rows by SKU
            var groupedData = dinput.AsEnumerable()
                .GroupBy(row => row["sku"].ToString())
                .Select(group => new
                {
                    SKU = group.Key,
                    Name = group.First()["Category"].ToString(),
                    Cities = group.Select(row => new { City = row["City"].ToString(), StockQuantity = int.Parse(row["Quantity"].ToString()) })
                });

            // Create the output DataTable with "Total" column
            var dout = new DataTable();
            dout.Columns.Add("Name", typeof(string));
            dout.Columns.Add("SKU", typeof(string));

            // Get all unique cities (optional)
            var allCities = groupedData.SelectMany(x => x.Cities).Select(x => x.City).Distinct().ToList();

            // Add city columns if needed (optional)
            if (allCities.Count > 0)
            {
                dout.Columns.AddRange(allCities.Select(city => new DataColumn(city, typeof(int))).ToArray());
            }

            // Add "Total" column
            dout.Columns.Add("Total", typeof(int));

            // Loop through grouped data
            foreach (var item in groupedData)
            {
                DataRow newRow = dout.NewRow();
                newRow["Name"] = item.Name;
                newRow["SKU"] = item.SKU;

                int totalQuantity = 0; // Initialize total quantity for this SKU

                // Fill city columns and calculate total
                foreach (var cityData in item.Cities)
                {
                    int cityIndex = dout.Columns.IndexOf(cityData.City);
                    if (cityIndex > -1)
                    {
                        newRow[cityIndex] = cityData.StockQuantity;
                        totalQuantity += cityData.StockQuantity;
                    }
                }

                newRow["Total"] = totalQuantity; // Set the total quantity for this SKU
                dout.Rows.Add(newRow);
            }

            // Add summary row
            DataRow summaryRow = dout.NewRow();
            summaryRow["Name"] = ""; // Empty name
            summaryRow["SKU"] = "Total"; // SKU set to "Total"

            // Calculate and set city totals
            foreach (var city in allCities)
            {
                int cityIndex = dout.Columns.IndexOf(city);
                if (cityIndex > -1)
                {
                    int cityTotal = dout.Rows.Cast<DataRow>()
                        .Sum(row => row.Field<int?>(city) ?? 0);
                    summaryRow[cityIndex] = cityTotal;
                }
            }

            // Set total quantity in summary row
            summaryRow["Total"] = dout.Rows.Cast<DataRow>().Sum(row => row.Field<int?>("Total") ?? 0);
            dout.Rows.Add(summaryRow);

            bc.objet = dout;
            return bc;
        }
        public BcReports(DbSingleton db, LookUp lookUp)
        {
            myDb = db;
            lookup = lookUp;
        }
        public static BcReports Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new BcReports(DbSingleton.Instance, LookUp.Instance);
                }
                return instance;
            }
        }
    }
}
