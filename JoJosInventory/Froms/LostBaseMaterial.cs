using JoJosInventory.Classes;
using JoJosInventory.Data;

namespace JoJosInventory.Froms
{
    public partial class LostBaseMaterial : Form
    {
        LookUp lookup = LookUp.Instance;
        BcRaw Raw = BcRaw.Instance;
        int Id;
        string NamE;
        string Sku;
        BcLogin lg = BcLogin.Instance;
        public LostBaseMaterial(int id, string name, string sku, DateTime? dtDue, string Qty) //legacy from edit 
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
            cmbCategory.DataSource = lookup.RawCategories;
            cmbSku.DataSource = lookup.RawSku;
            Id = id;
            NamE = name;
            Sku = sku;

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

            // Avisar cuando la merma supera el stock, pero dejar continuar: el operador puede
            // haber perdido más de lo que el sistema cree. Antes no había ninguna comprobación
            // y CurrentAmount quedaba en negativo sin rastro.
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

            // Descuento relativo en SQL, no escritura absoluta: BaseMaterialEdit escribía
            // CurrentAmount = (a-b) con un valor 'a' leído al abrir el formulario, pisando
            // cualquier movimiento ocurrido mientras tanto. Además borraba la fecha de vencimiento.
            Base bs = Raw.BaseMaterialIncreaseOrdecrease(Id, b.ToString(), "-");
            this.Cursor = Cursors.Default;
            if (bs.error)
            {
                MessageBox.Show(bs.message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // sin descuento no se registra la merma: dejaría un registro sin movimiento
            }

            bs = Raw.LostBaseMaterialAdd(Id.ToString(), b.ToString(), lg.Id, new DateOnly(dpDue.Value.Year, dpDue.Value.Month, dpDue.Value.Day), txtComments.Text);
            this.Cursor = Cursors.Default;
            if (bs.error)
            {
                // El stock ya se descontó; revertirlo para no dejar las dos tablas desalineadas.
                Base undo = Raw.BaseMaterialIncreaseOrdecrease(Id, b.ToString(), "+");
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
