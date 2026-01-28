namespace JoJosInventory.Controls
{
    partial class Crud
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Crud));
            imageList = new ImageList(components);
            tabcc = new TabControl();
            tabPage1 = new TabPage();
            FlPanel = new FlowLayoutPanel();
            pnSearch = new Panel();
            txtSKU = new TextBox();
            btnAdd = new Button();
            txtCategory = new TextBox();
            btnDelete = new Button();
            btnClear = new Button();
            btnSearch = new Button();
            label5 = new Label();
            label3 = new Label();
            label2 = new Label();
            btnExpand = new Button();
            dgv = new DataGridView();
            tabPage2 = new TabPage();
            label1 = new Label();
            pnHeader = new Panel();
            tabcc.SuspendLayout();
            tabPage1.SuspendLayout();
            FlPanel.SuspendLayout();
            pnSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            pnHeader.SuspendLayout();
            SuspendLayout();
            // 
            // imageList
            // 
            imageList.ColorDepth = ColorDepth.Depth8Bit;
            imageList.ImageStream = (ImageListStreamer)resources.GetObject("imageList.ImageStream");
            imageList.TransparentColor = Color.Transparent;
            imageList.Images.SetKeyName(0, "expand_less_FILL0_wght400_GRAD0_opsz24 (1).png");
            imageList.Images.SetKeyName(1, "expand_more_FILL0_wght400_GRAD0_opsz24 (1).png");
            // 
            // tabcc
            // 
            tabcc.Controls.Add(tabPage1);
            tabcc.Controls.Add(tabPage2);
            tabcc.Dock = DockStyle.Fill;
            tabcc.Location = new Point(0, 41);
            tabcc.Name = "tabcc";
            tabcc.SelectedIndex = 0;
            tabcc.Size = new Size(645, 372);
            tabcc.TabIndex = 5;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.Gray;
            tabPage1.Controls.Add(FlPanel);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(637, 344);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Categories";
            // 
            // FlPanel
            // 
            FlPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            FlPanel.BackColor = Color.Gray;
            FlPanel.Controls.Add(pnSearch);
            FlPanel.Controls.Add(dgv);
            FlPanel.Location = new Point(6, 6);
            FlPanel.Name = "FlPanel";
            FlPanel.Size = new Size(625, 332);
            FlPanel.TabIndex = 5;
            FlPanel.SizeChanged += FlPanel_SizeChanged;
            // 
            // pnSearch
            // 
            pnSearch.BackColor = Color.White;
            pnSearch.Controls.Add(txtSKU);
            pnSearch.Controls.Add(btnAdd);
            pnSearch.Controls.Add(txtCategory);
            pnSearch.Controls.Add(btnDelete);
            pnSearch.Controls.Add(btnClear);
            pnSearch.Controls.Add(btnSearch);
            pnSearch.Controls.Add(label5);
            pnSearch.Controls.Add(label3);
            pnSearch.Controls.Add(label2);
            pnSearch.Controls.Add(btnExpand);
            pnSearch.Dock = DockStyle.Top;
            pnSearch.Location = new Point(3, 3);
            pnSearch.Name = "pnSearch";
            pnSearch.Size = new Size(591, 37);
            pnSearch.TabIndex = 3;
            // 
            // txtSKU
            // 
            txtSKU.Location = new Point(272, 57);
            txtSKU.Name = "txtSKU";
            txtSKU.PlaceholderText = "SKU";
            txtSKU.Size = new Size(131, 23);
            txtSKU.TabIndex = 3;
            txtSKU.Visible = false;
            txtSKU.TextChanged += txtUsername_TextChanged;
            // 
            // btnAdd
            // 
            btnAdd.AutoSize = true;
            btnAdd.BackColor = Color.Navy;
            btnAdd.Enabled = false;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.ImageIndex = 1;
            btnAdd.Location = new Point(7, 86);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(83, 32);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "&Add This";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtCategory
            // 
            txtCategory.Location = new Point(7, 57);
            txtCategory.Name = "txtCategory";
            txtCategory.PlaceholderText = "Category";
            txtCategory.Size = new Size(244, 23);
            txtCategory.TabIndex = 2;
            txtCategory.TextChanged += txtUsername_TextChanged;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelete.AutoSize = true;
            btnDelete.BackColor = Color.Red;
            btnDelete.Enabled = false;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.ImageIndex = 1;
            btnDelete.Location = new Point(463, 5);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(65, 28);
            btnDelete.TabIndex = 0;
            btnDelete.Text = "&Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClear.AutoSize = true;
            btnClear.BackColor = Color.DarkOrange;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.ForeColor = Color.White;
            btnClear.ImageIndex = 1;
            btnClear.Location = new Point(518, 86);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(61, 32);
            btnClear.TabIndex = 6;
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
            btnSearch.Location = new Point(446, 86);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(65, 32);
            btnSearch.TabIndex = 5;
            btnSearch.Text = "&Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Visible = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(272, 39);
            label5.Name = "label5";
            label5.Size = new Size(28, 15);
            label5.TabIndex = 7;
            label5.Text = "SKU";
            label5.Visible = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(7, 39);
            label3.Name = "label3";
            label3.Size = new Size(55, 15);
            label3.TabIndex = 5;
            label3.Text = "Category";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(3, 8);
            label2.Name = "label2";
            label2.Size = new Size(146, 21);
            label2.TabIndex = 1;
            label2.Text = "Category / Search";
            // 
            // btnExpand
            // 
            btnExpand.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExpand.FlatStyle = FlatStyle.Flat;
            btnExpand.ImageIndex = 1;
            btnExpand.ImageList = imageList;
            btnExpand.Location = new Point(541, 8);
            btnExpand.Name = "btnExpand";
            btnExpand.Size = new Size(38, 23);
            btnExpand.TabIndex = 1;
            btnExpand.UseVisualStyleBackColor = true;
            btnExpand.Click += btnExpand_Click;
            // 
            // dgv
            // 
            dgv.AllowUserToOrderColumns = true;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.Location = new Point(3, 46);
            dgv.Name = "dgv";
            dgv.RowHeadersWidth = 51;
            dgv.RowTemplate.Height = 25;
            dgv.Size = new Size(593, 174);
            dgv.TabIndex = 10;
            dgv.CellClick += dgv_CellClick;
            dgv.CellValueChanged += dgv_CellValueChanged;
            dgv.CurrentCellDirtyStateChanged += dgv_CurrentCellDirtyStateChanged;
            dgv.Resize += dgv_Resize;
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.Gray;
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(637, 344);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Cities";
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
            label1.Text = "Categories and cities";
            // 
            // pnHeader
            // 
            pnHeader.BackColor = Color.Gray;
            pnHeader.Controls.Add(label1);
            pnHeader.Dock = DockStyle.Top;
            pnHeader.Location = new Point(0, 0);
            pnHeader.Name = "pnHeader";
            pnHeader.Size = new Size(645, 41);
            pnHeader.TabIndex = 2;
            // 
            // Crud
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.Gray;
            Controls.Add(tabcc);
            Controls.Add(pnHeader);
            Name = "Crud";
            Size = new Size(645, 413);
            tabcc.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            FlPanel.ResumeLayout(false);
            pnSearch.ResumeLayout(false);
            pnSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            pnHeader.ResumeLayout(false);
            pnHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private ImageList imageList;
        private TabControl tabcc;
        private TabPage tabPage1;
        private FlowLayoutPanel FlPanel;
        private Panel pnSearch;
        private TextBox txtSKU;
        private Button btnAdd;
        private TextBox txtCategory;
        private Button btnDelete;
        private Button btnClear;
        private Button btnSearch;
        private Label label5;
        private Label label3;
        private Label label2;
        private Button btnExpand;
        private DataGridView dgv;
        private TabPage tabPage2;
        private Label label1;
        private Panel pnHeader;
    }
}
