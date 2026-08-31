using JoJosInventory.Classes;
using JoJosInventory.Data;

namespace JoJosInventory.Froms
{
    public partial class LostPrintedModal : Form
    {
        LookUp lookup = LookUp.Instance;
        BcPrinted printed = BcPrinted.Instance;
        int Id;
        string NamE;
        string Sku;
        string City;
        BcLogin lg = BcLogin.Instance;
        public LostPrintedModal(int id, string name, string sku, string city, string Qty) //legacy from edit 
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
            Id = id;
            NamE = name;
            Sku = sku;
            City = city;
            txtQuantity.Text = Qty;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int a = Int32.Parse(txtQuantity.Text);
            int b = Int32.Parse(txtLost.Text);

            // Avisar cuando la merma supera el stock, pero dejar continuar. Ver la nota
            // equivalente en LostBaseMaterial.btnSave_Click.
            if (b > a)
            {
                DialogResult confirm = MessageBox.Show(
                    string.Format("The loss ({0}) is greater than the recorded stock ({1}).\r\n\r\nStock will go negative by {2}. Continue?", b, a, b - a),
                    "Loss exceeds stock", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (confirm != DialogResult.Yes)
                {
                    return;
                }
            }

            this.Cursor = Cursors.WaitCursor;
            Base bs = printed.PrintedProductsIncreaseOrdecrease(Id, b.ToString(), "-");
            this.Cursor = Cursors.Default;
            if (bs.error)
            {
                MessageBox.Show(bs.message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // sin descuento no se registra la merma: dejaría un registro sin movimiento
            }

            bs = printed.LostPrintedProductsAdd(Id.ToString(), b.ToString(), lg.Id, new DateOnly(dpDue.Value.Year, dpDue.Value.Month, dpDue.Value.Day), txtComments.Text);
            this.Cursor = Cursors.Default;
            if (bs.error)
            {
                // El stock ya se descontó; revertirlo para no dejar las dos tablas desalineadas.
                Base undo = printed.PrintedProductsIncreaseOrdecrease(Id, b.ToString(), "+");
                string detail = undo.error
                    ? "\r\n\r\nWARNING: the stock was already reduced and could not be restored. Adjust it manually."
                    : "\r\n\r\nThe stock change was rolled back.";
                MessageBox.Show(bs.message + detail, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.DialogResult = DialogResult.OK;
        }

        private void txtQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = UtilityClass.Quantity_KeyPress(e);
        }

        private void ModalEditBaseMaterial_Load(object sender, EventArgs e)
        {
            cmbCategory.Text = NamE;
            cmbSku.Text = Sku;
            cmbCity.Text = City;   
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            if (txtQuantity.Text.Length > 0 && cmbSku.Text.Length > 0 && cmbCategory.Text.Length > 0 && txtLost.Text.Length > 0)
            {
                btnSave.Enabled = true;
            }
            else
            {
                btnSave.Enabled = false;
            }
        }
    }
}
