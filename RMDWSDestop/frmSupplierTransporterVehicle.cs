using RMDWSDesktop.Models;
using RMDWSDesktop.Services;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace RMDWSDesktop
{
    public partial class frmSupplierTransporterVehicle : Form
    {
        private enum Mode
        {
            List,
            Add,
            Edit,
            Delete
        }

        private SupplierTransporterVehicleService supplierTransporterVehicleService = new SupplierTransporterVehicleService();

        private DataTable dt = new DataTable();

        private DataTable dtSupplier = new DataTable();
        private DataTable dtSupplierTransporter = new DataTable();

        public frmSupplierTransporterVehicle()
        {
            InitializeComponent();

            cbxAddSupplierCode.SelectedValueChanged += cbxAddSupplierCode_SelectedValueChanged;
            cbxAddTransporterCode.SelectedValueChanged += cbxAddTransporterCode_SelectedValueChanged;

            dtSupplier.PrimaryKey = new DataColumn[] { dtSupplier.Columns["SupplierCode"] };
            dtSupplierTransporter.PrimaryKey = new DataColumn[] { dtSupplierTransporter.Columns["TransporterCode"] };
        }

        private void btnModeList_Click(object sender, EventArgs e)
        {
            ControlButton(0);
        }

        private void ControlButton(Mode mode)
        {
            string supplierCode = "";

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

                        lblFunction.Text = "LIST SUPPLIER TRANSPORTER DRIVER";

                        dt = supplierTransporterVehicleService.ListAll(Globals.conn);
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

                        lblFunction.Text = "ADD SUPPLIER TRANSPORTER DRIVER";

                        supplierCode = cbxAddSupplierCode.Text;

                        txtAddVehicleNo.Clear();
                        chkAddIsActive.Checked = true;

                        txtAddVehicleNo.MaxLength = 20;

                        dtSupplier = supplierTransporterVehicleService.ListSupplier(Globals.conn);
                        DataView dvSupplier = dtSupplier.DefaultView;

                        cbxAddSupplierCode.Enabled = false;
                        cbxAddSupplierCode.Items.Clear();

                        cbxAddTransporterCode.Enabled = false;
                        cbxAddTransporterCode.Items.Clear();

                        if (dvSupplier.Count > 0)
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

                        lblFunction.Text = "EDIT SUPPLIER TRANSPORTER DRIVER";

                        txtEditTransporterCode.Clear();
                        txtEditVehicleNo.Clear();
                        chkEditIsActive.Checked = true;

                        txtEditVehicleNo.MaxLength = 20;

                        if (dgView.CurrentRow != null)
                        {
                            // Access by column index
                            //string valueByIndex = dataGridView1.CurrentRow.Cells[0].Value?.ToString();

                            // Access by column name (recommended for maintainability)

                            txtEditSupplierCode.Text = dgView.CurrentRow.Cells["colSupplierCode"].Value?.ToString();
                            txtEditSupplierName.Text = dgView.CurrentRow.Cells["colSupplierName"].Value?.ToString();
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

                        lblFunction.Text = "DELETE SUPPLIER TRANSPORTER DRIVER";

                        if (dgView.CurrentRow != null)
                        {
                            txtDeleteSupplierCode.Text = dgView.CurrentRow.Cells["colSupplierCode"].Value?.ToString();
                            txtDeleteSupplierName.Text = dgView.CurrentRow.Cells["colSupplierName"].Value?.ToString();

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

        private void frmSupplierTransporterVehicle_Load(object sender, EventArgs e)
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
            string vehicleNo = "";

            bool isActive = false;

            bool isValid = true;
            bool isSucceeded = false;

            SupplierTransporterVehicleModel supplierTransporterVehicleModel = new SupplierTransporterVehicleModel();


            try
            {
                supplierCode = cbxAddSupplierCode.Text.Trim();
                supplierName = txtAddSupplierName.Text.Trim();
                transporterCode = cbxAddTransporterCode.Text.Trim();
                transporterName = txtAddTransporterName.Text.Trim();
                vehicleNo = txtAddVehicleNo.Text.Trim().Replace(" ", "");

                isActive = chkAddIsActive.Checked;


                supplierTransporterVehicleModel.supplierCode = supplierCode;
                supplierTransporterVehicleModel.supplierName = supplierName;
                supplierTransporterVehicleModel.transporterCode = transporterCode;
                supplierTransporterVehicleModel.transporterName = transporterName;
                supplierTransporterVehicleModel.vehicleNo = vehicleNo;

                supplierTransporterVehicleModel.isActive = isActive;
                supplierTransporterVehicleModel.createdOn = DateTime.Now;
                supplierTransporterVehicleModel.createdBy = Globals.currentUserName;



                if (supplierCode.Length == 0)
                {
                    errorProvider.SetError(cbxAddSupplierCode, "Please select Supplier Code");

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
                    if (supplierTransporterVehicleService.CheckIsExisted(Globals.conn, supplierTransporterVehicleModel) == true)
                    {
                        errorProvider.SetError(txtAddVehicleNo, "Vehicle No is duplicated");

                        isValid = false;
                    }

                }

                if (isValid == true)
                {



                    isSucceeded = supplierTransporterVehicleService.Add(Globals.conn, supplierTransporterVehicleModel);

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

            string supplierCode = "";
            string supplierName = "";
            string transporterCode = "";
            string transporterName = "";
            string vehicleNo = "";

            bool isActive = false;

            bool isValid = true;
            bool isSucceeded = false;

            SupplierTransporterVehicleModel supplierTransporterVehicleModel = new SupplierTransporterVehicleModel();

            try
            {
                supplierCode = txtEditSupplierCode.Text.Trim();
                supplierName = txtEditSupplierName.Text.Trim();

                transporterCode = txtEditTransporterCode.Text.Trim();
                transporterName = txtEditTransporterName.Text.Trim();

                vehicleNo = txtEditVehicleNo.Text.Trim();

                isActive = chkEditIsActive.Checked;

                supplierTransporterVehicleModel.supplierCode = supplierCode;
                supplierTransporterVehicleModel.supplierName = supplierName;
                supplierTransporterVehicleModel.transporterCode = transporterCode;
                supplierTransporterVehicleModel.transporterName = transporterName;
                supplierTransporterVehicleModel.vehicleNo = vehicleNo;
                supplierTransporterVehicleModel.isActive = isActive;

                if (isValid == true)
                {

                    isSucceeded = supplierTransporterVehicleService.Edit(Globals.conn, supplierTransporterVehicleModel);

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
            string vehicleNo = "";

            bool isSucceeded = false;

            UserModel supplierTransporterVehicleModel = new UserModel();

            try
            {

                supplierCode = txtDeleteSupplierCode.Text.Trim();
                supplierName = txtDeleteSupplierName.Text.Trim();
                transporterCode = txtDeleteTransporterCode.Text.Trim();
                transporterName = txtDeleteVehicleNo.Text.Trim();
                vehicleNo = txtDeleteVehicleNo.Text.Trim();


                if (MessageBox.Show($"Delete Vehicle No : {vehicleNo}", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {

                    isSucceeded = supplierTransporterVehicleService.Delete(Globals.conn, supplierCode, transporterCode, vehicleNo);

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

            FilterTransporter(supplierCode, cbxAddTransporterCode);
        }

        private void FilterTransporter(string supplierCode, MTGCComboBox cbx)
        {
            cbx.Text = "";
            txtAddTransporterName.Text = "";

            cbx.Enabled = false;
            cbx.Items.Clear();

            if (supplierCode.Length > 0)
            {
                dtSupplierTransporter = supplierTransporterVehicleService.ListSupplierTransporter(Globals.conn, supplierCode);
                DataView dvSupplierTransporter = dtSupplierTransporter.DefaultView;

                if (dvSupplierTransporter.Count > 0)
                {
                    cbx.Enabled = true;
                    cbx.LoadingType = MTGCComboBox.CaricamentoCombo.DataTable;
                    cbx.SourceDataString = new string[2] { "TransporterCode", "TransporterName" };
                    cbx.SourceDataTable = dvSupplierTransporter.ToTable();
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

            DataView dv = dtSupplierTransporter.DefaultView;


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
