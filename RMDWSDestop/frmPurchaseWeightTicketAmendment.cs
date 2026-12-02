using RMDWSDesktop.Models;
using RMDWSDesktop.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO.Ports;
using System.Linq;
using System.Net.Configuration;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace RMDWSDesktop
{
    public partial class frmPurchaseWeightTicketAmendment : Form
    {
        private PurchaseWeighingService purchaseWeighingService = new PurchaseWeighingService();
        private DataTable dt;
        private List<WeightTicketModel> weightTicketList;

        private DataTable dtSupplierTransporterDriver;
        private DataView dvSupplierTransporterDriver;

        private DataTable dtDestination;
        private DataView dvDestination;

        private SupplierTransporterDriverService supplierTransporterDriverService = new SupplierTransporterDriverService();
        private DestinationService destinationService = new DestinationService();

        public frmPurchaseWeightTicketAmendment()
        {
            InitializeComponent();
        }

        private void frmPurchaseWeightTicketAmendment_Load(object sender, EventArgs e)
        {
            Init();
        }

        private void Init()
        {

            ResetDisplay();

            int startYear;
            int currentYear;
            int currentMonth;

            cbxYear.Items.Clear();

            startYear = 2000;
            currentYear = DateTime.Now.Year;
            currentMonth = DateTime.Now.Month;

            cbxYear.Items.Add(startYear.ToString("D4"));

            for (int year = startYear; year < currentYear; year++)
            {
                cbxYear.Items.Add((year + 1).ToString("D4"));
            }

            cbxYear.SelectedIndex = cbxYear.FindString(currentYear.ToString());
            cbxMonth.SelectedIndex = cbxMonth.FindString(currentMonth.ToString("D2"));
            cbxStatus.SelectedIndex = 0;

            btnNext.Enabled = false;

        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            String yearMonth = "";
            string status = "";
      
            yearMonth = cbxYear.Text + cbxMonth.Text;
            status = cbxStatus.Text;

            dt = new DataTable();
            dt = purchaseWeighingService.GetTicketByStatus(Globals.conn, yearMonth, status);

            DataView dv = dt.DefaultView;

            txtKeyword.Clear();

            if (dv.Count > 0)
            {
                lblRowCount.Text = $"Row Count : {dv.Count}";
            }
            else
            {
                lblRowCount.Text = $"Row Count : -";
            }

            dgView.DataSource = dv;

            btnSelect.Enabled = false;
            btnNext.Enabled = true;
            btnClose.Enabled = false;

            cbxYear.Visible = false;
            txtYear.Visible = true;
            txtYear.Text = cbxYear.Text;

            cbxMonth.Visible = false;
            txtMonth.Visible = true;
            txtMonth.Text = cbxMonth.Text;

            cbxStatus.Visible = false;
            txtStatus.Visible = true;
            txtStatus.Text = cbxStatus.Text;

            txtKeyword.Enabled = true;

            CheckAndDisableAmendmentButton();

        }

        private void CheckAndDisableAmendmentButton()
        {
            foreach (DataGridViewRow row in dgView.Rows)
            {

                if (row.Cells["colStatus"].Value?.ToString().ToUpper() == "CANCELLED")
                {
                    // Replace the button cell with a flat text box cell
                    row.Cells["colAmendment"] = new DataGridViewTextBoxCell
                    {
                        Value = "-"
                    };

                    // Set as read-only to avoid text editing
                    row.Cells["colAmendment"].ReadOnly = true;
                }

            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (pnlList.Visible == true)
            {
                ResetDisplay();
            }
            else
            {
                pnlList.Visible = true;
                pnlAmendment.Visible = false;
            }
        }

        private void ResetDisplay()
        {

            cbxYear.Visible = true;
            txtYear.Visible = false;
            txtYear.Text = "";

            cbxMonth.Visible = true;
            txtMonth.Visible = false;
            txtMonth.Text = "";

            cbxStatus.Visible = true;
            txtStatus.Visible = false;
            txtStatus.Text = "";

            btnSelect.Enabled = true;
            btnNext.Enabled = false;
            btnClose.Enabled = true;

            txtKeyword.Enabled = false;
            txtKeyword.Clear();
            lblRowCount.Text = "Row Count : -";

            if (dt != null)
            {
                dt.Rows.Clear();
            }

            pnlList.Visible = true;
            pnlAmendment.Visible = false;

            btnPrint.Enabled = false;

        }

        private void txtKeyword_TextChanged(object sender, EventArgs e)
        {
            DataView dv = dt.DefaultView;
            dv.RowFilter = string.Format("TicketNo LIKE '%{0}%'" +
                 " OR SupplierCode LIKE '%{0}%'" +
                 " OR SupplierName LIKE '%{0}%'" +
                 " OR TransporterCode LIKE '%{0}%'" +
                 " OR TransporterName LIKE '%{0}%'" +
                 " OR DriverNRIC LIKE '%{0}%'" +
                 " OR DriverName LIKE '%{0}%'" +
                 " OR PurchaseOrderNo LIKE '%{0}%'" +
                 " OR DeliveryOrderNo LIKE '%{0}%'" +
                 " OR MaterialCode LIKE '%{0}%'" +
                 " OR MaterialName LIKE '%{0}%'" +
                 " OR DestinationCode LIKE '%{0}%'" +
                 " OR DestinationName LIKE '%{0}%'", txtKeyword.Text);

            if (dv.Count > 0)
            {
                lblRowCount.Text = $"Row Count : {dv.Count}";

            }
            else
            {
                lblRowCount.Text = "Row Count : -";

            }
        }

        private void dgView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var senderGrid = (DataGridView)sender;

            weightTicketList = new List<WeightTicketModel>();

            string deliveryScheduleMasterID;
            string deliveryScheduleDetailID;
            string ticketNo;
            DateTime ticketDate;
            string supplierCode;
            string supplierName;
            string transporterCode;
            string transporterName;
            string vehicleNo;
            string driverNRIC;
            string driverName;
            string materialCode;
            string materialName;
            string destinationCode;
            string destinationName;
            string purchaseOrderNo;
            string deliveryOrderNo;
            string remarks;
            int inWeight;
            string inTime;
            int outWeight;
            string outTime;           
            int netWeight;
            string outWeighedBy = "";

            int idx;

            if (senderGrid.Columns[e.ColumnIndex] is DataGridViewButtonColumn && e.RowIndex >= 0)
            {

                // Set Screen
                cbxDriverNRIC.Visible = true;
                txtDriverNRIC.Clear();
                txtDriverNRIC.Visible = false;

                txtRemarks.Clear();
                txtRemarks.ReadOnly = false;
                txtRemarks.BackColor = Color.White;

                txtDeliveryOrderNo.Clear();
                txtDeliveryOrderNo.ReadOnly = false;
                txtDeliveryOrderNo.BackColor = Color.White;

                cbxDestinationCode.Visible = true;
                txtDestinationCode.Clear();
                txtDestinationCode.Visible = false;

                //errorProvider.SetError(cbxDriverNRIC, "");
                //errorProvider.SetError(txtDeliveryOrderNo, "");
                //errorProvider.SetError(cbxDestinationCode, "");

                DataGridViewRow row = senderGrid.Rows[e.RowIndex];

                deliveryScheduleMasterID = row.Cells["colDeliveryScheduleMasterID"].Value.ToString();
                deliveryScheduleDetailID = row.Cells["colDeliveryScheduleDetailID"].Value.ToString();


                ticketNo = row.Cells["colTicketNo"].Value.ToString();
                ticketDate = Convert.ToDateTime(row.Cells["colTicketDate"].Value);

                vehicleNo = row.Cells["colVehicleNo"].Value.ToString();

                supplierCode = row.Cells["colSupplierCode"].Value.ToString();
                supplierName = row.Cells["colSupplierName"].Value.ToString();

                transporterCode = row.Cells["colTransporterCode"].Value.ToString();
                transporterName = row.Cells["colTransporterName"].Value.ToString();

                driverNRIC = row.Cells["colDriverNRIC"].Value.ToString();
                driverName = row.Cells["colDriverName"].Value.ToString();

                purchaseOrderNo = row.Cells["colPurchaseOrderNo"].Value.ToString();
                deliveryOrderNo = row.Cells["colDeliveryOrderNo"].Value.ToString();

                materialCode = row.Cells["colMaterialCode"].Value.ToString();
                materialName = row.Cells["colMaterialName"].Value.ToString();

                destinationCode = row.Cells["colDestinationCode"].Value.ToString();
                destinationName = row.Cells["colDestinationName"].Value.ToString();

                remarks = row.Cells["colRemarks"].Value.ToString();

                inWeight = Convert.ToInt32(row.Cells["colINWeight"].Value);
                inTime = Convert.ToDateTime(row.Cells["colINTime"].Value).ToString("HH:mm");

                outWeight = Convert.ToInt32(row.Cells["colOUTWeight"].Value);
                outTime = Convert.ToDateTime(row.Cells["colOUTTime"].Value).ToString("HH:mm");
                netWeight = Convert.ToInt32(row.Cells["colNETWeight"].Value);
                
                outWeighedBy = row.Cells["colOUTWeighedBy"].Value.ToString();

                txtDeliveryScheduleMasterID.Text = deliveryScheduleMasterID;
                txtDeliveryScheduleDetailID.Text = deliveryScheduleDetailID;

                txtTicketNo.Text = ticketNo;
                txtTicketDate.Text = ticketDate.ToString("dd/MM/yyyy");
                txtVehicleNo.Text = vehicleNo;
                //txtDriverNRIC.Text = driverNRIC;
                //txtDriverName.Text = driverName;

                txtDriverName.Clear();
                FilterDriverNRIC(supplierCode, transporterCode, cbxDriverNRIC);

                idx = cbxDriverNRIC.FindString(driverNRIC);
                cbxDriverNRIC.SelectedIndex = idx;
                            
                txtTransporterCode.Text = transporterCode;
                txtTransporterName.Text = transporterName;
                txtSupplierCode.Text = supplierCode;
                txtSupplierName.Text = supplierName;
                txtMaterialCode.Text = materialCode;
                txtMaterialName.Text = materialName;


                dtDestination = destinationService.ListAll(Globals.conn);
                DataView dvDestination = dtDestination.DefaultView;

                dvDestination.RowFilter = "IsActive=1";

                cbxDestinationCode.Enabled = false;
                cbxDestinationCode.Items.Clear();

                if (dvDestination.Count > 0)
                {                 

                    cbxDestinationCode.Enabled = true;
                    cbxDestinationCode.LoadingType = MTGCComboBox.CaricamentoCombo.DataTable;
                    cbxDestinationCode.SourceDataString = new string[2] { "DestinationCode", "DestinationName" };
                    cbxDestinationCode.SourceDataTable = dvDestination.ToTable();
                    cbxDestinationCode.ColumnNum = 2;
                    cbxDestinationCode.ColumnWidth = "200; 500";
                    cbxDestinationCode.SelectedIndex = 0;
                    cbxDestinationCode.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
                    cbxDestinationCode.DropDownBackColor = Color.FromArgb(192, 255, 192);
                    cbxDestinationCode.GridLineHorizontal = false;
                    cbxDestinationCode.GridLineVertical = true;
                    //cbxDestinationCode.Focus();

                }

                txtDestinationName.Clear();

                idx = cbxDestinationCode.FindString(destinationCode);
                cbxDestinationCode.SelectedIndex = idx;

                //txtDestinationCode.Text = destinationCode;
                //txtDestinationName.Text = destinationName;

                txtPurchaseOrderNo.Text = purchaseOrderNo;
                txtDeliveryOrderNo.Text = deliveryOrderNo;
                txtRemarks.Text = remarks;

                txtInWeight.Text = inWeight.ToString();
                txtInTime.Text = inTime;

                txtOutWeight.Text = outWeight.ToString();
                txtOutTime.Text = outTime;

                txtNetWeight.Text = netWeight.ToString();

                txtOutWeighedBy.Text = outWeighedBy.ToString();

                btnSave.Enabled = true;
                btnPrint.Enabled = false;

                pnlList.Visible = false;
                pnlAmendment.Visible = true;
            }
        }

        private void pnlAmendment_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gbx02_Enter(object sender, EventArgs e)
        {

        }

       

        private void txtSupplierName_TextChanged(object sender, EventArgs e)
        {

        }

        private void FilterDriverNRIC(String supplierCode, String transporterCode, MTGCComboBox cbx)
        {
            cbx.Text = "";

            cbx.Enabled = false;
            cbx.Items.Clear();

            if (supplierCode.Length > 0)
            {
                dtSupplierTransporterDriver = supplierTransporterDriverService.ListSupplierTransporterDriver(Globals.conn, supplierCode, transporterCode);
                DataView dvSupplierTransporterDriver = dtSupplierTransporterDriver.DefaultView;

                dvSupplierTransporterDriver.RowFilter = "IsActive=1";

              

                if (dvSupplierTransporterDriver.Count > 0)
                {
                    cbx.Enabled = true;
                    cbx.LoadingType = MTGCComboBox.CaricamentoCombo.DataTable;
                    cbx.SourceDataString = new string[2] { "DriverNRIC", "DriverName" };
                    cbx.SourceDataTable = dvSupplierTransporterDriver.ToTable();
                    cbx.ColumnNum = 2;
                    cbx.ColumnWidth = "200; 500";
                    cbx.SelectedIndex = 0;
                    cbx.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
                    cbx.DropDownBackColor = Color.FromArgb(192, 255, 192);
                    cbx.GridLineHorizontal = false;
                    cbx.GridLineVertical = true;
                    //cbx.Focus();

                }

            }

        }

        private void cbxDriverNRIC_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbxDriverNRIC_SelectedValueChanged(object sender, EventArgs e)
        {

            errorProvider.SetError(cbxDriverNRIC, "");

            MTGCComboBox cbx = (MTGCComboBox)sender;

            string driverNRIC = "";
            string driverName = "";
         

            MTGCComboBoxItem itm;
            itm = (MTGCComboBoxItem)cbx.SelectedItem;

            DataView dv = dtSupplierTransporterDriver.DefaultView;

            if (itm != null)
            {
                driverNRIC = itm.Col1.ToString();
                driverName = itm.Col2.ToString();

                dv.RowFilter = $"DriverNRIC='{driverNRIC}'";

                foreach (DataRowView rowView in dv)
                {
                    driverName = rowView["DriverName"].ToString();
        
                }

            }

            txtDriverName.Text = driverName;
         
        }

        private void cbxDestinationCode_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbxDestinationCode_SelectedValueChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(cbxDestinationCode, "");

            MTGCComboBox cbx = (MTGCComboBox)sender;

            string destinationCode = "";
            string destinationName = "";


            MTGCComboBoxItem itm;
            itm = (MTGCComboBoxItem)cbx.SelectedItem;

            DataView dv = dtDestination.DefaultView;

            if (itm != null)
            {
                destinationCode = itm.Col1.ToString();
                destinationName = itm.Col2.ToString();

                dv.RowFilter = $"DestinationCode='{destinationCode}'";

                foreach (DataRowView rowView in dv)
                {
                    destinationName = rowView["DestinationName"].ToString();

                }

            }

            txtDestinationName.Text = destinationName;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {

            // For Crystal Report
            List<WeightTicketModel> weightTicketList;

            string ticketNo = "";
            string dateFormat = "dd/MM/yyyy";
            DateTime ticketDate;

            string vehicleNo = "";

            string driverNRIC = "";
            string driverName = "";

            string transporterCode = "";
            string transporterName = "";

            string supplierCode = "";
            string supplierName = "";

            string purchaseOrderNo = "";
            string deliveryOrderNo = "";

            string materialCode = "";
            string materialName = "";

            string destinationCode = "";
            string destinationName = "";

            string remarks = "";

            int inWeight = 0;
            string inTime = "";
            int outWeight = 0;
            string outTime = "";
            int netWeight = 0;
            string outWeighedBy = "";

            ticketNo = txtTicketNo.Text.Trim();
            DateTime.TryParseExact(txtTicketDate.Text.Trim(), dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out ticketDate);

            vehicleNo = txtVehicleNo.Text.Trim();
            driverNRIC = txtDriverNRIC.Text.Trim();
            driverName = txtDriverName.Text.Trim();

            transporterCode = txtTransporterCode.Text.Trim();
            transporterName = txtTransporterName.Text.Trim();
            supplierCode = txtSupplierCode.Text.Trim();
            supplierName = txtSupplierName.Text.Trim();

            remarks = txtRemarks.Text.Trim();

            // Weight IN
            purchaseOrderNo = txtPurchaseOrderNo.Text.Trim();
            deliveryOrderNo = txtDeliveryOrderNo.Text.Trim();

            materialCode = txtMaterialCode.Text.Trim();
            materialName = txtMaterialName.Text.Trim();

            destinationCode = cbxDestinationCode.Text.Trim();
            destinationName = txtDestinationName.Text.Trim();

            inWeight = Convert.ToInt32(txtInWeight.Text.Trim());
            inTime = txtInTime.Text.Trim();

            outWeight = Convert.ToInt32(txtOutWeight.Text.Trim());
            outTime = txtOutTime.Text.Trim();

            netWeight = Convert.ToInt32(txtNetWeight.Text.Trim());
            outWeighedBy = txtOutWeighedBy.Text.Trim();

            if (deliveryOrderNo != "")
            {
                weightTicketList = new List<WeightTicketModel>();

                WeightTicketModel weightTicketModel = new WeightTicketModel();

                weightTicketModel.ticketNo = ticketNo;
                weightTicketModel.ticketDate = ticketDate;
                weightTicketModel.vehicleNo = vehicleNo;
                weightTicketModel.driverNRIC = driverNRIC;
                weightTicketModel.driverName = driverName;
                weightTicketModel.transporterCode = transporterCode;
                weightTicketModel.transporterName = transporterName;
                weightTicketModel.supplierCustomerCode = supplierCode;
                weightTicketModel.supplierCustomerName = supplierName;
                weightTicketModel.remarks = remarks;
                weightTicketModel.purchaseOrderNo = purchaseOrderNo;
                weightTicketModel.deliveryOrderNo = deliveryOrderNo;
                weightTicketModel.destinationName = destinationName;
                weightTicketModel.materialCode = materialCode;
                weightTicketModel.materialName = materialName;
                weightTicketModel.destinationCode = destinationCode;
                weightTicketModel.destinationName = destinationName;

                weightTicketModel.inWeight = Convert.ToInt32(txtInWeight.Text.Trim());
                weightTicketModel.inTime = txtInTime.Text.Trim();

                weightTicketModel.outWeight = Convert.ToInt32(txtOutWeight.Text.Trim());
                weightTicketModel.outTime = txtOutTime.Text.Trim();
                weightTicketModel.netWeight = Convert.ToInt32(txtNetWeight.Text.Trim());
                weightTicketModel.outWeighedBy = outWeighedBy;

                weightTicketModel.isCancelled = false;
                weightTicketModel.cancellationReason = "";

                // 1st Copy
                weightTicketList.Add(weightTicketModel);

                // 2nd Copy
                weightTicketList.Add(weightTicketModel);

                frmCrystalReportViewer frmCrystalReportViewer = new frmCrystalReportViewer("PWT", weightTicketList);

                frmCrystalReportViewer.ShowDialog();
            }
            else
            {
                MessageBox.Show("Ticket can only be printed when Delivery Order No is available", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string ticketNo = "";

            string deliveryScheduleMasterID = "";
            string deliveryScheduleDetailID = "";

            string driverNRIC = "";
            string remarks = "";
            string deliveryOrderNo = "";
            string destinationCode = "";

            bool isValid = true;
            bool isSucceeded = false;
         
         
            try
            {

                ticketNo = txtTicketNo.Text.Trim();

                deliveryScheduleMasterID = txtDeliveryScheduleMasterID.Text.Trim();
                deliveryScheduleDetailID = txtDeliveryScheduleDetailID.Text.Trim();

                driverNRIC = cbxDriverNRIC.Text.Trim();
                remarks = txtRemarks.Text.Trim();

                deliveryOrderNo=txtDeliveryOrderNo.Text.Trim();
                destinationCode = cbxDestinationCode.Text.Trim();

                if (driverNRIC.Length == 0)
                {
                    errorProvider.SetError(cbxDriverNRIC, "Please select Driver NRIC");

                    isValid = false;

                }

                if (deliveryOrderNo.Length == 0)
                {
                    errorProvider.SetError(txtDeliveryOrderNo, "Please input Delivery Order No");

                    isValid = false;

                }

                if (destinationCode.Length == 0)
                {
                    errorProvider.SetError(cbxDestinationCode, "Please select Destination Code");

                    isValid = false;

                }

                if (isValid == true)
                {
                    if (MessageBox.Show($"Amend Ticket No : {ticketNo}", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        isSucceeded = purchaseWeighingService.AmendTicket(Globals.conn, deliveryScheduleMasterID,  driverNRIC, remarks, deliveryScheduleDetailID, deliveryOrderNo, destinationCode);

                        if (isSucceeded == true)
                        {

                            String yearMonth = "";
                            string status = "";

                            yearMonth = cbxYear.Text + cbxMonth.Text;
                            status = cbxStatus.Text;

                            dt = new DataTable();
                            dt = purchaseWeighingService.GetTicketByStatus(Globals.conn, yearMonth, status);

                            DataView dv = dt.DefaultView;

                            txtKeyword.Clear();

                            if (dv.Count > 0)
                            {
                                lblRowCount.Text = $"Row Count : {dv.Count}";
                            }
                            else
                            {
                                lblRowCount.Text = $"Row Count : -";
                            }

                            dgView.DataSource = dv;

                            btnSelect.Enabled = false;
                            btnNext.Enabled = true;
                            btnClose.Enabled = false;

                            cbxYear.Visible = false;
                            txtYear.Visible = true;
                            txtYear.Text = cbxYear.Text;

                            cbxMonth.Visible = false;
                            txtMonth.Visible = true;
                            txtMonth.Text = cbxMonth.Text;

                            cbxStatus.Visible = false;
                            txtStatus.Visible = true;
                            txtStatus.Text = cbxStatus.Text;

                            txtKeyword.Enabled = true;

                            CheckAndDisableAmendmentButton();

                            cbxDriverNRIC.Visible = false;
                            txtDriverNRIC.Visible = true;
                            txtDriverNRIC.Text = driverNRIC;

                            txtRemarks.ReadOnly = true;
                            txtRemarks.BackColor = SystemColors.Info;

                            txtDeliveryOrderNo.ReadOnly = true;
                            txtDeliveryOrderNo.BackColor = SystemColors.Info;

                            cbxDestinationCode.Visible = false;
                            txtDestinationCode.Visible = true;
                            txtDestinationCode.Text = destinationCode;

                            btnPrint.Enabled = true;
                            btnSave.Enabled = false;

                        }
                    }
                }

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }


            btnPrint.Enabled = true;
        }

        private void txtDeliveryOrderNo_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtDeliveryOrderNo, "");
        }

        private void pnlList_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
