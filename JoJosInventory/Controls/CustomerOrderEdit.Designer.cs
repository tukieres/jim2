namespace JoJosInventory.Controls
{
    partial class CustomerOrderEdit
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CustomerOrderEdit));
            pnHeader = new Panel();
            lblBack = new Label();
            btnSave = new Button();
            btnSaveContinue = new Button();
            label1 = new Label();
            imageList = new ImageList(components);
            FlPanel = new FlowLayoutPanel();
            pnData = new Panel();
            dpDate = new DateTimePicker();
            label8 = new Label();
            txtOrderSource = new TextBox();
            label2 = new Label();
            txtComments = new TextBox();
            cmbCustomer = new ComboBox();
            cmbStatus = new ComboBox();
            label4 = new Label();
            label7 = new Label();
            label9 = new Label();
            pnSearch = new Panel();
            cmbSearchCity = new ComboBox();
            label10 = new Label();
            cmbSearchSKU = new ComboBox();
            btnClear = new Button();
            btnSearch = new Button();
            label3 = new Label();
            label5 = new Label();
            cmbSearchCategory = new ComboBox();
            label6 = new Label();
            btnExpand = new Button();
            dgv = new DataGridView();
            lblUnsaved = new Label();
            pnHeader.SuspendLayout();
            FlPanel.SuspendLayout();
            pnData.SuspendLayout();
            pnSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            SuspendLayout();
            // 
            // pnHeader
            // 
            pnHeader.BackColor = Color.Gray;
            pnHeader.Controls.Add(lblBack);
            pnHeader.Controls.Add(btnSave);
            pnHeader.Controls.Add(btnSaveContinue);
            pnHeader.Controls.Add(label1);
            pnHeader.Dock = DockStyle.Top;
            pnHeader.Location = new Point(0, 0);
            pnHeader.Name = "pnHeader";
            pnHeader.Size = new Size(916, 41);
            pnHeader.TabIndex = 4;
            // 
            // lblBack
            // 
            lblBack.AutoSize = true;
            lblBack.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblBack.ForeColor = Color.Aqua;
            lblBack.Location = new Point(242, 18);
            lblBack.Name = "lblBack";
            lblBack.Size = new Size(169, 15);
            lblBack.TabIndex = 0;
            lblBack.Text = "<-- back to customer order list";
            lblBack.Click += label_Click;
            lblBack.MouseEnter += lblBack_MouseEnter;
            lblBack.MouseLeave += lblBack_MouseLeave;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSave.AutoSize = true;
            btnSave.BackColor = Color.Navy;
            btnSave.Enabled = false;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.ImageIndex = 1;
            btnSave.Location = new Point(631, 10);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(68, 32);
            btnSave.TabIndex = 1;
            btnSave.Text = "&Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnSaveContinue
            // 
            btnSaveContinue.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSaveContinue.AutoSize = true;
            btnSaveContinue.BackColor = Color.Navy;
            btnSaveContinue.Enabled = false;
            btnSaveContinue.FlatStyle = FlatStyle.Flat;
            btnSaveContinue.ForeColor = Color.White;
            btnSaveContinue.ImageIndex = 1;
            btnSaveContinue.Location = new Point(704, 10);
            btnSaveContinue.Name = "btnSaveContinue";
            btnSaveContinue.Size = new Size(193, 32);
            btnSaveContinue.TabIndex = 2;
            btnSaveContinue.Text = "Save &and continue editing";
            btnSaveContinue.UseVisualStyleBackColor = false;
            btnSaveContinue.Click += btnSaveContinue_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.White;
            label1.Location = new Point(14, 8);
            label1.Name = "label1";
            label1.Size = new Size(194, 25);
            label1.TabIndex = 3;
            label1.Text = "Edit Customer Order";
            // 
            // imageList
            // 
            imageList.ColorDepth = ColorDepth.Depth8Bit;
            imageList.ImageStream = (ImageListStreamer)resources.GetObject("imageList.ImageStream");
            imageList.TransparentColor = Color.Transparent;
            imageList.Images.SetKeyName(0, "expand_less_FILL0_wght400_GRAD0_opsz24 (1).png");
            imageList.Images.SetKeyName(1, "expand_more_FILL0_wght400_GRAD0_opsz24 (1).png");
            // 
            // FlPanel
            // 
            FlPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            FlPanel.BackColor = Color.Gray;
            FlPanel.Controls.Add(pnData);
            FlPanel.Controls.Add(pnSearch);
            FlPanel.Controls.Add(dgv);
            FlPanel.Location = new Point(14, 50);
            FlPanel.Margin = new Padding(0);
            FlPanel.Name = "FlPanel";
            FlPanel.Size = new Size(884, 431);
            FlPanel.TabIndex = 7;
            FlPanel.SizeChanged += FlPanel_SizeChanged;
            // 
            // pnData
            // 
            pnData.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnData.BackColor = Color.White;
            pnData.Controls.Add(dpDate);
            pnData.Controls.Add(label8);
            pnData.Controls.Add(txtOrderSource);
            pnData.Controls.Add(label2);
            pnData.Controls.Add(txtComments);
            pnData.Controls.Add(cmbCustomer);
            pnData.Controls.Add(cmbStatus);
            pnData.Controls.Add(label4);
            pnData.Controls.Add(label7);
            pnData.Controls.Add(label9);
            pnData.Location = new Point(3, 3);
            pnData.Name = "pnData";
            pnData.Size = new Size(881, 223);
            pnData.TabIndex = 12;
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
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(11, 62);
            label2.Name = "label2";
            label2.Size = new Size(66, 15);
            label2.TabIndex = 12;
            label2.Text = "Comments";
            // 
            // txtComments
            // 
            txtComments.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtComments.Location = new Point(10, 81);
            txtComments.Multiline = true;
            txtComments.Name = "txtComments";
            txtComments.ScrollBars = ScrollBars.Vertical;
            txtComments.Size = new Size(858, 128);
            txtComments.TabIndex = 7;
            txtComments.TextChanged += cmbCategory_TextChanged;
            // 
            // cmbCustomer
            // 
            cmbCustomer.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbCustomer.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbCustomer.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCustomer.FormattingEnabled = true;
            cmbCustomer.Location = new Point(400, 29);
            cmbCustomer.Name = "cmbCustomer";
            cmbCustomer.Size = new Size(305, 23);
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
            cmbStatus.Location = new Point(724, 30);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(143, 23);
            cmbStatus.TabIndex = 6;
            cmbStatus.TextChanged += cmbCategory_TextChanged;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Location = new Point(724, 10);
            label4.Name = "label4";
            label4.Size = new Size(47, 15);
            label4.TabIndex = 7;
            label4.Text = "Status *";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(402, 10);
            label7.Name = "label7";
            label7.Size = new Size(67, 15);
            label7.TabIndex = 6;
            label7.Text = "Customer *";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(10, 10);
            label9.Name = "label9";
            label9.Size = new Size(39, 15);
            label9.TabIndex = 5;
            label9.Text = "Date *";
            // 
            // pnSearch
            // 
            pnSearch.BackColor = Color.White;
            pnSearch.Controls.Add(cmbSearchCity);
            pnSearch.Controls.Add(label10);
            pnSearch.Controls.Add(cmbSearchSKU);
            pnSearch.Controls.Add(btnClear);
            pnSearch.Controls.Add(btnSearch);
            pnSearch.Controls.Add(label3);
            pnSearch.Controls.Add(label5);
            pnSearch.Controls.Add(cmbSearchCategory);
            pnSearch.Controls.Add(label6);
            pnSearch.Controls.Add(btnExpand);
            pnSearch.Dock = DockStyle.Top;
            pnSearch.Location = new Point(0, 235);
            pnSearch.Margin = new Padding(0, 6, 0, 0);
            pnSearch.Name = "pnSearch";
            pnSearch.Size = new Size(881, 37);
            pnSearch.TabIndex = 7;
            // 
            // cmbSearchCity
            // 
            cmbSearchCity.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbSearchCity.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbSearchCity.FormattingEnabled = true;
            cmbSearchCity.Location = new Point(366, 58);
            cmbSearchCity.Name = "cmbSearchCity";
            cmbSearchCity.Size = new Size(164, 23);
            cmbSearchCity.TabIndex = 10;
            cmbSearchCity.TextChanged += cmbSearchCategory_TextChanged;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(366, 40);
            label10.Name = "label10";
            label10.Size = new Size(28, 15);
            label10.TabIndex = 11;
            label10.Text = "City";
            // 
            // cmbSearchSKU
            // 
            cmbSearchSKU.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbSearchSKU.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbSearchSKU.FormattingEnabled = true;
            cmbSearchSKU.Location = new Point(187, 58);
            cmbSearchSKU.Name = "cmbSearchSKU";
            cmbSearchSKU.Size = new Size(164, 23);
            cmbSearchSKU.TabIndex = 7;
            cmbSearchSKU.TextChanged += cmbSearchCategory_TextChanged;
            // 
            // btnClear
            // 
            btnClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClear.AutoSize = true;
            btnClear.BackColor = Color.DarkOrange;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.ForeColor = Color.White;
            btnClear.ImageIndex = 1;
            btnClear.Location = new Point(808, 46);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(61, 32);
            btnClear.TabIndex = 8;
            btnClear.Text = "&Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.AutoSize = true;
            btnSearch.BackColor = Color.Green;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.ImageIndex = 1;
            btnSearch.Location = new Point(738, 46);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(65, 32);
            btnSearch.TabIndex = 9;
            btnSearch.Text = "&Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Visible = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(187, 40);
            label3.Name = "label3";
            label3.Size = new Size(28, 15);
            label3.TabIndex = 7;
            label3.Text = "SKU";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(7, 39);
            label5.Name = "label5";
            label5.Size = new Size(55, 15);
            label5.TabIndex = 5;
            label5.Text = "Category";
            // 
            // cmbSearchCategory
            // 
            cmbSearchCategory.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbSearchCategory.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbSearchCategory.FormattingEnabled = true;
            cmbSearchCategory.Location = new Point(7, 58);
            cmbSearchCategory.Name = "cmbSearchCategory";
            cmbSearchCategory.Size = new Size(164, 23);
            cmbSearchCategory.TabIndex = 4;
            cmbSearchCategory.TextChanged += cmbSearchCategory_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label6.Location = new Point(3, 8);
            label6.Name = "label6";
            label6.Size = new Size(61, 21);
            label6.TabIndex = 1;
            label6.Text = "Search";
            // 
            // btnExpand
            // 
            btnExpand.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExpand.FlatStyle = FlatStyle.Flat;
            btnExpand.ImageIndex = 1;
            btnExpand.ImageList = imageList;
            btnExpand.Location = new Point(832, 9);
            btnExpand.Name = "btnExpand";
            btnExpand.Size = new Size(38, 23);
            btnExpand.TabIndex = 3;
            btnExpand.UseVisualStyleBackColor = true;
            btnExpand.Click += btnExpand_Click;
            // 
            // dgv
            // 
            dgv.AllowUserToOrderColumns = true;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.Location = new Point(0, 278);
            dgv.Margin = new Padding(0, 6, 0, 0);
            dgv.Name = "dgv";
            dgv.RowHeadersWidth = 51;
            dgv.RowTemplate.Height = 25;
            dgv.Size = new Size(881, 100);
            dgv.TabIndex = 11;
            dgv.CellBeginEdit += dgv_CellBeginEdit;
            dgv.CellClick += dgv_CellClick;
            dgv.CellEndEdit += dgv_CellEndEdit;
            dgv.CellValidating += dgv_CellValidating;
            dgv.Resize += dgv_Resize;
            // 
            // lblUnsaved
            // 
            lblUnsaved.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblUnsaved.AutoSize = true;
            lblUnsaved.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point);
            lblUnsaved.ForeColor = Color.Red;
            lblUnsaved.Location = new Point(801, 481);
            lblUnsaved.Name = "lblUnsaved";
            lblUnsaved.Size = new Size(97, 13);
            lblUnsaved.TabIndex = 8;
            lblUnsaved.Text = "Unsaved changes";
            lblUnsaved.Visible = false;
            // 
            // CustomerOrderEdit
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.Gray;
            Controls.Add(lblUnsaved);
            Controls.Add(FlPanel);
            Controls.Add(pnHeader);
            Name = "CustomerOrderEdit";
            Size = new Size(916, 497);
            Load += CustomerOrdersEdit_Load;
            pnHeader.ResumeLayout(false);
            pnHeader.PerformLayout();
            FlPanel.ResumeLayout(false);
            pnData.ResumeLayout(false);
            pnData.PerformLayout();
            pnSearch.ResumeLayout(false);
            pnSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel pnHeader;
        private Label label1;
        private Button btnSave;
        private Button btnSaveContinue;
        private Label lblBack;
        private ImageList imageList;
        private FlowLayoutPanel FlPanel;
        private Panel pnSearch;
        private ComboBox cmbSearchSKU;
        private Button btnClear;
        private Button btnSearch;
        private Label label3;
        private Label label5;
        private DateTimePicker dateTimePicker1;
        private ComboBox cmbSearchCategory;
        private Label label6;
        private Button btnExpand;
        private DataGridView dgv;
        private Label lblUnsaved;
        private Panel pnData;
        private DateTimePicker dpDate;
        private Label label8;
        private TextBox txtOrderSource;
        private Label label2;
        private TextBox txtComments;
        private ComboBox cmbCustomer;
        private ComboBox cmbStatus;
        private Label label4;
        private Label label7;
        private Label label9;
        private ComboBox cmbSearchCity;
        private Label label10;
    }
}
