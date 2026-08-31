using JoJosInventory.Data;
using Microsoft.VisualBasic;

namespace JoJosInventory.Classes
{
    public class BcCustomers
    {
        DbSingleton myDb = DbSingleton.Instance;
        LookUp lookup = LookUp.Instance;
        private static BcCustomers? instance = null;

        public Base CustomerById(string id)
        {
            return myDb.CustomerById(id);
        }
        public Base CustomerSearch(string store, string email, string city)
        {
            return myDb.CustomerSearch(store, email, city);
        }
        public Base CustomerDelete(string list)
        {  
            Base b = myDb.CustomerDelete(list);
            if (b.error == false)
            {
                lookup.UpdateLookUp();
            }
            return b;        
        }
        public bool CustomerEdit(string store, string Email, string id, string city)
        {
            bool b = myDb.CustomerEdit(store, Email, id, city);
            if (b)
            {
                lookup.UpdateLookUp();
            }
            return b;

        }

        public Base CustomerAdd(string store, string email, string city)
        {
            Base b = myDb.CustomerAdd(store, email, city);
            if (b.error == false)
            {
                lookup.UpdateLookUp();
            }
            return b;

        }
        private BcCustomers()
        {
        }
        public static BcCustomers Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new BcCustomers();
                }
                return instance;
            }
        }
    }
}
