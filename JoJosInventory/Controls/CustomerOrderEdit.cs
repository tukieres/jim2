using JoJosInventory.Classes;
using JoJosInventory.Data;
using JoJosInventory.Froms;
using System.Data;
using System.Windows.Forms;

namespace JoJosInventory.Controls
{
    public partial class CustomerOrderEdit : UserControl
    {
        bool expanded = false;
        int h = 0; //is used to control completed orders. If is == 3 the the order is completed
        int Id = 0;
        Base bc;
        DataTable dt;
        BcCustomerOrder corder = BcCustomerOrder.Instance;
        BcPrinted pprinted = BcPrinted.Instance;
        LookUp lookup = LookUp.Instance;
        BcLogin login = BcLogin.Instance;
        private object originalValue;
        private object originalValueRequired;

        public CustomerOrderEdit(int id)
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
            Id = id;
            dgv.AllowUserToAddRows = false;
            dgv.RowHeadersVisible = false;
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

            s = cmbStatus.Text;
            cmbStatus.DataSource = new BindingSource(lookup.OrderStatusType, null);
            cmbStatus.DisplayMember = "Value";
            cmbStatus.ValueMember = "Key";
            cmbStatus.Text = s;

            s = cmbSearchCategory.Text;
            cmbSearchCategory.DataSource = new BindingSource(lookup.RawCategories, null);
            cmbSearchCategory.DisplayMember = "Value";
            cmbSearchCategory.Text = s;

            s = cmbSearchSKU.Text;
            cmbSearchSKU.DataSource = new BindingSource(lookup.RawSku, null);
            cmbSearchSKU.DisplayMember = "Value";
            cmbSearchSKU.Text = s;

            s = cmbSearchCity.Text;
            cmbSearchCity.DataSource = new BindingSource(lookup.City, null);
            cmbSearchCity.DisplayMember = "Value";
            cmbSearchCity.Text = s;

        }

        private void lookup_events_Lookup(object sender, EventArgs e)
        {
            SetCmbs();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            CloseMe();
        }

        public void CloseMe()
        {
            CustomerOrdersBase cob = (CustomerOrdersBase)this.Parent;
            cob.ShowCo();
            this.Parent.Controls.Remove(this);
            this.Dispose();
        }

        private void label_Click(object sender, EventArgs e)
        {
            CloseMe();
        }

        private void lblBack_MouseEnter(object sender, EventArgs e)
        {
            Cursor = Cursors.Hand;
        }

        private void lblBack_MouseLeave(object sender, EventArgs e)
        {
            Cursor = Cursors.Default;
        }

