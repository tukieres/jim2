using JoJosInventory.Classes;
using JoJosInventory.Data;

namespace JoJosInventory.Froms
{
    public partial class ModalCustomerAdd : Form
    {
        BcLogin lg = BcLogin.Instance;
        LookUp lookup = LookUp.Instance;
        BcCustomers customer = BcCustomers.Instance;

        public ModalCustomerAdd()
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
            cmbCity.DataSource = lookup.City;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            string password = UtilityClass.GenerateRandomString();
            Base bs = customer.CustomerAdd(txtStore.Text, txtEmail.Text,cmbCity.Text) as Base;
            if (bs.error == false)
            {
                MessageBox.Show("Customer has been created..!", "Customer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(bs.message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            this.Cursor = Cursors.Default;
        }


        private void txtUserEmail_TextChanged(object sender, EventArgs e)
        {
            if (UtilityClass.IsValidEmail(txtEmail.Text) && txtStore.Text.Length > 3)
            {
                btnSave.Enabled = true;
            }
            else
            {
                btnSave.Enabled = false;
            }
        }
        

        private void ModalUserAdmin_Load(object sender, EventArgs e)
        {
            //empty
        }
    }
}
