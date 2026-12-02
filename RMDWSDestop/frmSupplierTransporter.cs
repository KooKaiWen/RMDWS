using RMDWSDesktop.Models;
using RMDWSDesktop.Services;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace RMDWSDesktop
{

    public partial class frmSupplierTransporter : Form
    {
        private enum Mode
        {
            List,
            Add,
            Edit,
            Delete
        }

        private SupplierTransporterService supplierTransporterService = new SupplierTransporterService();

        private DataTable dt = new DataTable();

        private DataTable dtSupplier = new DataTable();

        public frmSupplierTransporter()
        {
            InitializeComponent();

            cbxAddSupplierCode.SelectedValueChanged += cbxAddSupplierCode_SelectedValueChanged;
            dtSupplier.PrimaryKey = new DataColumn[] { dtSupplier.Columns["SupplierCode"] };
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

                        lblFunction.Text = "LIST SUPPLIER TRANSPORTER";

                        dt = supplierTransporterService.ListAll(Globals.conn);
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

                        lblFunction.Text = "ADD SUPPLIER TRANSPORTER";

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

                        dtSupplier = supplierTransporterService.ListSupplier(Globals.conn);
                        DataView dvSupplier = dtSupplier.DefaultView;

                        cbxAddSupplierCode.Enabled = false;
                        cbxAddSupplierCode.Items.Clear();

                        if (dvSupplier.Count > 0 )
                        {
                            cbxAddSupplierCode.Enabled = true;
                            cbxAddSupplierCode.LoadingType = MTGCComboBox.CaricamentoCombo.DataTable;
                            cbxAddSupplierCode.SourceDataString = new string[2] { "SupplierCode", "SupplierName" };
                            cbxAddSupplierCode.SourceDataTable = dvSupplier.ToTable();
                            cbxAddSupplierCode.ColumnNum = 2;
                            cbxAddSupplierCode.ColumnWidth = "200; 500";
                            cbxAddSupplierCode.SelectedIndex = 0;
                            cbxAddSupplierCode.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
                            cbxAddSupplierCode.DropDownBackColor = Color.FromArgb(192, 255, 192);
                            cbxAddSupplierCode.GridLineHorizontal = false;
                            cbxAddSupplierCode.GridLineVertical = true;
                            cbxAddSupplierCode.Focus();

                        }
                        
                    }
                    break;

                case Mode.Edit:
                    {
                        // Edit
                        btnModeEdit.Enabled = false;

                        pnlEdit.Visible = true;

                        lblFunction.Text = "EDIT SUPPLIER TRANSPORTER";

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

                            txtEditSupplierCode.Text = dgView.CurrentRow.Cells["colSupplierCode"].Value?.ToString();
                            txtEditSupplierName.Text = dgView.CurrentRow.Cells["colSupplierName"].Value?.ToString();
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

                        lblFunction.Text = "DELETE SUPPLIER TRANSPORTER";

                        if (dgView.CurrentRow != null)
                        {
                            txtDeleteSupplierCode.Text = dgView.CurrentRow.Cells["colSupplierCode"].Value?.ToString();
                            txtDeleteSupplierName.Text = dgView.CurrentRow.Cells["colSupplierName"].Value?.ToString();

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

        private void frmSupplierTransporter_Load(object sender, EventArgs e)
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
            string transporterCode = "";
            string transporterName = "";
            string contactPerson = "";
            string contactNo = "";
            string address = "";
            bool isActive = false;

            bool isValid = true;
            bool isSucceeded = false;

            SupplierTransporterModel supplierTransporterModel = new SupplierTransporterModel();


            try
            {
                supplierCode = cbxAddSupplierCode.Text.Trim();
                supplierName = txtAddSupplierName.Text.Trim();
                transporterCode = txtAddTransporterCode.Text.Trim();
                transporterName = txtAddTransporterName.Text.Trim();
                contactPerson = txtAddContactPerson.Text.Trim();
                contactNo = txtAddContactNo.Text.Trim();
                address = txtAddAddress.Text.Trim();

                isActive = chkAddIsActive.Checked;

                supplierTransporterModel.supplierCode = supplierCode;
                supplierTransporterModel.supplierName = supplierName;
                supplierTransporterModel.transporterCode = transporterCode;
                supplierTransporterModel.transporterName = transporterName;
                supplierTransporterModel.contactPerson = contactPerson;
                supplierTransporterModel.contactNo = contactNo;
                supplierTransporterModel.address = address;
                supplierTransporterModel.isActive = isActive;
                supplierTransporterModel.createdOn = DateTime.Now;
                supplierTransporterModel.createdBy = Globals.currentUserName;


                if (supplierCode.Length == 0)
                {
                    errorProvider.SetError(cbxAddSupplierCode, "Please select Supplier Code");

                    isValid = false;
                }

                if (transporterCode.Length == 0)
                {
                    errorProvider.SetError(txtAddTransporterCode, "Please input Transporter Code");

                    isValid = false;
                }
                else
                {
                    if (supplierTransporterService.CheckIsExisted(Globals.conn, supplierTransporterModel) == true)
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

                    isSucceeded = supplierTransporterService.Add(Globals.conn, supplierTransporterModel);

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


            string supplierCode = "";
            string supplierName = "";
            string transporterCode = "";
            string transporterName = "";
            string contactPerson = "";
            string contactNo = "";
            string address = "";
            bool isActive = false;

            bool isValid = true;
            bool isSucceeded = false;

            SupplierTransporterModel supplierTransporterModel = new SupplierTransporterModel();

            try
            {
                supplierCode = txtEditSupplierCode.Text.Trim();
                supplierName = txtEditSupplierName.Text.Trim();
             
                transporterCode = txtEditTransporterCode.Text.Trim();
                transporterName = txtEditTransporterName.Text.Trim();
                contactPerson = txtEditContactPerson.Text.Trim();
                contactNo = txtEditContactNo.Text.Trim();
                address = txtEditAddress.Text.Trim();

                isActive = chkEditIsActive.Checked;

                supplierTransporterModel.supplierCode=supplierCode;
                supplierTransporterModel.supplierName =supplierName;
                supplierTransporterModel.transporterCode = transporterCode;
                supplierTransporterModel.transporterName = transporterName;
                supplierTransporterModel.contactPerson = contactPerson;
                supplierTransporterModel.contactNo = contactPerson;
                supplierTransporterModel.address = address;
                supplierTransporterModel.isActive = isActive;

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

                    isSucceeded = supplierTransporterService.Edit(Globals.conn, supplierTransporterModel);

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
            string transporterCode = "";
            string transporterName = "";


            bool isSucceeded = false;

            UserModel supplierTransporterModel = new UserModel();

            try
            {

                supplierCode = txtDeleteSupplierCode.Text.Trim();
                supplierName = txtDeleteSupplierName.Text.Trim();
                transporterCode = txtDeleteTransporterCode.Text.Trim();
                transporterName = txtDeleteTransporterName.Text.Trim();

                if (MessageBox.Show($"Delete Transporter Code : {transporterCode}", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {

                    isSucceeded = supplierTransporterService.Delete(Globals.conn, supplierCode, transporterCode);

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

        private void cbxAddSupplierCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(cbxAddSupplierCode, "");
        }

        private void cbxAddSupplierCode_SelectedValueChanged(object sender, EventArgs e)
        {
            MTGCComboBox cbx = (MTGCComboBox)sender;

            String supplierCode = "";
            String supplierName = "";

            MTGCComboBoxItem itm;
            itm = (MTGCComboBoxItem)cbx.SelectedItem;

            DataView dv = dtSupplier.DefaultView;
          
            if (itm != null)
            {
                supplierCode = itm.Col1.ToString();
                supplierName = itm.Col2.ToString();

                dv.RowFilter = "SupplierCode='" + supplierCode + "'";

                foreach (DataRowView rowView in dv)
                {

                    supplierName = rowView["SupplierName"].ToString();
                    
                }

            }

            txtAddSupplierName.Text = supplierName;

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
