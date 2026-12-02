using RMDWSDesktop.Models;
using RMDWSDesktop.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace RMDWSDesktop
{

    public partial class frmUserList : Form
    {
        private enum Mode
        {
            List,
            Add,
            Edit,
            Delete
        }

        private UserService userService = new UserService();

        private DataTable dt = new DataTable();
        //private DataView dv = new DataView();

        public frmUserList()
        {
            InitializeComponent();
        }

        private void btnModeList_Click(object sender, EventArgs e)
        {
            ControlButton(0);
        }

        private void ControlButton(Mode mode)
        {
            int index;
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

                        lblFunction.Text = "LIST USER";

                        dt = userService.ListAll(Globals.conn);
                        DataView dv = dt.DefaultView;

                        //view.RowFilter = "Status = 'Active'";

                        //BindingSource bs = new BindingSource();
                        //bs.DataSource = dv;
                        //dgView.DataSource = bs;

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

                        lblFunction.Text = "ADD USER";

                        txtAddUserID.Clear();
                        txtAddUserName.Clear();
                        txtAddUserPassword.Clear();
                        txtAddRetypeUserPassword.Clear();
                        chkAddIsActive.Checked = true;

                        txtAddUserID.MaxLength = 20;
                        txtAddUserName.MaxLength = 50;
                        txtAddUserPassword.MaxLength = 20;
                        txtAddRetypeUserPassword.MaxLength = 20;

                        cbxAddUserType.SelectedIndex = 2;

                        txtAddUserID.Focus();
                    }
                    break;

                case Mode.Edit:
                    {
                        // Edit
                        btnModeEdit.Enabled = false;

                        pnlEdit.Visible = true;

                        lblFunction.Text = "EDIT USER";

                        txtEditUserID.Clear();
                        txtEditUserName.Clear();
                        txtEditUserPassword.Clear();
                        txtEditRetypeUserPassword.Clear();
                        chkEditIsActive.Checked = true;

                        txtEditUserID.MaxLength = 20;
                        txtEditUserName.MaxLength = 50;
                        txtEditUserPassword.MaxLength = 20;
                        txtEditRetypeUserPassword.MaxLength = 20;

                        if (dgView.CurrentRow != null)
                        {
                            // Access by column index
                            //string valueByIndex = dataGridView1.CurrentRow.Cells[0].Value?.ToString();

                            // Access by column name (recommended for maintainability)

                            txtEditUserID.Text = dgView.CurrentRow.Cells["colUserID"].Value?.ToString();
                            txtEditUserName.Text = dgView.CurrentRow.Cells["colUserName"].Value?.ToString();
                            txtEditUserPassword.Text = dgView.CurrentRow.Cells["colUserPassword"].Value?.ToString();
                            txtEditRetypeUserPassword.Text = dgView.CurrentRow.Cells["colUserPassword"].Value?.ToString();
                            index = cbxEditUserType.FindStringExact(dgView.CurrentRow.Cells["colUserType"].Value?.ToString());

                            cbxEditUserType.SelectedIndex = index;

                            chkEditIsActive.Checked = Convert.ToBoolean(dgView.CurrentRow.Cells["colIsActive"].Value?.ToString());

                        }

                    }
                    break;

                case Mode.Delete:
                    {
                        // Delete
                        btnModeDelete.Enabled = false;

                        pnlDelete.Visible = true;

                        lblFunction.Text = "DELETE USER";

                        if (dgView.CurrentRow != null)
                        {

                            txtDeleteUserID.Text = dgView.CurrentRow.Cells["colUserID"].Value?.ToString();
                            txtDeleteUserName.Text = dgView.CurrentRow.Cells["colUserName"].Value?.ToString();
                            txtDeleteUserType.Text = dgView.CurrentRow.Cells["colUserType"].Value?.ToString();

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

        private void frmUserList_Load(object sender, EventArgs e)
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
            string userID = "";
            string userName = "";
            string userPassword = "";
            string userPasswordRetype = "";
            string userType = "";
            bool isActive = false;

            bool isValid = true;
            bool isSucceeded = false;

            UserModel userModel = new UserModel();

            try
            {
                userID = txtAddUserID.Text.Trim();
                userName = txtAddUserName.Text.Trim();
                userPassword = txtAddUserPassword.Text.Trim();
                userPasswordRetype = txtAddRetypeUserPassword.Text.Trim();

                userType = cbxAddUserType.Text;
                isActive = chkAddIsActive.Checked;

                userModel.userID = userID;
                userModel.userName = userName;
                userModel.userPassword = userPassword;
                userModel.userType = userType;
                userModel.isActive = isActive;
                userModel.createdOn = DateTime.Now;
                userModel.createdBy = Globals.currentUserName;

                if (userID.Length == 0)
                {
                    errorProvider.SetError(txtAddUserID, "Please input User ID");

                    isValid = false;
                }
                else
                {
                    if (userService.CheckIsExisted(Globals.conn, userModel) == true)
                    {
                        errorProvider.SetError(txtAddUserID, "User ID is duplicated");

                        isValid = false;
                    }

                }

                if (userName.Length == 0)
                {

                    errorProvider.SetError(txtAddUserName, "Please input Name");

                    isValid = false;

                }


                if (userName.Length == 0)
                {

                    errorProvider.SetError(txtAddUserPassword, "Please input Password");

                    isValid = false;

                }

                if (userPassword.Length == 0)
                {

                    errorProvider.SetError(txtAddUserPassword, "Please input Password");

                    isValid = false;

                }


                if (userPasswordRetype.Length == 0)
                {

                    errorProvider.SetError(txtAddRetypeUserPassword, "Please input Re-Type Password");

                    isValid = false;

                }
                else
                {

                    if (userPasswordRetype != userPassword)
                    {
                        errorProvider.SetError(txtAddRetypeUserPassword, "Re-Type Password is not matched with Password");

                        isValid = false;
                    }

                }

                if (isValid == true)
                {

                    isSucceeded = userService.Add(Globals.conn, userModel);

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

        private void txtAddUserID_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtAddUserID, "");
        }

        private void txtAddUserName_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtAddUserName, "");
        }

        private void txtAddUserPassword_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtAddUserPassword, "");
        }

        private void txtAddRetypeUserPassword_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtAddRetypeUserPassword, "");
        }

        private void txtEditUserName_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtEditUserName, "");
        }

        private void txtEditUserPassword_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtEditUserPassword, "");
        }

        private void txtEditRetypeUserPassword_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtEditRetypeUserPassword, "");
        }

        private void btnEditSave_Click(object sender, EventArgs e)
        {

            string userID = "";
            string userName = "";
            string userPassword = "";
            string userPasswordRetype = "";
            string userType = "";
            bool isActive = false;

            bool isValid = true;
            bool isSucceeded = false;

            UserModel userModel = new UserModel();

            try
            {
                userID = txtEditUserID.Text.Trim();
                userName = txtEditUserName.Text.Trim();
                userPassword = txtEditUserPassword.Text.Trim();
                userPasswordRetype = txtEditRetypeUserPassword.Text.Trim();

                userType = cbxEditUserType.Text;
                isActive = chkEditIsActive.Checked;

                userModel.userID = userID;
                userModel.userName = userName;
                userModel.userPassword = userPassword;
                userModel.userType = userType;
                userModel.isActive = isActive;

                if (userID.Length == 0)
                {
                    errorProvider.SetError(txtEditUserID, "Please input User ID");

                    isValid = false;
                }

                if (userName.Length == 0)
                {

                    errorProvider.SetError(txtEditUserName, "Please input Name");

                    isValid = false;

                }


                if (userName.Length == 0)
                {

                    errorProvider.SetError(txtEditUserPassword, "Please input Password");

                    isValid = false;

                }

                if (userPassword.Length == 0)
                {

                    errorProvider.SetError(txtEditUserPassword, "Please input Password");

                    isValid = false;

                }


                if (userPasswordRetype.Length == 0)
                {

                    errorProvider.SetError(txtEditRetypeUserPassword, "Please input Re-Type Password");

                    isValid = false;

                }
                else
                {

                    if (userPasswordRetype != userPassword)
                    {
                        errorProvider.SetError(txtEditRetypeUserPassword, "Re-Type Password is not matched with Password");

                        isValid = false;
                    }

                }

                if (isValid == true)
                {

                    isSucceeded = userService.Edit(Globals.conn, userModel);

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
            string userID = "";
            string userName = "";

            bool isSucceeded = false;


            UserModel userModel = new UserModel();

            try
            {
                userID = txtDeleteUserID.Text.Trim();
                userName = txtDeleteUserName.Text.Trim();

                if (MessageBox.Show($"Delete User ID : {userID}", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {

                    isSucceeded = userService.Delete(Globals.conn, userID);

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
            dv.RowFilter = string.Format("UserID LIKE '%{0}%'" +
                " OR UserName LIKE '%{0}%'" +
                " OR UserType LIKE '%{0}%'", txtKeyword.Text);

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

        private void btnDeleteCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"Cancel current process", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ControlButton(0);
            }
        }
    }
}
