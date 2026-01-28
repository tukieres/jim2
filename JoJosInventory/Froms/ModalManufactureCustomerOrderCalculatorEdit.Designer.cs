namespace JoJosInventory.Froms
{
    partial class ModalManufactureCustomerOrderCalculatorEdit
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
            txtQuantity = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            lblDiff = new Label();
            lblCity = new Label();
            lblSKU = new Label();
            lblName = new Label();
            lblOnHand = new Label();
            label14 = new Label();
            dgv = new DataGridView();
            dpDate = new DateTimePicker();
            dgv2 = new DataGridView();
            label8 = new Label();
            label9 = new Label();
            dpFinish = new DateTimePicker();
            label10 = new Label();
            txtRequired = new TextBox();
            label11 = new Label();
            cmbStatus = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgv2).BeginInit();
            SuspendLayout();
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.BackColor = Color.Red;
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(730, 593);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(87, 30);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "&Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSave.BackColor = Color.Navy;
            btnSave.Enabled = false;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(637, 593);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(87, 30);
            btnSave.TabIndex = 5;
            btnSave.Text = "&Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(15, 73);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(81, 23);
            txtQuantity.TabIndex = 4;
            txtQuantity.TextAlign = HorizontalAlignment.Right;
            txtQuantity.TextChanged += txtQuantity_TextChanged;
            txtQuantity.KeyPress += txtQuantity_KeyPress;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(57, 15);
            label1.TabIndex = 6;
            label1.Text = "Category";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(12, 50);
            label2.Name = "label2";
            label2.Size = new Size(72, 15);
            label2.TabIndex = 7;
            label2.Text = "Calculate to";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(123, 9);
            label3.Name = "label3";
            label3.Size = new Size(31, 15);
            label3.TabIndex = 8;
            label3.Text = "SKU";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label4.Location = new Point(218, 9);
            label4.Name = "label4";
            label4.Size = new Size(28, 15);
            label4.TabIndex = 9;
            label4.Text = "City";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label5.Location = new Point(312, 9);
            label5.Name = "label5";
            label5.Size = new Size(81, 15);
            label5.TabIndex = 10;
            label5.Text = "Required Qty";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label6.Location = new Point(451, 9);
            label6.Name = "label6";
            label6.Size = new Size(78, 15);
            label6.TabIndex = 11;
            label6.Text = "Qty On Hand";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label7.Location = new Point(581, 9);
            label7.Name = "label7";
            label7.Size = new Size(29, 15);
            label7.TabIndex = 12;
            label7.Text = "Diff";
            // 
            // lblDiff
            // 
            lblDiff.Location = new Point(581, 24);
            lblDiff.Name = "lblDiff";
            lblDiff.Size = new Size(44, 15);
            lblDiff.TabIndex = 18;
            lblDiff.Text = "000";
            lblDiff.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblCity
            // 
            lblCity.AutoSize = true;
            lblCity.Location = new Point(218, 24);
            lblCity.Name = "lblCity";
            lblCity.Size = new Size(28, 15);
            lblCity.TabIndex = 15;
            lblCity.Text = "City";
            // 
            // lblSKU
            // 
            lblSKU.AutoSize = true;
            lblSKU.Location = new Point(123, 24);
            lblSKU.Name = "lblSKU";
            lblSKU.Size = new Size(28, 15);
            lblSKU.TabIndex = 14;
            lblSKU.Text = "SKU";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(12, 24);
            lblName.Name = "lblName";
            lblName.Size = new Size(55, 15);
            lblName.TabIndex = 13;
            lblName.Text = "Category";
            // 
            // lblOnHand
            // 
            lblOnHand.Location = new Point(485, 24);
            lblOnHand.Name = "lblOnHand";
            lblOnHand.Size = new Size(44, 15);
            lblOnHand.TabIndex = 19;
            lblOnHand.Text = "000";
            lblOnHand.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label14.Location = new Point(12, 104);
            label14.Name = "label14";
            label14.Size = new Size(87, 15);
            label14.TabIndex = 21;
            label14.Text = "Base Materials";
            // 
            // dgv
            // 
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.Location = new Point(12, 122);
            dgv.MinimumSize = new Size(574, 200);
            dgv.Name = "dgv";
            dgv.ReadOnly = true;
            dgv.RowHeadersWidth = 51;
            dgv.RowTemplate.Height = 25;
            dgv.Size = new Size(805, 230);
            dgv.TabIndex = 22;
            // 
            // dpDate
            // 
            dpDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dpDate.CustomFormat = "MM/dd/yyyy";
            dpDate.Format = DateTimePickerFormat.Short;
            dpDate.Location = new Point(729, 24);
            dpDate.Name = "dpDate";
            dpDate.ShowUpDown = true;
            dpDate.Size = new Size(88, 23);
            dpDate.TabIndex = 23;
            dpDate.ValueChanged += dpDate_ValueChanged;
            // 
            // dgv2
            // 
            dgv2.AllowUserToAddRows = false;
            dgv2.AllowUserToDeleteRows = false;
            dgv2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgv2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv2.Location = new Point(12, 373);
            dgv2.MinimumSize = new Size(574, 212);
            dgv2.Name = "dgv2";
            dgv2.ReadOnly = true;
            dgv2.RowHeadersWidth = 51;
            dgv2.RowTemplate.Height = 25;
            dgv2.Size = new Size(805, 212);
            dgv2.TabIndex = 25;
            dgv2.CellClick += dgv2_CellClick;
            dgv2.CellContentClick += dgv2_CellContentClick;
            dgv2.CellValueChanged += dgv_CellValueChanged;
            dgv2.CurrentCellDirtyStateChanged += dgv_CurrentCellDirtyStateChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label8.Location = new Point(12, 355);
            label8.Name = "label8";
            label8.Size = new Size(45, 15);
            label8.TabIndex = 24;
            label8.Text = "Orders";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label9.Location = new Point(727, 6);
            label9.Name = "label9";
            label9.Size = new Size(34, 15);
            label9.TabIndex = 26;
            label9.Text = "Date";
            // 
            // dpFinish
            // 
            dpFinish.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dpFinish.CustomFormat = "MM/dd/yyyy";
            dpFinish.Format = DateTimePickerFormat.Short;
            dpFinish.Location = new Point(729, 73);
            dpFinish.Name = "dpFinish";
            dpFinish.ShowUpDown = true;
            dpFinish.Size = new Size(88, 23);
            dpFinish.TabIndex = 27;
            dpFinish.ValueChanged += dpFinish_ValueChanged;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label10.Location = new Point(727, 55);
            label10.Name = "label10";
            label10.Size = new Size(68, 15);
            label10.TabIndex = 28;
            label10.Text = "Finish Date";
            // 
            // txtRequired
            // 
            txtRequired.Location = new Point(312, 27);
            txtRequired.Name = "txtRequired";
            txtRequired.Size = new Size(81, 23);
            txtRequired.TabIndex = 29;
            txtRequired.TextAlign = HorizontalAlignment.Right;
            txtRequired.TextChanged += txtRequired_TextChanged;
            txtRequired.KeyPress += txtQuantity_KeyPress;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label11.Location = new Point(581, 55);
            label11.Name = "label11";
            label11.Size = new Size(42, 15);
            label11.TabIndex = 30;
            label11.Text = "Status";
            // 
            // cmbStatus
            // 
            cmbStatus.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbStatus.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(581, 73);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(109, 23);
            cmbStatus.TabIndex = 32;
            cmbStatus.SelectedIndexChanged += cmbStatus_SelectedIndexChanged;
            // 
            // ModalManufactureCustomerOrderCalculatorEdit
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(829, 635);
            ControlBox = false;
            Controls.Add(cmbStatus);
            Controls.Add(label11);
            Controls.Add(txtRequired);
            Controls.Add(label10);
            Controls.Add(dpFinish);
            Controls.Add(label9);
            Controls.Add(dgv2);
            Controls.Add(label8);
            Controls.Add(dpDate);
            Controls.Add(dgv);
            Controls.Add(label14);
            Controls.Add(lblOnHand);
            Controls.Add(lblDiff);
            Controls.Add(lblCity);
            Controls.Add(lblSKU);
            Controls.Add(lblName);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtQuantity);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "ModalManufactureCustomerOrderCalculatorEdit";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Manufacture Customer Order";
            Load += ModalManufactureCustomerOrderCalculator_Load;
            Resize += ModalManufactureCustomerOrderCalculator_Resize;
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgv2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCancel;
        private Button btnSave;
        private TextBox txtQuantity;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label lblDiff;
        private Label lblCity;
        private Label lblSKU;
        private Label lblName;
        private Label lblOnHand;
        private Label label14;
        private DataGridView dgv;
        private DateTimePicker dpDate;
        private DataGridView dgv2;
        private Label label8;
        private Label label9;
        private DateTimePicker dpFinish;
        private Label label10;
        private TextBox txtRequired;
        private Label label11;
        private ComboBox cmbStatus;
    }
}