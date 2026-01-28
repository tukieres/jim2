using JoJosInventory.Classes;
using System.Data;
using JoJosInventory.Data;
using JoJosInventory.Froms;
using System.Security.Claims;

namespace JoJosInventory.Controls
{
    public partial class AdminUsers : UserControl
    {
        BcUsers users = BcUsers.Instance;
        Base bc;
        bool expanded = false;
        DataTable dt;

        public AdminUsers()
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

            DataGridViewCheckBoxColumn chkColumn = new DataGridViewCheckBoxColumn();
            chkColumn.Name = "ToDelete";
            chkColumn.HeaderText = "To delete";
            dgv.Columns.Add(chkColumn);
            dgv.Columns["ToDelete"].DisplayIndex = 0;

            dgv.Columns["Id"].Visible = false;
            dgv.Columns["UserName"].HeaderText = "Username";
            dgv.Columns["Password"].Visible = false;
            dgv.Columns["Email"].HeaderText = "Email";
            dgv.Columns["IsActive"].HeaderText = "Active";
            dgv.Columns["IsDelete"].Visible = false;
            dgv.Columns["ResetPasswordRequired"].Visible = false;
            dgv.Columns["Code"].Visible = false;

            DataGridViewButtonColumn btnColumn = new DataGridViewButtonColumn();
            btnColumn.Name = "Edit";
            btnColumn.HeaderText = "Edit";
            btnColumn.Text = "Edit";
            btnColumn.UseColumnTextForButtonValue = true;
            dgv.Columns.Add(btnColumn);


            dgv.Columns["UserName"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.Columns["Email"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgv.Columns["IsActive"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            foreach (DataGridViewColumn col in dgv.Columns)
            {
                col.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            dgv.Columns["ToDelete"].ReadOnly = false;
            dgv.Columns["Username"].ReadOnly = true;
            dgv.Columns["Email"].ReadOnly = true;
            dgv.Columns["IsActive"].ReadOnly = true;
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ModalUserAdminAdd f1 = new ModalUserAdminAdd();
            DialogResult result = f1.ShowDialog();

            if (result == DialogResult.OK)
            {                
                searchFilters();
            }
            else
            {
                //click on cancel
            }
        }
        private void dgv_Resize()
        {
            if (dgv.Columns.Count > 0)
            {
                int width = dgv.Width - 21;
                dgv.Columns["ToDelete"].Width = (10 * width) / 100;
                dgv.Columns["Username"].Width = (20 * width) / 100;
                dgv.Columns["Email"].Width = (40 * width) / 100;
                dgv.Columns["IsActive"].Width = (20 * width) / 100;
                dgv.Columns["Edit"].Width = (10 * width) / 100;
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
                int Id = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["Id"].Value);

                ModalUserAdmin f1 = new ModalUserAdmin(Id, this);
                DialogResult result = f1.ShowDialog();

                if (result == DialogResult.OK)
                {
                    MessageBox.Show("Update Successful", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    searchFilters();
                }
                else
                {
                    //click on cancel
                }
            }
        }

        public void searchFilters()
        {
            this.Cursor = Cursors.WaitCursor;
            bc = users.UserssSearch("", "");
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
            txtEmail.Text = string.Empty;
            txtUsername.Text = string.Empty;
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
            var resp = MessageBox.Show("This operation cannot be reversed, do you wish to delete the selected users?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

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
                Base bs = users.UsersDelete(formattedIds);
                if (bs.error == false) { searchFilters(); } else { MessageBox.Show(bs.message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }

                this.Cursor = Cursors.Default;
            }
        }

        private void FilterDgv()
        {
            string s = "";
            dt.DefaultView.RowFilter = "Username LIKE '%" + txtUsername.Text + "%' AND email LIKE '%" + txtEmail.Text + "%'" + s;
        }
        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            FilterDgv();
        }
    }
}
