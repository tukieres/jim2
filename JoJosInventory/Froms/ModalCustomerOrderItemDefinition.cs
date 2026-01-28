using JoJosInventory.Classes;
using JoJosInventory.Controls;
using JoJosInventory.Data;

namespace JoJosInventory.Froms
{
    public partial class ModalCustomerOrderItemDefinition : Form
    {
        int Id;
        CustomerOrderEdit Coe;
        LookUp lookup = LookUp.Instance;
        public ModalCustomerOrderItemDefinition(string? cat, string? sku, string? qty, int id, int? StatusId, CustomerOrderEdit coe)
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
            lblCat.Text = cat;
            lblSku.Text = sku;
            txtQty.Text = qty;

            cmbStatus.DataSource = new BindingSource(lookup.OrdersItemStatus, null);
            cmbStatus.DisplayMember = "Value";
            cmbStatus.ValueMember = "Key";
            if (StatusId != null) cmbStatus.SelectedValue = StatusId;

            Id = id;
            Coe = coe;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = UtilityClass.Quantity_KeyPress(e);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Coe.UpdateDgv(Id, txtQty.Text, cmbStatus.SelectedValue.ToString(), cmbStatus.Text);
            this.DialogResult = DialogResult.OK;
        }

        private void txtQty_TextChanged(object sender, EventArgs e)
        {
            string h = (cmbStatus.SelectedValue == null) ? "-2" : cmbStatus.SelectedIndex.ToString();
            if (h != "-2")
            {
                if (txtQty.Text.Length > 0 && h != "0")
                {
                    btnSave.Enabled = true;
                }
                else
                {
                    btnSave.Enabled = false;
                }

                if (txtQty.Text.Length == 0 && h == "0")
                {
                    btnSave.Enabled = true;
                }
            }
        }
    }
}
