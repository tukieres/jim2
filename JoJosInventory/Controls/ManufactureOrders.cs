using JoJosInventory.Classes;
using System.Data;
using JoJosInventory.Data;
using JoJosInventory.Froms;

namespace JoJosInventory.Controls
{
    public partial class ManufactureOrders : UserControl
    {
        BcManufactureOrder Morders = BcManufactureOrder.Instance;
        Base bc;
        bool expanded = false;
        LookUp lookup = LookUp.Instance;
        DataTable dt;

        public ManufactureOrders()
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
            dgv.AllowUserToAddRows = false;
            dgv.RowHeadersVisible = false;
            searchFilters();
            lookup.event_UpdateLookUp += lookup_events_Lookup;
            SetCmbs();
        }

        private void SetCmbs()
        {
            string s = cmbCategory.Text;
            cmbCategory.DataSource = new BindingSource(lookup.RawCategories, null);
            cmbCategory.DisplayMember = "Value";
            cmbCategory.Text = s;

            s = cmbSKU.Text;
            cmbSKU.DataSource = new BindingSource(lookup.RawSku, null);
            cmbSKU.DisplayMember = "Value";
            cmbSKU.Text = s;

            s = cmbCity.Text;
            cmbCity.DataSource = new BindingSource(lookup.City, null);
            cmbCity.DisplayMember = "Value";
            cmbCity.Text = s;

            s = cmbStatus.Text;
            cmbStatus.DataSource = new BindingSource(lookup.OrderStatusType, null);
            cmbStatus.DisplayMember = "Value";
            cmbStatus.ValueMember = "Key";
            cmbStatus.Text = s;

        }

        private void lookup_events_Lookup(object sender, EventArgs e)
        {
            SetCmbs();
            ClearCmbs();

        }

        private void Formatdgv()
        {
            dgv.Columns.Clear();
            dt = (DataTable)bc.objet;
            dgv.DataSource = dt;

            DataGridViewCheckBoxColumn chkColumn = new DataGridViewCheckBoxColumn();
            chkColumn.Name = "ToDelete";
            chkColumn.HeaderText = "To delete";
            dgv.Columns.Add(chkColumn);
            dgv.Columns["ToDelete"].DisplayIndex = 0;
            dgv.Columns["MoId"].Visible = false;
            dgv.Columns["PrId"].Visible = false;
            dgv.Columns["StatusId"].Visible = false;
            dgv.Columns["Category"].HeaderText = "Category";
            dgv.Columns["SKU"].HeaderText = "Sku";
            dgv.Columns["City"].HeaderText = "City";
            dgv.Columns["Received"].HeaderText = "Received on";
            dgv.Columns["Finished"].HeaderText = "Finished on";
            dgv.Columns["StatusM"].HeaderText = "Status";
            dgv.Columns["Quantity"].HeaderText = "Quantity";

            DataGridViewButtonColumn btnColumn = new DataGridViewButtonColumn();
            btnColumn.Name = "Edit";
            btnColumn.HeaderText = "Edit";
            btnColumn.Text = "Edit";
            btnColumn.UseColumnTextForButtonValue = true;
            dgv.Columns.Add(btnColumn);

            dgv.Columns["ToDelete"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.Columns["Received"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.Columns["Finished"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            dgv.Columns["ToDelete"].ReadOnly = false;
            dgv.Columns["MoId"].ReadOnly = true;
            dgv.Columns["PrId"].ReadOnly = true;
            dgv.Columns["StatusId"].ReadOnly = true;
            dgv.Columns["Category"].ReadOnly = true;
            dgv.Columns["SKU"].ReadOnly = true;
            dgv.Columns["City"].ReadOnly = true;
            dgv.Columns["Received"].ReadOnly = true;
            dgv.Columns["Finished"].ReadOnly = true;
            dgv.Columns["StatusM"].ReadOnly = true;
            dgv.Columns["Quantity"].ReadOnly = false;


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
            var f1 = new ModalManufactureSelectProduct();
            DialogResult result = f1.ShowDialog();
            searchFilters();
        }
        private void dgv_Resize()
        {
            if (dgv.Columns.Count > 0)
            {

                int width = dgv.Width - 21;
                dgv.Columns["ToDelete"].Width = (int)(width * (0.11));
                dgv.Columns["Category"].Width = (int)(width * (0.11));
                dgv.Columns["SKU"].Width = (int)(width * (0.11));
                dgv.Columns["City"].Width = (int)(width * (0.11));
                dgv.Columns["Received"].Width = (int)(width * (0.11));
                dgv.Columns["Finished"].Width = (int)(width * (0.11));
                dgv.Columns["StatusM"].Width = (int)(width * (0.11));
                dgv.Columns["Quantity"].Width = (int)(width * (0.11));
                dgv.Columns["Edit"].Width = (int)(width * (0.11));

            }
        }

        private void dgv_Resize(object sender, EventArgs e)
        {
            dgv_Resize();
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //Edit buttons
            if (e.ColumnIndex == dgv.Columns["Edit"].Index && e.RowIndex >= 0)
            {
                var f1 = new ModalManufactureCustomerOrderCalculatorEdit(Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["MoId"].Value));
                DialogResult result = f1.ShowDialog();
                searchFilters();
            }
        }

        public void searchFilters()
        {
            this.Cursor = Cursors.WaitCursor;            
            bc = Morders.ManufactureOrdersSearch(txtLastRecords.Text, "", "", "", "",null,null);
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
            lookup.UpdateLookUp();
            ClearCmbs();
            searchFilters();
        }

        private void dgv_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            //Check to delete            
            if (e.ColumnIndex == dgv.Columns["ToDelete"].Index && e.RowIndex >= 0)
            {
                //bool isCheckeo = Convert.ToBoolean(dgv.Rows[e.RowIndex].Cells["ToDelete"].Value);
                bool test = false;

                foreach (DataGridViewRow row in dgv.Rows)
                {

                    if (row.Cells["todelete"] != null && row.Cells["toDelete"].Value != null && !row.IsNewRow)
                    {
                        bool isChecked = Convert.ToBoolean(row.Cells["toDelete"].Value);
                        if (isChecked)
                        {
                            int rowIndex = row.Index;
                            test = true;
                        }
                    }
                }
                if (test) { btnDelete.Enabled = true; } else { btnDelete.Enabled = false; }
            }

        }

        private void dgv_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgv.IsCurrentCellDirty)
            {
                dgv.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var resp = MessageBox.Show("This operation cannot be reversed, do you wish to delete the selected manufacture orders?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (resp.ToString() == "Yes")
            {
                this.Cursor = Cursors.WaitCursor;
                List<string> markedIds = new List<string>();
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.Cells["ToDelete"] != null && row.Cells["ToDelete"].Value != null && !row.IsNewRow)
                    {
                        bool isChecked = Convert.ToBoolean(row.Cells["ToDelete"].Value);
                        if (isChecked)
                        {
                            string id = row.Cells["MoId"].Value.ToString();
                            markedIds.Add(id);
                        }
                    }
                }                
                string formattedIds = "(" + string.Join(",", markedIds) + ")";                
                Base bs = Morders.ManufactureOrdersDelete2(formattedIds);
                if (bs.error == false) { searchFilters(); } else { MessageBox.Show(bs.message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }

                this.Cursor = Cursors.Default;
            }
         }

