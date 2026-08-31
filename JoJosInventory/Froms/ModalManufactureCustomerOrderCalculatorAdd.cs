using JoJosInventory.Classes;
using JoJosInventory.Controls;
using JoJosInventory.Data;
using System.Data;
using System.Xml.Schema;

namespace JoJosInventory.Froms
{
    public partial class ModalManufactureCustomerOrderCalculatorAdd : Form
    {
        Base bc;
        Base bc2;
        DataTable dt;
        DataTable dt2;
        LookUp lookup = LookUp.Instance;
        BcLogin login = BcLogin.Instance;
        BcCustomerOrder corder = BcCustomerOrder.Instance;
        BcManufactureOrder morder = BcManufactureOrder.Instance;
        int ProductId;
        string NamE;
        string Sku;
        string City;
        int Qty;

        public ModalManufactureCustomerOrderCalculatorAdd(int productId, string name, string sku, string city, int qty)
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
            ProductId = productId;
            Name = name;
            Sku = sku;
            City = city;
            Qty = qty;
            lblName.Text = name;
            lblSKU.Text = sku;
            lblCity.Text = city;
            lblOnHand.Text = qty.ToString();
            lblRequired.Text = "0";
            lblDiff.Text = "0";
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        /// <summary>
        /// Avisa si algún material queda en negativo con la cantidad pedida y devuelve false si
        /// el operador decide no continuar. Se avisa pero no se bloquea: puede haber material
        /// que el sistema no refleja todavía.
        /// </summary>
        private bool ConfirmRawMaterialShortfall()
        {
            List<string> shortfalls = new List<string>();
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.Cells["TotalRaw"].Value == null) { continue; }
                int rest;
                if (!int.TryParse(row.Cells["TotalRaw"].Value.ToString(), out rest) || rest >= 0) { continue; }
                shortfalls.Add(string.Format("   {0}  —  short by {1}", row.Cells["RawSKU"].Value, -rest));
            }
            if (shortfalls.Count == 0) { return true; }

            DialogResult confirm = MessageBox.Show(
                "There is not enough raw material for this quantity:\r\n\r\n"
                + string.Join("\r\n", shortfalls)
                + "\r\n\r\nSaving will reserve material that is not in stock. Continue?",
                "Insufficient raw material", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            return confirm == DialogResult.Yes;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ConfirmRawMaterialShortfall()) { return; }

            btnSave.Enabled = false;

