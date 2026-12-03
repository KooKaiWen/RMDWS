using RMDWSDesktop.Models;
using RMDWSDesktop.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace RMDWSDesktop
{

    public partial class frmSupplierList : Form
    {
        private enum Mode
        {
            List,
            Add,
            Edit,
            Delete
        }

        private SupplierService supplierService = new SupplierService();

        private DataTable dt = new DataTable();
        //private DataView dv = new DataView();

        public frmSupplierList()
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

                        lblFunction.Text = "LIST SUPPLIER";

                        dt = supplierService.ListAll(Globals.conn);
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

                        lblFunction.Text = "ADD SUPPLIER";

                        txtAddSupplierCode.Clear();
                        txtAddSupplierName.Clear();
                        txtAddContactPerson.Clear();
                        txtAddContactNo.Clear();
                        txtAddAddress.Clear();
                        chkAddIsActive.Checked = true;

                        txtAddSupplierCode.MaxLength = 20;
                        txtAddSupplierName.MaxLength = 50;
                        txtAddContactPerson.MaxLength = 50;
                        txtAddContactNo.MaxLength = 20;
                        txtAddAddress.MaxLength = 200;

                        txtAddSupplierCode.Focus();
                    }
                    break;

                case Mode.Edit:
                    {
                        // Edit
                        btnModeEdit.Enabled = false;

                        pnlEdit.Visible = true;

                        lblFunction.Text = "EDIT SUPPLIER";

                        txtEditSupplierCode.Clear();
                        txtEditSupplierName.Clear();
                        txtEditContactPerson.Clear();
                        txtEditContactNo.Clear();
                        txtEditAddress.Clear();
                        chkEditIsActive.Checked = true;

                        txtEditSupplierCode.MaxLength = 20;
                        txtEditSupplierName.MaxLength = 50;
                        txtEditContactPerson.MaxLength = 50;
                        txtEditContactNo.MaxLength = 20;
                        txtEditAddress.MaxLength = 200;

                        if (dgView.CurrentRow != null)
                        {
                            // Access by column index
                            //string valueByIndex = dataGridView1.CurrentRow.Cells[0].Value?.ToString();

                            // Access by column name (recommended for maintainability)

                            txtEditSupplierCode.Text = dgView.CurrentRow.Cells["colSupplierCode"].Value?.ToString();
                            txtEditSupplierName.Text = dgView.CurrentRow.Cells["colSupplierName"].Value?.ToString();
                            txtEditContactPerson.Text = dgView.CurrentRow.Cells["colContactPerson"].Value?.ToString();
                            txtEditContactNo.Text = dgView.CurrentRow.Cells["colContactNo"].Value?.ToString();
                            txtEditAddress.Text = dgView.CurrentRow.Cells["colAddress"].Value?.ToString();

                            chkEditIsActive.Checked = Convert.ToBoolean(dgView.CurrentRow.Cells["colIsActive"].Value?.ToString());

                        }

                    }
                    break;

                case Mode.Delete:
                    {
                        // Delete
                        btnModeDelete.Enabled = false;

                        pnlDelete.Visible = true;

                        lblFunction.Text = "DELETE SUPPLIER";

                        if (dgView.CurrentRow != null)
                        {

                            txtDeleteSupplierCode.Text = dgView.CurrentRow.Cells["colSupplierCode"].Value?.ToString();
                            txtDeleteSupplierName.Text = dgView.CurrentRow.Cells["colSupplierName"].Value?.ToString();
                            txtDeleteContactPerson.Text = dgView.CurrentRow.Cells["colContactPerson"].Value?.ToString();
                            txtDeleteContactNo.Text = dgView.CurrentRow.Cells["colContactNo"].Value?.ToString();
                            txtDeleteAddress.Text = dgView.CurrentRow.Cells["colAddress"].Value?.ToString();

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

        private void frmSupplierList_Load(object sender, EventArgs e)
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
            string supplierCode = "";
            string supplierName = "";
            string contactPerson = "";
            string contactNo = "";
            string address = "";
            bool isActive = false;

            bool isValid = true;
            bool isSucceeded = false;

            SupplierModel supplierModel = new SupplierModel();


            try
            {
                supplierCode = txtAddSupplierCode.Text.Trim();
                supplierName = txtAddSupplierName.Text.Trim();
                contactPerson = txtAddContactPerson.Text.Trim();
                contactNo = txtAddContactNo.Text.Trim();
                address = txtAddAddress.Text.Trim();

                isActive = chkAddIsActive.Checked;

                supplierModel.supplierCode = supplierCode;
                supplierModel.supplierName = supplierName;
                supplierModel.contactPerson = contactPerson;
                supplierModel.contactNo = contactNo;
                supplierModel.address = address;
                supplierModel.isActive = isActive;
                supplierModel.createdOn = DateTime.Now;
                supplierModel.createdBy = Globals.currentUserName;

                if (supplierCode.Length == 0)
                {
                    errorProvider.SetError(txtAddSupplierCode, "Please input Supplier Code");

                    isValid = false;
                }
                else
                {
                    if (supplierService.CheckIsExisted(Globals.conn, supplierModel) == true)
                    {
                        errorProvider.SetError(txtAddSupplierCode, "Supplier Code is duplicated");

                        isValid = false;
                    }

                }

                if (supplierName.Length == 0)
                {

                    errorProvider.SetError(txtAddSupplierName, "Please input Name");

                    isValid = false;

                }
                               
                if (isValid == true)
                {

                    isSucceeded = supplierService.Add(Globals.conn, supplierModel);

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

        private void txtAddSupplierCode_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtAddSupplierCode, "");
        }

        private void txtAddSupplierName_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtAddSupplierName, "");
        }

        private void txtAddContactPerson_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtAddContactPerson, "");
        }

        private void txtAddContactNo_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtAddContactNo, "");
        }

        private void txtEditSupplierName_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtEditSupplierName, "");
        }

        private void txtEditUserPassword_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtEditContactPerson, "");
        }

        private void txtEditRetypeUserPassword_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtEditContactNo, "");
        }

        private void btnEditSave_Click(object sender, EventArgs e)
        {

            string supplierCode = "";
            string supplierName = "";
            string contactPerson = "";
            string contactNo = "";
            string address = "";
            bool isActive = false;

            bool isValid = true;
            bool isSucceeded = false;

            SupplierModel supplierModel = new SupplierModel();

            try
            {
                supplierCode = txtEditSupplierCode.Text.Trim();
                supplierName = txtEditSupplierName.Text.Trim();
                contactPerson = txtEditContactPerson.Text.Trim();
                contactNo = txtEditContactNo.Text.Trim();
                address = txtEditAddress.Text.Trim();

                isActive = chkEditIsActive.Checked;

                supplierModel.supplierCode = supplierCode;
                supplierModel.supplierName = supplierName;
                supplierModel.contactPerson = contactPerson;
                supplierModel.contactNo = contactPerson;
                supplierModel.address = address;
                supplierModel.isActive = isActive;

                if (supplierCode.Length == 0)
                {
                    errorProvider.SetError(txtEditSupplierCode, "Please input Supplier Code");

                    isValid = false;
                }

                if (supplierName.Length == 0)
                {

                    errorProvider.SetError(txtEditSupplierName, "Please input Name");

                    isValid = false;

                }

                //if (contactPerson.Length == 0)
                //{

                //    errorProvider.SetError(txtEditContactPerson, "Please input Contact Person");

                //    isValid = false;

                //}

                //if (contactNo.Length == 0)
                //{

                //    errorProvider.SetError(txtEditContactNo, "Please input Contact No");

                //    isValid = false;

                //}

                if (isValid == true)
                {

                    isSucceeded = supplierService.Edit(Globals.conn, supplierModel);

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
            string supplierCode = "";
            string supplierName = "";


            bool isSucceeded = false;

            UserModel supplierModel = new UserModel();

            try
            {
                supplierCode = txtDeleteSupplierCode.Text.Trim();
                supplierName = txtDeleteSupplierName.Text.Trim();

                if (MessageBox.Show($"Delete Supplier Code : {supplierCode}", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {

                    isSucceeded = supplierService.Delete(Globals.conn, supplierCode);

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
            dv.RowFilter = string.Format("SupplierCode LIKE '%{0}%'" +
                " OR SupplierName LIKE '%{0}%'" +
                " OR ContactPerson LIKE '%{0}%'" +
                " OR ContactNo LIKE '%{0}%'" +
                " OR Address LIKE '%{0}%'", txtKeyword.Text);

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

        private void dgView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