        private void CustomerOrders_Load(object sender, EventArgs e)
        {
            ClearCmbs();
        }

        private void ClearCmbs()
        {
            cmbCategory.Text = string.Empty;
            cmbSKU.Text = string.Empty;
            cmbStatus.Text = string.Empty;
            cmbCity.Text = string.Empty;
            txtLastRecords.Text = "100";
        }

        private void FilterDgv()
        {
            try
            {
                string filter = "";

                // Filtrar por EMAIL
                if (!string.IsNullOrEmpty(cmbCategory.Text))
                {
                    filter += $"Category LIKE '%{cmbCategory.Text}%' AND ";
                }

                if (!string.IsNullOrEmpty(cmbCity.Text))
                {
                    filter += $"City LIKE '%{cmbCity.Text}%' AND ";
                }

                // Filtrar por ExternalId
                if (!string.IsNullOrEmpty(cmbSKU.Text))
                {
                    filter += $"SKU LIKE '%{cmbSKU.Text}%' AND ";
                }

                // Filtrar por Status
                if (!string.IsNullOrEmpty(cmbStatus.Text))
                {
                    filter += $"StatusM LIKE '%{cmbStatus.Text}%' AND ";
                }

                // Eliminar el "AND" adicional al final del filtro
                if (!string.IsNullOrEmpty(filter))
                {
                    filter = filter.Remove(filter.Length - 5); // Eliminar los últimos 5 caracteres (" AND ")
                }

                dt.DefaultView.RowFilter = filter;
            }
            catch
            {
                // Manejar cualquier excepción aquí, si es necesario
            }

        }
        private void cmbCategory_TextChanged(object sender, EventArgs e)
        {
            FilterDgv();
        }

        private void txtLastRecords_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = UtilityClass.Quantity_KeyPress(e);
        }

        private void txtLastRecords_TextChanged(object sender, EventArgs e)
        {
            searchFilters();
        }

        private void dpDate_ValueChanged(object sender, EventArgs e)
        {
            FilterDgv();
        }
    }
}
