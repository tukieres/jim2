namespace JoJosInventory.Controls
{
    partial class CustomerOrdersAdd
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnHeader = new Panel();
            lblBack = new Label();
            btnAdd = new Button();
            btnAddEdit = new Button();
            label1 = new Label();
            pnMain = new Panel();
            dpDate = new DateTimePicker();
            label8 = new Label();
            txtOrderSource = new TextBox();
            label6 = new Label();
            txtComments = new TextBox();
            cmbCustomer = new ComboBox();
            cmbStatus = new ComboBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            panel1 = new Panel();
            label11 = new Label();
            pnHeader.SuspendLayout();
            pnMain.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pnHeader
            // 
            pnHeader.BackColor = Color.Gray;
            pnHeader.Controls.Add(lblBack);
            pnHeader.Controls.Add(btnAdd);
            pnHeader.Controls.Add(btnAddEdit);
            pnHeader.Controls.Add(label1);
            pnHeader.Dock = DockStyle.Top;
            pnHeader.Location = new Point(0, 0);
            pnHeader.Name = "pnHeader";
            pnHeader.Size = new Size(1006, 41);
            pnHeader.TabIndex = 4;
            // 
            // lblBack
            // 
            lblBack.AutoSize = true;
            lblBack.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblBack.ForeColor = Color.Aqua;
            lblBack.Location = new Point(278, 18);
            lblBack.Name = "lblBack";
            lblBack.Size = new Size(177, 15);
            lblBack.TabIndex = 0;
            lblBack.Text = "<-- back to customer orders List";
            lblBack.Click += label_Click;
            lblBack.MouseEnter += lblBack_MouseEnter;
            lblBack.MouseLeave += lblBack_MouseLeave;
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdd.AutoSize = true;
            btnAdd.BackColor = Color.Navy;
            btnAdd.Enabled = false;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.ImageIndex = 1;
            btnAdd.Location = new Point(791, 11);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(83, 32);
            btnAdd.TabIndex = 0;
            btnAdd.Tag = "0";
            btnAdd.Text = "&Add New";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnAddEdit
            // 
            btnAddEdit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddEdit.AutoSize = true;
            btnAddEdit.BackColor = Color.Navy;
            btnAddEdit.Enabled = false;
            btnAddEdit.FlatStyle = FlatStyle.Flat;
            btnAddEdit.ForeColor = Color.White;
            btnAddEdit.ImageIndex = 1;
            btnAddEdit.Location = new Point(880, 11);
            btnAddEdit.Name = "btnAddEdit";
            btnAddEdit.Size = new Size(108, 32);
            btnAddEdit.TabIndex = 1;
            btnAddEdit.Tag = "1";
            btnAddEdit.Text = "Add and &Edit";
            btnAddEdit.UseVisualStyleBackColor = false;
            btnAddEdit.Click += btnAdd_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.White;
            label1.Location = new Point(14, 8);
            label1.Name = "label1";
            label1.Size = new Size(232, 25);
            label1.TabIndex = 3;
            label1.Text = "Add Customer Order List";
            // 
            // pnMain
            // 
            pnMain.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnMain.BackColor = Color.White;
            pnMain.Controls.Add(dpDate);
            pnMain.Controls.Add(label8);
            pnMain.Controls.Add(txtOrderSource);
            pnMain.Controls.Add(label6);
            pnMain.Controls.Add(txtComments);
            pnMain.Controls.Add(cmbCustomer);
            pnMain.Controls.Add(cmbStatus);
            pnMain.Controls.Add(label5);
            pnMain.Controls.Add(label4);
            pnMain.Controls.Add(label3);
            pnMain.Location = new Point(14, 47);
            pnMain.Name = "pnMain";
            pnMain.Size = new Size(974, 223);
            pnMain.TabIndex = 5;
            // 
            // dpDate
            // 
            dpDate.Format = DateTimePickerFormat.Short;
            dpDate.Location = new Point(11, 30);
            dpDate.Name = "dpDate";
            dpDate.Size = new Size(143, 23);
            dpDate.TabIndex = 3;
            dpDate.ValueChanged += cmbCategory_TextChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(171, 10);
            label8.Name = "label8";
            label8.Size = new Size(90, 15);
            label8.TabIndex = 14;
            label8.Text = "Oder Source # *";
            // 
            // txtOrderSource
            // 
            txtOrderSource.Location = new Point(171, 30);
            txtOrderSource.Name = "txtOrderSource";
            txtOrderSource.Size = new Size(203, 23);
            txtOrderSource.TabIndex = 4;
            txtOrderSource.TextChanged += cmbCategory_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(11, 62);
            label6.Name = "label6";
            label6.Size = new Size(66, 15);
            label6.TabIndex = 12;
            label6.Text = "Comments";
            // 
            // txtComments
            // 
            txtComments.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtComments.Location = new Point(10, 81);
            txtComments.Multiline = true;
            txtComments.Name = "txtComments";
            txtComments.ScrollBars = ScrollBars.Vertical;
            txtComments.Size = new Size(956, 128);
            txtComments.TabIndex = 7;
            txtComments.TextChanged += cmbCategory_TextChanged;
            txtComments.Validated += cmbCategory_TextChanged;
            // 
            // cmbCustomer
            // 
            cmbCustomer.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbCustomer.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbCustomer.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbCustomer.FormattingEnabled = true;
            cmbCustomer.Location = new Point(400, 29);
            cmbCustomer.Name = "cmbCustomer";
            cmbCustomer.Size = new Size(405, 23);
            cmbCustomer.TabIndex = 5;
            cmbCustomer.TextChanged += cmbCategory_TextChanged;
            // 
            // cmbStatus
            // 
            cmbStatus.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            cmbStatus.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbStatus.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(822, 29);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(143, 23);
            cmbStatus.TabIndex = 6;
            cmbStatus.TextChanged += cmbCategory_TextChanged;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label5.AutoSize = true;
            label5.Location = new Point(822, 11);
            label5.Name = "label5";
            label5.Size = new Size(47, 15);
            label5.TabIndex = 7;
            label5.Text = "Status *";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(402, 10);
            label4.Name = "label4";
            label4.Size = new Size(67, 15);
            label4.TabIndex = 6;
            label4.Text = "Customer *";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(10, 10);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 5;
            label3.Text = "Date *";
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.White;
            panel1.Controls.Add(label11);
            panel1.Location = new Point(14, 275);
            panel1.Name = "panel1";
            panel1.Size = new Size(974, 50);
            panel1.TabIndex = 6;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.ForeColor = Color.Gray;
            label11.Location = new Point(8, 19);
            label11.Name = "label11";
            label11.Size = new Size(268, 15);
            label11.TabIndex = 14;
            label11.Text = "Before defning the product you must frst create it";
            // 
            // CustomerOrdersAdd
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.Gray;
            Controls.Add(panel1);
            Controls.Add(pnMain);
            Controls.Add(pnHeader);
            Name = "CustomerOrdersAdd";
            Size = new Size(1006, 341);
            Load += PrintedProductsAdd_Load;
            pnHeader.ResumeLayout(false);
            pnHeader.PerformLayout();
            pnMain.ResumeLayout(false);
            pnMain.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Panel pnHeader;
        private Label label1;
        private Button btnAdd;
        private Button btnAddEdit;
        private Label lblBack;
        private Panel pnMain;
        private Label label6;
        private TextBox txtComments;
        private ComboBox cmbCustomer;
        private ComboBox cmbStatus;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label8;
        private TextBox txtOrderSource;
        private Panel panel1;
        private Label label11;
        private DateTimePicker dpDate;
    }
}
