namespace JoJosInventory.Froms
{
    partial class LostPrintedModal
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
            cmbCategory = new ComboBox();
            cmbSku = new ComboBox();
            dpDue = new DateTimePicker();
            txtQuantity = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtComments = new TextBox();
            label6 = new Label();
            txtLost = new TextBox();
            label7 = new Label();
            cmbCity = new ComboBox();
            SuspendLayout();
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Red;
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(275, 263);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(87, 30);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "&Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Navy;
            btnSave.Enabled = false;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(182, 263);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(87, 30);
            btnSave.TabIndex = 5;
            btnSave.Text = "&Report";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // cmbCategory
            // 
            cmbCategory.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbCategory.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbCategory.Enabled = false;
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(12, 27);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(149, 23);
            cmbCategory.TabIndex = 0;
            cmbCategory.TextChanged += txtQuantity_TextChanged;
            // 
            // cmbSku
            // 
            cmbSku.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbSku.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbSku.Enabled = false;
            cmbSku.FormattingEnabled = true;
            cmbSku.Location = new Point(12, 95);
            cmbSku.Name = "cmbSku";
            cmbSku.Size = new Size(149, 23);
            cmbSku.TabIndex = 3;
            cmbSku.TextChanged += txtQuantity_TextChanged;
            // 
            // dpDue
            // 
            dpDue.Format = DateTimePickerFormat.Short;
            dpDue.Location = new Point(213, 27);
            dpDue.Name = "dpDue";
            dpDue.Size = new Size(149, 23);
            dpDue.TabIndex = 2;
            // 
            // txtQuantity
            // 
            txtQuantity.Enabled = false;
            txtQuantity.Location = new Point(213, 95);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(149, 23);
            txtQuantity.TabIndex = 4;
            txtQuantity.TextAlign = HorizontalAlignment.Right;
            txtQuantity.TextChanged += txtQuantity_TextChanged;
            txtQuantity.KeyPress += txtQuantity_KeyPress;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(55, 15);
            label1.TabIndex = 6;
            label1.Text = "Category";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(213, 77);
            label2.Name = "label2";
            label2.Size = new Size(53, 15);
            label2.TabIndex = 7;
            label2.Text = "Quantity";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 77);
            label3.Name = "label3";
            label3.Size = new Size(28, 15);
            label3.TabIndex = 8;
            label3.Text = "SKU";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(213, 9);
            label4.Name = "label4";
            label4.Size = new Size(56, 15);
            label4.TabIndex = 9;
            label4.Text = "Lost Date";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 195);
            label5.Name = "label5";
            label5.Size = new Size(66, 15);
            label5.TabIndex = 11;
            label5.Text = "Comments";
            // 
            // txtComments
            // 
            txtComments.Location = new Point(12, 213);
            txtComments.Name = "txtComments";
            txtComments.Size = new Size(350, 23);
            txtComments.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(213, 138);
            label6.Name = "label6";
            label6.Size = new Size(100, 15);
            label6.TabIndex = 13;
            label6.Text = "Damage Quantity";
            // 
            // txtLost
            // 
            txtLost.Location = new Point(213, 156);
            txtLost.Name = "txtLost";
            txtLost.Size = new Size(149, 23);
            txtLost.TabIndex = 12;
            txtLost.TextAlign = HorizontalAlignment.Right;
            txtLost.TextChanged += txtQuantity_TextChanged;
            txtLost.KeyPress += txtQuantity_KeyPress;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(12, 138);
            label7.Name = "label7";
            label7.Size = new Size(28, 15);
            label7.TabIndex = 15;
            label7.Text = "City";
            // 
            // cmbCity
            // 
            cmbCity.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbCity.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbCity.Enabled = false;
            cmbCity.FormattingEnabled = true;
            cmbCity.Location = new Point(12, 156);
            cmbCity.Name = "cmbCity";
            cmbCity.Size = new Size(149, 23);
            cmbCity.TabIndex = 14;
            // 
            // LostPrintedModal
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(380, 300);
            ControlBox = false;
            Controls.Add(label7);
            Controls.Add(cmbCity);
            Controls.Add(label6);
            Controls.Add(txtLost);
            Controls.Add(label5);
            Controls.Add(txtComments);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtQuantity);
            Controls.Add(dpDue);
            Controls.Add(cmbSku);
            Controls.Add(cmbCategory);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "LostPrintedModal";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Report Damage Printed Product";
            Load += ModalEditBaseMaterial_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCancel;
        private Button btnSave;
        private ComboBox cmbCategory;
        private ComboBox cmbSku;
        private DateTimePicker dpDue;
        private TextBox txtQuantity;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtComments;
        private Label label6;
        private TextBox txtLost;
        private Label label7;
        private ComboBox cmbCity;
    }
}