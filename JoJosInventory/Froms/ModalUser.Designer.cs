namespace JoJosInventory.Froms
{
    partial class ModalUser
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnCancel = new Button();
            btnSave = new Button();
            txtEmail = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtUserName = new TextBox();
            txtPassword = new TextBox();
            txtRePassword = new TextBox();
            btnReset = new Button();
            btnLogout = new Button();
            SuspendLayout();
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Red;
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(194, 287);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(87, 30);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "&Close";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Navy;
            btnSave.Enabled = false;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(194, 107);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(87, 30);
            btnSave.TabIndex = 2;
            btnSave.Text = "&Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(12, 75);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "Email";
            txtEmail.Size = new Size(270, 23);
            txtEmail.TabIndex = 1;
            txtEmail.TextChanged += txtUserEmail_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(65, 15);
            label1.TabIndex = 6;
            label1.Text = "User Name";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 58);
            label2.Name = "label2";
            label2.Size = new Size(36, 15);
            label2.TabIndex = 7;
            label2.Text = "Email";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 149);
            label3.Name = "label3";
            label3.Size = new Size(57, 15);
            label3.TabIndex = 8;
            label3.Text = "Password";
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(12, 27);
            txtUserName.Name = "txtUserName";
            txtUserName.PlaceholderText = "UserName";
            txtUserName.Size = new Size(270, 23);
            txtUserName.TabIndex = 0;
            txtUserName.TextChanged += txtUserEmail_TextChanged;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(12, 167);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.PlaceholderText = "Password";
            txtPassword.Size = new Size(270, 23);
            txtPassword.TabIndex = 3;
            txtPassword.TextChanged += txtPassword_TextChanged;
            // 
            // txtRePassword
            // 
            txtRePassword.Location = new Point(12, 201);
            txtRePassword.Name = "txtRePassword";
            txtRePassword.PasswordChar = '*';
            txtRePassword.PlaceholderText = "Re-Password";
            txtRePassword.Size = new Size(270, 23);
            txtRePassword.TabIndex = 4;
            txtRePassword.TextChanged += txtPassword_TextChanged;
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.Navy;
            btnReset.Enabled = false;
            btnReset.ForeColor = Color.White;
            btnReset.Location = new Point(156, 236);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(125, 30);
            btnReset.TabIndex = 5;
            btnReset.Text = "&Reset Password";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.Navy;
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(100, 287);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(87, 30);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "&Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // ModalUser
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(296, 329);
            ControlBox = false;
            Controls.Add(btnReset);
            Controls.Add(txtRePassword);
            Controls.Add(btnLogout);
            Controls.Add(txtPassword);
            Controls.Add(txtUserName);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtEmail);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "ModalUser";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "My Account";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCancel;
        private Button btnSave;
        private TextBox txtEmail;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtUserName;
        private TextBox txtPassword;
        private TextBox txtRePassword;
        private Button btnReset;
        private Button btnLogout;
    }
}