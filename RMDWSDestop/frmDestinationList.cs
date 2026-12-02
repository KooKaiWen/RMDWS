using RMDWSDesktop.Models;
using RMDWSDesktop.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace RMDWSDesktop
{
    public partial class frmDestinationList : Form
    {
        private enum Mode
        {
            List,
            Add,
            Edit,
            Delete
        }

        private DestinationService destinationService = new DestinationService();

        private DataTable dt = new DataTable();
        //private DataView dv = new DataView();

        public frmDestinationList()
        {
            InitializeComponent();
        }

        private void btnModeList_Click(object sender, EventArgs e)
        {
            ControlButton(0);
        }

        private void ControlButton(Mode mode)
        {

            btnModeList.Enabled = false;
            btnModeAdd.Enabled = false;
            btnModeEdit.Enabled = false;
            btnModeDelete.Enabled = false;
            btnClose.Enabled = false;

            pnlAdd.Visible = false;
            pnlEdit.Visible = false;
            pnlDelete.Visible = false;
            pnlList.Visible = false;

            switch (mode)
            {
                case Mode.List:
                    {
                        // List
                        if (dt.Rows.Count > 0)
                        {
                            btnModeList.Enabled = true;
                            btnModeAdd.Enabled = true;
                            btnModeEdit.Enabled = true;
                            btnModeDelete.Enabled = true;
                            btnClose.Enabled = true;
                        }
                        else
                        {
                            btnModeList.Enabled = true;
                            btnModeAdd.Enabled = true;
                            btnModeEdit.Enabled = false;
                            btnModeDelete.Enabled = false;
                            btnClose.Enabled = true;
                        }

                        pnlList.Visible = true;

                        lblFunction.Text = "LIST DESTINATION";

                        dt = destinationService.ListAll(Globals.conn);
                        DataView dv = dt.DefaultView;

                        txtKeyword.Clear();
                        lblRowCount.Text = "Row Count : -";

                        dgView.DataSource = dv;

                        if (dv.Count == 0)
                        {
                            btnModeEdit.Enabled = false;
                            btnModeDelete.Enabled = false;

                        }
                        else
                        {
                            btnModeEdit.Enabled = true;
                            btnModeDelete.Enabled = true;
                        }

                        lblRowCount.Text = string.Format("Row Count : {0}", dv.Count.ToString());

                    }
                    break;
                case Mode.Add:
                    {
                        // Add
                        btnModeAdd.Enabled = false;

                        pnlAdd.Visible = true;

                        lblFunction.Text = "ADD DESTINATION";

                        txtAddDestinationCode.Clear();
                        txtAddDestinationName.Clear();
                        chkAddIsActive.Checked = true;

                        txtAddDestinationCode.MaxLength = 20;
                        txtAddDestinationName.MaxLength = 50;

                        txtAddDestinationCode.Focus();
                    }
                    break;

                case Mode.Edit:
                    {
                        // Edit
                        btnModeEdit.Enabled = false;

                        pnlEdit.Visible = true;

                        lblFunction.Text = "EDIT DESTINATION";

                        txtEditDestinationCode.Clear();
                        txtEditDestinationName.Clear();
                        chkEditIsActive.Checked = true;

                        txtEditDestinationCode.MaxLength = 20;
                        txtEditDestinationName.MaxLength = 50;

                        if (dgView.CurrentRow != null)
                        {
                            // Access by column index
                            //string valueByIndex = dataGridView1.CurrentRow.Cells[0].Value?.ToString();

                            // Access by column name (recommended for maintainability)

                            txtEditDestinationCode.Text = dgView.CurrentRow.Cells["colDestinationCode"].Value?.ToString();
                            txtEditDestinationName.Text = dgView.CurrentRow.Cells["colDestinationName"].Value?.ToString();

                            chkEditIsActive.Checked = Convert.ToBoolean(dgView.CurrentRow.Cells["colIsActive"].Value?.ToString());

                        }

                    }
                    break;

                case Mode.Delete:
                    {
                        // Delete
                        btnModeDelete.Enabled = false;

                        pnlDelete.Visible = true;

                        lblFunction.Text = "DELETE DESTINATION";

                        if (dgView.CurrentRow != null)
                        {

                            txtDeleteDestinationCode.Text = dgView.CurrentRow.Cells["colDestinationCode"].Value?.ToString();
                            txtDeleteDestinationName.Text = dgView.CurrentRow.Cells["colDestinationName"].Value?.ToString();

                            if (Convert.ToBoolean(dgView.CurrentRow.Cells["colIsActive"].Value?.ToString()) == true)
                            {
                                txtDeleteIsActive.Text = "Y";
                            }
                            else
                            {
                                txtDeleteIsActive.Text = "N";
                            }

                        }
                    }
                    break;

            }

        }

        private void frmDestinationList_Load(object sender, EventArgs e)
        {
            ControlButton(Mode.List);
        }

        private void btnModeAdd_Click(object sender, EventArgs e)
        {
            ControlButton(Mode.Add);
        }

        private void btnModeEdit_Click(object sender, EventArgs e)
        {
            ControlButton(Mode.Edit);
        }

        private void btnModeDelete_Click(object sender, EventArgs e)
        {
            ControlButton(Mode.Delete);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAddSave_Click(object sender, EventArgs e)
        {
            string destinationCode = "";
            string destinationName = "";

            bool isActive = false;

            bool isValid = true;
            bool isSucceeded = false;

            DestinationModel destinationModel = new DestinationModel();


            try
            {
                destinationCode = txtAddDestinationCode.Text.Trim();
                destinationName = txtAddDestinationName.Text.Trim();

                isActive = chkAddIsActive.Checked;

                destinationModel.destinationCode = destinationCode;
                destinationModel.destinationName = destinationName;
                destinationModel.isActive = isActive;
                destinationModel.createdOn = DateTime.Now;
                destinationModel.createdBy = Globals.currentUserName;

                if (destinationCode.Length == 0)
                {
                    errorProvider.SetError(txtAddDestinationCode, "Please input Destination Code");

                    isValid = false;
                }
                else
                {
                    if (destinationService.CheckIsExisted(Globals.conn, destinationModel) == true)
                    {
                        errorProvider.SetError(txtAddDestinationCode, "Destination Code is duplicated");

                        isValid = false;
                    }

                }

                if (destinationName.Length == 0)
                {

                    errorProvider.SetError(txtAddDestinationName, "Please input Name");

                    isValid = false;

                }


                if (isValid == true)
                {

                    isSucceeded = destinationService.Add(Globals.conn, destinationModel);

                    if (isSucceeded == true)
                    {

                        ControlButton(0);
                    }
                }


            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

        }

        private void txtAddDestinationCode_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtAddDestinationCode, "");
        }

        private void txtAddDestinationName_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtAddDestinationName, "");
        }

        private void txtEditDestinationName_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtEditDestinationName, "");
        }

        private void btnEditSave_Click(object sender, EventArgs e)
        {

            string destinationCode = "";
            string destinationName = "";
            bool isActive = false;

            bool isValid = true;
            bool isSucceeded = false;

            DestinationModel destinationModel = new DestinationModel();

            try
            {
                destinationCode = txtEditDestinationCode.Text.Trim();
                destinationName = txtEditDestinationName.Text.Trim();

                isActive = chkEditIsActive.Checked;

                destinationModel.destinationCode = destinationCode;
                destinationModel.destinationName = destinationName;
                destinationModel.isActive = isActive;

                if (destinationCode.Length == 0)
                {
                    errorProvider.SetError(txtEditDestinationCode, "Please input Destination Code");

                    isValid = false;
                }

                if (destinationName.Length == 0)
                {

                    errorProvider.SetError(txtEditDestinationName, "Please input Name");

                    isValid = false;

                }



                if (isValid == true)
                {

                    isSucceeded = destinationService.Edit(Globals.conn, destinationModel);

                    if (isSucceeded == true)
                    {
                        ControlButton(0);
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void btnDeleteProceed_Click(object sender, EventArgs e)
        {
            string destinationCode = "";
            string destinationName = "";

            bool isSucceeded = false;

            UserModel destinationModel = new UserModel();

            try
            {
                destinationCode = txtDeleteDestinationCode.Text.Trim();
                destinationName = txtDeleteDestinationName.Text.Trim();

                if (MessageBox.Show($"Delete Destination Code : {destinationCode}", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {

                    isSucceeded = destinationService.Delete(Globals.conn, destinationCode);

                    if (isSucceeded == true)
                    {
                        ControlButton(0);
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {



        }

        private void txtKeyword_TextChanged(object sender, EventArgs e)
        {
            DataView dv = dt.DefaultView;
            dv.RowFilter = string.Format("DestinationCode LIKE '%{0}%'" +
                " OR DestinationName LIKE '%{0}%'", txtKeyword.Text);

            if (dv.Count > 0)
            {
                lblRowCount.Text = $"Row Count : {dv.Count}";

                btnModeEdit.Enabled = true;
                btnModeDelete.Enabled = true;
            }
            else
            {
                lblRowCount.Text = "Row Count : -";

                btnModeEdit.Enabled = false;
                btnModeDelete.Enabled = false;
            }
        }

        private void btnDeleteCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"Cancel current process", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ControlButton(0);
            }
        }

        private void btnAddCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"Cancel current process", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ControlButton(0);
            }
        }

        private void btnEditCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"Cancel current process", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ControlButton(0);
            }
        }
    }
}
