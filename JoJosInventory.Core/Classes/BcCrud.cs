using JoJosInventory.Data;
using Microsoft.VisualBasic;

namespace JoJosInventory.Classes
{
    public class BcCrud
    {
        DbSingleton myDb = DbSingleton.Instance;
        LookUp lookup = LookUp.Instance;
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
        private BcCrud()
        {
        }
        public static BcCrud Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new BcCrud();
                }
                return instance;
            }
        }
    }
}
