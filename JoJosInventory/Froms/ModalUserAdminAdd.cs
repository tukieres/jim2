using JoJosInventory.Classes;
using JoJosInventory.Controls;
using JoJosInventory.Data;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Logging;
using System.Data;
using System.Xml.Linq;

namespace JoJosInventory.Froms
{
    public partial class ModalUserAdminAdd : Form
    {
        BcLogin lg = BcLogin.Instance;
        LookUp lookup = LookUp.Instance;
        BcUsers users = BcUsers.Instance;
        AdminUsers AU;

        public ModalUserAdminAdd()
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();

            string s = cmbRoles.Text;
            cmbRoles.DataSource = new BindingSource(lookup.Roles, null);
            cmbRoles.DisplayMember = "Value";
            cmbRoles.ValueMember = "Key";
            cmbRoles.Text = s;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            string password = UtilityClass.GenerateRandomString();
            Base bs = users.UserAdd(txtUserName.Text, UtilityClass.CreateMD5(password), txtEmail.Text, chkActive.Checked, cmbRoles.SelectedValue.ToString()) as Base;
            if (bs.error == false)
            {
                MessageBox.Show("User has been created, with password: " + password + ", please set a new password when login", "User", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            if (UtilityClass.IsValidEmail(txtEmail.Text) && txtUserName.Text.Length > 3)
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
