using JoJosInventory.Data;
using Microsoft.VisualBasic;

namespace JoJosInventory.Classes
{
    public class BcRaw
    {
        private readonly DbSingleton myDb;
        private readonly LookUp lookup;
        private static BcRaw? instance = null;
        public Base LostBaseMaterialAdd(string IdRaw, string LostQty, string IdUser, DateOnly dDate, string Comments)
        {
            return myDb.LostBaseMaterialAdd(IdRaw, LostQty, IdUser, dDate, Comments);
        }
        public Base LostBaseMaterialSearch(DateOnly FromDate, DateOnly ToDate)
        {
            return myDb.LostBaseMaterialSearch(FromDate, ToDate);  
        }
        public Base BaseMaterialEdit(int Id, string name, string sku, DateOnly? dueDate, string qty, bool updateQty = true)
        {
            Base b = myDb.BaseMaterialEdit(Id, name, sku, dueDate, qty, updateQty);
            if (!b.error) { lookup.UpdateLookUp(); }
            return b;
        }

        public Base BaseMaterialIncreaseOrdecrease(int id, string value, string symbol)
        {
            return myDb.BaseMaterialIncreaseOrdecrease(id, value, symbol);
        }

        public Base BaseMaterialAdd(string name, string sku, DateOnly? dueDate, string qty )
        {            
            Base b = myDb.BaseMaterialAdd(name,sku,dueDate,qty);
            if (!b.error) { lookup.UpdateLookUp(); }
            return b;
        }
        public Base BaseMaterialDelete(string list)
        {
            Base b = myDb.BaseMaterialDelete(list);
            if (!b.error) { lookup.UpdateLookUp(); }
            return b;
        }
        public Base BaseMaterialSearch(string? category, DateOnly? Duedate, string? SKU)
        {
            return myDb.BaseMaterialSearch(category, Duedate, SKU); 
        }

        public BcRaw(DbSingleton db, LookUp lookUp)
        {
            myDb = db;
            lookup = lookUp;
        }
        public static BcRaw Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new BcRaw(DbSingleton.Instance, LookUp.Instance);
                }
                return instance;
            }
        }
    }
}
