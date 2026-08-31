using JoJosInventory.Controls;
using JoJosInventory.Data;
using System.Windows.Forms.Design.Behavior;

namespace JoJosInventory.Classes
{
    public class BcManufactureOrder
    {
        DbSingleton myDb = DbSingleton.Instance;
        private static BcManufactureOrder? instance = null;
        private BcManufactureOrder()
        {
        }

        // Unidad de trabajo. Guardar una orden de manufactura toca cinco tablas desde varios
        // bucles de la UI; envolver la secuencia evita que un fallo a mitad deje unas filas
        // aplicadas y otras no. Alcanza a todas las clases Bc porque comparten el DbSingleton.
        public Base BeginWork() { return myDb.BeginWork(); }
        public Base CommitWork() { return myDb.CommitWork(); }
        public void RollbackWork() { myDb.RollbackWork(); }
        public static BcManufactureOrder Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new BcManufactureOrder();
                }
                return instance;
            }
        }
        public Base ManufactureOrderGetOrderById(string ManufactureOrderId)
        { 
            return myDb.ManufactureOrderGetOrderById(ManufactureOrderId);
        }
        public Base ManufactureOrderGetOrderItemsByProduct(string ProductId)
        {
            return myDb.ManufactureOrderGetOrderItemsByProduct(ProductId);
        }
        public Base ManufactureOrderGetOrderItemsByProductEdit(string ProductId, string ManufactureId,string Sstatus)
        {
            return myDb.ManufactureOrderGetOrderItemsByProductEdit(ProductId,ManufactureId,Sstatus);
        }
        public Base ManufactureOrdersDelete2(string list)
        {
            return myDb.ManufactureOrdersDelete2(list);
        }
        public Base ManufactureOrdersDelete(string list)
        {
            return myDb.ManufactureOrdersDelete(list);
        }
        public Base ManufactureOrderCreate(string UserId, string ProductId, string Date, string StatusId, string Quantity)
        {
            return myDb.ManufactureOrderCreate(UserId, ProductId, Date, StatusId, Quantity);                
        }
        
        public Base ManufactureOrderUpdate(string UserId, string Date, string? FinishDate, string StatusId, string Quantity, string MOrderId)
        {
            return myDb.ManufactureOrderUpdate(UserId, Date, FinishDate, StatusId, Quantity, MOrderId);
        }        
        public Base ManufactureOrder_MappingClear(string ManufactureOrderId)
        {
            return myDb.ManufactureOrder_MappingClear(ManufactureOrderId);
        }
        public Base ManufactureOrder_MappingCreate(string IdOrder, string ManufactureOrderId, string ProductId)
        {
            return myDb.ManufactureOrder_MappingCreate(IdOrder, ManufactureOrderId, ProductId);
        }
        public Base ManufactureOrder_RawMaterialUpdate(string MOrderId, string IdRaw, string Valor, string action)
        {
            return myDb.ManufactureOrder_RawMaterialUpdate(MOrderId, IdRaw, Valor, action);
        }
        public Base ManufactureOrder_RawMaterialReserve(string MOrderId, string IdRaw, string Valor)
        {
            return myDb.ManufactureOrder_RawMaterialReserve(MOrderId, IdRaw, Valor);
        }
        public Base ManufactureOrder_OrderItemUpdate(string OrderId, string ProdcutId)
        {
            return myDb.ManufactureOrder_OrderItemUpdate(OrderId, ProdcutId);
        }

        public Base ManufactureOrder_OrderItemUpdate(string OrderItemId, int UpdateTo)
        {
            return myDb.ManufactureOrder_OrderItemUpdate(OrderItemId, UpdateTo);
        }
        public Base ManufactureCustomerOrderCalculator(string ProductId, string OrderID)
        {
            return myDb.ManufactureCustomerOrderCalculator(ProductId, OrderID);
        }
        public Base ManufactureCustomerOrderCalculator(string ProductId)
        {
            return myDb.ManufactureCustomerOrderCalculator(ProductId);
        }
        public Base ManufactureOrdersSearch(string? topCount, string Category, string SKU, string CITY, string StatusM, string? Received, string? Finished)
        {
            return myDb.ManufactureOrdersSearch(topCount, Category, SKU, CITY, StatusM, Received, Finished);
        }

    }
}
