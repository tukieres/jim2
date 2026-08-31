using JoJosInventory.Data;
using System.Data.SqlClient;

namespace JoJosInventory.Classes
{
    public class BcPrinted
    {
        private readonly DbSingleton myDb;
        private readonly LookUp lookup;

        private static BcPrinted? instance = null;
        public Base LostPrintedProductsAdd(string IdProduct, string LostQty, string IdUser, DateOnly dDate, string Comments)
        { 
            Base b = myDb.LostPrintedProductsAdd(IdProduct, LostQty, IdUser, dDate, Comments);
            if (b.error == false)
            {
                lookup.UpdateLookUp();
            }
            return b;
        }
        public Base LostPrintedSearch(DateOnly FromDate, DateOnly ToDate)
        {
            return myDb.LostPrintedSearch(FromDate, ToDate);
        }
        public Base PrintedProductsEdit(int id, string name, string sku, string shortDescription, string fullDescription, string qty, string city, string lista, bool updateQty = true)
        {
            Base b = myDb.PrintedProductsEdit(id,name,sku,shortDescription,fullDescription,qty,city,lista,updateQty);
            if (b.error == false)
            {
                lookup.UpdateLookUp();
            }
            return b;

        }
        public Base PrintedProductsIncreaseOrdecrease(int id, string value, string symbol)
        {
            return myDb.PrintedProductsIncreaseOrdecrease(id,value,symbol);
        }
        public Base PrintedProductsAdd(string name, string sku, string? shortD, string description, string qty, string city)
        {
            Base b = myDb.PrintedProductsAdd(name, sku, shortD, description, qty, city);
            if (b.error == false)
            {
                lookup.UpdateLookUp();
            }
            return b;

        }
        public Base PrintedProductsDelete(string list)
        {
            Base b = myDb.PrintedProductsDelete(list);
            if (b.error == false)
            {
                lookup.UpdateLookUp();
            }
            return b;

        }
        public Base PrintedProductsDefinition(int id)
        {
            return myDb.PrintedProductsDefinition(id);
        }
        public Base PrintedProductsId(int id)
        {
            return myDb.PrintedProductsId(id);
        }
        public Base PrintedProductsSearch(string? category, string? city, string? SKU, string? description)
        {
            return myDb.PrintedProductsSearch(category, city, SKU, description);
        }
        public BcPrinted(DbSingleton db, LookUp lookUp)
        {
            myDb = db;
            lookup = lookUp;
        }
        public static BcPrinted Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new BcPrinted(DbSingleton.Instance, LookUp.Instance);
                }
                return instance;
            }
        }
    }
}