            // Crear la orden, mapearla y reservar el material tiene que ser todo o nada. Si la
            // reserva fallaba a mitad, la orden quedaba creada con solo parte de su material
            // reservado, y al cancelarla o borrarla se liberaba el total: AmountLocked negativo.
            Base work = morder.BeginWork();
            if (work.error)
            {
                btnSave.Enabled = true;
                MessageBox.Show(work.message, "Error starting save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                this.Cursor = Cursors.WaitCursor;
                Base bs = morder.ManufactureOrderCreate(login.Id, ProductId.ToString(), dpDate.Value.Date.ToString("yyyy-MM-dd"), "2", txtQuantity.Text);
                this.Cursor = Cursors.Default;
                if (bs.error)
                {
                    MessageBox.Show(bs.message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataTable dcorder = (DataTable)bs.objet;
                int ManufactureOrderId = Convert.ToInt32(dcorder.Rows[0][0]);

                //********************
                foreach (DataGridViewRow row in dgv2.Rows)
                {
                    if (row.Cells["Add"] != null && row.Cells["Add"].Value != null && !row.IsNewRow)
                    {
                        bool isChecked = Convert.ToBoolean(row.Cells["Add"].Value);
                        if (isChecked)
                        {
                            int odi = Int32.Parse(row.Cells["OrderId"].Value.ToString());
                            if (!ManufactureOrder_MappingCreate(odi.ToString(), ManufactureOrderId.ToString(), ProductId.ToString())) { return; }
                        }
                    }
                }
                //********************
                //Updating Raw Material
                foreach (DataGridViewRow rowi in dgv.Rows)
                {
                    if (!ManufactureOrder_RawMaterialReserve(ManufactureOrderId.ToString(), rowi.Cells["RawId"].Value.ToString(), rowi.Cells["ToManufacture"].Value.ToString())) { return; }
                }

                Base commit = morder.CommitWork();
                if (commit.error)
                {
                    MessageBox.Show(commit.message, "Error saving", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                this.DialogResult = DialogResult.OK;
            }
            finally
            {
                morder.RollbackWork();
                this.Cursor = Cursors.Default;
                if (this.DialogResult != DialogResult.OK) { btnSave.Enabled = true; }
            }
        }

        /// <summary>Devuelve true si el mapeo y la actualización del order item se aplicaron.</summary>
        private bool ManufactureOrder_MappingCreate(string IdOrder, string ManufactureOrderId, string ProductId)
        {
            this.Cursor = Cursors.WaitCursor;
            Base bs = morder.ManufactureOrder_MappingCreate(IdOrder, ManufactureOrderId, ProductId);
            this.Cursor = Cursors.Default;
            if (bs.error)
            {
                MessageBox.Show(bs.message, "Error mapping customer order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            bs = morder.ManufactureOrder_OrderItemUpdate(IdOrder, ProductId);
            this.Cursor = Cursors.Default;
            if (bs.error)
            {
                MessageBox.Show(bs.message, "Error updating order item", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        /// <summary>Devuelve true si la reserva de materia prima se registró y aplicó.</summary>
        private bool ManufactureOrder_RawMaterialReserve(string MOrderId, string IdRaw, string Valor)
        {
            Base bs = morder.ManufactureOrder_RawMaterialReserve(MOrderId, IdRaw, Valor);
            this.Cursor = Cursors.Default;
            if (bs.error)
            {
                MessageBox.Show(bs.message, "Error reserving raw material", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;

        }

        private void txtQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = UtilityClass.Quantity_KeyPress(e);
        }

        private void Formatdgv2()
        {
            try
            {

                dgv2.Columns.Clear();
                dt2 = (DataTable)bc2.objet;

                DataRow fr = dt2.Rows[0];

                dgv2.DataSource = dt2;
                dgv2.AutoGenerateColumns = true;

                DataGridViewCheckBoxColumn chkColumn = new DataGridViewCheckBoxColumn();
                chkColumn.Name = "Add";
                chkColumn.HeaderText = "Add";
                dgv2.Columns.Add(chkColumn);

                dgv2.Columns["Add"].DisplayIndex = 0;
                dgv2.Columns["OrderId"].DisplayIndex = 1;
                dgv2.Columns["OrderItemsId"].DisplayIndex = 2;
                dgv2.Columns["CustomerId"].DisplayIndex = 3;
                dgv2.Columns["OrderSource"].DisplayIndex = 4;
                dgv2.Columns["OrderDate"].DisplayIndex = 5;
                dgv2.Columns["Quantity"].DisplayIndex = 6;
                dgv2.Columns["omom"].DisplayIndex = 7;
                dgv2.Columns["email"].DisplayIndex = 8;

                dgv2.RowHeadersVisible = false;

                dgv2.Columns["OrderItemsId"].Visible = false;
                dgv2.Columns["CustomerId"].Visible = false;
                dgv2.Columns["omom"].Visible = false;

                dgv2.Columns["OrderId"].HeaderText = "Order";
                dgv2.Columns["OrderSource"].HeaderText = "Source";
                dgv2.Columns["OrderDate"].HeaderText = "Date";
                dgv2.Columns["Quantity"].HeaderText = "Quantity";
                dgv2.Columns["email"].HeaderText = "Email";

                /*dgv2.Columns["RawCurrentAmount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgv2.Columns["RawQty"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgv2.Columns["ToManufacture"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;*/

                foreach (DataGridViewColumn col in dgv2.Columns)
                {
                    col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                dgv2.Columns["Add"].ReadOnly = false;

                dgv2_Resize();
            }
            catch (Exception e) { }
        }
        private void dgv2_Resize()
        {
            if (dgv.Columns.Count > 0)
            {
                int width = dgv.Width - 21;
                dgv2.Columns["Add"].Width = (int)(width * (0.05));
                dgv2.Columns["OrderId"].Width = (int)(width * (0.19));
                dgv2.Columns["OrderSource"].Width = (int)(width * (0.19));
                dgv2.Columns["OrderDate"].Width = (int)(width * (0.19));
                dgv2.Columns["Quantity"].Width = (int)(width * (0.19));
                dgv2.Columns["email"].Width = (int)(width * (0.19));

            }
        }

        private void Formatdgv()
        {
            dgv.Columns.Clear();
            dt = (DataTable)bc.objet;

            if (dt.Rows.Count > 0) { txtQuantity.Enabled = true; } else { txtQuantity.Enabled = false; }
            if (dt.Rows[0][9] == DBNull.Value) { txtQuantity.Enabled = false; }


            DataRow fr = dt.Rows[0];

            lblName.Text = fr["Name"].ToString();
            lblSKU.Text = fr["Sku"].ToString();
            lblCity.Text = fr["City"].ToString();
            lblOnHand.Text = fr["StockQuantity"].ToString();

            dgv.DataSource = dt;
            dgv.AutoGenerateColumns = true;

            dgv.Columns["RawSKU"].DisplayIndex = 0;
            dgv.Columns["RawName"].DisplayIndex = 1;
            dgv.Columns["RawCurrentAmount"].DisplayIndex = 2;
            dgv.Columns["RawQty"].DisplayIndex = 3;
            dgv.Columns["TotalRaw"].DisplayIndex = 4;
            dgv.Columns["ToManufacture"].DisplayIndex = 5;

            dgv.RowHeadersVisible = false;
            dgv.Columns["ProductId"].Visible = false;
            dgv.Columns["Name"].Visible = false;
            dgv.Columns["SKU"].Visible = false;
            dgv.Columns["City"].Visible = false;
            dgv.Columns["StockQuantity"].Visible = false;
            dgv.Columns["RawId"].Visible = false;

            dgv.Columns["RawSKU"].HeaderText = "SKU";
            dgv.Columns["RawName"].HeaderText = "Category";
            dgv.Columns["RawCurrentAmount"].HeaderText = "Qty Available"; //On hands - Locked
            dgv.Columns["RawQty"].HeaderText = "Qty * Unit of Product";
            dgv.Columns["ToManufacture"].HeaderText = "To Manufacture";

            dgv.Columns["RawCurrentAmount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv.Columns["RawQty"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv.Columns["ToManufacture"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            dgv_Resize();
        }
        private void dgv_Resize()
        {
            if (dgv.Columns.Count > 0)
            {
                int width = dgv.Width - 21;
                dgv.Columns["RawSKU"].Width = (int)(width * (0.20)); ;
                dgv.Columns["RawName"].Width = (int)(width * (0.20)); ;
                dgv.Columns["RawCurrentAmount"].Width = (int)(width * (0.15));
                dgv.Columns["RawQty"].Width = (int)(width * (0.15));
                dgv.Columns["TotalRaw"].Width = (int)(width * (0.15));
                dgv.Columns["ToManufacture"].Width = (int)(width * (0.15));
            }
        }

        private void searchFilters()
        {
            this.Cursor = Cursors.WaitCursor;
            bc = morder.ManufactureCustomerOrderCalculator(ProductId.ToString());
            if (!bc.error)
            {
                Formatdgv();
                btnSave.Enabled = false;
            }
            this.Cursor = Cursors.Default;

            this.Cursor = Cursors.WaitCursor;
            bc2 = morder.ManufactureOrderGetOrderItemsByProduct(ProductId.ToString());
            if (!bc2.error)
            {
                Formatdgv2();
                btnSave.Enabled = false;
            }
            this.Cursor = Cursors.Default;

        }

        private void ModalManufactureCustomerOrderCalculator_Load(object sender, EventArgs e)
        {
            Cursor.Equals(Cursors.WaitCursor);
            searchFilters();
            Cursor.Equals(Cursors.Default);
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (txtQuantity.Text == "") txtQuantity.Text = "0";

                int rawQty;
                if (row.Cells["RawQty"].Value == null || string.IsNullOrWhiteSpace(row.Cells["RawQty"].Value.ToString()))
                {
                    rawQty = 0;
                }
                else
                {
                    rawQty = Int32.Parse(row.Cells["RawQty"].Value.ToString());
                }
                int rawCurrentAmount;
                if (row.Cells["RawCurrentAmount"].Value == null || string.IsNullOrWhiteSpace(row.Cells["RawCurrentAmount"].Value.ToString()))
                {
                    rawCurrentAmount = 0;
                }
                else
                {
                    rawCurrentAmount = Int32.Parse(row.Cells["RawCurrentAmount"].Value.ToString());
                }

                int ToManu = Int32.Parse(txtQuantity.Text.ToString()) * rawQty;
                int Rest = rawCurrentAmount - Int32.Parse(txtQuantity.Text.ToString()) * rawQty;

                // Mostrar el faltante real en vez de aplanarlo a 0. Esconderlo permitía crear
                // órdenes que reservan material inexistente sin que nadie lo notara.
                row.Cells["TotalRaw"].Value = Rest;
                row.Cells["TotalRaw"].Style.ForeColor = Rest < 0 ? Color.Red : dgv.DefaultCellStyle.ForeColor;
                row.Cells["ToManufacture"].Value = ToManu;
            }
            btnSave.Enabled = true;
        }


        private void ModalManufactureCustomerOrderCalculator_Resize(object sender, EventArgs e)
        {
            dgv_Resize();
        }

        private void dgv2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //Edit buttons
            /*if (e.ColumnIndex == dgv.Columns["Edit"].Index && e.RowIndex >= 0)
            {
                CustomerOrderEdit coe = new CustomerOrderEdit(Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["Id"].Value));
                coe.Dock = DockStyle.Fill;
                this.Parent.Controls.Add(coe);
                this.Parent.Controls.Remove(this);
            }*/
        }

        private void dgv_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            //Check           
            if (e.ColumnIndex == dgv2.Columns["Add"].Index && e.RowIndex >= 0)
            {

                bool test = false;

                foreach (DataGridViewRow row in dgv2.Rows)
                {

                    if (row.Cells["Add"] != null && row.Cells["Add"].Value != null && !row.IsNewRow)
                    {
                        bool isChecked = Convert.ToBoolean(row.Cells["Add"].Value);
                        if (isChecked)
                        {
                            int rowIndex = row.Index;
                            test = true;
                        }
                    }
                }

            }

        }
        private void dgv_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgv.IsCurrentCellDirty)
            {
                dgv.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgv2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dgv2.Columns["Add"].Index)
            {
                DataGridViewCheckBoxCell chkCell = (DataGridViewCheckBoxCell)dgv2.Rows[e.RowIndex].Cells["Add"];
                if (chkCell != null)
                {
                    bool isChecked = Convert.ToBoolean(chkCell.Value);
                    dgv2.Rows[e.RowIndex].Cells["Add"].Value = !isChecked; // Cambiar el estado del checkbox
                }
            }
        }
    }
}
