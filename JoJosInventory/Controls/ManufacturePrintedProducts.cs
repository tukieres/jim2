using JoJosInventory.Classes;
using System.Data;
using JoJosInventory.Data;
using JoJosInventory.Froms;

namespace JoJosInventory.Controls
{
    public partial class ManufacturePrintedProducts : UserControl
    {
        BcPrinted Printed = BcPrinted.Instance;
        Base bc;
        bool expanded = false;
        LookUp lookup = LookUp.Instance;
        DataTable dt;
        
        public ManufacturePrintedProducts()
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
            dgv.AllowUserToAddRows = false;
            dgv.RowHeadersVisible = false;
            searchFilters();
            cmbCategory.DataSource = lookup.RawCategories;
            cmbSku.DataSource = lookup.RawSku;
            cmbCity.DataSource = lookup.City;
        }

        private void Formatdgv()
        {
            dgv.Columns.Clear();
            dt = (DataTable)bc.objet;
            dgv.DataSource = dt;

            dgv.Columns["Id"].Visible = false;
            dgv.Columns["Name"].HeaderText = "Category";
            dgv.Columns["Sku"].HeaderText = "SKU";
            dgv.Columns["City"].HeaderText = "City";
            dgv.Columns["StockQuantity"].HeaderText = "Qty on hand";
            dgv.Columns["FullDescription"].HeaderText = "Description";

            DataGridViewButtonColumn btnColumn = new DataGridViewButtonColumn();
            btnColumn.Name = "Manufacture";
            btnColumn.HeaderText = "Manufacrue";
            btnColumn.Text = "Manufacture";
            btnColumn.UseColumnTextForButtonValue = true;
            dgv.Columns.Add(btnColumn);

            dgv.Columns["StockQuantity"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            dgv.Columns["Id"].ReadOnly = true;
            dgv.Columns["Name"].ReadOnly = true;
            dgv.Columns["Sku"].ReadOnly = true;
            dgv.Columns["City"].ReadOnly = true;
            dgv.Columns["StockQuantity"].ReadOnly = true;
            dgv.Columns["FullDescription"].ReadOnly = true;
            dgv.Columns["Manufacture"].ReadOnly = false;

            dgv_Resize();
        }
        private void btnExpand_Click(object sender, EventArgs e)
        {
            if (expanded)
            {
                pnSearch.Height = 37;
                expanded = false;
                btnExpand.ImageIndex = 1;

            }
            else
            {
                pnSearch.Height = 144;
                expanded = true;
                btnExpand.ImageIndex = 0;
            }
            dgv.Height = FlPanel.Height - pnSearch.Height - 10;

        }

        private void FlPanel_SizeChanged(object sender, EventArgs e)
        {
            foreach (Control child in FlPanel.Controls)
            {
                child.Width = FlPanel.Width - 10;
            }
            dgv.Height = FlPanel.Height - pnSearch.Height - 10;

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            PrintedProductsAdd ppa = new PrintedProductsAdd();
            ppa.Dock = DockStyle.Fill;
            this.Parent.Controls.Add(ppa);
            this.Parent.Controls.Remove(this);
        }
        private void dgv_Resize()
        {
            if (dgv.Columns.Count > 0)
            {
                int width = dgv.Width - 21;
                dgv.Columns["Id"].Width = 0;
                dgv.Columns["Name"].Width = (int)(width * (0.15));
                dgv.Columns["Sku"].Width = (int)(width * (0.10));
                dgv.Columns["City"].Width = (int)(width * (0.15));
                dgv.Columns["StockQuantity"].Width = (int)(width * (0.10));
                dgv.Columns["FullDescription"].Width = (int)(width * (0.35));
                dgv.Columns["Manufacture"].Width = (int)(width * (0.15));
            }
        }

        private void dgv_Resize(object sender, EventArgs e)
        {
            dgv_Resize();
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgv.Columns["Manufacture"].Index && e.RowIndex >= 0)
            {
                int IdX = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["Id"].Value);
                string nameX = dgv.Rows[e.RowIndex].Cells["Name"].Value.ToString();
                string skuX = dgv.Rows[e.RowIndex].Cells["Sku"].Value.ToString();
                string cityX = dgv.Rows[e.RowIndex].Cells["City"].Value.ToString();
                int qtyX = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["StockQuantity"].Value);

                var f1 = new ModalManufactureCustomerOrderCalculatorAdd(IdX, nameX,skuX,cityX,qtyX);
                DialogResult result = f1.ShowDialog();


                ModalManufactureSelectProduct mpp = this.Parent as ModalManufactureSelectProduct;
                mpp.DialogResult = DialogResult.OK;
            }
        }

        public void searchFilters()
        {
            this.Cursor = Cursors.WaitCursor;
            bc = Printed.PrintedProductsSearch("", "", "", "");
            if (!bc.error)
            {
                Formatdgv();
                FilterDgv();
            }
            this.Cursor = Cursors.Default;
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            searchFilters();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            cmbCategory.Text = string.Empty;
            cmbSku.Text = string.Empty;
            cmbCity.Text = string.Empty;
            txtDescription.Text = string.Empty;
            searchFilters();
        }

        private void dgv_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgv_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgv.IsCurrentCellDirty)
            {
                dgv.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void PrintedProducts_Load(object sender, EventArgs e)
        {
            cmbSku.Text = string.Empty;
            cmbCategory.Text = string.Empty;
            cmbCity.Text = string.Empty;
        }

        private void FilterDgv()
        {
            string s = "";
            dt.DefaultView.RowFilter = "NAME LIKE '%" + cmbCategory.Text + "%' AND Sku LIKE '%" + cmbSku.Text + "%' AND City LIKE '%" + cmbCity.Text + "%' AND FullDescription LIKE '%" + txtDescription.Text + "%'";
        }
        private void cmbCategory_TextChanged(object sender, EventArgs e)
        {
            FilterDgv();
        }
    }
}
