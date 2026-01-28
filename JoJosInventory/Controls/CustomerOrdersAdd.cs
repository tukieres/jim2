using JoJosInventory.Classes;
using JoJosInventory.Data;
using System.Data;
namespace JoJosInventory.Controls
{
    public partial class CustomerOrdersAdd : UserControl
    {
        BcCustomerOrder corder = BcCustomerOrder.Instance;
        LookUp lookup = LookUp.Instance;
        BcLogin login = BcLogin.Instance;
        public CustomerOrdersAdd()
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
            
            lookup.event_UpdateLookUp += lookup_events_Lookup;
            SetCmbs();

        }
        private void SetCmbs()
        {
            string s = cmbCustomer.Text;
            cmbCustomer.DataSource = new BindingSource(lookup.Customers, null);
            cmbCustomer.DisplayMember = "Value";
            cmbCustomer.ValueMember = "Key";
            cmbCustomer.Text = s;

            /*s = cmbStatus.Text;
            cmbStatus.DataSource = new BindingSource(lookup.OrderStatusType, null);
            cmbStatus.DisplayMember = "Value";
            cmbStatus.ValueMember = "Key";
            cmbStatus.Text = s;*/

            s = cmbStatus.Text;
            var dataSource = lookup.OrderStatusType.Where(item => item.Key != 3).ToList();
            cmbStatus.DataSource = new BindingSource(dataSource, null);
            cmbStatus.DisplayMember = "Value";
            cmbStatus.ValueMember = "Key";
            cmbStatus.Text = s;


        }

        private void lookup_events_Lookup(object sender, EventArgs e)
        {
            SetCmbs();            
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            CloseMe(-1);
        }

        private void CloseMe(int id)
        {
            CustomerOrdersBase cob = (CustomerOrdersBase)this.Parent;
            this.Parent.Controls.Remove(this);
            if (id == -1)
            {
                cob.ShowCo();
            }
            else
            {
                cob.ShowEdit(id);
            }
            this.Dispose();
        }

        private void label_Click(object sender, EventArgs e)
        {
            CloseMe(-1);
        }

        private void lblBack_MouseEnter(object sender, EventArgs e)
        {
            Cursor = Cursors.Hand;
        }

        private void lblBack_MouseLeave(object sender, EventArgs e)
        {
            Cursor = Cursors.Default;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            Base co = corder.CustomerOrderAdd(cmbCustomer.SelectedValue.ToString(), "1", txtOrderSource.Text, DateOnly.FromDateTime(dpDate.Value).ToString(), cmbStatus.SelectedValue.ToString(), txtComments.Text, login.Id);                
            this.Cursor = Cursors.Default;
            if (!co.error)
            {
                DataTable dt = (DataTable)co.objet;
                int Value = Convert.ToInt32(dt.Rows[0][0]);

                Button btn = (Button)sender;
                CloseMe(btn.Tag.ToString() == "1" ? Value : -1);
            }
            else
            {
                MessageBox.Show(co.message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void PrintedProductsAdd_Load(object sender, EventArgs e)
        {
            cmbStatus.Text = string.Empty;
            cmbCustomer.Text = string.Empty;
        }
        private void cmbCategory_TextChanged(object sender, EventArgs e)
        {
            if ( cmbStatus.Text.Length > 0 && cmbCustomer.Text.Length > 0 && txtOrderSource.Text.Length > 0 && dpDate.Value.ToString().Length > 0)
            {
                btnAdd.Enabled = true;
                btnAddEdit.Enabled = true;
            }
            else
            {
                btnAdd.Enabled = false;
                btnAddEdit.Enabled = false;
            }
        }
    }
}
