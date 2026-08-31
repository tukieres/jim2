using JoJosInventory.Classes;
using JoJosInventory.Data;
using Microsoft.VisualBasic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Design.Behavior;

namespace JoJosInventory.Froms
{
    public partial class ModalManufactureCustomerOrderCalculator : Form
    {
        Base bc;
        DataTable dt;
        LookUp lookup = LookUp.Instance;
        BcLogin login = BcLogin.Instance;
        BcCustomerOrder corder = BcCustomerOrder.Instance;
        BcManufactureOrder morder = BcManufactureOrder.Instance;
        int OrderId, ProductId, OrderItemId;
        string NamE;
        string Sku;

        public ModalManufactureCustomerOrderCalculator(int orderId, int productId, int orderItemId)
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
            OrderId = orderId;
            ProductId = productId;
            OrderItemId = orderItemId;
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

            // Todo o nada: antes, si el INSERT del mapeo fallaba, la orden quedaba creada sin
            // reservar nada de material (la reserva estaba anidada dentro del if de éxito del
            // mapeo), pero al cancelarla o borrarla se liberaba el total igual.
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
                if (!ManufactureOrder_MappingCreate(OrderId.ToString(), ManufactureOrderId.ToString(), ProductId.ToString())) { return; }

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

        /// <summary>Devuelve true si el mapeo, la reserva de material y el order item se aplicaron.</summary>
        private bool ManufactureOrder_MappingCreate(string IdOrder, string ManufactureOrderId, string ProductId)
        {
            Base bs = morder.ManufactureOrder_MappingCreate(IdOrder, ManufactureOrderId, ProductId);
            this.Cursor = Cursors.Default;
            if (bs.error)
            {
                MessageBox.Show(bs.message, "Error mapping customer order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (!ManufactureOrder_RawMaterialReserve(ManufactureOrderId, row.Cells["RawId"].Value.ToString(), row.Cells["ToManufacture"].Value.ToString()))
                {
                    return false;
                }
            }

            bs = morder.ManufactureOrder_OrderItemUpdate(OrderItemId.ToString(),2);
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
        private void Formatdgv()
        {
            dgv.Columns.Clear();
            dt = (DataTable)bc.objet;

            if (dt.Rows.Count > 0) { txtQuantity.Enabled = true; } else { txtQuantity.Enabled = false; }
            if (dt.Rows[0][9] == DBNull.Value)  { txtQuantity.Enabled = false; }
                

            DataRow fr = dt.Rows[0];

            lblName.Text = fr["Name"].ToString();
            lblSKU.Text = fr["Sku"].ToString();
            lblCity.Text = fr["City"].ToString();
            lblDiff.Text = fr["Diffe"].ToString();
            lblOnHand.Text = fr["StockQuantity"].ToString();
            lblRequired.Text = fr["Quantity"].ToString();

            dgv.DataSource = dt;
            dgv.AutoGenerateColumns = true;

            dgv.Columns["RawSKU"].DisplayIndex = 0;
            dgv.Columns["RawName"].DisplayIndex = 1;
            dgv.Columns["RawCurrentAmount"].DisplayIndex = 2;
            dgv.Columns["RawQty"].DisplayIndex = 3;
            dgv.Columns["TotalRaw"].DisplayIndex = 4;
            dgv.Columns["ToManufacture"].DisplayIndex = 5;

            dgv.RowHeadersVisible = false;
            dgv.Columns["OrderId"].Visible = false;
            dgv.Columns["ProductId"].Visible = false;
            //dgv.Columns["Id"].Visible = false; //RawId
            dgv.Columns["Name"].Visible = false;
            dgv.Columns["SKU"].Visible = false;
            dgv.Columns["City"].Visible = false;
            dgv.Columns["Quantity"].Visible = false;
            dgv.Columns["StockQuantity"].Visible = false;
            dgv.Columns["Diffe"].Visible = false;
            dgv.Columns["RawId"].Visible = false;

            dgv.Columns["RawSKU"].HeaderText = "SKU";
            dgv.Columns["RawName"].HeaderText = "Category";
            dgv.Columns["RawCurrentAmount"].HeaderText = "Qty Available"; //On hands - Locked
            dgv.Columns["RawQty"].HeaderText = "Qty * Unit of Product";
            dgv.Columns["TotalRaw"].HeaderText = "Restante";
            dgv.Columns["ToManufacture"].HeaderText = "To Manufacture";

            dgv.Columns["RawCurrentAmount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv.Columns["RawQty"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv.Columns["TotalRaw"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv.Columns["ToManufacture"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            /*dgv.Columns["Sku"].ReadOnly = true;*/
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
            bc = morder.ManufactureCustomerOrderCalculator(ProductId.ToString(), OrderId.ToString());
            if (!bc.error)
            {
                Formatdgv();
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



                //int ToManu = Int32.Parse(txtQuantity.Text.ToString()) * Int32.Parse(row.Cells["RawQty"].Value.ToString()); 
                int ToManu = Int32.Parse(txtQuantity.Text.ToString()) * rawQty;
                //int Rest = Int32.Parse(row.Cells["RawCurrentAmount"].Value.ToString()) - Int32.Parse(txtQuantity.Text.ToString()) * Int32.Parse(row.Cells["RawQty"].Value.ToString());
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

    }
}
