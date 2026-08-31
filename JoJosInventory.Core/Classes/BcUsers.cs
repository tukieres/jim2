using JoJosInventory.Data;
using Microsoft.VisualBasic;

namespace JoJosInventory.Classes
{
    public class BcUsers
    {
        private readonly DbSingleton myDb;
        private readonly LookUp lookup;
        private static BcUsers? instance = null;

        public Base UsersById(string id)
        {
            return myDb.UserById(id);
        }
        public Base UserssSearch(string username, string email)
        {
            return myDb.UsersSearch(username, email);
        }
        public Base UsersDelete(string list)
        {  
            return myDb.UsersDelete(list); 
        }
        public bool UserEdit(string UserName, string Email, string IsActive, string RoleId, string id)
        {
            return myDb.UserEdit(UserName, Email, IsActive, RoleId, id);
        }

        public Base UserAdd(string userName, string password, string email, bool isActive, string roleId)
        {
            return myDb.UserAdd(userName, password, email, isActive, roleId);  
        }
        public BcUsers(DbSingleton db, LookUp lookUp)
        {
            myDb = db;
            lookup = lookUp;
        }
        public static BcUsers Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new BcUsers(DbSingleton.Instance, LookUp.Instance);
                }
                return instance;
            }
        }
    }
}
