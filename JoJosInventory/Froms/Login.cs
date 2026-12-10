using JoJosInventory.Classes;
using JoJosInventory.Data;

namespace JoJosInventory.Froms
{
    public partial class Login : Form
    {
        DbSingleton myDb = DbSingleton.Instance;
        BcLogin login = BcLogin.Instance;
        public Login()
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
        }

        private void TryLogin()
        {
            this.Cursor = Cursors.WaitCursor;
            // btnLogin.Enabled va primero para que corte antes de autenticar: al revés, se
            // validaban las credenciales y se dejaba la sesión cargada aunque el botón
            // estuviera deshabilitado (Enter en los textbox llama aquí sin mirar el botón).
            if (btnLogin.Enabled && login.SignIn(txtUserName.Text, txtPassword.Text))
            {
                MainForm newMain = new MainForm();
                newMain.FormClosed += new FormClosedEventHandler(NewMain_FormClosed);
                newMain.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("User and password error", "Authentication failured", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            this.Cursor = Cursors.Default;
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            TryLogin();
        }
        private void NewMain_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnForgot_Click(object sender, EventArgs e)
        {
            recoveryPassword newRecovery = new recoveryPassword();
            newRecovery.FormClosed += new FormClosedEventHandler(NewRecovery_FormClosed);
            newRecovery.Show();
            this.Hide();
        }
        private void NewRecovery_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Show();
        }

        private void txtUserName_TextChanged(object sender, EventArgs e)
        {
            if (txtUserName.Text.Length > 4 && txtPassword.Text.Length > 4)
            { btnLogin.Enabled = true; }
            else { btnLogin.Enabled = false; }
        }

        private async void Login_Load(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            // Antes se comprobaba la red con un ping a 8.8.8.8, pero muchas redes bloquean ICMP
            // y el login se cerraba aunque hubiera conexión. Lo que importa es llegar a esta API.
            string? result = await UtilityClass.GetApiDataAsync("http://15.204.8.66/credentials");
            if (string.IsNullOrEmpty(result))
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show("There is no connection to the network,\r\nPlease try again later", "No network connection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
                return;
            }
            result = EncryptionHelper.DecryptString(result);
            //myDb.CreateConnection("Server=15.204.8.66;Database=jojosInventory;User Id=jim;Password=Jim123456++;");
            myDb.CreateConnection(result.ToString());
            this.Cursor = Cursors.Default;
        }

        private void Login_FormClosed(object sender, FormClosedEventArgs e)
        {
            myDb.CloseConnection();
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TryLogin();
            }
        }
    }
}
