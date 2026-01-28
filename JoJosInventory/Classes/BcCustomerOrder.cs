using JoJosInventory.Data;
using System.Drawing;
using System.Windows.Forms.Design.Behavior;

namespace JoJosInventory.Classes
{
    public class BcCustomerOrder
    {
        DbSingleton myDb = DbSingleton.Instance;
        private static BcCustomerOrder? instance = null;
        private BcCustomerOrder()
        {
        }
        public static BcCustomerOrder Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new BcCustomerOrder();
                }
                return instance;
            }
        }
        public Base CustomerOrderId(int id)
        {
            return myDb.CustomerOrderId(id);
        }
        /*public Base ManufactureOrderCreate(string UserId, string ProductId, string Date, string StatusId, string Quantity)
        {
            return myDb.ManufactureOrderCreate(UserId, ProductId, Date, StatusId, Quantity);                
        }
        public Base ManufactureOrder_MappingCreate(string IdOrder, string ManufactureOrderId)
        {
            return myDb.ManufactureOrder_MappingCreate(IdOrder, ManufactureOrderId);
        }
        public Base ManufactureOrder_RawMaterialUpdate(string IdRaw, string Valor)
        {
            return myDb.ManufactureOrder_RawMaterialUpdate(IdRaw, Valor);
        }
        public Base ManufactureOrder_OrderItemUpdate(string OrderItemId)
        {
            return myDb.ManufactureOrder_OrderItemUpdate(OrderItemId);
        }
        public Base ManufactureCustomerOrderCalculator(string ProductId, string OrderID)
        {
            return myDb.ManufactureCustomerOrderCalculator(ProductId, OrderID);
        }*/
        public Base CustomerOrdersEdit(string OrderId, string ExternalId, string Date, string StatusId, string Comments, string UserId, string lista, string CustomerId)
        {
            return myDb.CustomerOrdersEdit(OrderId, ExternalId, Date, StatusId, Comments, UserId, lista, CustomerId);
        }
        public Base CustomerOrderAdd(string CustomerId, string OrderNumber, string? ExternalId, string Date, string StatusId, string Comments, string UserId)
        {
            return myDb.CustomerOrderAdd(CustomerId, OrderNumber, ExternalId, Date, StatusId, Comments, UserId);
        }
        public Base CustomerOrderDefinition(int id)
        {
            return myDb.CustomerOrderDefinition(id);
        }
        public Base CustomerOrdersSearch(string? topCount, string? email, string? date, string? status, string? Order, string? Source)
        {
            return myDb.CustomerOrdersSearch(topCount,email,date,status,Order,Source);
        }
        public Base CustomerOrdersDelete(string list)
        {
            return myDb.CustomerOrdersDelete(list);
        }

    }
}
