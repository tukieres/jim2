namespace JoJosInventory.Controls
{
    public partial class ManufactureOrdersBase : UserControl
    {
        ManufactureOrders Mo = new Controls.ManufactureOrders();
        public ManufactureOrdersBase()
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
            Mo.Dock = DockStyle.Fill;
            ShowCo();
        }

        public void ShowCo()
        {
            this.Controls.Add(Mo);
            Mo.searchFilters();
        }

        public void ShowEdit(int id)
        {
            PrintedProductsEdit Pe = new PrintedProductsEdit(id);
            Pe.Dock = DockStyle.Fill;
            this.Controls.Add(Pe);

        }
        public void searchFilters()
        {
            Mo.searchFilters();
        }



    }
}
