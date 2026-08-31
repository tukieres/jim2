
using JoJosInventory.Classes;

namespace JoJosInventory.Data
{
    public class LookUp
    {        
        private static LookUp? instance = null;
        private readonly DbSingleton myDb;

        public List<string> RawCategories { get; set; }
        public List<string> RawSku { get; set; }
        public List<string> City { get; set; }
        public Dictionary<int, string> OrderStatusType { get; set; }
        public Dictionary<int, string> Customers { get; set; }
        public Dictionary<int, string> Orders { get; set; }
        public Dictionary<int, string> OrdersItemStatus { get; set; }
        public Dictionary<int, string> ManufacturingOrdersStatusType { get; set; }
        public Dictionary<int, string> Roles { get; set; }

        public LookUp(DbSingleton db)
        {
            myDb = db;
            Base myResult = myDb.RawCategoryGetList();

            if (myResult.objet is List<object>)
            {
                List<object> listMain = (List<object>)myResult.objet;

                if (listMain.Count > 0 && listMain[0] is List<string>)
                {
                    RawCategories = ((List<string>)listMain[0]).ToList();
                }

                if (listMain.Count > 1 && listMain[1] is List<string>)
                {
                    RawSku = ((List<string>)listMain[1]).ToList();
                }

                if (listMain.Count > 2 && listMain[2] is List<string>)
                {
                    City = ((List<string>)listMain[2]).ToList();
                }

                if (listMain.Count > 3 && listMain[3] is Dictionary<int, string>)
                {
                    OrderStatusType = (Dictionary<int, string>)listMain[3];
                }

                if (listMain.Count > 4 && listMain[4] is Dictionary<int, string>)
                {
                    Customers = (Dictionary<int, string>)listMain[4];
                }

                if (listMain.Count > 5 && listMain[5] is Dictionary<int, string>)
                {
                    Orders = (Dictionary<int, string>)listMain[5];
                }

                if (listMain.Count > 6 && listMain[6] is Dictionary<int, string>)
                {
                    OrdersItemStatus = (Dictionary<int, string>)listMain[6];
                }

                if (listMain.Count > 7 && listMain[7] is Dictionary<int, string>)
                {
                    ManufacturingOrdersStatusType = (Dictionary<int, string>)listMain[7];
                }

                if (listMain.Count > 8 && listMain[8] is Dictionary<int, string>)
                {
                    Roles = (Dictionary<int, string>)listMain[8];
                }

            }
        }

        public event EventHandler event_UpdateLookUp;

        protected virtual void OnEvent_UpdateLoopUp(EventArgs e)
        {
            event_UpdateLookUp?.Invoke(this, e);
        }

        public void UpdateLookUp()
        {
            try
            {
                Base myResult = myDb.RawCategoryGetList();
                if (myResult.objet is List<object>)
                {
                    List<object> listMain = (List<object>)myResult.objet;

                    if (listMain.Count > 0 && listMain[0] is List<string>)
                    {
                        RawCategories = ((List<string>)listMain[0]).ToList();
                    }

                    if (listMain.Count > 1 && listMain[1] is List<string>)
                    {
                        RawSku = ((List<string>)listMain[1]).ToList();
                    }

                    if (listMain.Count > 2 && listMain[2] is List<string>)
                    {
                        City = ((List<string>)listMain[2]).ToList();
                    }

                    if (listMain.Count > 3 && listMain[3] is Dictionary<int, string>)
                    {
                        OrderStatusType = (Dictionary<int, string>)listMain[3];
                    }

                    if (listMain.Count > 4 && listMain[4] is Dictionary<int, string>)
                    {
                        Customers = (Dictionary<int, string>)listMain[4];
                    }

                    if (listMain.Count > 5 && listMain[5] is Dictionary<int, string>)
                    {
                        Orders = (Dictionary<int, string>)listMain[5];
                    }
                }
            }
            catch (Exception ex)
            {
                // El fallo se tragaba en silencio y aun así se disparaba el evento de "lookup
                // actualizado", así que los combos quedaban con datos viejos presentados como
                // recién refrescados — y esos valores se escriben después a la base de datos.
                LastError = ex.Message;
                return;
            }
            LastError = null;
            OnEvent_UpdateLoopUp(new EventArgs());
        }

        /// <summary>
        /// Mensaje del último refresco fallido, o null si el último refresco fue correcto.
        /// Las listas conservan los datos del último refresco bueno.
        /// </summary>
        public string? LastError { get; private set; }

        public static LookUp Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new LookUp(DbSingleton.Instance);
                }
                return instance;
            }
        }
    }
}
