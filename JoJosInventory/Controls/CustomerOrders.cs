using JoJosInventory.Classes;
using System.Data;
using JoJosInventory.Data;

namespace JoJosInventory.Controls
{
    public partial class CustomerOrders : UserControl
    {
        BcCustomerOrder Corders = BcCustomerOrder.Instance;
        Base bc;
        bool expanded = false;
        LookUp lookup = LookUp.Instance;
        DataTable dt;

        public CustomerOrders()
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
            string s = cmbCustomer.Text;
            cmbCustomer.DataSource = new BindingSource(lookup.Customers, null);
            cmbCustomer.DisplayMember = "Value";
            cmbCustomer.ValueMember = "Key";
            cmbCustomer.Text = s;

            s = cmbOrderNumber.Text;
            cmbOrderNumber.DataSource = new BindingSource(lookup.Orders, null);
            if (lookup.Orders.Count > 0)
            {
                cmbOrderNumber.DisplayMember = "Value";
                cmbOrderNumber.ValueMember = "Key";
                cmbOrderNumber.Text = s;
            }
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
            dgv.Columns["Id"].Visible = false;
            dgv.Columns["email"].Visible = false;
            dgv.Columns["OrderNumber"].HeaderText = "Order #";
            dgv.Columns["ExternalId"].HeaderText = "Order Source #";
            dgv.Columns["Date"].HeaderText = "Received On";
            dgv.Columns["FinishDate"].HeaderText = "Finished On";
            dgv.Columns["Status"].HeaderText = "Status";
            dgv.Columns["Comments"].Visible = false;
            dgv.Columns["CustName"].HeaderText = "Store - City";
            dgv.Columns["CustName"].DisplayIndex = 1;

            DataGridViewButtonColumn btnColumn = new DataGridViewButtonColumn();
            btnColumn.Name = "Edit";
            btnColumn.HeaderText = "Edit";
            btnColumn.Text = "Edit";
            btnColumn.UseColumnTextForButtonValue = true;
            dgv.Columns.Add(btnColumn);

            dgv.Columns["ToDelete"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.Columns["Date"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.Columns["FinishDate"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            dgv.Columns["ToDelete"].ReadOnly = false;
            dgv.Columns["Id"].ReadOnly = true;
            dgv.Columns["CustName"].ReadOnly = true;
            dgv.Columns["email"].ReadOnly = true;
            dgv.Columns["OrderNumber"].ReadOnly = true;
            dgv.Columns["ExternalId"].ReadOnly = true;
            dgv.Columns["Date"].ReadOnly = true;
            dgv.Columns["FinishDate"].ReadOnly = true;
            dgv.Columns["Status"].ReadOnly = true;
            dgv.Columns["Edit"].ReadOnly = false;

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
            CustomerOrdersAdd co = new CustomerOrdersAdd();
            co.Dock = DockStyle.Fill;
            this.Parent.Controls.Add(co);            
            this.Parent.Controls.Remove(this);
        }
        private void dgv_Resize()
        {
            if (dgv.Columns.Count > 0)
            {
                int width = dgv.Width - 21;
                dgv.Columns["ToDelete"].Width = (int)(width * (0.05));
                dgv.Columns["CustName"].Width = (int)(width * (0.10));
                dgv.Columns["OrderNumber"].Width = (int)(width * (0.15));
                dgv.Columns["ExternalId"].Width = (int)(width * (0.15));
                dgv.Columns["Date"].Width = (int)(width * (0.15));
                dgv.Columns["FinishDate"].Width = (int)(width * (0.15));
                dgv.Columns["Status"].Width = (int)(width * (0.15));
                dgv.Columns["Edit"].Width = (int)(width * (0.10));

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
                CustomerOrderEdit coe = new CustomerOrderEdit(Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["Id"].Value));
                coe.Dock = DockStyle.Fill;
                this.Parent.Controls.Add(coe);
                this.Parent.Controls.Remove(this);
            }
        }

        public void searchFilters()
        {
            this.Cursor = Cursors.WaitCursor;
            bc = Corders.CustomerOrdersSearch(txtLastRecords.Text, cmbCustomer.Text, chkDate.Checked ? DateOnly.FromDateTime(dpDate.Value).ToString() : null, cmbStatus.Text, cmbOrderNumber.Text, txtSource.Text);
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
            var resp = MessageBox.Show("This operation cannot be reversed, do you wish to delete the selected customer orders?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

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
                            string id = row.Cells["Id"].Value.ToString();
                            markedIds.Add(id);
                        }
                    }
                }
                string formattedIds = "(" + string.Join(",", markedIds) + ")";
                Base bs = Corders.CustomerOrdersDelete(formattedIds);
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
            cmbCustomer.Text = string.Empty;
            cmbOrderNumber.Text = string.Empty;
            cmbStatus.Text = string.Empty;
            chkDate.Checked = false;
            txtSource.Text = string.Empty;
            txtLastRecords.Text = "100";
        }

        private void FilterDgv()
        {
            try
            {
                string filter = "";

                // Filtrar por EMAIL
                if (!string.IsNullOrEmpty(cmbCustomer.Text))
                {
                    filter += $"CustName LIKE '%{cmbCustomer.Text}%' AND ";
                }

                // Filtrar por OrderNumber
                if (!string.IsNullOrEmpty(cmbOrderNumber.Text))
                {
                    filter += $"Id = {cmbOrderNumber.Text} AND ";
                }

                // Filtrar por ExternalId
                if (!string.IsNullOrEmpty(txtSource.Text))
                {
                    filter += $"ExternalId LIKE '%{txtSource.Text}%' AND ";
                }

                // Filtrar por Status
                if (!string.IsNullOrEmpty(cmbStatus.Text))
                {
                    filter += $"Status LIKE '%{cmbStatus.Text}%' AND ";
                }

                // Filtrar por Date si la casilla está marcada
                if (chkDate.Checked && !string.IsNullOrEmpty(dpDate.Text))
                {
                    // Asegúrate de que dpDate.Text contenga una fecha válida
                    DateTime date;
                    if (DateTime.TryParse(dpDate.Text, out date))
                    {
                        filter += $"Date = '{date.ToShortDateString()}' AND ";
                    }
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

        private void chkDate_CheckedChanged(object sender, EventArgs e)
        {
            dpDate.Enabled = chkDate.Checked;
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
