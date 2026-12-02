using RMDWSDesktop.Models;
using RMDWSDesktop.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace RMDWSDesktop
{

    public partial class frmCustomerList : Form
    {
        private enum Mode
        {
            List,
            Add,
            Edit,
            Delete
        }

        private CustomerService customerService = new CustomerService();

        private DataTable dt = new DataTable();
        //private DataView dv = new DataView();

        public frmCustomerList()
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

                        lblFunction.Text = "LIST CUSTOMER";

                        dt = customerService.ListAll(Globals.conn);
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

                        lblFunction.Text = "ADD CUSTOMER";

                        txtAddCustomerCode.Clear();
                        txtAddCustomerName.Clear();
                        txtAddContactPerson.Clear();
                        txtAddContactNo.Clear();
                        txtAddAddress.Clear();
                        chkAddIsActive.Checked = true;

                        txtAddCustomerCode.MaxLength = 20;
                        txtAddCustomerName.MaxLength = 50;
                        txtAddContactPerson.MaxLength = 50;
                        txtAddContactNo.MaxLength = 20;
                        txtAddAddress.MaxLength = 200;

                        txtAddCustomerCode.Focus();
                    }
                    break;

                case Mode.Edit:
                    {
                        // Edit
                        btnModeEdit.Enabled = false;

                        pnlEdit.Visible = true;

                        lblFunction.Text = "EDIT CUSTOMER";

                        txtEditCustomerCode.Clear();
                        txtEditCustomerName.Clear();
                        txtEditContactPerson.Clear();
                        txtEditContactNo.Clear();
                        txtEditAddress.Clear();
                        chkEditIsActive.Checked = true;

                        txtEditCustomerCode.MaxLength = 20;
                        txtEditCustomerName.MaxLength = 50;
                        txtEditContactPerson.MaxLength = 50;
                        txtEditContactNo.MaxLength = 20;
                        txtEditAddress.MaxLength = 200;

                        if (dgView.CurrentRow != null)
                        {
                            // Access by column index
                            //string valueByIndex = dataGridView1.CurrentRow.Cells[0].Value?.ToString();

                            // Access by column name (recommended for maintainability)

                            txtEditCustomerCode.Text = dgView.CurrentRow.Cells["colCustomerCode"].Value?.ToString();
                            txtEditCustomerName.Text = dgView.CurrentRow.Cells["colCustomerName"].Value?.ToString();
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

                        lblFunction.Text = "DELETE CUSTOMER";

                        if (dgView.CurrentRow != null)
                        {

                            txtDeleteCustomerCode.Text = dgView.CurrentRow.Cells["colCustomerCode"].Value?.ToString();
                            txtDeleteCustomerName.Text = dgView.CurrentRow.Cells["colCustomerName"].Value?.ToString();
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

        private void frmCustomerList_Load(object sender, EventArgs e)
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
            string customerCode = "";
            string customerName = "";
            string contactPerson = "";
            string contactNo = "";
            string address = "";
            bool isActive = false;

            bool isValid = true;
            bool isSucceeded = false;

            CustomerModel customerModel = new CustomerModel();


            try
            {
                customerCode = txtAddCustomerCode.Text.Trim();
                customerName = txtAddCustomerName.Text.Trim();
                contactPerson = txtAddContactPerson.Text.Trim();
                contactNo = txtAddContactNo.Text.Trim();
                address = txtAddAddress.Text.Trim();

                isActive = chkAddIsActive.Checked;

                customerModel.customerCode = customerCode;
                customerModel.customerName = customerName;
                customerModel.contactPerson = contactPerson;
                customerModel.contactNo = contactNo;
                customerModel.address = address;
                customerModel.isActive = isActive;
                customerModel.createdOn = DateTime.Now;
                customerModel.createdBy = Globals.currentUserName;

                if (customerCode.Length == 0)
                {
                    errorProvider.SetError(txtAddCustomerCode, "Please input Customer Code");

                    isValid = false;
                }
                else
                {
                    if (customerService.CheckIsExisted(Globals.conn, customerModel) == true)
                    {
                        errorProvider.SetError(txtAddCustomerCode, "Customer Code is duplicated");

                        isValid = false;
                    }

                }

                if (customerName.Length == 0)
                {

                    errorProvider.SetError(txtAddCustomerName, "Please input Name");

                    isValid = false;

                }

                //if (contactPerson.Length == 0)
                //{

                //    errorProvider.SetError(txtAddContactPerson, "Please input Contact Person");

                //    isValid = false;

                //}


                //if (contactNo.Length == 0)
                //{

                //    errorProvider.SetError(txtAddContactNo, "Please input Contact No");

                //    isValid = false;

                //}


                if (isValid == true)
                {

                    isSucceeded = customerService.Add(Globals.conn, customerModel);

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

        private void txtAddCustomerCode_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtAddCustomerCode, "");
        }

        private void txtAddCustomerName_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtAddCustomerName, "");
        }

        private void txtAddContactPerson_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtAddContactPerson, "");
        }

        private void txtAddContactNo_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtAddContactNo, "");
        }

        private void txtEditUserName_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtEditCustomerName, "");
        }

        private void txtEditContactPerson_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtEditContactPerson, "");
        }

        private void txtEditContactNo_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtEditContactNo, "");
        }

        private void btnEditSave_Click(object sender, EventArgs e)
        {

            string customerCode = "";
            string customerName = "";
            string contactPerson = "";
            string contactNo = "";
            string address = "";
            bool isActive = false;

            bool isValid = true;
            bool isSucceeded = false;

            CustomerModel customerModel = new CustomerModel();

            try
            {
                customerCode = txtEditCustomerCode.Text.Trim();
                customerName = txtEditCustomerName.Text.Trim();
                contactPerson = txtEditContactPerson.Text.Trim();
                contactNo = txtEditContactNo.Text.Trim();
                address = txtEditAddress.Text.Trim();

                isActive = chkEditIsActive.Checked;

                customerModel.customerCode = customerCode;
                customerModel.customerName = customerName;
                customerModel.contactPerson = contactPerson;
                customerModel.contactNo = contactPerson;
                customerModel.address = address;
                customerModel.isActive = isActive;

                if (customerCode.Length == 0)
                {
                    errorProvider.SetError(txtEditCustomerCode, "Please input Customer Code");

                    isValid = false;
                }

                if (customerName.Length == 0)
                {

                    errorProvider.SetError(txtEditCustomerName, "Please input Name");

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

                    isSucceeded = customerService.Edit(Globals.conn, customerModel);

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
            string customerCode = "";
            string customerName = "";


            bool isSucceeded = false;

            UserModel customerModel = new UserModel();

            try
            {
                customerCode = txtDeleteCustomerCode.Text.Trim();
                customerName = txtDeleteCustomerName.Text.Trim();

                if (MessageBox.Show($"Delete Customer Code : {customerCode}", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {

                    isSucceeded = customerService.Delete(Globals.conn, customerCode);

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
            dv.RowFilter = string.Format("CustomerCode LIKE '%{0}%'" +
                " OR CustomerName LIKE '%{0}%'" +
                " OR ContactPerson LIKE '%{0}%'" +
                " OR ContactNo LIKE '%{0}%'" +
                " OR Address LIKE '%{0}%'", txtKeyword.Text);

            if (dv.Count> 0)
            {
                lblRowCount.Text = $"Row Count : {dv.Count}";

                btnModeEdit.Enabled = true;
                btnModeDelete.Enabled =true;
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
