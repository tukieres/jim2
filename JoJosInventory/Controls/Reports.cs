using JoJosInventory.Classes;
using System.Data;
using JoJosInventory.Data;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Data.Common;

namespace JoJosInventory.Controls
{
    public partial class Reports : UserControl
    {
        BcReports Rp = BcReports.Instance;
        Base bc;
        bool expanded = false;
        DataTable dt;
        LookUp lookup = LookUp.Instance;

        public Reports()
        {
            this.AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
            dgv.AllowUserToAddRows = false;
            dgv.RowHeadersVisible = false;
            cmbCity.DataSource = lookup.City;
            
            dtpFrom.Format = DateTimePickerFormat.Custom;
            dtpFrom.CustomFormat = "MMMM yyyy";
            dtpFrom.Value = DateTime.Today.AddMonths(-11);

            dtpTo.Format = DateTimePickerFormat.Custom;
            dtpTo.CustomFormat = "MMMM yyyy";

            searchFilters("QPOH");
        }

        private void FormatdgvqQPOH() //QuantityPrintedOnHand
        {
            lookup.UpdateLookUp();
            cmbCity.DataSource = lookup.City;
            dgv.Columns.Clear();
            dt = (DataTable)bc.objet;
            dgv.DataSource = dt;

            dgv.Columns["Category"].HeaderText = "Category";
            dgv.Columns["SKU"].HeaderText = "Item";
            dgv.Columns["Total"].HeaderText = "Qty Printed  On Hand";


            //dgv.Columns["Email"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                if (col.HeaderText != "Category" && col.HeaderText != "Item") { col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; } else { col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft; }
                col.ReadOnly = true;
            }

            //dgv.Columns["Edit"].ReadOnly = false;

            dgv_Resize();
        }        
        private void FormatdgvqQSBP() //QuantitySolByPeriod
        {
            lookup.UpdateLookUp();
            cmbCity.DataSource = lookup.City;
            dgv.Columns.Clear();
            dt = (DataTable)bc.objet;
            dgv.DataSource = dt;

            dgv.Columns["Name"].HeaderText = "Category";
            dgv.Columns["SKU"].HeaderText = "Item";
            dgv.Columns["Total"].HeaderText = "Qty Sold";


            //dgv.Columns["Email"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                if (col.HeaderText != "Category" && col.HeaderText != "Item") { col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; } else { col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft; }
                col.ReadOnly = true;
            }

            //dgv.Columns["Edit"].ReadOnly = false;

