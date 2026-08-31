using JoJosInventory.Classes;
using JoJosInventory.Data;

namespace JoJosInventory.Froms
{
    public partial class ModalEditBaseMaterial : Form
    {
        LookUp lookup = LookUp.Instance;
        BcRaw Raw = BcRaw.Instance;
        int Id;
        string NamE;
        string Sku;
        string QtyOriginal; // cantidad tal como se cargó, para no reescribirla si no se tocó
        public ModalEditBaseMaterial(int id, string name, string sku, DateTime? dtDue, string Qty)
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
            cmbCategory.DataSource = lookup.RawCategories;
            cmbSku.DataSource = lookup.RawSku;
            Id = id;
            NamE = name;
            Sku = sku;
            if (dtDue == null) chkDue.Checked = false;
            else
            {
                chkDue.Checked = true;
                dpDue.Value = (DateTime)dtDue;
            }

            txtQuantity.Text = Qty;
            QtyOriginal = Qty;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Solo reescribir CurrentAmount si el usuario realmente cambió la cantidad. Guardar
            // el formulario con la cantidad intacta reescribía el valor leído al abrirlo,
            // revirtiendo en silencio cualquier movimiento de stock ocurrido mientras tanto.
            bool qtyChanged = txtQuantity.Text.Trim() != (QtyOriginal ?? string.Empty).Trim();

            this.Cursor = Cursors.WaitCursor;
            Base bs = Raw.BaseMaterialEdit(Id, cmbCategory.Text, cmbSku.Text, chkDue.Checked ? DateOnly.FromDateTime(dpDue.Value) : null, txtQuantity.Text, qtyChanged);
            this.Cursor = Cursors.Default;
            if (!bs.error)
            {
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show(bs.message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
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
            if (txtQuantity.Text.Length > 0 && cmbSku.Text.Length > 0 && cmbCategory.Text.Length > 0)
            {
                btnSave.Enabled = true;
            }
            else
            {
                btnSave.Enabled = false;
            }
        }

        private void chkDue_CheckedChanged(object sender, EventArgs e)
        {
            dpDue.Enabled = chkDue.Checked;
        }
    }
}
