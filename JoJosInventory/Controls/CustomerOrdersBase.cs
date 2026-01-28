namespace JoJosInventory.Controls
{
    public partial class CustomerOrdersBase : UserControl
    {
        CustomerOrders Co = new Controls.CustomerOrders();
        public CustomerOrdersBase()
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
            Co.Dock = DockStyle.Fill;
            ShowCo();
        }

        public void ShowCo()
        {
            this.Controls.Add(Co);
            Co.searchFilters();
        }

        public void ShowEdit(int id)
        {
            CustomerOrderEdit Ce = new CustomerOrderEdit(id);
            Ce.Dock = DockStyle.Fill;
            this.Controls.Add(Ce);

        }
        public void searchFilters()
        {            
            this.Controls.Clear();
            ShowCo();
            //Co.searchFilters();
        }


    }
}
