using JoJosInventory.Classes;
using System.Data;
using JoJosInventory.Data;
using JoJosInventory.Froms;
using System.Security.Claims;
using System.Windows.Forms;

namespace JoJosInventory.Controls
{
    public partial class LostPrintedProducts : UserControl
    {
        BcPrinted printed = BcPrinted.Instance;
        Base bc;
        bool expanded = false;
        LookUp lookup = LookUp.Instance;
        DataTable dt;

        public LostPrintedProducts()
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
            dgv.AllowUserToAddRows = false;
            dgv.RowHeadersVisible = false;

            searchFilters();
        }

        private void Formatdgv()
        {
            dgv.Columns.Clear();
            dt = (DataTable)bc.objet;
            dgv.DataSource = dt;

            dgv.Columns["LostProductId"].Visible = false;
            dgv.Columns["ProductName"].HeaderText = "Name";
            dgv.Columns["UserName"].HeaderText = "User";
            dgv.Columns["Quantity"].HeaderText = "Lost Quantity";
            dgv.Columns["Date"].HeaderText = "Date";
            dgv.Columns["Comments"].HeaderText = "Comments";

            dgv.Columns["ProductName"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.Columns["UserName"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.Columns["Quantity"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv.Columns["Date"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.Columns["Comments"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            dgv.Columns["ProductName"].ReadOnly = true;
            dgv.Columns["UserName"].ReadOnly = true;
            dgv.Columns["Quantity"].ReadOnly = true;
            dgv.Columns["Date"].ReadOnly = true;
            dgv.Columns["Comments"].ReadOnly = true;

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
                pnSearch.Height = 127;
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
        private void dgv_Resize()
        {
            if (dgv.Columns.Count > 0)
            {
                int width = dgv.Width;
                
                dgv.Columns["LostProductId"].Width = 1;
                dgv.Columns["ProductName"].Width = (width * 15 / 100) - 3;
                dgv.Columns["UserName"].Width = (width /100 * 15) -3;
                dgv.Columns["Quantity"].Width = (width / 100 * 15) -3;
                dgv.Columns["Date"].Width = (width / 100 * 15) -3;
                dgv.Columns["Comments"].Width = (width / 100 * 40) -3;
            }
        }

        private void dgv_Resize(object sender, EventArgs e)
        {
            dgv_Resize();
        }

        public void searchFilters()
        {
            this.Cursor = Cursors.WaitCursor;
            bc = printed.LostPrintedSearch(new DateOnly(dpFrom.Value.Year, dpFrom.Value.Month, dpFrom.Value.Day), new DateOnly(dpTo.Value.Year, dpTo.Value.Month, dpTo.Value.Day));
            if (!bc.error)
            {
                Formatdgv();
            }
            this.Cursor = Cursors.Default;
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            searchFilters();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            DateTime fechaActual = DateTime.Today;
            DateTime fechaHaceUnMes = fechaActual.AddMonths(-1);
            dpFrom.Value = fechaHaceUnMes;
            dpTo.Value = fechaActual;
            searchFilters();
        }

        private void LostRawBaseIndex_Load(object sender, EventArgs e)
        {
            DateTime fechaActual = DateTime.Today;
            DateTime fechaHaceUnMes = fechaActual.AddMonths(-1);
            dpFrom.Value = fechaHaceUnMes;
            dpTo.Value = fechaActual;
        }
    }
}
