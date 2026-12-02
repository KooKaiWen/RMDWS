using RMDWSDesktop.Models;
using RMDWSDesktop.Services;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace RMDWSDesktop
{

    public partial class frmCustomerTransporter : Form
    {
        private enum Mode
        {
            List,
            Add,
            Edit,
            Delete
        }

        private CustomerTransporterService customerTransporterService = new CustomerTransporterService();

        private DataTable dt = new DataTable();

        private DataTable dtCustomer = new DataTable();

        public frmCustomerTransporter()
        {
            InitializeComponent();

            cbxAddCustomerCode.SelectedValueChanged += cbxAddCustomerCode_SelectedValueChanged;
            dtCustomer.PrimaryKey = new DataColumn[] { dtCustomer.Columns["CustomerCode"] };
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

                        lblFunction.Text = "LIST CUSTOMER TRANSPORTER";

                        dt = customerTransporterService.ListAll(Globals.conn);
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

                        lblFunction.Text = "ADD CUSTOMER TRANSPORTER";

                        txtAddTransporterCode.Clear();
                        txtAddTransporterName.Clear();
                        txtAddContactPerson.Clear();
                        txtAddContactNo.Clear();
                        txtAddAddress.Clear();
                        chkAddIsActive.Checked = true;

                        txtAddTransporterCode.MaxLength = 20;
                        txtAddTransporterName.MaxLength = 50;
                        txtAddContactPerson.MaxLength = 50;
                        txtAddContactNo.MaxLength = 20;
                        txtAddAddress.MaxLength = 200;

                        //txtAddTransporterCode.Focus();

                        dtCustomer = customerTransporterService.ListCustomer(Globals.conn);
                        DataView dvCustomer = dtCustomer.DefaultView;

                        cbxAddCustomerCode.Enabled = false;
                        cbxAddCustomerCode.Items.Clear();

                        if (dvCustomer.Count > 0)
                        {
                            cbxAddCustomerCode.Enabled = true;
                            cbxAddCustomerCode.LoadingType = MTGCComboBox.CaricamentoCombo.DataTable;
                            cbxAddCustomerCode.SourceDataString = new string[2] { "CustomerCode", "CustomerName" };
                            cbxAddCustomerCode.SourceDataTable = dvCustomer.ToTable();
                            cbxAddCustomerCode.ColumnNum = 2;
                            cbxAddCustomerCode.ColumnWidth = "200; 500";
                            cbxAddCustomerCode.SelectedIndex = 0;
                            cbxAddCustomerCode.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
                            cbxAddCustomerCode.DropDownBackColor = Color.FromArgb(192, 255, 192);
                            cbxAddCustomerCode.GridLineHorizontal = false;
                            cbxAddCustomerCode.GridLineVertical = true;
                            cbxAddCustomerCode.Focus();

                        }

                    }
                    break;

                case Mode.Edit:
                    {
                        // Edit
                        btnModeEdit.Enabled = false;

                        pnlEdit.Visible = true;

                        lblFunction.Text = "EDIT CUSTOMER TRANSPORTER";

                        txtEditTransporterCode.Clear();
                        txtEditTransporterName.Clear();
                        txtEditContactPerson.Clear();
                        txtEditContactNo.Clear();
                        txtEditAddress.Clear();
                        chkEditIsActive.Checked = true;

                        txtEditTransporterCode.MaxLength = 20;
                        txtEditTransporterName.MaxLength = 50;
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
                            txtEditTransporterCode.Text = dgView.CurrentRow.Cells["colTransporterCode"].Value?.ToString();
                            txtEditTransporterName.Text = dgView.CurrentRow.Cells["colTransporterName"].Value?.ToString();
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

                        lblFunction.Text = "DELETE CUSTOMER TRANSPORTER";

                        if (dgView.CurrentRow != null)
                        {
                            txtDeleteCustomerCode.Text = dgView.CurrentRow.Cells["colCustomerCode"].Value?.ToString();
                            txtDeleteCustomerName.Text = dgView.CurrentRow.Cells["colCustomerName"].Value?.ToString();

                            txtDeleteTransporterCode.Text = dgView.CurrentRow.Cells["colTransporterCode"].Value?.ToString();
                            txtDeleteTransporterName.Text = dgView.CurrentRow.Cells["colTransporterName"].Value?.ToString();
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

        private void frmCustomerTransporter_Load(object sender, EventArgs e)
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
            string transporterCode = "";
            string transporterName = "";
            string contactPerson = "";
            string contactNo = "";
            string address = "";
            bool isActive = false;

            bool isValid = true;
            bool isSucceeded = false;

            CustomerTransporterModel customerTransporterModel = new CustomerTransporterModel();


            try
            {
                customerCode = cbxAddCustomerCode.Text.Trim();
                customerName = txtAddCustomerName.Text.Trim();
                transporterCode = txtAddTransporterCode.Text.Trim();
                transporterName = txtAddTransporterName.Text.Trim();
                contactPerson = txtAddContactPerson.Text.Trim();
                contactNo = txtAddContactNo.Text.Trim();
                address = txtAddAddress.Text.Trim();

                isActive = chkAddIsActive.Checked;

                customerTransporterModel.customerCode = customerCode;
                customerTransporterModel.customerName = customerName;
                customerTransporterModel.transporterCode = transporterCode;
                customerTransporterModel.transporterName = transporterName;
                customerTransporterModel.contactPerson = contactPerson;
                customerTransporterModel.contactNo = contactNo;
                customerTransporterModel.address = address;
                customerTransporterModel.isActive = isActive;
                customerTransporterModel.createdOn = DateTime.Now;
                customerTransporterModel.createdBy = Globals.currentUserName;


                if (customerCode.Length == 0)
                {
                    errorProvider.SetError(cbxAddCustomerCode, "Please select Customer Code");

                    isValid = false;
                }

                if (transporterCode.Length == 0)
                {
                    errorProvider.SetError(txtAddTransporterCode, "Please input Transporter Code");

                    isValid = false;
                }
                else
                {
                    if (customerTransporterService.CheckIsExisted(Globals.conn, customerTransporterModel) == true)
                    {
                        errorProvider.SetError(txtAddTransporterCode, "Transporter Code is duplicated");

                        isValid = false;
                    }

                }

                if (transporterName.Length == 0)
                {

                    errorProvider.SetError(txtAddTransporterName, "Please input Name");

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

                    isSucceeded = customerTransporterService.Add(Globals.conn, customerTransporterModel);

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

        private void txtAddTransporterCode_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtAddTransporterCode, "");
        }

        private void txtAddTransporterName_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtAddTransporterName, "");
        }

        private void txtAddContactPerson_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtAddContactPerson, "");
        }

        private void txtAddContactNo_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtAddContactNo, "");
        }

        private void txtEditTransporterName_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtEditTransporterName, "");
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

            string customerCode = "";
            string customerName = "";
            string transporterCode = "";
            string transporterName = "";
            string contactPerson = "";
            string contactNo = "";
            string address = "";
            bool isActive = false;

            bool isValid = true;
            bool isSucceeded = false;

            CustomerTransporterModel customerTransporterModel = new CustomerTransporterModel();

            try
            {
                customerCode = txtEditCustomerCode.Text.Trim();
                customerName = txtEditCustomerName.Text.Trim();

                transporterCode = txtEditTransporterCode.Text.Trim();
                transporterName = txtEditTransporterName.Text.Trim();
                contactPerson = txtEditContactPerson.Text.Trim();
                contactNo = txtEditContactNo.Text.Trim();
                address = txtEditAddress.Text.Trim();

                isActive = chkEditIsActive.Checked;

                customerTransporterModel.customerCode = customerCode;
                customerTransporterModel.customerName = customerName;
                customerTransporterModel.transporterCode = transporterCode;
                customerTransporterModel.transporterName = transporterName;
                customerTransporterModel.contactPerson = contactPerson;
                customerTransporterModel.contactNo = contactPerson;
                customerTransporterModel.address = address;
                customerTransporterModel.isActive = isActive;

                if (transporterCode.Length == 0)
                {
                    errorProvider.SetError(txtEditTransporterCode, "Please input Transporter Code");

                    isValid = false;
                }

                if (transporterName.Length == 0)
                {

                    errorProvider.SetError(txtEditTransporterName, "Please input Name");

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

                    isSucceeded = customerTransporterService.Edit(Globals.conn, customerTransporterModel);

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
            string transporterCode = "";
            string transporterName = "";


            bool isSucceeded = false;

            UserModel customerTransporterModel = new UserModel();

            try
            {

                customerCode = txtDeleteCustomerCode.Text.Trim();
                customerName = txtDeleteCustomerName.Text.Trim();
                transporterCode = txtDeleteTransporterCode.Text.Trim();
                transporterName = txtDeleteTransporterName.Text.Trim();

                if (MessageBox.Show($"Delete Transporter Code : {transporterCode}", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {

                    isSucceeded = customerTransporterService.Delete(Globals.conn, customerCode, transporterCode);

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
                " OR TransporterCode LIKE '%{0}%'" +
                " OR TransporterName LIKE '%{0}%'" +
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

        private void cbxAddCustomerCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(cbxAddCustomerCode, "");
        }

        private void cbxAddCustomerCode_SelectedValueChanged(object sender, EventArgs e)
        {
            MTGCComboBox cbx = (MTGCComboBox)sender;

            String customerCode = "";
            String customerName = "";

            MTGCComboBoxItem itm;
            itm = (MTGCComboBoxItem)cbx.SelectedItem;

            DataView dv = dtCustomer.DefaultView;

            if (itm != null)
            {
                customerCode = itm.Col1.ToString();
                customerName = itm.Col2.ToString();

                dv.RowFilter = "CustomerCode='" + customerCode + "'";

                foreach (DataRowView rowView in dv)
                {

                    customerName = rowView["CustomerName"].ToString();

                }

            }

            txtAddCustomerName.Text = customerName;

        }

        private void btnAddCancel_Click(object sender, EventArgs e)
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

        private void btnEditCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"Cancel current process", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ControlButton(0);
            }
        }
    }
}
