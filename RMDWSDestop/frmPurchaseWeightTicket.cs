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

namespace RMDWSDesktop
{
    public partial class frmPurchaseWeightTicket : Form
    {
        private PurchaseWeighingService purchaseWeighingService = new PurchaseWeighingService();
        private DataTable dt;
        private List<WeightTicketModel> weightTicketList;

        public frmPurchaseWeightTicket()
        {
            InitializeComponent();
        }

        private void frmPurchaseWeightTicket_Load(object sender, EventArgs e)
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
            btnPrint.Enabled = false;
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            string status = "";
            String yearMonth = "";

            status = cbxStatus.Text;
            yearMonth = cbxYear.Text + cbxMonth.Text;

            dt = new DataTable();
            dt = purchaseWeighingService.GetTicketByStatus(Globals.conn, yearMonth, status);

            DataView dv = dt.DefaultView;

            txtKeyword.Clear();

            if (dv.Count > 0)
            {
                lblRowCount.Text = $"Row Count : {dv.Count}";
                btnPrint.Enabled = true;
            }
            else
            {
                lblRowCount.Text = $"Row Count : -";
                btnPrint.Enabled = false;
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

            CheckAndDisableReprintButton();

         


        }

        private void CheckAndDisableReprintButton()
        {
            foreach (DataGridViewRow row in dgView.Rows)
            {


                if (row.Cells["colStatus"].Value?.ToString().ToUpper() != "COMPLETED")
                {
                    // Replace the button cell with a flat text box cell
                    row.Cells["colReprint"] = new DataGridViewTextBoxCell
                    {
                        Value = "-"
                    };

                    // Set as read-only to avoid text editing
                    row.Cells["colReprint"].ReadOnly = true;
                }
                //else
                //{
                //    if (row.Cells["colDeliveryOrderNo"].Value?.ToString().ToUpper() == "")
                //    {
                //        // Replace the button cell with a flat text box cell
                //        row.Cells["colReprint"] = new DataGridViewTextBoxCell
                //        {
                //            Value = "-"
                //        };

                //        // Set as read-only to avoid text editing
                //        row.Cells["colReprint"].ReadOnly = true;

                //    }
                //}

            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {

            ResetDisplay();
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
            btnPrint.Enabled = false;
            btnClose.Enabled = true;

            txtKeyword.Enabled = false;
            txtKeyword.Clear();
            lblRowCount.Text = "Row Count : -";

            if (dt != null)
            {
                dt.Rows.Clear();

            }





            //dgView.DataSource = null;

            //dgView.Rows.Clear();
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
            string outWeighedBy;

            if (senderGrid.Columns[e.ColumnIndex] is DataGridViewButtonColumn && e.RowIndex >= 0)
            {
                DataGridViewRow row = senderGrid.Rows[e.RowIndex];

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
                outWeighedBy= row.Cells["colOUTWeighedBy"].Value.ToString();

                netWeight = Convert.ToInt32(row.Cells["colNETWeight"].Value);

                if (deliveryOrderNo != "")
                {

                    WeightTicketModel weightTicketModel = new WeightTicketModel();

                    weightTicketModel.ticketNo = ticketNo;
                    weightTicketModel.ticketDate = ticketDate;

                    weightTicketModel.vehicleNo = vehicleNo;
                    weightTicketModel.supplierCustomerCode = supplierCode;
                    weightTicketModel.supplierCustomerName = supplierName;
                    weightTicketModel.transporterCode = transporterCode;
                    weightTicketModel.transporterName = transporterName;
                    weightTicketModel.driverNRIC = driverNRIC;
                    weightTicketModel.driverName = driverName;
                    weightTicketModel.purchaseOrderNo = purchaseOrderNo;
                    weightTicketModel.deliveryOrderNo = deliveryOrderNo;
                    weightTicketModel.materialCode = materialCode;
                    weightTicketModel.materialName = materialName;
                    weightTicketModel.destinationCode = destinationCode;
                    weightTicketModel.destinationName = destinationName;
                    weightTicketModel.inWeight = inWeight;
                    weightTicketModel.inTime = inTime;
                    weightTicketModel.outWeight = outWeight;
                    weightTicketModel.outTime = outTime;
                    weightTicketModel.netWeight = netWeight;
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
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {

            // For Crystal Report
            List<WeightTicketModel> weightTicketList;

            string[] param;

            string selectedYear = "";
            string selectedMonth = "";
            string selectedStatus = "";

            string ticketNo = "";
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

            string status = "";
            bool isCancelled = false;
            string cancellationReason = "";

            selectedYear = cbxYear.Text;
            selectedMonth = cbxMonth.Text;
            selectedStatus = cbxStatus.Text;

            param = new string[4];
            param[0] = "P"; // Purchase
            param[1] = selectedYear;
            param[2] = selectedMonth;
            param[3] = selectedStatus;

            weightTicketList = new List<WeightTicketModel>();

            if (dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {

                    ticketNo = "";
                    ticketDate = DateTime.Now;

                    vehicleNo = "";
                    driverNRIC = "";
                    driverName = "";

                    transporterCode = "";
                    transporterName = "";

                    supplierCode = "";
                    supplierName = "";

                    purchaseOrderNo = "";
                    deliveryOrderNo = "";

                    materialCode = "";
                    materialName = "";

                    destinationCode = "";
                    destinationName = "";

                    remarks = "";

                    inWeight = 0;
                    inTime = "";
                    outWeight = 0;
                    outTime = "";
                    netWeight = 0;

                    status = "";
                    isCancelled = false;
                    cancellationReason = "";

                    if (!row.IsNull("Status"))
                    {
                        status = (row["Status"].ToString());
                    }

                    if (!row.IsNull("TicketNo"))
                    {
                        ticketNo = (row["TicketNo"].ToString());
                    }

                    if (!row.IsNull("TicketDate"))
                    {
                        ticketDate = Convert.ToDateTime(row["TicketDate"]);
                    }

                    if (!row.IsNull("VehicleNo"))
                    {
                        vehicleNo = (row["VehicleNo"].ToString());
                    }

                    if (!row.IsNull("DriverNRIC"))
                    {
                        driverNRIC = (row["DriverNRIC"].ToString());
                    }

                    if (!row.IsNull("DriverName"))
                    {
                        driverName = (row["DriverName"].ToString());
                    }

                    if (!row.IsNull("TransporterCode"))
                    {
                        transporterCode = (row["TransporterCode"].ToString());
                    }

                    if (!row.IsNull("TransporterName"))
                    {
                        transporterName = (row["TransporterName"].ToString());
                    }

                    if (!row.IsNull("SupplierCode"))
                    {
                        supplierCode = (row["SupplierCode"].ToString());
                    }

                    if (!row.IsNull("SupplierName"))
                    {
                        supplierName = (row["SupplierName"].ToString());
                    }

                    if (!row.IsNull("Remarks"))
                    {
                        remarks = (row["Remarks"].ToString());
                    }

                    if (!row.IsNull("PurchaseOrderNo"))
                    {
                        purchaseOrderNo = (row["PurchaseOrderNo"].ToString());
                    }

                    if (!row.IsNull("DeliveryOrderNo"))
                    {
                        deliveryOrderNo = (row["DeliveryOrderNo"].ToString());
                    }

                    if (!row.IsNull("MaterialCode"))
                    {
                        materialCode = (row["MaterialCode"].ToString());
                    }

                    if (!row.IsNull("MaterialName"))
                    {
                        materialName = (row["MaterialName"].ToString());
                    }

                    if (!row.IsNull("DestinationCode"))
                    {
                        destinationCode = (row["DestinationCode"].ToString());
                    }

                    if (!row.IsNull("DestinationName"))
                    {
                        destinationName = (row["DestinationName"].ToString());
                    }

                    if (!row.IsNull("InWeight"))
                    {
                        inWeight = Convert.ToInt32(row["InWeight"]);
                    }

                    if (!row.IsNull("InTime"))
                    {
                        inTime = Convert.ToDateTime(row["InTime"]).ToString("HH:mm");
                    }

                    if (!row.IsNull("OutWeight"))
                    {
                        outWeight = Convert.ToInt32(row["OutWeight"]);
                    }

                    if (!row.IsNull("OutTime"))
                    {
                        outTime = Convert.ToDateTime(row["OutTime"]).ToString("HH:mm");
                    }

                    if (!row.IsNull("NetWeight"))
                    {
                        netWeight = Convert.ToInt32(row["NetWeight"]);
                    }

                    if (!row.IsNull("IsCancelled"))
                    {
                        isCancelled = Convert.ToBoolean(row["IsCancelled"]);
                    }

                    if (!row.IsNull("CancellationReason"))
                    {
                        cancellationReason = (row["CancellationReason"].ToString());
                    }


                    WeightTicketModel weightTicketModel = new WeightTicketModel();

                    weightTicketModel.status = status;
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

                    weightTicketModel.inWeight = inWeight;
                    weightTicketModel.inTime = inTime;

                    weightTicketModel.outWeight = outWeight;
                    weightTicketModel.outTime = outTime;

                    weightTicketModel.netWeight = netWeight;

                    weightTicketModel.isCancelled = false;
                    weightTicketModel.cancellationReason = "";

                    // 1st Copy
                    weightTicketList.Add(weightTicketModel);
                }
            }

            frmCrystalReportViewer frmCrystalReportViewer = new frmCrystalReportViewer("PWTL", weightTicketList, param);

            frmCrystalReportViewer.ShowDialog();
        }

        private void lblFunction_Click(object sender, EventArgs e)
        {

        }
    }
}
