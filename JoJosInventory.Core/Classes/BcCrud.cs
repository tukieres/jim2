using JoJosInventory.Data;
using Microsoft.VisualBasic;

namespace JoJosInventory.Classes
{
    public class BcCrud
    {
        private readonly DbSingleton myDb;
        private readonly LookUp lookup;
        private static BcCrud? instance = null;
        public Base CityAdd(string city)
        {
            return myDb.CityAdd(city);
        }
        public Base CityDelete(string list)
        {
            return myDb.CityDelete(list);
        }
        public Base CitySearch(string city)
        {
            return myDb.CitySearch(city);
        }
        public Base CategoryAdd(string category, string sku)
        {
            return myDb.CategoryAdd(category, sku);
        }
        public Base CategoryDelete(string list)
        {
            return myDb.CategoryDelete(list);
        }
        public Base CategorySearch(string category, string sku)
        {
            return myDb.CategorySearch(category, sku);
        }
        public BcCrud(DbSingleton db, LookUp lookUp)
        {
            myDb = db;
            lookup = lookUp;
        }
        public static BcCrud Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new BcCrud(DbSingleton.Instance, LookUp.Instance);
                }
                return instance;
            }
        }
    }
}
