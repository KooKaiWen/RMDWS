using RMDWSDesktop.Models;
using RMDWSDesktop.Services;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace RMDWSDesktop
{
    public partial class frmCustomerTransporterVehicle : Form
    {
        private enum Mode
        {
            List,
            Add,
            Edit,
            Delete
        }

        private CustomerTransporterVehicleService customerTransporterVehicleService = new CustomerTransporterVehicleService();

        private DataTable dt = new DataTable();

        private DataTable dtCustomer = new DataTable();
        private DataTable dtCustomerTransporter = new DataTable();

        public frmCustomerTransporterVehicle()
        {
            InitializeComponent();

            cbxAddCustomerCode.SelectedValueChanged += cbxAddCustomerCode_SelectedValueChanged;
            cbxAddTransporterCode.SelectedValueChanged += cbxAddTransporterCode_SelectedValueChanged;

            dtCustomer.PrimaryKey = new DataColumn[] { dtCustomer.Columns["CustomerCode"] };
            dtCustomerTransporter.PrimaryKey = new DataColumn[] { dtCustomerTransporter.Columns["TransporterCode"] };
        }

        private void btnModeList_Click(object sender, EventArgs e)
        {
            ControlButton(0);
        }

        private void ControlButton(Mode mode)
        {
            string customerCode = "";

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

                        lblFunction.Text = "LIST CUSTOMER TRANSPORTER DRIVER";

                        dt = customerTransporterVehicleService.ListAll(Globals.conn);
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

                        lblFunction.Text = "ADD CUSTOMER TRANSPORTER DRIVER";

                        customerCode = cbxAddCustomerCode.Text;

                        txtAddVehicleNo.Clear();                     
                        chkAddIsActive.Checked = true;

                        txtAddVehicleNo.MaxLength = 20;
                    
                        dtCustomer = customerTransporterVehicleService.ListCustomer(Globals.conn);
                        DataView dvCustomer = dtCustomer.DefaultView;

                        cbxAddCustomerCode.Enabled = false;
                        cbxAddCustomerCode.Items.Clear();

                        cbxAddTransporterCode.Enabled = false;
                        cbxAddTransporterCode.Items.Clear();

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

                        lblFunction.Text = "EDIT CUSTOMER TRANSPORTER DRIVER";

                        txtEditTransporterCode.Clear();
                        txtEditVehicleNo.Clear();                   
                        chkEditIsActive.Checked = true;

                        txtEditVehicleNo.MaxLength = 20;
                     

                        if (dgView.CurrentRow != null)
                        {
                            // Access by column index
                            //string valueByIndex = dataGridView1.CurrentRow.Cells[0].Value?.ToString();

                            // Access by column name (recommended for maintainability)

                            txtEditCustomerCode.Text = dgView.CurrentRow.Cells["colCustomerCode"].Value?.ToString();
                            txtEditCustomerName.Text = dgView.CurrentRow.Cells["colCustomerName"].Value?.ToString();
                            txtEditTransporterCode.Text = dgView.CurrentRow.Cells["colTransporterCode"].Value?.ToString();
                            txtEditTransporterName.Text = dgView.CurrentRow.Cells["colTransporterName"].Value?.ToString();

                            txtEditVehicleNo.Text = dgView.CurrentRow.Cells["colVehicleNo"].Value?.ToString();
                          
                            chkEditIsActive.Checked = Convert.ToBoolean(dgView.CurrentRow.Cells["colIsActive"].Value?.ToString());

                        }

                    }
                    break;

                case Mode.Delete:
                    {
                        // Delete
                        btnModeDelete.Enabled = false;

                        pnlDelete.Visible = true;

                        lblFunction.Text = "DELETE CUSTOMER TRANSPORTER DRIVER";

                        if (dgView.CurrentRow != null)
                        {
                            txtDeleteCustomerCode.Text = dgView.CurrentRow.Cells["colCustomerCode"].Value?.ToString();
                            txtDeleteCustomerName.Text = dgView.CurrentRow.Cells["colCustomerName"].Value?.ToString();

                            txtDeleteTransporterCode.Text = dgView.CurrentRow.Cells["colTransporterCode"].Value?.ToString();
                            txtDeleteTransporterName.Text = dgView.CurrentRow.Cells["colTransporterName"].Value?.ToString();
                            txtDeleteVehicleNo.Text = dgView.CurrentRow.Cells["colVehicleNo"].Value?.ToString();
                        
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

        private void frmCustomerTransporterVehicle_Load(object sender, EventArgs e)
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
            string vehicleNo = "";
           
            bool isActive = false;

            bool isValid = true;
            bool isSucceeded = false;

            CustomerTransporterVehicleModel customerTransporterVehicleModel = new CustomerTransporterVehicleModel();

            try
            {
                customerCode = cbxAddCustomerCode.Text.Trim();
                customerName = txtAddCustomerName.Text.Trim();
                transporterCode = cbxAddTransporterCode.Text.Trim();
                transporterName = txtAddTransporterName.Text.Trim();
                vehicleNo = txtAddVehicleNo.Text.Trim();
          
                isActive = chkAddIsActive.Checked;

                customerTransporterVehicleModel.customerCode = customerCode;
                customerTransporterVehicleModel.customerName = customerName;
                customerTransporterVehicleModel.transporterCode = transporterCode;
                customerTransporterVehicleModel.transporterName = transporterName;
                customerTransporterVehicleModel.vehicleNo = vehicleNo;               
                customerTransporterVehicleModel.isActive = isActive;
                customerTransporterVehicleModel.createdOn = DateTime.Now;
                customerTransporterVehicleModel.createdBy = Globals.currentUserName;


                if (customerCode.Length == 0)
                {
                    errorProvider.SetError(cbxAddCustomerCode, "Please select Customer Code");

                    isValid = false;
                }

                if (transporterCode.Length == 0)
                {
                    errorProvider.SetError(cbxAddTransporterCode, "Please input Transporter Code");

                    isValid = false;
                }


                if (vehicleNo.Length == 0)
                {

                    errorProvider.SetError(txtAddVehicleNo, "Please input Vehicle No");

                    isValid = false;

                }
                else
                {
                    if (customerTransporterVehicleService.CheckIsExisted(Globals.conn, customerTransporterVehicleModel) == true)
                    {
                        errorProvider.SetError(txtAddVehicleNo, "Vehicle No is duplicated");

                        isValid = false;
                    }

                }




                if (isValid == true)
                {
                

                    isSucceeded = customerTransporterVehicleService.Add(Globals.conn, customerTransporterVehicleModel);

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



        private void btnEditSave_Click(object sender, EventArgs e)
        {

            string customerCode = "";
            string customerName = "";
            string transporterCode = "";
            string transporterName = "";
            string vehicleNo = "";
       
            bool isActive = false;

            bool isValid = true;
            bool isSucceeded = false;

            CustomerTransporterVehicleModel customerTransporterVehicleModel = new CustomerTransporterVehicleModel();

            try
            {
                customerCode = txtEditCustomerCode.Text.Trim();
                customerName = txtEditCustomerName.Text.Trim();

                transporterCode = txtEditTransporterCode.Text.Trim();
                transporterName = txtEditTransporterName.Text.Trim();

                vehicleNo = txtEditVehicleNo.Text.Trim();
              
                isActive = chkEditIsActive.Checked;

                customerTransporterVehicleModel.customerCode = customerCode;
                customerTransporterVehicleModel.customerName = customerName;
                customerTransporterVehicleModel.transporterCode = transporterCode;
                customerTransporterVehicleModel.transporterName = transporterName;
                customerTransporterVehicleModel.vehicleNo = vehicleNo;
                customerTransporterVehicleModel.isActive = isActive;




                if (isValid == true)
                {

                  
                    isSucceeded = customerTransporterVehicleService.Edit(Globals.conn, customerTransporterVehicleModel);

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
            string vehicleNo = "";



            bool isSucceeded = false;

            UserModel customerTransporterVehicleModel = new UserModel();

            try
            {

                customerCode = txtDeleteCustomerCode.Text.Trim();
                customerName = txtDeleteCustomerName.Text.Trim();
                transporterCode = txtDeleteTransporterCode.Text.Trim();
                transporterName = txtDeleteVehicleNo.Text.Trim();
                vehicleNo = txtDeleteVehicleNo.Text.Trim();


                if (MessageBox.Show($"Delete Vehicle No : {vehicleNo}", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {

                    isSucceeded = customerTransporterVehicleService.Delete(Globals.conn, customerCode, transporterCode, vehicleNo);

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
                " OR VehicleNo LIKE '%{0}%'", txtKeyword.Text);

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


            FilterTransporter(customerCode, cbxAddTransporterCode);

        }


        private void FilterTransporter(string customerCode, MTGCComboBox cbx)
        {

            cbx.Text = "";
            txtAddTransporterName.Text = "";

            cbx.Enabled = false;
            cbx.Items.Clear();

            if (customerCode.Length > 0)
            {
                dtCustomerTransporter = customerTransporterVehicleService.ListCustomerTransporter(Globals.conn, customerCode);
                DataView dvCustomerTransporter = dtCustomerTransporter.DefaultView;

                if (dvCustomerTransporter.Count > 0)
                {
                    cbx.Enabled = true;
                    cbx.LoadingType = MTGCComboBox.CaricamentoCombo.DataTable;
                    cbx.SourceDataString = new string[2] { "TransporterCode", "TransporterName" };
                    cbx.SourceDataTable = dvCustomerTransporter.ToTable();
                    cbx.ColumnNum = 2;
                    cbx.ColumnWidth = "200; 500";
                    cbx.SelectedIndex = 0;
                    cbx.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
                    cbx.DropDownBackColor = Color.FromArgb(192, 255, 192);
                    cbx.GridLineHorizontal = false;
                    cbx.GridLineVertical = true;
                    cbx.Focus();

                }

            }

        }

        private void cbxAddTransporterCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(cbxAddTransporterCode, "");
        }

        private void cbxAddTransporterCode_SelectedValueChanged(object sender, EventArgs e)
        {
            MTGCComboBox cbx = (MTGCComboBox)sender;

            String transporterCode = "";
            String transporterName = "";

            MTGCComboBoxItem itm;
            itm = (MTGCComboBoxItem)cbx.SelectedItem;

            DataView dv = dtCustomerTransporter.DefaultView;


            if (itm != null)
            {
                transporterCode = itm.Col1.ToString();
                transporterName = itm.Col2.ToString();

                dv.RowFilter = "TransporterCode='" + transporterCode + "'";

                foreach (DataRowView rowView in dv)
                {

                    transporterName = rowView["TransporterName"].ToString();

                }

            }

            txtAddTransporterName.Text = transporterName;

        }

        private void txtAddVehicleNo_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtAddVehicleNo, "");
        }

     

        private void txtEditVehicleNo_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtEditVehicleNo, "");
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
