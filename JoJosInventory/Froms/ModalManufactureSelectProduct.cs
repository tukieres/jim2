
namespace JoJosInventory.Froms
{
    public partial class ModalManufactureSelectProduct : Form
    {
        Controls.ManufacturePrintedProducts Mp = new Controls.ManufacturePrintedProducts();
        public ModalManufactureSelectProduct()
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
            Mp.Dock = DockStyle.Fill;
            this.Controls.Add( Mp );
        }
    }
}
