using JoJosInventory.Classes;
using JoJosInventory.Controls;
using JoJosInventory.Data;
using System.Data;
using System.Linq.Expressions;
using System.Windows.Forms.Design.Behavior;
using System.Xml.Schema;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace JoJosInventory.Froms
{
    public partial class ModalManufactureCustomerOrderCalculatorEdit : Form
    {
        Base bc;
        Base bc2;
        DataTable dt;
        DataTable dt2;
        DataTable dt3;
        LookUp lookup = LookUp.Instance;
        BcLogin login = BcLogin.Instance;
        BcCustomerOrder corder = BcCustomerOrder.Instance;
        BcManufactureOrder morder = BcManufactureOrder.Instance;
        BcPrinted Pproduct = BcPrinted.Instance;
        int MoId;
        int ProductId;
        string NamE;
        string Sku;
        string City;
        int Qty;
        int IMOrder;

        // Status de orden de manufactura con efecto de inventario implementado en
        // DbSingleton.ManufactureOrder_RawMaterialUpdate. Cualquier otro se rechaza allí.
        static readonly int[] SupportedStatus = { 2, 3, 4, 6 };

        public ModalManufactureCustomerOrderCalculatorEdit(int IdManufactureOrder)
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
            IMOrder = IdManufactureOrder;
            bc = morder.ManufactureOrderGetOrderById(IdManufactureOrder.ToString());
            dt3 = (DataTable)bc.objet;

            DataRow fr = dt3.Rows[0];

            // Solo ofrecer los status que ManufactureOrder_RawMaterialUpdate sabe ajustar
            // (2 Received, 3 Processing, 4 Finished, 6 Cancelled). La consulta que llena el
            // lookup no tiene WHERE, así que cualquier fila de la tabla era seleccionable, y
            // elegir una no soportada movía la orden sin tocar la reserva de materia prima.
            int currentStatus = Convert.ToInt32(fr["MoStatusId"]);
            Dictionary<int, string> selectableStatus = lookup.ManufacturingOrdersStatusType
                .Where(s => SupportedStatus.Contains(s.Key) || s.Key == currentStatus)
                .ToDictionary(s => s.Key, s => s.Value);

            cmbStatus.DataSource = new BindingSource(selectableStatus, null);
            cmbStatus.DisplayMember = "Value";
            cmbStatus.ValueMember = "Key";


            cmbStatus.SelectedValue = currentStatus;
            MoId = Convert.ToInt32(fr["MoId"]);
            ProductId = Convert.ToInt32(fr["PoId"]);
            Name = fr["Category"].ToString();
            Sku = fr["SKU"].ToString();
            City = fr["City"].ToString();
            Qty = Convert.ToInt32(fr["QtyRequired"]);
            lblName.Text = Name;
            lblSKU.Text = Sku;
            lblCity.Text = City;
            lblOnHand.Text = Qty.ToString();
            txtRequired.Text = fr["QtyRequired"].ToString();
            lblDiff.Text = "0";
            if (fr["ReceivedDate"] != DBNull.Value && fr["ReceivedDate"] != null)
            {
                dpDate.Value = Convert.ToDateTime(fr["ReceivedDate"]);
            }

            if (fr["FinishDate"] != DBNull.Value && fr["FinishDate"] != null)
            {
                dpFinish.Value = Convert.ToDateTime(fr["FinishDate"]);
            }


            if (cmbStatus.SelectedValue.ToString() == "6" || cmbStatus.SelectedValue.ToString() == "4") { DisableControls(this); }

        }

        private void DisableControls(Control control)
        {
            foreach (Control childControl in control.Controls)
            {
                DisableControls(childControl);
                childControl.Enabled = false;
            }
            btnCancel.Enabled = true;
        }


        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            /* Manufacturing order status
            Id	Status
            2	Received
            3	Processing
            4	Finished
            6	Cancelled
            */

            if (!ConfirmRawMaterialShortfall()) { return; }

            bool hasError = false;

            // Evita el reintento sobre un guardado a medias: si algo falla, el diálogo queda
            // abierto y un segundo clic reejecutaba los siete pasos completos, duplicando los
            // movimientos de inventario.
            btnSave.Enabled = false;

            // Los siete pasos de abajo tocan ManufacturingOrder, Order_ManufacturingOrder_Mapping,
            // OrderItems, Product y RawMaterial. Sin una unidad de trabajo, un fallo a mitad
            // dejaba el status ya cambiado y la reserva de material aplicada solo en parte.
            Base work = morder.BeginWork();
            if (work.error)
            {
                btnSave.Enabled = true;
                MessageBox.Show(work.message, "Error starting save", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {

                //limpia el mapeo de las customer ordenes contra las manufacture ordenes
                this.Cursor = Cursors.WaitCursor;
                Base clearResult = morder.ManufactureOrder_MappingClear(IMOrder.ToString());
                if (clearResult.error)
                {
                    // Sin limpiar el mapeo previo, el remapeo de abajo duplica filas.
                    this.Cursor = Cursors.Default;
                    MessageBox.Show(clearResult.message, "Error clearing previous mapping", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                //actualiza el status del Manufacture Order
                string? FinishDate = null;
                if (cmbStatus.SelectedValue.ToString() == "4") { FinishDate = dpFinish.Value.Date.ToString("yyyy-MM-dd"); }
                Base updateResult = morder.ManufactureOrderUpdate(login.Id, dpDate.Value.Date.ToString("yyyy-MM-dd"), FinishDate, cmbStatus.SelectedValue.ToString(), txtRequired.Text, IMOrder.ToString());
                this.Cursor = Cursors.Default;

                if (updateResult.error)
                {
                    MessageBox.Show(updateResult.message, "Error updating manufacture order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    hasError = true;
                }

                if (cmbStatus.SelectedValue.ToString() != "6") //si esta cancelada no la vuelve a mapear, asi no se bloquean las ordenes para futuros mapeos
                {
                    //vuelve a mapear las odernes
                    foreach (DataGridViewRow row in dgv2.Rows)
                    {
                        if (row.Cells["Add"] != null && row.Cells["Add"].Value != null && !row.IsNewRow)
                        {
                            bool isChecked = Convert.ToBoolean(row.Cells["Add"].Value);
                            if (isChecked)
                            {
                                int odi = Int32.Parse(row.Cells["OrderId"].Value.ToString());
                                if (!ManufactureOrder_MappingCreate(odi.ToString(), IMOrder.ToString(), ProductId.ToString()))
                                {
                                    hasError = true;
                                }
                            }
                        }
                    }

                    //Para cada Customer Order Item mapeada le actualiza el status
                    Base bs;
                    foreach (DataGridViewRow rowi in dgv2.Rows)
                    {
                        if (rowi.Cells["Add"] != null && rowi.Cells["Add"].Value != null && !rowi.IsNewRow)
                        {
                            bool isChecked = Convert.ToBoolean(rowi.Cells["Add"].Value);
                            if (isChecked)
                            {
                                int cmbSId = Int32.Parse(cmbStatus.SelectedValue.ToString()) - 1;
                                string orderItemId = rowi.Cells["OrderItemsId"].Value.ToString();
                                bs = morder.ManufactureOrder_OrderItemUpdate(orderItemId, cmbSId);

                                if (cmbStatus.SelectedValue.ToString() == "4")//Finished
                                {
                                    string OrderItemQty = rowi.Cells["Quantity"].Value.ToString();
                                    bc = Pproduct.PrintedProductsIncreaseOrdecrease(ProductId, OrderItemQty, "-");
                                    if (bc.error)
                                    {
                                        MessageBox.Show(bc.message, "Error decreasing stock for order item", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                        hasError = true;
                                    }
                                }
                                this.Cursor = Cursors.Default;
                                if (bs.error)
                                {
                                    MessageBox.Show(bs.message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    hasError = true;
                                }
                            }
                        }
                    }
                }

                //********************
                //*Updating Raw Material
                foreach (DataGridViewRow rowi in dgv.Rows)
                {
                    // Solo la cantidad requerida AHORA. Lo que hay que liberar ya no se calcula
                    // acá: sale del snapshot de la reserva. Antes se derivaba de 'Required', un
                    // valor capturado al abrir el formulario, y de la receta vigente — dos
                    // fuentes que podían haber cambiado desde que la orden se creó.
                    int valol = Int32.Parse(txtRequired.Text) * Int32.Parse(rowi.Cells["RawQty"].Value.ToString());
                    if (!ManufactureOrder_RawMaterialUpdate(IMOrder.ToString(), rowi.Cells["RawId"].Value.ToString(), valol.ToString(), cmbStatus.SelectedValue.ToString()))
                    {
                        hasError = true;
                    }
                }

                //update printed prodcut inventory
                if (cmbStatus.SelectedValue.ToString() == "4")//Finished
                {
                    bc = Pproduct.PrintedProductsIncreaseOrdecrease(ProductId, txtRequired.Text, "+");
                    if (bc.error)
                    {
                        MessageBox.Show(bc.message, "Error adding manufactured products to stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        hasError = true;
                    }
                }

                if (!hasError)
                {
                    // Nada queda escrito hasta acá: o entra todo o no entra nada.
                    Base commit = morder.CommitWork();
                    if (commit.error)
                    {
                        MessageBox.Show(commit.message, "Error saving", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        this.DialogResult = DialogResult.OK;
                    }
                }
            }
            finally
            {
                // Descarta la unidad de trabajo si no se llegó a confirmar. Es seguro llamarlo
                // aunque ya se haya hecho commit.
                morder.RollbackWork();
                this.Cursor = Cursors.Default;
                // Solo se rehabilita si el diálogo sigue abierto (hubo error). Un guardado
                // correcto cierra el modal y no debe permitir un segundo envío.
                if (this.DialogResult != DialogResult.OK) { btnSave.Enabled = true; }
            }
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

        /// <summary>
        /// Devuelve true si el ajuste de materia prima se aplicó. Antes era void: el llamador no
        /// podía saber que había fallado, el bucle seguía con el siguiente material y el diálogo
        /// cerraba con OK. Ese era el camino que dejaba AmountLocked aplicado a medias entre los
        /// materiales de un producto.
        /// </summary>
        private bool ManufactureOrder_RawMaterialUpdate(string MOrderId, string IdRaw, string Valor, string statusMorder)
        {
            /* Manufacturing order status
            Id	Status
            2	Received
            3	Processing
            4	Finished
            6	Cancelled
            */

            Base bs = morder.ManufactureOrder_RawMaterialUpdate(MOrderId, IdRaw, Valor, statusMorder);
            this.Cursor = Cursors.Default;
            if (bs.error)
            {
                MessageBox.Show(bs.message, "Error updating raw material", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Devuelve true si tanto el mapeo como la actualización del order item se aplicaron.
        /// El error del INSERT de mapeo antes se perdía porque 'bs' se sobreescribía sin mirarlo.
        /// </summary>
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



                foreach (DataGridViewRow row in dgv2.Rows)
                {
                    string omomValue = row.Cells["omom"].Value.ToString();
                    // Solo marcar checkbox si la orden ya está mapeada a esta manufactura
                    if (omomValue == IMOrder.ToString())
                    {
                        DataGridViewCheckBoxCell chkCell = (DataGridViewCheckBoxCell)row.Cells["Add"];
                        chkCell.Value = true;
                    }
                }

                dgv2_Resize();
            }
            catch (Exception e)
            {
                // Consecuencia real de tragarse esto: si falla antes del bucle de arriba, los
                // checkboxes de las órdenes ya mapeadas no se restauran, y btnSave_Click borra
                // el mapeo (ManufactureOrder_MappingClear) sin recrear ninguno — todas las
                // órdenes de cliente se desvinculan en silencio. Mejor no dejar guardar.
                btnSave.Enabled = false;
                MessageBox.Show(
                    "The mapped customer orders could not be loaded, so saving is disabled to avoid unlinking them.\r\n\r\n" + e.Message,
                    "Error loading customer orders", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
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

            if (dt.Rows.Count > 0 ) { txtQuantity.Enabled = true; } else { txtQuantity.Enabled = false; }
            if (cmbStatus.SelectedValue.ToString() == "6" || cmbStatus.SelectedValue.ToString() == "4") { txtQuantity.Enabled = false; }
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
            bc2 = morder.ManufactureOrderGetOrderItemsByProductEdit(ProductId.ToString(), IMOrder.ToString(), cmbStatus.SelectedValue.ToString());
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
                    btnSave.Enabled = true;
                }
            }
        }

        private void txtRequired_TextChanged(object sender, EventArgs e)
        {
            btnSave.Enabled = true;
        }

        private void cmbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnSave.Enabled = true;
        }

        private void dpDate_ValueChanged(object sender, EventArgs e)
        {
            btnSave.Enabled = true;
        }

        private void dpFinish_ValueChanged(object sender, EventArgs e)
        {
            btnSave.Enabled = true;
        }
    }
}
