namespace JoJosInventory.Controls
{
    partial class Reports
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Reports));
            dgv = new DataGridView();
            pnHeader = new Panel();
            btnExport = new Button();
            label1 = new Label();
            imageList = new ImageList(components);
            pnSearch = new Panel();
            lblReport = new Label();
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel1 = new Panel();
            rdoQSBP = new RadioButton();
            rdoQDBP = new RadioButton();
            rdoQPCP = new RadioButton();
            rdoQLOH = new RadioButton();
            rdoQPOH = new RadioButton();
            pnCityPeriod = new Panel();
            btnCityPeriod = new Button();
            dtpTo = new DateTimePicker();
            label4 = new Label();
            dtpFrom = new DateTimePicker();
            label3 = new Label();
            cmbCity = new ComboBox();
            label2 = new Label();
            lblTitle = new Label();
            btnExpand = new Button();
            FlPanel = new FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            pnHeader.SuspendLayout();
            pnSearch.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            pnCityPeriod.SuspendLayout();
            FlPanel.SuspendLayout();
            SuspendLayout();
            // 
            // dgv
            // 
            dgv.AllowUserToOrderColumns = true;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.Location = new Point(3, 179);
            dgv.Name = "dgv";
            dgv.RowHeadersWidth = 51;
            dgv.RowTemplate.Height = 25;
            dgv.Size = new Size(583, 100);
            dgv.TabIndex = 10;
            dgv.CellClick += dgv_CellClick;
            dgv.CellValueChanged += dgv_CellValueChanged;
            dgv.CurrentCellDirtyStateChanged += dgv_CurrentCellDirtyStateChanged;
            dgv.Resize += dgv_Resize;
            // 
            // pnHeader
            // 
            pnHeader.BackColor = Color.Gray;
            pnHeader.Controls.Add(btnExport);
            pnHeader.Controls.Add(label1);
            pnHeader.Dock = DockStyle.Top;
            pnHeader.Location = new Point(0, 0);
            pnHeader.Name = "pnHeader";
            pnHeader.Size = new Size(627, 41);
            pnHeader.TabIndex = 2;
            // 
            // btnExport
            // 
            btnExport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExport.AutoSize = true;
            btnExport.BackColor = Color.Navy;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.ForeColor = Color.White;
            btnExport.ImageIndex = 1;
            btnExport.Location = new Point(517, 9);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(83, 32);
            btnExport.TabIndex = 5;
            btnExport.Text = "&Export";
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += btnExport_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.White;
            label1.Location = new Point(14, 8);
            label1.Name = "label1";
            label1.Size = new Size(82, 25);
            label1.TabIndex = 3;
            label1.Text = "Reports";
            // 
            // imageList
            // 
            imageList.ColorDepth = ColorDepth.Depth8Bit;
            imageList.ImageStream = (ImageListStreamer)resources.GetObject("imageList.ImageStream");
            imageList.TransparentColor = Color.Transparent;
            imageList.Images.SetKeyName(0, "expand_less_FILL0_wght400_GRAD0_opsz24 (1).png");
            imageList.Images.SetKeyName(1, "expand_more_FILL0_wght400_GRAD0_opsz24 (1).png");
            // 
            // pnSearch
            // 
            pnSearch.BackColor = Color.White;
            pnSearch.Controls.Add(lblReport);
            pnSearch.Controls.Add(flowLayoutPanel1);
            pnSearch.Controls.Add(lblTitle);
            pnSearch.Controls.Add(btnExpand);
            pnSearch.Dock = DockStyle.Top;
            pnSearch.Location = new Point(3, 3);
            pnSearch.Name = "pnSearch";
            pnSearch.Size = new Size(591, 170);
            pnSearch.TabIndex = 3;
            // 
            // lblReport
            // 
            lblReport.AutoSize = true;
            lblReport.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblReport.Location = new Point(134, 6);
            lblReport.Name = "lblReport";
            lblReport.Size = new Size(57, 21);
            lblReport.TabIndex = 7;
            lblReport.Text = "report";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanel1.BackColor = Color.White;
            flowLayoutPanel1.Controls.Add(panel1);
            flowLayoutPanel1.Controls.Add(pnCityPeriod);
            flowLayoutPanel1.Location = new Point(3, 32);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(580, 135);
            flowLayoutPanel1.TabIndex = 6;
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(rdoQSBP);
            panel1.Controls.Add(rdoQDBP);
            panel1.Controls.Add(rdoQPCP);
            panel1.Controls.Add(rdoQLOH);
            panel1.Controls.Add(rdoQPOH);
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(242, 129);
            panel1.TabIndex = 0;
            // 
            // rdoQSBP
            // 
            rdoQSBP.AutoSize = true;
            rdoQSBP.Location = new Point(14, 106);
            rdoQSBP.Name = "rdoQSBP";
            rdoQSBP.Size = new Size(150, 19);
            rdoQSBP.TabIndex = 4;
            rdoQSBP.Tag = "QSBP";
            rdoQSBP.Text = "Quantity Sold by Period";
            rdoQSBP.UseVisualStyleBackColor = true;
            rdoQSBP.Click += rdos_Click;
            // 
            // rdoQDBP
            // 
            rdoQDBP.AutoSize = true;
            rdoQDBP.Location = new Point(14, 81);
            rdoQDBP.Name = "rdoQDBP";
            rdoQDBP.Size = new Size(171, 19);
            rdoQDBP.TabIndex = 3;
            rdoQDBP.TabStop = true;
            rdoQDBP.Tag = "QDBP";
            rdoQDBP.Text = "Quantity Damage by Period";
            rdoQDBP.UseVisualStyleBackColor = true;
            rdoQDBP.Click += rdos_Click;
            // 
            // rdoQPCP
            // 
            rdoQPCP.AutoSize = true;
            rdoQPCP.Location = new Point(14, 53);
            rdoQPCP.Name = "rdoQPCP";
            rdoQPCP.Size = new Size(212, 19);
            rdoQPCP.TabIndex = 2;
            rdoQPCP.TabStop = true;
            rdoQPCP.Tag = "QPCP";
            rdoQPCP.Text = "Quantity Printed by City and Period";
            rdoQPCP.UseVisualStyleBackColor = true;
            rdoQPCP.Click += rdos_Click;
            // 
            // rdoQLOH
            // 
            rdoQLOH.AutoSize = true;
            rdoQLOH.Location = new Point(14, 28);
            rdoQLOH.Name = "rdoQLOH";
            rdoQLOH.Size = new Size(154, 19);
            rdoQLOH.TabIndex = 1;
            rdoQLOH.TabStop = true;
            rdoQLOH.Tag = "QLOH";
            rdoQLOH.Text = "Quantity Plain On Hand ";
            rdoQLOH.UseVisualStyleBackColor = true;
            rdoQLOH.Click += rdos_Click;
            // 
            // rdoQPOH
            // 
            rdoQPOH.AutoSize = true;
            rdoQPOH.Checked = true;
            rdoQPOH.Location = new Point(14, 3);
            rdoQPOH.Name = "rdoQPOH";
            rdoQPOH.Size = new Size(163, 19);
            rdoQPOH.TabIndex = 0;
            rdoQPOH.TabStop = true;
            rdoQPOH.Tag = "QPOH";
            rdoQPOH.Text = "Quantity Printed On Hand";
            rdoQPOH.UseVisualStyleBackColor = true;
            rdoQPOH.Click += rdos_Click;
            // 
            // pnCityPeriod
            // 
            pnCityPeriod.BackColor = Color.Transparent;
            pnCityPeriod.Controls.Add(btnCityPeriod);
            pnCityPeriod.Controls.Add(dtpTo);
            pnCityPeriod.Controls.Add(label4);
            pnCityPeriod.Controls.Add(dtpFrom);
            pnCityPeriod.Controls.Add(label3);
            pnCityPeriod.Controls.Add(cmbCity);
            pnCityPeriod.Controls.Add(label2);
            pnCityPeriod.Enabled = false;
            pnCityPeriod.Location = new Point(251, 3);
            pnCityPeriod.Name = "pnCityPeriod";
            pnCityPeriod.Size = new Size(178, 129);
            pnCityPeriod.TabIndex = 1;
            // 
            // btnCityPeriod
            // 
            btnCityPeriod.Location = new Point(93, 102);
            btnCityPeriod.Name = "btnCityPeriod";
            btnCityPeriod.Size = new Size(75, 23);
            btnCityPeriod.TabIndex = 6;
            btnCityPeriod.Text = "&Search";
            btnCityPeriod.UseVisualStyleBackColor = true;
            btnCityPeriod.Click += btnCityPeriod_Click;
            // 
            // dtpTo
            // 
            dtpTo.Location = new Point(47, 64);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(121, 23);
            dtpTo.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(3, 70);
            label4.Name = "label4";
            label4.Size = new Size(22, 15);
            label4.TabIndex = 4;
            label4.Text = "To:";
            // 
            // dtpFrom
            // 
            dtpFrom.Location = new Point(47, 30);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(121, 23);
            dtpFrom.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(3, 34);
            label3.Name = "label3";
            label3.Size = new Size(38, 15);
            label3.TabIndex = 2;
            label3.Text = "From:";
            // 
            // cmbCity
            // 
            cmbCity.FormattingEnabled = true;
            cmbCity.Location = new Point(47, 0);
            cmbCity.Name = "cmbCity";
            cmbCity.Size = new Size(121, 23);
            cmbCity.TabIndex = 1;
            cmbCity.SelectedIndexChanged += cmbCity_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(3, 5);
            label2.Name = "label2";
            label2.Size = new Size(31, 15);
            label2.TabIndex = 0;
            label2.Text = "City:";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.Location = new Point(3, 6);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(134, 21);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Selected Report:";
            // 
            // btnExpand
            // 
            btnExpand.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExpand.FlatStyle = FlatStyle.Flat;
            btnExpand.ImageIndex = 1;
            btnExpand.ImageList = imageList;
            btnExpand.Location = new Point(545, 6);
            btnExpand.Name = "btnExpand";
            btnExpand.Size = new Size(38, 23);
            btnExpand.TabIndex = 3;
            btnExpand.UseVisualStyleBackColor = true;
            btnExpand.Click += btnExpand_Click;
            // 
            // FlPanel
            // 
            FlPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            FlPanel.BackColor = Color.Gray;
            FlPanel.Controls.Add(pnSearch);
            FlPanel.Controls.Add(dgv);
            FlPanel.Location = new Point(14, 47);
            FlPanel.Name = "FlPanel";
            FlPanel.Size = new Size(597, 298);
            FlPanel.TabIndex = 4;
            FlPanel.SizeChanged += FlPanel_SizeChanged;
            // 
            // Reports
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.Gray;
            Controls.Add(FlPanel);
            Controls.Add(pnHeader);
            Name = "Reports";
            Size = new Size(627, 358);
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            pnHeader.ResumeLayout(false);
            pnHeader.PerformLayout();
            pnSearch.ResumeLayout(false);
            pnSearch.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnCityPeriod.ResumeLayout(false);
            pnCityPeriod.PerformLayout();
            FlPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgv;
        private Panel pnHeader;
        private Panel pnSearch;
        private Button btnExpand;
        private FlowLayoutPanel FlPanel;
        private ImageList imageList;
        private Label lblTitle;
        private Label label1;
        private Button btnExport;
        private FlowLayoutPanel flowLayoutPanel1;
        private Panel panel1;
        private Panel pnCityPeriod;
        private RadioButton rdoQSBP;
        private RadioButton rdoQDBP;
        private RadioButton rdoQPCP;
        private RadioButton rdoQLOH;
        private RadioButton rdoQPOH;
        private DateTimePicker dtpTo;
        private Label label4;
        private DateTimePicker dtpFrom;
        private Label label3;
        private ComboBox cmbCity;
        private Label label2;
        private Button btnCityPeriod;
        private Label lblReport;
    }
}