        private void FlPanel_SizeChanged(object sender, EventArgs e)
        {
            foreach (Control child in FlPanel.Controls)
            {
                child.Width = FlPanel.Width;
            }
            dgv.Height = FlPanel.Height - pnData.Height - pnSearch.Height - 10;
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
                pnSearch.Height = 84;
                expanded = true;
                btnExpand.ImageIndex = 0;
            }
            dgv.Height = FlPanel.Height - pnData.Height - pnSearch.Height - 10;

        }
        private void Formatdgv()
        {                        
            dgv.Columns.Clear();            
            dt = (DataTable)bc.objet;
            dgv.DataSource = dt;
            dgv.AutoGenerateColumns = true;

            var btnColumn = new DataGridViewButtonColumn();
            btnColumn.Name = "Edit";
            btnColumn.HeaderText = "Edit";
            btnColumn.Text = "Edit";
            btnColumn.UseColumnTextForButtonValue = true;
            dgv.Columns.Add(btnColumn);

            var btnColumn2 = new DataGridViewButtonColumn();
            btnColumn2.Name = "Manufacture";
            btnColumn2.HeaderText = "Manufacture";
            btnColumn2.Text = "Manufacture";
            btnColumn2.UseColumnTextForButtonValue = true;
            dgv.Columns.Add(btnColumn2);

            dgv.Columns["ProductId"].DisplayIndex = 0;
            dgv.Columns["OrderItemId"].DisplayIndex = 1;
            dgv.Columns["Sku"].DisplayIndex = 2;
            dgv.Columns["Category"].DisplayIndex = 3;
            dgv.Columns["City"].DisplayIndex = 4;
            dgv.Columns["Required"].DisplayIndex = 5;
            dgv.Columns["OnHand"].DisplayIndex = 6;
            dgv.Columns["StatusId"].DisplayIndex = 7;
            dgv.Columns["Name"].DisplayIndex = 8;
            dgv.Columns["Edit"].DisplayIndex = 9;
            dgv.Columns["Manufacture"].DisplayIndex = 10;

            dgv.Columns["ProductId"].Visible = false;
            dgv.Columns["OrderItemId"].Visible = false;
            dgv.Columns["StatusId"].Visible = false;
            dgv.Columns["IsDeleted"].Visible = false;

            dgv.Columns["Required"].HeaderText = "Required Qty";
            dgv.Columns["OnHand"].HeaderText = "Qty on Hands";
            dgv.Columns["Name"].HeaderText = "Status";

            dgv.Columns["SKU"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.Columns["Required"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv.Columns["OnHand"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv.Columns["Name"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            dgv.Columns["Sku"].ReadOnly = true;
            dgv.Columns["Category"].ReadOnly = true;
            dgv.Columns["City"].ReadOnly = true;
            dgv.Columns["Required"].ReadOnly = false;
            dgv.Columns["OnHand"].ReadOnly = true;
            dgv.Columns["Name"].ReadOnly = true;

            dgv_Resize();
        }
        private void dgv_Resize()
        {
            if (dgv.Columns.Count > 0)
            {
                int width = dgv.Width - 21;
                dgv.Columns["Sku"].Width = (int)(width * (0.10)); ;
                dgv.Columns["Category"].Width = (int)(width * (0.10)); ;
                dgv.Columns["City"].Width = (int)(width * (0.10));
                dgv.Columns["Required"].Width = (int)(width * (0.16));
                dgv.Columns["OnHand"].Width = (int)(width * (0.16));
                dgv.Columns["Name"].Width = (int)(width * (0.16));
                dgv.Columns["Edit"].Width = (int)(width * (0.10));
                dgv.Columns["Manufacture"].Width = (int)(width * (0.12));
            }
        }

        private void searchFilters()
        {
            this.Cursor = Cursors.WaitCursor;
            bc = corder.CustomerOrderDefinition(Id);
            if (!bc.error)
            {
                Formatdgv();
                FilterDgv();
                lblUnsaved.Visible = false;
                btnSave.Enabled = false;
                btnSaveContinue.Enabled = false;
            }
            this.Cursor = Cursors.Default;
        }
        private void FilterDgv()
        {
            if (dt != null)
            {
                dt.DefaultView.RowFilter = "Category LIKE '%" + cmbSearchCategory.Text + "%' AND Sku LIKE '%" + cmbSearchSKU.Text + "%' AND City LIKE '%" + cmbSearchCity.Text + "%'";
            }

        }
        private void CustomerOrdersEdit_Load(object sender, EventArgs e)
        {
            Cursor.Equals(Cursors.WaitCursor);
            DataTable dtb = (DataTable)corder.CustomerOrderId(Id).objet;
            if (dtb != null)
            {
                foreach (DataRow dr in dtb.Rows)
                {
                    dpDate.Value = DateTime.Parse(dr[5].ToString());
                    txtOrderSource.Text = dr[3].ToString();
                    h = Int16.Parse(dr[1].ToString());
                    cmbCustomer.SelectedValue = h;
                    h = Int16.Parse(dr[6].ToString());
                    cmbStatus.SelectedValue = h;
                    if (h == 3) { pnData.Enabled = false; /*dgv.Enabled = false;*/} //if is completed
                    txtComments.Text = dr[8].ToString();
                }
            }
            cmbSearchCategory.Text = string.Empty;
            cmbSearchSKU.Text = string.Empty;
            cmbSearchCity.Text = string.Empty;
            lblUnsaved.Visible = false;
            btnSave.Enabled = false;
            btnSaveContinue.Enabled = false;
            searchFilters();
            Cursor.Equals(Cursors.Default);

        }

        private void dgv_Resize(object sender, EventArgs e)
        {
            dgv_Resize();
        }

        private void txtQty_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = UtilityClass.Quantity_KeyPress(e);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            cmbSearchCategory.Text = string.Empty;
            cmbSearchCity.Text = string.Empty;
            cmbSearchSKU.Text = string.Empty;
            searchFilters();
            FilterDgv();
        }

        private void cmbSearchCategory_TextChanged(object sender, EventArgs e)
        {
            FilterDgv();
        }


        public void UpdateDgv(int id, string? Qty, string? StatusId, string? Status)
        {
            if (Qty == "") { Qty = null; }
            if (StatusId == "-1") { StatusId = null; Status = null; }
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.Cells["ProductId"].Value.ToString() == id.ToString())
                {
                    row.Cells["Required"].Value = (Qty == null) ? DBNull.Value : Qty;
                    row.Cells["Name"].Value = (Status == null) ? DBNull.Value : Status;
                    row.Cells["StatusId"].Value = (StatusId == null) ? DBNull.Value : StatusId;
                }
            }
            lblUnsaved.Visible = true;
            btnSave.Enabled = true;
            btnSaveContinue.Enabled = true;
            CustomerOrderUpdate();
        }
        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Check if a valid cell was clicked (avoid errors if clicked outside the data)
            if (e.RowIndex >= 0)
            {
                // Check if the status is "Completed" (Id = 3)
                if (dgv.Rows[e.RowIndex].Cells["StatusId"].Value.ToString() == "3")
                {
                    MessageBox.Show("It cannot be edited or manufactured because it is marked as completed!", "Warning", MessageBoxButtons.OK);
                    return; // Exit the function, preventing editing
                }

                // Allow editing of the "Required" cell if that column is clicked
                /*if (e.ColumnIndex == dgv.Columns["Required"].Index && e.RowIndex >= 0)
                {
                    dgv.BeginEdit(true); // Allow editing of the "Required" cell
                }*/

                // Handle the "Edit" button
                if (e.ColumnIndex == dgv.Columns["Edit"].Index && e.RowIndex >= 0)
                {
                    int Id = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["ProductId"].Value);
                    string Name = dgv.Rows[e.RowIndex].Cells["Category"].Value.ToString();
                    string Sku = dgv.Rows[e.RowIndex].Cells["Sku"].Value.ToString();
                    string Required = dgv.Rows[e.RowIndex].Cells["Required"].Value.ToString();

                    int StsId = -1;
                    object cellValue = dgv.Rows[e.RowIndex].Cells["StatusId"].Value;
                    if (cellValue != null && cellValue != DBNull.Value)
                    {
                        StsId = Convert.ToInt32(cellValue);
                    }

                    var f1 = new ModalCustomerOrderItemDefinition(Name, Sku, Required, Id, StsId, this);
                    DialogResult result = f1.ShowDialog();
                }

                // Handle the "Manufacture" button
                if (e.ColumnIndex == dgv.Columns["Manufacture"].Index && e.RowIndex >= 0)
                {
                    var requiredCellValue = dgv.Rows[e.RowIndex].Cells["Required"].Value;
                    if (requiredCellValue == DBNull.Value || Convert.ToInt32(requiredCellValue) == 0)
                    {
                        MessageBox.Show("Eeek, You must add a required value!", "Warning", MessageBoxButtons.OK);
                    }
                    else
                    {
                        int ProductId = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["ProductId"].Value);
                        int OrderItemId = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["OrderItemId"].Value);
                        var f1 = new ModalManufactureCustomerOrderCalculator(Id, ProductId, OrderItemId);
                        DialogResult result = f1.ShowDialog();
                        searchFilters();
                    }
                }
            }
        }

        private void CustomerOrderUpdate()
        {
            this.Cursor = Cursors.WaitCursor;
            dt.DefaultView.RowFilter = "";

            string concatenate = string.Empty;
            foreach (DataGridViewRow row in dgv.Rows)//actauliza todos los order items
            {
                var cellValue = row.Cells["Required"].Value;
                if (cellValue != null)
                    if (cellValue.ToString() != string.Empty)
                    {
                        {
                            if (concatenate == string.Empty)//very first time
                            {
                                if (cmbStatus.SelectedValue.ToString() != "3")//en caso de no estar completada la orden
                                {
                                    concatenate = "(" + Id + "," + row.Cells["ProductId"].Value + "," + row.Cells["Required"].Value + "," + row.Cells["StatusId"].Value + ")";
                                }
                                else //completado
                                {
                                    //bc = pprinted.PrintedProductsIncreaseOrdecrease(Convert.ToInt32(row.Cells["ProductId"].Value), row.Cells["Required"].Value.ToString(), "-");
                                    concatenate = "(" + Id + "," + row.Cells["ProductId"].Value + "," + row.Cells["Required"].Value + "," + 3 + ")"; //marca como completado a todos los items
                                }
                            }
                            else //no at first time
                            {
                                if (cmbStatus.SelectedValue.ToString() != "3")//en caso de no estar completada la orden
                                {
                                    concatenate = concatenate + " ,(" + Id + "," + row.Cells["ProductId"].Value + "," + row.Cells["Required"].Value + "," + row.Cells["StatusId"].Value + ")";
                                }
                                else//completados
                                {
                                    //bc = pprinted.PrintedProductsIncreaseOrdecrease(Convert.ToInt32(row.Cells["ProductId"].Value), row.Cells["Required"].Value.ToString(), "-");
                                    concatenate = concatenate + " ,(" + Id + "," + row.Cells["ProductId"].Value + "," + row.Cells["Required"].Value + "," + 3 + ")";//marca como completado a todos los items
                                }
                            }
                        }
                    }
            }
            /*string concatenate = string.Empty;
            HashSet<int> productosProcesados = new HashSet<int>();

            foreach (DataGridViewRow row in dgv.Rows)
            {
                var cellValue = row.Cells["Required"].Value;
                if (cellValue == null || string.IsNullOrWhiteSpace(cellValue.ToString()))
                    continue;

                int productId = Convert.ToInt32(row.Cells["ProductId"].Value);
                if (productosProcesados.Contains(productId))
                    continue;
                productosProcesados.Add(productId);

                int statusId = cmbStatus.SelectedValue.ToString() != "3"
                    ? Convert.ToInt32(row.Cells["StatusId"].Value)
                    : 3;

                string fila = $"({Id},{productId},{row.Cells["Required"].Value},{statusId})";

                if (string.IsNullOrEmpty(concatenate))
                    concatenate = fila;
                else
                    concatenate += " , " + fila;
            }*/

            //actualiza el customer order
            Base bs = corder.CustomerOrdersEdit(Id.ToString(), txtOrderSource.Text, dpDate.Value.ToString(), cmbStatus.SelectedValue.ToString(), txtComments.Text, login.Id, concatenate, cmbCustomer.SelectedValue.ToString());

            FilterDgv();

            this.Cursor = Cursors.Default;
            if (!bs.error)
            {
                lblUnsaved.Visible = false;
                btnSave.Enabled = false;
                btnSaveContinue.Enabled = false;
                searchFilters();
            }
            else
            {
                MessageBox.Show(bs.message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void cmbCategory_TextChanged(object sender, EventArgs e)
        {
            if (txtOrderSource.Text.Length > 0 && cmbCustomer.Text.Length > 0 && cmbStatus.Text.Length > 0)
            {
                btnSave.Enabled = true;
                btnSaveContinue.Enabled = true;
            }
            else
            {
                btnSave.Enabled = false;
                btnSaveContinue.Enabled = false;
            }
            lblUnsaved.Visible = true;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            CustomerOrderUpdate();
            CloseMe();
        }

        private void btnSaveContinue_Click(object sender, EventArgs e)
        {
            CustomerOrderUpdate();
            if (cmbStatus.SelectedValue.ToString() == "3") { pnData.Enabled = false; dgv.Enabled = false; }
        }

        private void dgv_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            /*if (dgv.Columns[e.ColumnIndex].Name == "Required")
            {
                if (!int.TryParse(e.FormattedValue.ToString(), out int newIntegerValue) || newIntegerValue < 0)
                {
                    dgv.Rows[e.RowIndex].Cells["StatusId"].Value = originalValue;
                    e.Cancel = true;
                    MessageBox.Show("Por favor, ingrese un valor numérico entero válido.", "Valor no válido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }*/
        }

        /*private void dgv_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgv.Columns[e.ColumnIndex].Name == "Required")
            {
                if ((!int.TryParse(dgv.Rows[e.RowIndex].Cells["StatusId"].Value.ToString(), out int newIntegerValue) || newIntegerValue < 0) && (!int.TryParse(dgv.Rows[e.RowIndex].Cells["Required"].Value.ToString(), out int newIntegerValue2) || newIntegerValue2 < 0))
                {
                    dgv.Rows[e.RowIndex].Cells["StatusId"].Value = originalValue;
                    dgv.Rows[e.RowIndex].Cells["Required"].Value = originalValueRequired;
                    //e.Cancel = true;
                    //MessageBox.Show("Por favor, ingrese un valor numérico entero válido.", "Valor no válido", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    dgv.Rows[e.RowIndex].Cells["StatusId"].Value = 2;
                    dgv.Rows[e.RowIndex].Cells["Name"].Value = "Pending"; // Asume que la columna "Name" representa el nombre del estatus
                }
                // Cambiar el estatus a "Pending" (Id = 2)
                
                // Marca como cambios sin guardar
                lblUnsaved.Visible = true;
                btnSave.Enabled = true;
                btnSaveContinue.Enabled = true;

                // Actualizar orden
                if (dgv.IsCurrentCellInEditMode)
                {
                    dgv.EndEdit();
                }
                //CustomerOrderUpdate();
                this.BeginInvoke(new MethodInvoker(CustomerOrderUpdate));
            }
        }*/
        private void dgv_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (dgv.Columns[e.ColumnIndex].Name == "Required")
            {
                var cell = dgv.Rows[e.RowIndex].Cells["Required"];
                var input = cell.Value?.ToString()?.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    cell.Value = DBNull.Value;
                }
                else if (!int.TryParse(input, out int qty) || qty < 0)
                {
                    cell.Value = originalValueRequired;
                    dgv.Rows[e.RowIndex].Cells["StatusId"].Value = originalValue;
                    return;
                }
                else
                {
                    dgv.Rows[e.RowIndex].Cells["StatusId"].Value = 2;
                    dgv.Rows[e.RowIndex].Cells["Name"].Value = "Pending";
                }

                lblUnsaved.Visible = true;
                btnSave.Enabled = true;
                btnSaveContinue.Enabled = true;

                if (dgv.IsCurrentCellInEditMode)
                {
                    dgv.EndEdit();
                }

                this.BeginInvoke(new MethodInvoker(CustomerOrderUpdate));
            }
        }




        private void dgv_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            originalValue = dgv[e.ColumnIndex, e.RowIndex].Value;
            if (dgv.Columns[e.ColumnIndex].Name == "Required")
            {
                originalValueRequired = originalValue;
            }
        }
    }
}
