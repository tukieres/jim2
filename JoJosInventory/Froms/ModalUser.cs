using JoJosInventory.Classes;
using JoJosInventory.Data;
using Microsoft.VisualBasic.Logging;

namespace JoJosInventory.Froms
{
    public partial class ModalUser : Form
    {
        BcLogin lg = BcLogin.Instance;
        MainForm Mf;

        public ModalUser(MainForm mf)
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
            txtUserName.Text = lg.Username;
            txtEmail.Text = lg.Email;


            Mf = mf;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            if (lg.SetUserNameEmail(txtUserName.Text,txtEmail.Text,lg.Id))
            {
                MessageBox.Show("Username or Email set successfully", "Username", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lg.Username = txtUserName.Text;
                lg.Email = txtEmail.Text;
                Mf.RefreshUser();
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

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Mf.Close();
            this.Close();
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
            
            if (lg.SetNewPassword(lg.Id, txtPassword.Text))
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
    }
}