            dgv_Resize();
        }

        private void FormatdgvqQLOH() //QuantityPlainOnHand
        {
            dgv.Columns.Clear();
            dt = (DataTable)bc.objet;
            dgv.DataSource = dt;

            dgv.Columns["Category"].HeaderText = "Category";
            dgv.Columns["SKU"].HeaderText = "Item";
            dgv.Columns["QtyPlainOnHand"].HeaderText = "Qty Plain On Hand";


            //dgv.Columns["Email"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                if (col.HeaderText != "Category" && col.HeaderText != "Item") { col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; } else { col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft; }
                col.ReadOnly = true;
            }

            //dgv.Columns["Edit"].ReadOnly = false;

            dgv_Resize();
        }

        private void FormatdgvqQPCP() //Quantity Printed by City and Period
        {
            dgv.Columns.Clear();
            dt = (DataTable)bc.objet;
            dgv.DataSource = dt;

            dgv.Columns["Category"].HeaderText = "Category";
            dgv.Columns["SKU"].HeaderText = "Item";
            //dgv.Columns["FD"].HeaderText = "Date";
            //dgv.Columns["Quantity"].HeaderText = "Qty ";



            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                if (col.HeaderText != "Category" && col.HeaderText != "Item") { col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; } else { col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft; }
                col.ReadOnly = true;
            }

            //dgv.Columns["Edit"].ReadOnly = false;

            dgv_Resize();
        }

        private void FormatdgvqQDBP() //Quantity Damage by Period
        {
            dgv.Columns.Clear();
            dt = (DataTable)bc.objet;
            dgv.DataSource = dt;

            dgv.Columns["Category"].HeaderText = "Category";
            dgv.Columns["SKU"].HeaderText = "Item";
            //dgv.Columns["FD"].HeaderText = "Date";
            //dgv.Columns["Quantity"].HeaderText = "Qty ";



            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                if (col.HeaderText != "Category" && col.HeaderText != "Item") { col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; } else { col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft; }
                col.ReadOnly = true;
            }

            //dgv.Columns["Edit"].ReadOnly = false;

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
                pnSearch.Height = 170;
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
            /*if (dgv.Columns.Count > 0)
            {
                int width = dgv.Width - 21;
                dgv.Columns["Name"].Width = (10 * width) / 100;
                dgv.Columns["SKU"].Width = (30 * width) / 100;
                dgv.Columns["Email"].Width = (50 * width) / 100;
                dgv.Columns["Edit"].Width = (10 * width) / 100;
            }*/
        }

        private void dgv_Resize(object sender, EventArgs e)
        {
            dgv_Resize();
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        public void searchFilters(string rp)
        {
            this.Cursor = Cursors.WaitCursor;
            switch (rp)
            {
                case "QPOH":
                    rdoQPOH.Checked = true;
                    pnCityPeriod.Enabled = false;
                    bc = Rp.QuantityPrintedOnHand();
                    lblReport.Text = "Quantity Printed on Hand";
                    FormatdgvqQPOH();
                    break;
                case "QLOH": //Quantity Plain On Hand
                    rdoQLOH.Checked = true;
                    pnCityPeriod.Enabled = false;
                    bc = Rp.QuantityPlainOnHand();
                    lblReport.Text = "Quantity Plain on Hand";
                    FormatdgvqQLOH();
                    break;
                case "QPCP": //Quantity Printed by City and Period
                    {
                        btnCityPeriod.Tag = "QPCP";
                        rdoQPCP.Checked = true;
                        pnCityPeriod.Enabled = true;
                        cmbCity.Enabled = true;
                        DateTime selectedDate = dtpFrom.Value;
                        int year = selectedDate.Year;
                        int month = selectedDate.Month;
                        string from = new DateTime(year, month, 1).ToString();
                        selectedDate = dtpTo.Value;
                        year = selectedDate.Year;
                        month = selectedDate.Month + 1;
                        if (month == 13) { month = 1; year = year + 1; }
                        DateTime firstDayOfNextMonth = new DateTime(year, month, 1);
                        string to = firstDayOfNextMonth.AddMinutes(-1).ToString();
                        bc = Rp.QuantityPrintedbyCityAndPeriod(from, to, cmbCity.Text);
                        lblReport.Text = "Quantity Printed by City and Period " + "(" + cmbCity.Text + ")";
                        FormatdgvqQPCP();
                    }
                    break;
                case "QDBP": //Quantity Damage by Period
                    {
                        btnCityPeriod.Tag = "QDBP";
                        rdoQDBP.Checked = true;
                        pnCityPeriod.Enabled = true;
                        cmbCity.Enabled = false;
                        DateTime selectedDate = dtpFrom.Value;
                        int year = selectedDate.Year;
                        int month = selectedDate.Month;
                        string from = new DateTime(year, month, 1).ToString();
                        selectedDate = dtpTo.Value;
                        year = selectedDate.Year;
                        month = selectedDate.Month + 1;
                        if (month == 13) { month = 1; year = year + 1; }
                        DateTime firstDayOfNextMonth = new DateTime(year, month, 1);
                        string to = firstDayOfNextMonth.AddMinutes(-1).ToString();
                        bc = Rp.QuantityDamagebyPeriod(from, to);
                        lblReport.Text = "Quantity Damage by Period";
                        FormatdgvqQDBP();
                    }
                    break;
                case "QSBP": //Quantity Sold by Period
                    {
                        btnCityPeriod.Tag = "QSBP";
                        rdoQSBP.Checked = true;
                        pnCityPeriod.Enabled = true;
                        cmbCity.Enabled = false;
                        DateTime selectedDate = dtpFrom.Value;
                        int year = selectedDate.Year;
                        int month = selectedDate.Month;
                        string from = new DateTime(year, month, 1).ToString();
                        selectedDate = dtpTo.Value;
                        year = selectedDate.Year;
                        month = selectedDate.Month + 1;
                        if (month == 13) { month = 1; year = year + 1; }
                        DateTime firstDayOfNextMonth = new DateTime(year, month, 1);
                        string to = firstDayOfNextMonth.AddMinutes(-1).ToString();
                        bc = Rp.QuantitySoldByPeriod(from, to);
                        lblReport.Text = "Quantity Sold by Period";
                        FormatdgvqQSBP();

                    }                    
                    break;
                default:
                    break;
            }
            this.Cursor = Cursors.Default;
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
        private void btnExport_Click(object sender, EventArgs e)
        {
            ExportToCsv();
        }

        public void ExportToCsv()
        {
            // Create a SaveFileDialog object
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "CSV (*.csv)|*.csv";
            saveFileDialog.Title = "Select CSV File to Save";
            saveFileDialog.FileName = lblReport.Text + " " + DateTime.Now.ToString("yyyy") + "-" + DateTime.Now.ToString("MM") + "-" + DateTime.Now.ToString("dd");

            // Show the dialog box and get the selected file path
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = saveFileDialog.FileName;

                // Export the data to the selected file
                ExportToCsv(filePath);
            }
        }

        private void ExportToCsv(string filePath)
        {
            if (dgv.DataSource == null)
            {
                // Handle no data scenario (optional)
                return;
            }

            var dataTable = (DataTable)dgv.DataSource;

            StringBuilder csvData = new StringBuilder();

            csvData.Append(String.Format("\"{0}\",", lblReport.Text));
            if (cmbCity.Enabled) { csvData.Append(String.Format("\"{0}\",", cmbCity.Text)); }
            if (dtpFrom.Enabled) { csvData.Append(String.Format("\"{0}\",", "From: " + dtpFrom.Value.ToString("yyyy-MM-dd"))); }
            if (dtpTo.Enabled) { csvData.Append(String.Format("\"{0}\",", "To: " + dtpTo.Value.ToString("yyyy-MM-dd"))); }
            csvData.AppendLine(); 
            csvData.AppendLine(); 

            // Write header row
            foreach (DataColumn column in dataTable.Columns)
            {
                csvData.Append(String.Format("\"{0}\",", column.ColumnName));
            }
            csvData.AppendLine(); // Add newline after header row

            // Write data rows
            foreach (DataRow row in dataTable.Rows)
            {
                foreach (object cellValue in row.ItemArray)
                {
                    string formattedValue = (cellValue == null) ? "" : cellValue.ToString().Replace(",", "\\,"); // Escape commas in values
                    csvData.Append(String.Format("\"{0}\",", formattedValue));
                }
                csvData.AppendLine(); // Add newline after each data row
            }

            try
            {
                File.WriteAllText(filePath, csvData.ToString());
                MessageBox.Show("Data exported successfully to: " + filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error exporting data: " + ex.Message);
            }
        }

        private void cmbCity_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCity.Enabled) { lblReport.Text = RemoveTextInParentheses(lblReport.Text) + "(" + cmbCity.SelectedValue + ")"; }
        }

        private void rdos_Click(object sender, EventArgs e)
        {
            RadioButton rdo = (RadioButton)sender;
            searchFilters(rdo.Tag.ToString());
        }

        public static string RemoveTextInParentheses(string text)
        {
            if (text == null)
            {
                return null;
            }

            Regex regex = new Regex(@"\(.*?\)", RegexOptions.Compiled); // Use compiled regex for better performance
            return regex.Replace(text, "");
        }

        private void btnCityPeriod_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            searchFilters(btn.Tag.ToString());
        }
    }
}
