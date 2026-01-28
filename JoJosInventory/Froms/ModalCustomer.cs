using JoJosInventory.Classes;
using JoJosInventory.Controls;
using JoJosInventory.Data;
using System.Data;

namespace JoJosInventory.Froms
{
    public partial class ModalCustomer : Form
    {
        BcCustomers customer = BcCustomers.Instance;
        LookUp lookup = LookUp.Instance;
        int Id;
        string store, Email, City;        
        Customers CU;

        public ModalCustomer(int id, Customers cu)
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
            Id = id;
            CU = cu;
            cmbCity.DataSource = lookup.City;            
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            if (customer.CustomerEdit(txtStore.Text, txtEmail.Text, Id.ToString(), cmbCity.Text))
            {
                MessageBox.Show("Data set successfully", "Customer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CU.searchFilters();
                this.Close();
            }
            else
            {
                MessageBox.Show("Problems updating customer. Please try later", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            Cursor.Equals(Cursors.WaitCursor);
            DataTable dtb = (DataTable)customer.CustomerById(Id.ToString()).objet;
            if (dtb != null)
            {
                foreach (DataRow dr in dtb.Rows)
                {
                    Id = Int16.Parse(dr[0].ToString());
                    store = dr[1].ToString();
                    Email = dr[2].ToString();
                    City = dr[4].ToString();
                    txtEmail.Text = Email;
                    txtStore.Text = store;
                    cmbCity.SelectedIndex= cmbCity.FindStringExact(City);
                }
            }
            Cursor.Equals(Cursors.Default);
        }
    }
}
