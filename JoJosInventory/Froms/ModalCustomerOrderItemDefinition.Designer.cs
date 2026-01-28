namespace JoJosInventory.Froms
{
    partial class ModalCustomerOrderItemDefinition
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
            btnSave = new Button();
            btnCancel = new Button();
            label3 = new Label();
            lblCategory = new Label();
            txtQty = new TextBox();
            label1 = new Label();
            lblCat = new Label();
            lblSku = new Label();
            cmbStatus = new ComboBox();
            label2 = new Label();
            SuspendLayout();
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Navy;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(50, 153);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(87, 30);
            btnSave.TabIndex = 7;
            btnSave.Text = "&Edit";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Red;
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(143, 153);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(87, 30);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "&Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(14, 12);
            label3.Name = "label3";
            label3.Size = new Size(34, 15);
            label3.TabIndex = 11;
            label3.Text = "SKU:";
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblCategory.Location = new Point(14, 42);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(60, 15);
            lblCategory.TabIndex = 10;
            lblCategory.Text = "Category:";
            // 
            // txtQty
            // 
            txtQty.Location = new Point(80, 75);
            txtQty.Name = "txtQty";
            txtQty.Size = new Size(150, 23);
            txtQty.TabIndex = 12;
            txtQty.TextAlign = HorizontalAlignment.Right;
            txtQty.TextChanged += txtQty_TextChanged;
            txtQty.KeyPress += txtQty_KeyPress;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(14, 78);
            label1.Name = "label1";
            label1.Size = new Size(58, 15);
            label1.TabIndex = 13;
            label1.Text = "Quantity:";
            // 
            // lblCat
            // 
            lblCat.AutoSize = true;
            lblCat.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblCat.Location = new Point(80, 42);
            lblCat.Name = "lblCat";
            lblCat.Size = new Size(60, 15);
            lblCat.TabIndex = 14;
            lblCat.Text = "Category:";
            // 
            // lblSku
            // 
            lblSku.AutoSize = true;
            lblSku.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblSku.Location = new Point(80, 12);
            lblSku.Name = "lblSku";
            lblSku.Size = new Size(34, 15);
            lblSku.TabIndex = 15;
            lblSku.Text = "SKU:";
            // 
            // cmbStatus
            // 
            cmbStatus.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbStatus.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(80, 114);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(149, 23);
            cmbStatus.TabIndex = 16;
            cmbStatus.TextChanged += txtQty_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(16, 117);
            label2.Name = "label2";
            label2.Size = new Size(45, 15);
            label2.TabIndex = 17;
            label2.Text = "Status:";
            // 
            // ModalCustomerOrderItemDefinition
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoSize = true;
            ClientSize = new Size(256, 195);
            ControlBox = false;
            Controls.Add(label2);
            Controls.Add(cmbStatus);
            Controls.Add(lblSku);
            Controls.Add(lblCat);
            Controls.Add(label1);
            Controls.Add(txtQty);
            Controls.Add(label3);
            Controls.Add(lblCategory);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "ModalCustomerOrderItemDefinition";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Edit Order Item";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSave;
        private Button btnCancel;
        private Label label3;
        private Label lblCategory;
        private TextBox txtQty;
        private Label label1;
        private Label lblCat;
        private Label lblSku;
        private ComboBox cmbStatus;
        private Label label2;
    }
}