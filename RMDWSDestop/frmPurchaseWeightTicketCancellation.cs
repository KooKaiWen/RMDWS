using RMDWSDesktop.Models;
using RMDWSDesktop.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Net.Configuration;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace RMDWSDesktop
{
    public partial class frmPurchaseWeightTicketCancellation : Form
    {
        private PurchaseWeighingService purchaseWeighingService = new PurchaseWeighingService();
        private DataTable dt;
        private List<WeightTicketModel> weightTicketList;

        public frmPurchaseWeightTicketCancellation()
        {
            InitializeComponent();
        }

        private void frmPurchaseWeightTicketCancellation_Load(object sender, EventArgs e)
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

            CheckAndDisableCancellationButton();

        }

        private void CheckAndDisableCancellationButton()
        {
            foreach (DataGridViewRow row in dgView.Rows)
            {

                if (row.Cells["colStatus"].Value?.ToString().ToUpper() == "CANCELLED")
                {
                    // Replace the button cell with a flat text box cell
                    row.Cells["colCancellation"] = new DataGridViewTextBoxCell
                    {
                        Value = "-"
                    };

                    // Set as read-only to avoid text editing
                    row.Cells["colCancellation"].ReadOnly = true;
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
                pnlCancellation.Visible = false;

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
            pnlCancellation.Visible = false;

            txtCancellationReason.Clear();
            txtCancellationReason.MaxLength = 50;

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

            if (senderGrid.Columns[e.ColumnIndex] is DataGridViewButtonColumn && e.RowIndex >= 0)
            {
                DataGridViewRow row = senderGrid.Rows[e.RowIndex];

                deliveryScheduleMasterID = row.Cells["colDeliveryScheduleMasterID"].Value.ToString();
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

                txtDeliveryScheduleMasterID.Text = deliveryScheduleMasterID;
                txtTicketNo.Text = ticketNo;
                txtTicketDate.Text = ticketDate.ToString("dd/MM/yyyy");
                txtVehicleNo.Text = vehicleNo;
                txtDriverNRIC.Text = driverNRIC;
                txtDriverName.Text = driverName;
                txtTransporterCode.Text = transporterCode;
                txtTransporterName.Text = transporterName;
                txtSupplierCode.Text = supplierCode;
                txtSupplierName.Text = supplierName;
                txtMaterialCode.Text = materialCode;
                txtMaterialName.Text = materialName;
                txtDestinationCode.Text = destinationCode;
                txtDestinationName.Text = destinationName;
                txtPurchaseOrderNo.Text = purchaseOrderNo;
                txtDeliveryOrderNo.Text = deliveryOrderNo;
                txtRemarks.Text = remarks;

                txtInWeight.Text = inWeight.ToString();
                txtInTime.Text = inTime;

                txtOutWeight.Text = outWeight.ToString();
                txtOutTime.Text = outTime;

                txtNetWeight.Text = netWeight.ToString();

                txtCancellationReason.Clear();

                pnlList.Visible = false;
                pnlCancellation.Visible = true;
            }
        }

        private void pnlCancellation_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gbx02_Enter(object sender, EventArgs e)
        {

        }

        private void btnCancelConfirm_Click(object sender, EventArgs e)
        {
            string deliveryScheduleMasterID = "";
            string ticketNo = "";
            string cancellationReason = "";

            bool isValid = true;
            bool isSucceeded = false;

            string status = "";

            UserModel customerModel = new UserModel();

            try
            {
                status = txtStatus.Text;

                deliveryScheduleMasterID = txtDeliveryScheduleMasterID.Text;
                ticketNo = txtTicketNo.Text;
                cancellationReason = txtCancellationReason.Text;

                if (cancellationReason.Length == 0)
                {

                    errorProvider.SetError(txtCancellationReason, "Please input Cancellation Reason");

                    isValid = false;

                }

                if (isValid == true)
                {
                    if (MessageBox.Show($"Cancel Ticket No : {ticketNo}", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        isSucceeded = purchaseWeighingService.CancelTicket(Globals.conn, deliveryScheduleMasterID , ticketNo, cancellationReason);

                        if (isSucceeded == true)
                        {
                            dt = new DataTable();

                            String yearMonth = "";

                            yearMonth = cbxYear.Text + cbxMonth.Text;

                            //dt = purchaseWeighingService.GetTicket(Globals.conn, yearMonth);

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

                            pnlList.Visible = true;
                            pnlCancellation.Visible = false;

                            CheckAndDisableCancellationButton();
                        }
                    }
                }

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

        }

        private void txtCancellationReason_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtCancellationReason, "");
        }

        private void txtSupplierName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
