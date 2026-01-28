using JoJosInventory.Classes;
using JoJosInventory.Controls;
using JoJosInventory.Data;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.Logging;
using System.Data;
using System.Xml.Linq;

namespace JoJosInventory.Froms
{
    public partial class ModalUserAdmin : Form
    {
        BcLogin lg = BcLogin.Instance;
        LookUp lookup = LookUp.Instance;
        BcUsers users = BcUsers.Instance;
        int Id, RoleId;
        string UserName, Email, Role;
        bool IsActive;
        AdminUsers AU;

        public ModalUserAdmin(int id, AdminUsers au)
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
            Id = id;
            AU= au;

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
            int ia = 0;
            if (chkActive.Checked) { ia =1; }
            if (users.UserEdit(txtUserName.Text, txtEmail.Text, ia.ToString(), cmbRoles.SelectedValue.ToString(), Id.ToString()))
            {
                MessageBox.Show("Data set successfully", "User", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (lg.Id == Id.ToString())
                {
                    lg.Username = txtUserName.Text;
                    lg.Email = txtEmail.Text;
                }
                AU.searchFilters();
                this.Close();
            }
            else
            {
                MessageBox.Show("Problems setting Username or password. Please try later", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            if (txtPassword.Text.Length > 5 && txtRePassword.Text.Length > 5 && txtRePassword.Text == txtPassword.Text)
            {
                btnReset.Enabled = true;
            }
            else
            {
                btnReset.Enabled = false;
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            if (lg.SetNewPassword(Id.ToString(), txtPassword.Text))
            {
                MessageBox.Show("New password created successfully", "New password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
            }
            else
            {
                MessageBox.Show("Problems creating a new password. Please try later", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            this.Cursor = Cursors.Default;
        }

        private void ModalUserAdmin_Load(object sender, EventArgs e)
        {
            Cursor.Equals(Cursors.WaitCursor);
            DataTable dtb = (DataTable)users.UsersById(Id.ToString()).objet;
            if (dtb != null)
            {
                foreach (DataRow dr in dtb.Rows)
                {
                    Id= Int16.Parse(dr[0].ToString());
                    UserName = dr[1].ToString();
                    Email = dr[2].ToString();
                    IsActive = dr[3] != DBNull.Value && (bool)dr[3];
                    RoleId = Int16.Parse(dr[4].ToString());
                    Role = dr[5].ToString();

                    cmbRoles.SelectedValue = RoleId;
                    txtEmail.Text = Email;
                    txtUserName.Text = UserName;
                    chkActive.Checked = IsActive;
                }
            }
            Cursor.Equals(Cursors.Default);
        }
    }
}
