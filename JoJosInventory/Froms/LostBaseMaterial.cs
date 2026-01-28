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
            this.Cursor = Cursors.WaitCursor;
            Base bs = Raw.BaseMaterialEdit(Id, cmbCategory.Text, cmbSku.Text, null, (a-b).ToString());
            this.Cursor = Cursors.Default;
            if (!bs.error)
            {
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show(bs.message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            bs = Raw.LostBaseMaterialAdd(Id.ToString(), b.ToString(), lg.Id, new DateOnly(dpDue.Value.Year, dpDue.Value.Month, dpDue.Value.Day), txtComments.Text);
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
