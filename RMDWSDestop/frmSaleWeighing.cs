using Microsoft.AspNetCore.SignalR.Client;
using Newtonsoft.Json.Linq;
using RMDWSDesktop.Models;
using RMDWSDesktop.Services;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RMDWSLib;

namespace RMDWSDesktop
{
    public partial class frmSaleWeighing : Form
    {
        private string transType = "";

        private HubConnection lprHub;
        private LPRService lprService = new LPRService();
        private SaleWeighingService saleWeighingService = new SaleWeighingService();
        private CustomerTransporterDriverService customerTransporterDriverService = new CustomerTransporterDriverService();
        private SaleDeliveryScheduleService saleDeliveryScheduleService = new SaleDeliveryScheduleService();

        private DataTable dtSaleDeliverySchedule;
        private DataView dvSaleDeliverySchedule;

        private DataView dvMaterial;
        private DataView dvDestination;

        private DataTable dtCustomerTransporterDriver;
        private DataView dvCustomerTransporterDriver;

        //private bool isLPRVehicleNoValid = false;
        private bool isTicketPendingOut = false;
        private bool isContinueWeighIn = false;
        private bool isWeighingInProgress = false;
        private bool isManualInputVehicleNo = false;

        private string newTicketNo = "";

        private int totalScheduleDelivery = 0;
        private int completedScheduleDelivery = 0;

        private ITOS itos = new ITOS();

        //private SerialPort serialPort;

        //Dim WithEvents pRS232 As New System.IO.Ports.SerialPort

        //private String dataRx = "";
        //private int countRx = 0;
        //private bool isPlusMinusSignRx = false;

        public frmSaleWeighing()
        {
            InitializeComponent();
        }

        private void frmSaleWeighing_Load(object sender, EventArgs e)
        {
            Init();
        }
        private void Init()
        {
            transType = "S";

            EstablishSignalR();
            ResetLPRVehicleNoResult();
            ResetFormDisplayUI();
            SetSerialPort();

            if (Globals.isAllowedManualWeightInput == "1")
            {
                lblCaption33.Visible = true;
                txtBufferIN.Visible = true;
            }
            else
            {
                lblCaption33.Visible = false;
                txtBufferIN.Visible = false;
            }

        }
        private void ResetLPRDisplayUI()
        {
            isWeighingInProgress = false;
            isTicketPendingOut = false;

            txtLPRVehicleNo.Clear();
            picLPRVehicleNoResult.BackColor = Color.Transparent;
            txtLPRDetectionTime.Clear();
        }

        private void ResetFormDisplayUI()
        {
            chkManualInputVehicleNo.Visible = true;
            chkManualInputVehicleNo.Checked = false;

            isManualInputVehicleNo = false;

            lblCompletedScheduledDelivery.Text = "0 / 0";
            txtDeliveryScheduleMasterID.Text = "";

            txtTicketNo.Clear();
            txtTicketDate.Clear();

            txtDeliveryDate.Clear();

            txtDeliveryPICContactName1.Clear();
            txtDeliveryPICContactNo1.Clear();
            txtDeliveryPICContactID1.Clear();

            txtDeliveryPICContactName2.Clear();
            txtDeliveryPICContactNo2.Clear();
            txtDeliveryPICContactID2.Clear();

            txtDeliveryDateRemarks.Clear();

            txtCustomerCode.Clear();
            txtCustomerName.Clear();

            txtTransporterCode.Clear();
            txtTransporterName.Clear();

            txtVehicleNo.Clear();

            txtDriverNRIC.Clear();
            txtDriverName.Clear();
            txtDriverStatus.Clear();
            txtDriverContactNo.Clear();

            txtDriverNRIC.Visible = true;
            cbxDriverNRIC.Visible = false;
            cbxDriverNRIC.Items.Clear();
            cbxDriverNRIC.Items.Clear();

            chkChangeDriverNRIC.Visible = false;
            chkChangeDriverNRIC.Checked = false;

            txtRemarks.Clear();
            txtRemarks.ReadOnly = true;
            txtRemarks.BackColor = SystemColors.Info;

            cbxPurchaseOrderNo.Items.Clear();
            cbxPurchaseOrderNo.Visible = false;
            cbxPurchaseOrderNo.Enabled = false;
            txtPurchaseOrderNo.Visible = true;
            txtPurchaseOrderNo.Clear();

            //cbxDeliveryOrderNo.Items.Clear();
            //cbxDeliveryOrderNo.Visible = false;
            //cbxDeliveryOrderNo.Enabled = false;
            //txtDeliveryOrderNo.Visible = true;
            //txtDeliveryOrderNo.Clear();

            txtDeliveryOrderNo.BackColor = SystemColors.Info;
            txtDeliveryOrderNo.ReadOnly = true;
            txtDeliveryOrderNo.Clear();

            cbxMaterialCode.Items.Clear();
            cbxMaterialCode.Visible = false;
            cbxMaterialCode.Enabled = false;
            txtMaterialCode.Visible = true;
            txtMaterialCode.Clear();

            txtMaterialName.Clear();

            cbxDestinationCode.Items.Clear();
            cbxDestinationCode.Visible = false;
            cbxDestinationCode.Enabled = false;
            txtDestinationCode.Visible = true;
            txtDestinationCode.Clear();

            txtDestinationName.Clear();

            txtInWeight.Clear();
            txtInTime.Clear();

            txtOutWeight.Clear();
            txtOutTime.Clear();

            txtNetWeight.Clear();

            lblLiveWeight.Text = "-";

            btnCapture.Enabled = false;
            btnClear.Enabled = false;
            btnSave.Enabled = false;
            btnPrint.Enabled = false;

            btnCancel.Visible = false;
            btnNext.Visible = false;

            btnClose.Enabled = true;

        }

        private async void EstablishSignalR()
        {
            lprHub = new HubConnectionBuilder()

          .WithUrl($"http://{Globals.lprAPIServerIP}:8082/LprHub")
          .WithAutomaticReconnect() // Keeps the WinForm client resilient
          .Build();

            lprHub.On<string, string>("ReceiveMessage", (user, message) =>
            {

                String lprVehicleNo = "";

                dtSaleDeliverySchedule = new DataTable();

                if (txtLPRVehicleNo.InvokeRequired)
                {
                    if (txtLPRVehicleNo != null && !txtLPRVehicleNo.IsDisposed && txtLPRVehicleNo.IsHandleCreated)
                    {
                        txtLPRVehicleNo.Invoke(new Action(() =>
                        {

                            if (chkManualInputVehicleNo.Checked == false)
                            {

                                if (isWeighingInProgress == false)
                                {
                                    txtLPRVehicleNo.Clear();
                                    picLPRVehicleNoResult.BackColor = Color.Transparent;
                                    txtLPRDetectionTime.Clear();

                                    var json = JObject.Parse(message);

                                    var plateInfo = json["AlarmInfoPlate"]["result"]["PlateResult"]["license"];
                                    var timeInfo = json["AlarmInfoPlate"]["result"]["PlateResult"]["start_time"];
                                    var ctrlTypeInfo = json["AlarmInfoPlate"]["result"]["PlateResult"]["gioouts"][0]["ctrltype"];

                                    lprVehicleNo = plateInfo.ToString();

                                    isManualInputVehicleNo = false;

                                    ValidateVehicleNo(lprVehicleNo, isManualInputVehicleNo);
                                }
                            }

                        }));
                    }

                }
                else
                {
                    if (isWeighingInProgress == false)
                    {
                        if (chkManualInputVehicleNo.Checked == false)
                        {

                            txtLPRVehicleNo.Text = message;
                        }
                    }
                }

            });

            try
            {
                // 3. Start the connection asynchronously
                await lprHub.StartAsync();

                // lblStatus.Text = "Connected to Modern Hub!";

                Console.WriteLine("Connection started successfully.");

            }
            catch (Exception ex)
            {
                //lblStatus.Text = $"Connection failed: {ex.Message}";

                Console.WriteLine($"Connection failed to start : {ex.Message}");
            }
        }
        private void ValidateVehicleNo(string lprVehicleNo, bool isManualInputVehicleNo)
        {
            DataRow dr;

            string deliveryScheduleMasterID = "";
            string deliveryScheduleDetailID = "";

            string transporterCode = "";
            string driverNRIC = "";
            string lprVehicleNoResult;

            DataRowView drView;

            try
            {
                totalScheduleDelivery = 0;
                completedScheduleDelivery = 0;

                LPRDetectionLogModel lprDetectionLogModel = new LPRDetectionLogModel();

                dtSaleDeliverySchedule = saleWeighingService.GetSaleDeliverySchedule(Globals.conn, lprVehicleNo, DateTime.Now);

                tmrResetLPRVehicleNoResult.Stop();
                tmrResetLPRVehicleNoResult.Enabled = false;

                ResetFormDisplayUI();

                if (dtSaleDeliverySchedule.Rows.Count > 0)
                {
                    chkManualInputVehicleNo.Visible = false;

                    if (serialPort.IsOpen == false)
                    {
                        try
                        {
                            serialPort.Open();
                            serialPort.DiscardInBuffer();
                        }
                        catch { }
                    }

                    isWeighingInProgress = true;

                    dvSaleDeliverySchedule = dtSaleDeliverySchedule.DefaultView;

                    // Workaround
                    dvDestination = dtSaleDeliverySchedule.DefaultView;

                    if (dvSaleDeliverySchedule.Count > 0)
                    {
                        totalScheduleDelivery = dvSaleDeliverySchedule.Count;
                        dvSaleDeliverySchedule.RowFilter = "IsCompleted=1";

                        completedScheduleDelivery = dvSaleDeliverySchedule.Count;

                        lblCompletedScheduledDelivery.Text = $"{completedScheduleDelivery} / {totalScheduleDelivery}";

                        dvSaleDeliverySchedule.RowFilter = "";

                        drView = dvSaleDeliverySchedule[0];

                        txtDeliveryScheduleMasterID.Text = drView["DeliveryScheduleMasterID"].ToString();

                    }

                    txtLPRVehicleNo.Text = lprVehicleNo;
                    txtLPRDetectionTime.Text = DateTime.Now.ToString("HH:mm");
                    picLPRVehicleNoResult.BackColor = Color.LightGreen;

                    dr = dtSaleDeliverySchedule.Select("IsInWeighed=1 AND IsOutWeighed=0").FirstOrDefault();

                    if (dr != null)
                    {
                        // Weigh OUT
                        // OUT not completed weighing

                        // Not allowed to change driver
                        chkChangeDriverNRIC.Visible = false;
                        chkChangeDriverNRIC.Checked = false;

                        isTicketPendingOut = true;

                        if (dr["TicketNo"] != DBNull.Value)
                        {
                            txtTicketNo.Text = Convert.ToString(dr["TicketNo"]);
                        }

                        if (dr["TicketNo"] != DBNull.Value)
                        {
                            txtTicketDate.Text = Convert.ToDateTime(dr["TicketDate"]).ToString("dd/MM/yyyy");
                        }

                        if (dr["DeliveryScheduleMasterID"] != DBNull.Value)
                        {
                            deliveryScheduleMasterID = Convert.ToString(dr["DeliveryScheduleMasterID"]);

                            txtDeliveryScheduleMasterID.Text = deliveryScheduleMasterID;
                        }

                        if (dr["DeliveryScheduleDetailID"] != DBNull.Value)
                        {
                            deliveryScheduleDetailID = Convert.ToString(dr["DeliveryScheduleDetailID"]);

                            txtDeliveryScheduleDetailID.Text = deliveryScheduleDetailID;
                        }

                        if (dr["DeliveryDate"] != DBNull.Value)
                        {
                            txtDeliveryDate.Text = Convert.ToDateTime(dr["DeliveryDate"]).ToString("dd/MM/yyyy");
                        }

                        if (dr["DeliveryPICContactName1"] != DBNull.Value)
                        {
                            txtDeliveryPICContactName1.Text = Convert.ToString(dr["DeliveryPICContactName1"]);
                        }

                        if (dr["DeliveryPICContactNo1"] != DBNull.Value)
                        {
                            txtDeliveryPICContactNo1.Text = Convert.ToString(dr["DeliveryPICContactNo1"]);
                        }

                        if (dr["DeliveryPICContactID1"] != DBNull.Value)
                        {
                            txtDeliveryPICContactID1.Text = Convert.ToString(dr["DeliveryPICContactID1"]);
                        }

                        if (dr["DeliveryPICContactName2"] != DBNull.Value)
                        {
                            txtDeliveryPICContactName2.Text = Convert.ToString(dr["DeliveryPICContactName2"]);
                        }

                        if (dr["DeliveryPICContactNo2"] != DBNull.Value)
                        {
                            txtDeliveryPICContactNo2.Text = Convert.ToString(dr["DeliveryPICContactNo2"]);
                        }

                        if (dr["DeliveryPICContactID2"] != DBNull.Value)
                        {
                            txtDeliveryPICContactID2.Text = Convert.ToString(dr["DeliveryPICContactID2"]);
                        }

                        if (dr["DeliveryDateRemarks"] != DBNull.Value)
                        {
                            txtDeliveryDateRemarks.Text = Convert.ToString(dr["DeliveryDateRemarks"]);
                        }

                        if (dr["CustomerCode"] != DBNull.Value)
                        {
                            txtCustomerCode.Text = Convert.ToString(dr["CustomerCode"]);
                        }

                        if (dr["CustomerName"] != DBNull.Value)
                        {
                            txtCustomerName.Text = Convert.ToString(dr["CustomerName"]);
                        }

                        if (dr["TransporterCode"] != DBNull.Value)
                        {
                            transporterCode = Convert.ToString(dr["TransporterCode"]);
                            txtTransporterCode.Text = transporterCode;
                        }

                        if (dr["TransporterName"] != DBNull.Value)
                        {
                            txtTransporterName.Text = Convert.ToString(dr["TransporterName"]);
                        }

                        if (dr["VehicleNo"] != DBNull.Value)
                        {
                            txtVehicleNo.Text = Convert.ToString(dr["VehicleNo"]);
                        }

                        if (dr["DriverNRIC"] != DBNull.Value)
                        {
                            driverNRIC = Convert.ToString(dr["DriverNRIC"]);
                            txtDriverNRIC.Text = driverNRIC;
                        }

                        if (dr["DriverName"] != DBNull.Value)
                        {
                            txtDriverName.Text = Convert.ToString(dr["DriverName"]);
                        }

                        // Driver ContactNo
                        if (dr["DriverContactNo"] != DBNull.Value)
                        {
                            txtDriverContactNo.Text = Convert.ToString(dr["DriverContactNo"]);
                        }

                        if (dr["DriverStatus"] != DBNull.Value)
                        {
                            txtDriverStatus.Text = Convert.ToString(dr["DriverStatus"]);
                        }

                        if (dr["OriginalDriverNRIC"] != DBNull.Value)
                        {
                            txtOriginalDriverNRIC.Text = Convert.ToString(dr["OriginalDriverNRIC"]);
                        }

                        //txtRemarks.ReadOnly = false;
                        //txtRemarks.BackColor = Color.White;

                        if (dr["Remarks"] != DBNull.Value)
                        {
                            txtRemarks.Text = Convert.ToString(dr["Remarks"]);
                        }

                        cbxPurchaseOrderNo.Visible = false;
                        txtPurchaseOrderNo.Visible = true;
                        txtPurchaseOrderNo.Clear();

                        if (dr["PurchaseOrderNo"] != DBNull.Value)
                        {
                            txtPurchaseOrderNo.Text = Convert.ToString(dr["PurchaseOrderNo"]);
                        }

                        //cbxDeliveryOrderNo.Visible = false;
                        //txtDeliveryOrderNo.Visible = true;
                        //txtDeliveryOrderNo.Clear();

                        txtDeliveryOrderNo.BackColor = Color.White;
                        txtDeliveryOrderNo.ReadOnly = false;

                        if (dr["DeliveryOrderNo"] != DBNull.Value)
                        {
                            txtDeliveryOrderNo.Text = Convert.ToString(dr["DeliveryOrderNo"]);
                        }

                        if (dr["MaterialCode"] != DBNull.Value)
                        {
                            txtMaterialCode.Text = Convert.ToString(dr["MaterialCode"]);
                        }

                        if (dr["MaterialName"] != DBNull.Value)
                        {
                            txtMaterialName.Text = Convert.ToString(dr["MaterialName"]);
                        }

                        if (dr["DestinationCode"] != DBNull.Value)
                        {
                            txtDestinationCode.Text = Convert.ToString(dr["DestinationCode"]);
                        }

                        if (dr["DestinationName"] != DBNull.Value)
                        {
                            txtDestinationName.Text = Convert.ToString(dr["DestinationName"]);
                        }

                        if (dr["InWeight"] != DBNull.Value)
                        {
                            //txtInWeight.Text = Convert.ToString(dr["InWeight"]) + " " + "KG";
                            txtInWeight.Text = Convert.ToString(dr["InWeight"]);
                        }

                        if (dr["InTime"] != DBNull.Value)
                        {
                            txtInTime.Text = Convert.ToDateTime(dr["InTime"]).ToString("HH:mm");
                        }

                        txtOutWeight.Clear();
                        txtOutTime.Clear();
                        txtNetWeight.Clear();

                        //tmrSimulateLiveWeight = true;

                        Application.DoEvents();

                        btnCapture.Enabled = true;

                        btnClear.Enabled = false;
                        btnSave.Enabled = false;
                        //btnPrint.Enabled = false;

                        btnCancel.Visible = true;
                        btnNext.Visible = false;

                        btnClose.Enabled = false;

                        lprVehicleNoResult = "Valid";

                        //if (lprService.SendDataToLPRDisplay(" ", " ", 2) == true)
                        //{
                        //    // 0 : Yellow, 1 : Red, 2 : Green
                        //    lprService.SendDataToLPRDisplay(lprVehicleNo.ToUpper(), lprVehicleNoResult, 2);

                        //}



                        if (itos.SendDataToLPRDisplay(Globals.lprDisplayCOMSetting, " ", " ", 2) == true)
                        {
                            // 0 : Yellow, 1 : Red, 2 : Green
                            itos.SendDataToLPRDisplay(Globals.lprDisplayCOMSetting, lprVehicleNo.ToUpper(), lprVehicleNoResult, 2);

                        }


                        // Open Barrier Gate : Material to weigh                    
                        itos.OpenBarrierGate(Globals.barrierGateCOMSetting, Globals.barrierGateRelay);

                    }
                    else
                    {

                        //SetSerialPort();

                        // Weigh IN

                        newTicketNo = saleWeighingService.GetNewTicketNo(Globals.conn) + "*";

                        txtTicketNo.Text = newTicketNo;
                        //newTicketDate = DateTime.Now;

                        //txtTicketDate.Text = newTicketDate.ToString("dd/MM/yyyy");

                        txtTicketDate.Text = DateTime.Now.ToString("dd/MM/yyyy");

                        dr = dtSaleDeliverySchedule.AsEnumerable().FirstOrDefault();

                        if (dr != null)
                        {
                            if (dr["DeliveryScheduleMasterID"] != DBNull.Value)
                            {
                                deliveryScheduleMasterID = Convert.ToString(dr["DeliveryScheduleMasterID"]);
                            }

                            if (dr["DeliveryDate"] != DBNull.Value)
                            {
                                txtDeliveryDate.Text = Convert.ToDateTime(dr["DeliveryDate"]).ToString("dd/MM/yyyy");
                            }

                            if (dr["DeliveryPICContactName1"] != DBNull.Value)
                            {
                                txtDeliveryPICContactName1.Text = Convert.ToString(dr["DeliveryPICContactName1"]);
                            }

                            if (dr["DeliveryPICContactNo1"] != DBNull.Value)
                            {
                                txtDeliveryPICContactNo1.Text = Convert.ToString(dr["DeliveryPICContactNo1"]);
                            }

                            if (dr["DeliveryPICContactID1"] != DBNull.Value)
                            {
                                txtDeliveryPICContactID1.Text = Convert.ToString(dr["DeliveryPICContactID1"]);
                            }

                            if (dr["DeliveryPICContactName2"] != DBNull.Value)
                            {
                                txtDeliveryPICContactName2.Text = Convert.ToString(dr["DeliveryPICContactName2"]);
                            }

                            if (dr["DeliveryPICContactNo2"] != DBNull.Value)
                            {
                                txtDeliveryPICContactNo2.Text = Convert.ToString(dr["DeliveryPICContactNo2"]);
                            }

                            if (dr["DeliveryPICContactID2"] != DBNull.Value)
                            {
                                txtDeliveryPICContactID2.Text = Convert.ToString(dr["DeliveryPICContactID2"]);
                            }

                            if (dr["DeliveryDateRemarks"] != DBNull.Value)
                            {
                                txtDeliveryDateRemarks.Text = Convert.ToString(dr["DeliveryDateRemarks"]);
                            }

                            if (dr["CustomerCode"] != DBNull.Value)
                            {
                                txtCustomerCode.Text = Convert.ToString(dr["CustomerCode"]);
                            }

                            if (dr["CustomerName"] != DBNull.Value)
                            {
                                txtCustomerName.Text = Convert.ToString(dr["CustomerName"]);
                            }

                            if (dr["TransporterCode"] != DBNull.Value)
                            {
                                txtTransporterCode.Text = Convert.ToString(dr["TransporterCode"]);
                            }

                            if (dr["TransporterName"] != DBNull.Value)
                            {
                                txtTransporterName.Text = Convert.ToString(dr["TransporterName"]);
                            }

                            if (dr["VehicleNo"] != DBNull.Value)
                            {
                                txtVehicleNo.Text = Convert.ToString(dr["VehicleNo"]);
                            }

                            dvSaleDeliverySchedule.RowFilter = "IsInWeighed=0";

                            txtDriverNRIC.Clear();
                            txtDriverNRIC.Visible = true;

                            cbxDriverNRIC.Visible = false;
                            cbxDriverNRIC.Items.Clear();

                            if (dr["DriverNRIC"] != DBNull.Value)
                            {
                                txtDriverNRIC.Text = Convert.ToString(dr["DriverNRIC"]);
                            }

                            if (dr["DriverName"] != DBNull.Value)
                            {
                                txtDriverName.Text = Convert.ToString(dr["DriverName"]);
                            }

                            //chkChangeDriverNRIC.Checked = false;

                            //if (dvSaleDeliverySchedule.Count > 0)
                            //{
                            //    // Not allowed to change driver

                            //    chkChangeDriverNRIC.Visible = false;

                            //}
                            //else
                            //{
                            //    chkChangeDriverNRIC.Visible = true;

                            //    //    if (completedScheduleDelivery == 0)
                            //    //    {
                            //    //        // Allowed to change driver                          
                            //    //        chkChangeDriverNRIC.Visible = true;

                            //    //    }
                            //    //    else
                            //    //    {
                            //    //        chkChangeDriverNRIC.Visible = false;
                            //    //    }

                            //}

                            // Driver ContactNo
                            if (dr["DriverContactNo"] != DBNull.Value)
                            {
                                txtDriverContactNo.Text = Convert.ToString(dr["DriverContactNo"]);
                            }

                            if (dr["DriverStatus"] != DBNull.Value)
                            {
                                txtDriverStatus.Text = Convert.ToString(dr["DriverStatus"]);
                            }

                            if (dr["OriginalDriverNRIC"] != DBNull.Value)
                            {
                                txtOriginalDriverNRIC.Text = Convert.ToString(dr["OriginalDriverNRIC"]);
                            }

                            txtRemarks.ReadOnly = false;
                            txtRemarks.BackColor = Color.White;

                        }

                        // Sale Order No                
                        txtPurchaseOrderNo.Visible = false;
                        cbxPurchaseOrderNo.Visible = true;

                        // Delivery Order No
                        //txtDeliveryOrderNo.Visible = false;
                        //cbxDeliveryOrderNo.Visible = true;

                        txtDeliveryOrderNo.BackColor = Color.White;
                        txtDeliveryOrderNo.ReadOnly = false;

                        // Material Code                   
                        txtMaterialCode.Visible = false;
                        cbxMaterialCode.Visible = true;

                        // Destination Code        
                        txtDestinationCode.Visible = false;
                        cbxDestinationCode.Visible = true;

                        // 1. Remove the row filter criteria
                        dtSaleDeliverySchedule.DefaultView.RowFilter = string.Empty;
                        // 2. Remove the sorting rules
                        dtSaleDeliverySchedule.DefaultView.Sort = "PurchaseOrderNo ASC";
                        // 3. Reset the RowState filter to show current data (default behavior)
                        dtSaleDeliverySchedule.DefaultView.RowStateFilter = DataViewRowState.CurrentRows;

                        DataTable dtPurchaseOrderNo = dtSaleDeliverySchedule.DefaultView.ToTable(true, "PurchaseOrderNo");
                        //dtPurchaseOrderNo.DefaultView.Sort = "PurchaseOrderNo ASC";

                        //foreach(DataRow r in dtPurchaseOrderNo.Rows)
                        //{
                        //   MessageBox.Show( Convert.ToString(r["PurchaseOrderNo"]));
                        //}                                  

                        cbxPurchaseOrderNo.Items.Clear();
                        cbxPurchaseOrderNo.Enabled = false;

                        if (dtPurchaseOrderNo.Rows.Count > 0)
                        {
                            cbxPurchaseOrderNo.Enabled = true;
                            cbxPurchaseOrderNo.LoadingType = MTGCComboBox.CaricamentoCombo.DataTable;
                            cbxPurchaseOrderNo.SourceDataString = new string[1] { "PurchaseOrderNo" };
                            cbxPurchaseOrderNo.SourceDataTable = dtPurchaseOrderNo;
                            cbxPurchaseOrderNo.ColumnNum = 1;
                            cbxPurchaseOrderNo.ColumnWidth = "200";
                            cbxPurchaseOrderNo.SelectedIndex = 0;
                            cbxPurchaseOrderNo.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
                            cbxPurchaseOrderNo.DropDownBackColor = Color.FromArgb(192, 255, 192);
                            cbxPurchaseOrderNo.GridLineHorizontal = false;
                            cbxPurchaseOrderNo.GridLineVertical = true;

                        }

                        // btnCapture.Enabled = false;
                        btnClear.Enabled = false;
                        btnSave.Enabled = false;
                        //btnPrint.Enabled = false;

                        btnCancel.Visible = true;
                        btnNext.Visible = false;

                        btnClose.Enabled = false;

                        //dr = dtSaleDeliverySchedule.Select("IsInWeighed=0 OR IsOutWeighed=0").FirstOrDefault();

                        dr = dtSaleDeliverySchedule.Select("IsCompleted=0").FirstOrDefault();

                        if (dr != null)
                        {
                            lprVehicleNoResult = "Valid";

                            if (isContinueWeighIn == false)
                            {

                                if (itos.SendDataToLPRDisplay(Globals.lprDisplayCOMSetting, " ", " ", 2) == true)
                                {
                                    // 0 : Yellow, 1 : Red, 2 : Green
                                    itos.SendDataToLPRDisplay(Globals.lprDisplayCOMSetting, lprVehicleNo.ToUpper(), lprVehicleNoResult, 2);

                                }

                                // Material to weigh
                                itos.OpenBarrierGate(Globals.barrierGateCOMSetting, Globals.barrierGateRelay);

                            }
                            else
                            {
                                isContinueWeighIn = false;
                            }

                        }
                        else
                        {
                            // No other delivery material to weight
                            lprVehicleNoResult = "Delivery Completed";

                            if (itos.SendDataToLPRDisplay(Globals.lprDisplayCOMSetting, " ", " ", 2) == true)
                            {
                                // 0 : Yellow, 1 : Red, 2 : Green
                                itos.SendDataToLPRDisplay(Globals.lprDisplayCOMSetting, lprVehicleNo.ToUpper(), lprVehicleNoResult, 1);

                            }

                            txtDeliveryOrderNo.BackColor = SystemColors.Info;
                            txtDeliveryOrderNo.ReadOnly = true;
                        }

                        isContinueWeighIn = false;

                    }

                }
                else
                {
                    //CloseSerialPort();

                    //isLPRVehicleNoValid = false;
                    lprVehicleNoResult = "Invalid";

                    txtLPRVehicleNo.Text = lprVehicleNo;
                    txtLPRDetectionTime.Text = DateTime.Now.ToString("HH:mm");
                    picLPRVehicleNoResult.BackColor = Color.Red;

                    tmrResetLPRVehicleNoResult.Enabled = true;

                    if (itos.SendDataToLPRDisplay(Globals.lprDisplayCOMSetting, " ", " ", 1) == true)
                    {   // 0 : Yellow, 1 : Red, 2 : Green
                        itos.SendDataToLPRDisplay(Globals.lprDisplayCOMSetting, lprVehicleNo.ToUpper(), lprVehicleNoResult, 1);
                    }

                    isContinueWeighIn = false;
                }

                lprDetectionLogModel.processType = "S";
                lprDetectionLogModel.vehicleNo = lprVehicleNo;
                lprDetectionLogModel.result = lprVehicleNoResult;
                lprDetectionLogModel.isManual = isManualInputVehicleNo;
                lprDetectionLogModel.deliveryScheduleMasterID = deliveryScheduleMasterID;

                lprService.AddLPRDetectionLog(Globals.conn, lprDetectionLogModel);
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void SetSerialPort()
        {

            try
            {
                txtBufferIN.Clear();

                // Weigher
                string[] param = Globals.weigherCOMSetting.Split(',');

                serialPort = new SerialPort();

                serialPort.PortName = param[0];
                serialPort.BaudRate = int.Parse(param[1].Trim());
                serialPort.DataBits = 7;
                serialPort.StopBits = StopBits.One;
                serialPort.Parity = Parity.Even;
                serialPort.ReadBufferSize = 32768;
                serialPort.ReadTimeout = 500;
                //serialPort.NewLine = "\r\n";
                //serialPort.Handshake = Handshake.XOnXOff;
                serialPort.NewLine = Environment.NewLine;
                serialPort.ReceivedBytesThreshold = 18;

                serialPort.DataReceived += new SerialDataReceivedEventHandler(SerialPort_DataReceived);
                //serialPort.Open();

                //serialPort.DiscardInBuffer();
                //serialPort.DiscardOutBuffer();
                //serialPort.DiscardNull = true;


                //Line Feed
                //serialPort.NewLine = "\n";                      


                Application.DoEvents();
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }

        private void CloseSerialPort()
        {
            try
            {
                if (serialPort != null)
                {
                    if (serialPort.IsOpen == true)
                    {
                        //tmrSimulateLiveWeight = false;

                        //serialPort.ReadTimeout = 500;
                        //serialPort.WriteTimeout = 500;

                        serialPort.DiscardInBuffer();
                        serialPort.DiscardOutBuffer();
                        serialPort.Close();

                        Application.DoEvents();
                    }

                    //serialPort.Dispose();
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SerialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            int symbolPosition = -1;
            string weightRx = "";

            try
            {

                if (serialPort.IsOpen == true)
                {
                    //    this.Invoke(new Action(() =>
                    //    {
                    string dataRx = serialPort.ReadLine();

                    symbolPosition = dataRx.IndexOf("+");

                    if (symbolPosition >= 0 && dataRx.Length >= 8)
                    {
                        weightRx = dataRx.Substring(symbolPosition + 1, 7);
                    }

                    if (lblLiveWeight.InvokeRequired)
                    {
                        // We are on a background thread. Marshal to the UI thread.
                        //txtBufferIN.Invoke(new Action(() => txtBufferIN.Text = dataRx.Replace("ST,GS,+","").Replace("kg","")));

                        if (symbolPosition >= 0 && dataRx.Length >= 8)
                        {
                            if (lblLiveWeight != null && !lblLiveWeight.IsDisposed && lblLiveWeight.IsHandleCreated)
                            {
                                lblLiveWeight.BeginInvoke(new Action(() => lblLiveWeight.Text = Convert.ToInt32(weightRx).ToString() + " " + "KG"));
                            }
                        }

                    }
                    else
                    {
                        // We are on the UI thread. Safe to modify the control.
                        //txtBufferIN.Text = dataRx.Replace("ST,GS,+", "").Replace("kg", "");

                        if (lblLiveWeight != null && !lblLiveWeight.IsDisposed && lblLiveWeight.IsHandleCreated)
                        {
                            lblLiveWeight.BeginInvoke(new Action(() => lblLiveWeight.Text = Convert.ToInt32(weightRx).ToString() + " " + "KG"));
                        }

                    }

                    if (txtLiveWeight.InvokeRequired)
                    {

                        // We are on a background thread. Marshal to the UI thread.
                        //txtBufferIN.Invoke(new Action(() => txtBufferIN.Text = dataRx.Replace("ST,GS,+","").Replace("kg","")));

                        if (symbolPosition >= 0 && dataRx.Length >= 8)
                        {
                            if (lblLiveWeight != null && !lblLiveWeight.IsDisposed && lblLiveWeight.IsHandleCreated)
                            {
                                txtLiveWeight.BeginInvoke(new Action(() => txtLiveWeight.Text = weightRx));
                            }
                        }

                    }
                    else
                    {
                        // We are on the UI thread. Safe to modify the control.
                        //txtBufferIN.Text = dataRx.Replace("ST,GS,+", "").Replace("kg", "");
                        //txtLiveWeight.Text = Convert.ToInt32(dataRx.Replace("ST,GS,+", "").Replace("kg", "")).ToString() + " KG";
                        if (lblLiveWeight != null && !lblLiveWeight.IsDisposed && lblLiveWeight.IsHandleCreated)
                        {
                            txtLiveWeight.BeginInvoke(new Action(() => txtLiveWeight.Text = weightRx));
                        }
                    }


                    Application.DoEvents();
                    //}));          
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private async void frmSaleWeighing_Closing(object sender, FormClosingEventArgs e)
        {
            if (itos.SendDataToLPRDisplay(Globals.lprDisplayCOMSetting, " ", " ", 2) == true)
            {
                itos.SendDataToLPRDisplay(Globals.lprDisplayCOMSetting, "Welcome To MCF RMD", " ", 2);
            }

            if (lprHub != null)
            {
                await lprHub.StopAsync();
                await lprHub.DisposeAsync();
            }

            if (serialPort.IsOpen == true)
            {
                serialPort.Close();
            }

            if (serialPort != null)
            {
                serialPort.Dispose();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void tmrResetLPRVehicleNoResult_Tick(object sender, EventArgs e)
        {
            ResetLPRVehicleNoResult();
        }

        private void ResetLPRVehicleNoResult()
        {
            txtLPRVehicleNo.Text = "";
            txtLPRDetectionTime.Text = "";

            picLPRVehicleNoResult.BackColor = Color.Transparent;
            //isLPRVehicleNoValid = false;

            //tmrResetLPRVehicleNoResult.Stop();
            tmrResetLPRVehicleNoResult.Enabled = false;

            if (itos.SendDataToLPRDisplay(Globals.lprDisplayCOMSetting, " ", " ", 2) == true)
            {
                //lprService.SendDataToLPRDisplay("Sale", " ", 2);

                if (transType == "S")
                {
                    // 0 : Yellow, 1 : Red, 2 : Green
                    itos.SendDataToLPRDisplay(Globals.lprDisplayCOMSetting, "Sale", " ", 2);
                }

            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {

            try
            {
                if (itos.SendDataToLPRDisplay(Globals.lprDisplayCOMSetting, " ", " ", 2) == true)
                {
                    // 0 : Yellow, 1 : Red, 2 : Green
                    //lprService.SendDataToLPRDisplay("Sale", " ", 2);

                    if (transType == "S")
                    {
                        // 0 : Yellow, 1 : Red, 2 : Green
                        itos.SendDataToLPRDisplay(Globals.lprDisplayCOMSetting, "Sale", " ", 2);
                    }


                }

                ResetLPRDisplayUI();
                ResetFormDisplayUI();

                if (serialPort.IsOpen == true)
                {
                    serialPort.Close();

                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void txtLiveWeight_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtLiveWeight_KeyDown(object sender, KeyEventArgs e)
        {
            string liveWeight;
            int num;

            if (e.KeyCode == Keys.Enter)
            {
                liveWeight = txtLiveWeight.Text.Trim();

                bool isNumeric = int.TryParse(liveWeight, out num);

                if (isNumeric == true)
                {
                    lblLiveWeight.Text = num.ToString() + " " + "KG";

                    //  btnCapture.Enabled = true;
                }
                else
                {
                    lblLiveWeight.Text = "-";

                    //    btnCapture.Enabled = false;
                }

            }
        }


        private void cbxPurchaseOrderNo_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        private void cbxPurchaseOrderNo_SelectedValueChanged(object sender, EventArgs e)
        {
            MTGCComboBox cbx = (MTGCComboBox)sender;
            string purchaseOrderNo = "";

            MTGCComboBoxItem itm;
            itm = (MTGCComboBoxItem)cbx.SelectedItem;

            cbxMaterialCode.Items.Clear();
            cbxMaterialCode.Enabled = false;
            cbxMaterialCode.Text = "";
            txtMaterialName.Clear();

            cbxDestinationCode.Items.Clear();
            cbxDestinationCode.Enabled = false;
            cbxDestinationCode.Text = "";
            txtDestinationName.Clear();

            txtInWeight.Clear();
            txtInTime.Clear();
            txtOutWeight.Clear();
            txtOutTime.Clear();
            txtNetWeight.Clear();

            txtLiveWeight.Text = "-";

            if (itm != null)
            {
                purchaseOrderNo = itm.Col1.ToString();

                dvSaleDeliverySchedule.RowFilter = $"PurchaseOrderNo='{purchaseOrderNo}'";
                dvSaleDeliverySchedule.Sort = "MaterialCode ASC";
                DataTable dtMaterial = dvSaleDeliverySchedule.ToTable(true, "MaterialCode", "MaterialName");

                dvMaterial = new DataView(dtMaterial);

                cbxMaterialCode.Items.Clear();
                cbxMaterialCode.Enabled = false;

                if (dtMaterial.Rows.Count > 0)
                {
                    cbxMaterialCode.Enabled = true;
                    cbxMaterialCode.LoadingType = MTGCComboBox.CaricamentoCombo.DataTable;
                    cbxMaterialCode.SourceDataString = new string[2] { "MaterialCode", "MaterialName" };
                    cbxMaterialCode.SourceDataTable = dtMaterial;
                    cbxMaterialCode.ColumnNum = 2;
                    cbxMaterialCode.ColumnWidth = "200;500";
                    cbxMaterialCode.SelectedIndex = 0;
                    cbxMaterialCode.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
                    cbxMaterialCode.DropDownBackColor = Color.FromArgb(192, 255, 192);
                    cbxMaterialCode.GridLineHorizontal = false;
                    cbxMaterialCode.GridLineVertical = true;
                }

            }


        }

        private void cbxDeliveryOrderNo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbxDeliveryOrderNo_SelectedValueChanged(object sender, EventArgs e)
        {


        }

        private void cbxMaterialCode_SelectedIndexChanged(object sender, EventArgs e)
        {



        }

        private void cbxMaterialCode_SelectedValueChanged(object sender, EventArgs e)
        {

            string purchaseOrderNo = "";
            string deliveryOrderNo = "";
            string materialCode = "";

            MTGCComboBox cbx = (MTGCComboBox)sender;

            MTGCComboBoxItem itm;
            itm = (MTGCComboBoxItem)cbx.SelectedItem;

            cbxDestinationCode.Items.Clear();
            cbxDestinationCode.Enabled = false;
            cbxDestinationCode.Text = "";
            txtDestinationName.Clear();

            txtInWeight.Clear();
            txtInTime.Clear();
            txtOutWeight.Clear();
            txtOutTime.Clear();
            txtNetWeight.Clear();

            txtLiveWeight.Text = "-";

            //btnCapture.Enabled = false;
            //btnClear.Enabled = false;
            //btnSave.Enabled = false;
            //btnPrint.Enabled = false;

            purchaseOrderNo = cbxPurchaseOrderNo.Text;
            deliveryOrderNo = txtDeliveryOrderNo.Text;

            //DataView dvMaterial = new DataView(dvSaleDeliverySchedule.ToTable());
            //DataView dvDestination = new DataView(dvSaleDeliverySchedule.ToTable());

            if (itm != null)
            {
                materialCode = itm.Col1.ToString();
                int idx = cbx.SelectedIndex;

                DataTable dtMaterial = dvMaterial.ToTable();
                DataRow drMaterial = dtMaterial.Rows[idx];

                if (drMaterial["MaterialName"] != DBNull.Value)
                {
                    txtMaterialName.Text = Convert.ToString(drMaterial["MaterialName"]);
                }

                dvDestination.RowFilter = $"PurchaseOrderNo='{purchaseOrderNo}' AND MaterialCode='{materialCode}'";
                DataTable dtDestination = dvDestination.ToTable(true, "DestinationCode", "DestinationName");

                cbxDestinationCode.Items.Clear();
                cbxDestinationCode.Enabled = false;

                if (dtDestination.Rows.Count > 0)
                {
                    cbxDestinationCode.Enabled = true;
                    cbxDestinationCode.LoadingType = MTGCComboBox.CaricamentoCombo.DataTable;
                    cbxDestinationCode.SourceDataString = new string[2] { "DestinationCode", "DestinationName" };
                    cbxDestinationCode.SourceDataTable = dtDestination;
                    cbxDestinationCode.ColumnNum = 2;
                    cbxDestinationCode.ColumnWidth = "200;500";
                    cbxDestinationCode.SelectedIndex = 0;
                    cbxDestinationCode.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
                    cbxDestinationCode.DropDownBackColor = Color.FromArgb(192, 255, 192);
                    cbxDestinationCode.GridLineHorizontal = false;
                    cbxDestinationCode.GridLineVertical = true;

                }




            }
        }

        private void cbxDestinationCode_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        private void cbxDestinationCode_SelectedValueChanged(object sender, EventArgs e)
        {


            MTGCComboBox cbx = (MTGCComboBox)sender;

            string purchaseOrderNo = "";
            string deliveryOrderNo = "";
            string materialCode = "";
            String destinationCode = "";
            String destinationName = "";

            int inWeight = 0;
            int outWeight = 0;
            int netWeight = 0;

            bool isInWeighed = false;
            bool isOutWeighed = false;

            try
            {
                txtInWeight.Clear();
                txtInTime.Clear();
                txtOutWeight.Clear();
                txtOutTime.Clear();
                txtNetWeight.Clear();

                MTGCComboBoxItem itm;
                itm = (MTGCComboBoxItem)cbx.SelectedItem;

                purchaseOrderNo = cbxPurchaseOrderNo.Text.Trim();
                materialCode = cbxMaterialCode.Text.Trim();

                if (itm != null)
                {
                    destinationCode = itm.Col1.ToString();

                    destinationName = itm.Col2.ToString();

                    dvSaleDeliverySchedule.RowFilter = $"PurchaseOrderNo='{purchaseOrderNo}' AND MaterialCode='{materialCode}' AND DestinationCode='{destinationCode}'";

                    if (dvSaleDeliverySchedule.Count > 0)
                    {
                        DataRowView dataRowView = dvSaleDeliverySchedule[0];

                        if (dataRowView["DeliveryOrderNo"] != DBNull.Value)
                        {
                            deliveryOrderNo = Convert.ToString(dataRowView["DeliveryOrderNo"]);
                            txtDeliveryOrderNo.Text = deliveryOrderNo;
                        }

                        if (dataRowView["DestinationName"] != DBNull.Value)
                        {
                            txtDestinationName.Text = Convert.ToString(dataRowView["DestinationName"]);
                        }

                        if (dataRowView["DeliveryScheduleDetailID"] != DBNull.Value)
                        {
                            txtDeliveryScheduleDetailID.Text = Convert.ToString(dataRowView["DeliveryScheduleDetailID"]);
                        }

                        if (dataRowView["InWeight"] != DBNull.Value)
                        {
                            inWeight = Convert.ToInt32(dataRowView["InWeight"]);
                            //txtInWeight.Text = inWeight.ToString() + " " + "KG";
                            txtInWeight.Text = inWeight.ToString();
                        }

                        if (dataRowView["InTime"] != DBNull.Value)
                        {
                            txtInTime.Text = Convert.ToDateTime(dataRowView["InTime"]).ToString("HH:mm");
                        }

                        if (dataRowView["IsInWeighed"] != DBNull.Value)
                        {
                            isInWeighed = Convert.ToBoolean(dataRowView["IsInWeighed"]);
                        }

                        if (dataRowView["OutWeight"] != DBNull.Value)
                        {
                            outWeight = Convert.ToInt32(dataRowView["OutWeight"]);
                            //txtOutWeight.Text = outWeight.ToString() + " " + "KG";
                            txtOutWeight.Text = outWeight.ToString();
                        }

                        if (dataRowView["OutTime"] != DBNull.Value)
                        {
                            txtOutTime.Text = Convert.ToDateTime(dataRowView["OutTime"]).ToString("HH:mm");
                        }

                        if (dataRowView["IsOutWeighed"] != DBNull.Value)
                        {
                            isOutWeighed = Convert.ToBoolean(dataRowView["IsOutWeighed"]);
                        }

                        if (isInWeighed == true)
                        {
                            txtTicketNo.Text = Convert.ToString(dataRowView["TicketNo"]);
                            txtOutWeighedBy.Text = Convert.ToString(dataRowView["OutWeighedBy"]);
                        }
                        else
                        {
                            txtTicketNo.Text = newTicketNo;
                            txtOutWeighedBy.Text = "";
                        }

                        chkChangeDriverNRIC.Checked = false;

                        if (isInWeighed == true)
                        {
                            chkChangeDriverNRIC.Visible = false;
                        }
                        else
                        {
                            chkChangeDriverNRIC.Visible = true;
                        }

                        if (isInWeighed == true && isOutWeighed == true)
                        {
                            // Completed                         

                            txtDeliveryOrderNo.BackColor = SystemColors.Info;
                            txtDeliveryOrderNo.ReadOnly = true;

                            if (dataRowView["NetWeight"] != DBNull.Value)
                            {
                                netWeight = Convert.ToInt32(dataRowView["NetWeight"]);
                                //txtNetWeight.Text = netWeight.ToString() + " " + "KG";
                                txtNetWeight.Text = netWeight.ToString();
                            }

                            lblLiveWeight.Text = "-";

                            txtBufferIN.BackColor = SystemColors.Info;
                            txtBufferIN.ReadOnly = true;

                            btnCapture.Enabled = false;
                            btnClear.Enabled = false;
                            btnSave.Enabled = false;

                            //if (deliveryOrderNo != "")
                            //{
                            //    btnPrint.Enabled = true;
                            //}
                            //else
                            //{
                            //    btnPrint.Enabled = false;
                            //}

                            btnPrint.Enabled = true;

                            //tmrSimulateLiveWeight = false;

                            txtRemarks.ReadOnly = true;
                            txtRemarks.BackColor = SystemColors.Info;


                        }
                        else
                        {

                            txtDeliveryOrderNo.BackColor = Color.White;
                            txtDeliveryOrderNo.ReadOnly = false;

                            txtRemarks.ReadOnly = false;
                            txtRemarks.BackColor = Color.White;

                            if (serialPort.IsOpen == false)
                            {
                                try
                                {
                                    serialPort.Open();
                                    serialPort.DiscardInBuffer();
                                }
                                catch { }
                            }

                            //tmrSimulateLiveWeight = true;
                            Application.DoEvents();

                            txtBufferIN.BackColor = Color.White;
                            txtBufferIN.ReadOnly = false;

                            btnCapture.Enabled = true;
                            btnClear.Enabled = false;
                            btnSave.Enabled = false;
                            btnPrint.Enabled = false;

                        }

                    }

                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnCapture_Click(object sender, EventArgs e)
        {

            try
            {
                int weight;
                bool isNumeric = int.TryParse(txtLiveWeight.Text.Replace("KG", "").Trim(), out weight);

                if (isNumeric == true)
                {
                    if (weight > 0)
                    {
                        btnClear.Enabled = true;
                        btnSave.Enabled = true;
                        btnPrint.Enabled = false;

                        //tmrSimulateLiveWeight = false;

                        if (serialPort.IsOpen == true)
                        {
                            //tmrSimulateLiveWeight = false;

                            //serialPort.DiscardInBuffer();
                            //serialPort.DiscardOutBuffer();

                            //serialPort.DiscardInBuffer();serialPort.DataReceived -= SerialPort_DataReceived;
                            serialPort.Close();

                        }

                        btnCapture.Enabled = false;
                    }
                    else
                    {
                        MessageBox.Show("Invalid Weight", "Information", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Invalid Weight", "Information", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show("Clear captured weight", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    lblLiveWeight.Text = "-";

                    btnSave.Enabled = false;
                    btnPrint.Enabled = false;

                    txtBufferIN.Clear();

                    //tmrSimulateLiveWeight = true;

                    if (serialPort.IsOpen == false)
                    {
                        try
                        {
                            serialPort.Open();
                        }
                        catch { }
                    }

                    btnCapture.Enabled = true;
                    btnClear.Enabled = false;

                    Application.DoEvents();


                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaleWeighingModel saleWeighingModel = new SaleWeighingModel();

            string ticketNo = "";
            string dateFormat = "dd/MM/yyyy";
            DateTime ticketDate;

            string vehicleNo = "";

            string driverNRIC = "";
            string driverName = "";

            string originalDriverNRIC = "";

            string transporterCode = "";
            string transporterName = "";

            string customerCode = "";
            string customerName = "";

            string purchaseOrderNo = "";
            string deliveryOrderNo = "";

            string materialCode = "";
            string materialName = "";

            string destinationCode = "";
            string destinationName = "";

            string remarks = "";

            string deliveryScheduleMasterID = "";
            string deliveryScheduleDetailID = "";

            int inWeight = 0;
            DateTime inTime;
            bool isInWeighed = false;
            int outWeight = 0;
            DateTime outTime;
            bool isOutWeighed = false;
            int netWeight = 0;

            bool isSucceeded = false;

            ticketNo = txtTicketNo.Text.Trim().Replace("*", "");
            DateTime.TryParseExact(txtTicketDate.Text.Trim(), dateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out ticketDate);

            deliveryScheduleMasterID = txtDeliveryScheduleMasterID.Text.Trim();
            deliveryScheduleDetailID = txtDeliveryScheduleDetailID.Text.Trim();

            vehicleNo = txtVehicleNo.Text.Trim();

            if (cbxDriverNRIC.Visible == true)
            {
                driverNRIC = cbxDriverNRIC.Text.Trim();
            }
            else
            {
                driverNRIC = txtDriverNRIC.Text.Trim();
            }

            driverName = txtDriverName.Text.Trim();

            transporterCode = txtTransporterCode.Text.Trim();
            transporterName = txtTransporterName.Text.Trim();
            customerCode = txtCustomerCode.Text.Trim();
            customerName = txtCustomerName.Text.Trim();

            remarks = txtRemarks.Text.Trim();

            isContinueWeighIn = false;

            if (isTicketPendingOut == false)
            {
                // Weight IN
                purchaseOrderNo = cbxPurchaseOrderNo.Text.Trim();
                deliveryOrderNo = txtDeliveryOrderNo.Text.Trim();

                materialCode = cbxMaterialCode.Text.Trim();
                materialName = txtMaterialName.Text.Trim();

                destinationCode = cbxDestinationCode.Text.Trim();
                destinationName = txtDestinationName.Text.Trim();

                inWeight = Convert.ToInt32(txtLiveWeight.Text.Trim());
                inTime = DateTime.Now;
                isInWeighed = true;
                isOutWeighed = false;

                saleWeighingModel.ticketNo = ticketNo;
                saleWeighingModel.ticketDate = ticketDate;
                saleWeighingModel.deliveryScheduleMasterID = deliveryScheduleMasterID;
                saleWeighingModel.deliveryScheduleDetailID = deliveryScheduleDetailID;
                saleWeighingModel.remarks = remarks;
                saleWeighingModel.inWeight = inWeight;
                saleWeighingModel.inTime = inTime;
                saleWeighingModel.inWeighedBy = Globals.currentUserName;
                saleWeighingModel.isInWeighed = isInWeighed;
                saleWeighingModel.isOutWeighed = isOutWeighed;
                saleWeighingModel.isCancelled = false;

                isSucceeded = saleWeighingService.SaveInTicket(Globals.conn, saleWeighingModel);

                if (isSucceeded == true)
                {



                    originalDriverNRIC = txtOriginalDriverNRIC.Text;

                    if (driverNRIC != originalDriverNRIC)
                    {
                        // Driver change
                        saleDeliveryScheduleService.UpdateDeliveryScheduleMasterDriver(Globals.conn, deliveryScheduleMasterID, driverNRIC);
                    }

                    if (cbxDriverNRIC.Visible == true)
                    {
                        cbxDriverNRIC.Visible = false;
                        cbxDriverNRIC.Items.Clear();

                        txtDriverNRIC.Visible = true;
                        txtDriverNRIC.Text = driverNRIC;

                        chkChangeDriverNRIC.Visible = false;
                        chkChangeDriverNRIC.Checked = false;
                    }


                    txtRemarks.ReadOnly = true;
                    txtRemarks.BackColor = SystemColors.Info;

                    cbxPurchaseOrderNo.Visible = false;
                    txtPurchaseOrderNo.Visible = true;
                    txtPurchaseOrderNo.Text = purchaseOrderNo;

                    //cbxDeliveryOrderNo.Visible = false;
                    //txtDeliveryOrderNo.Visible = true;
                    //txtDeliveryOrderNo.Text = deliveryOrderNo;

                    txtDeliveryOrderNo.BackColor = SystemColors.Info;
                    txtDeliveryOrderNo.ReadOnly = true;

                    cbxMaterialCode.Visible = false;
                    txtMaterialCode.Visible = true;
                    txtMaterialCode.Text = materialCode;

                    cbxDestinationCode.Visible = false;
                    txtDestinationCode.Visible = true;
                    txtDestinationCode.Text = destinationCode;

                    //txtInWeight.Text = inWeight.ToString() + " " + "KG";
                    txtInWeight.Text = inWeight.ToString();
                    txtInTime.Text = inTime.ToString("HH:mm");

                    lblLiveWeight.Text = "-";

                    btnCapture.Enabled = false;
                    btnClear.Enabled = false;
                    btnPrint.Enabled = false;

                    btnCancel.Visible = false;
                    btnNext.Visible = true;
                    btnClose.Enabled = true;

                    btnSave.Enabled = false;

                    txtBufferIN.Clear();
                    //txtBufferIN.ReadOnly = true;
                    //txtBufferIN.BackColor = SystemColors.Info;

                    isContinueWeighIn = false;

                    saleDeliveryScheduleService.UpdateDeliveryScheduleDetailDeliveryOrderNo(Globals.conn, deliveryScheduleMasterID, deliveryScheduleDetailID, deliveryOrderNo);
                }


            }
            else
            {

                //Weigh OUT
                purchaseOrderNo = txtPurchaseOrderNo.Text.Trim();
                deliveryOrderNo = txtDeliveryOrderNo.Text.Trim();

                materialCode = txtMaterialCode.Text.Trim();
                materialName = txtMaterialName.Text.Trim();

                destinationCode = txtDestinationCode.Text.Trim();
                destinationName = txtDestinationName.Text.Trim();

                inWeight = Convert.ToInt32(txtInWeight.Text.Replace(" ", "").Replace("KG", "").Trim());
                outWeight = Convert.ToInt32(txtLiveWeight.Text.Trim());
                outTime = DateTime.Now;
                isOutWeighed = true;

                netWeight = outWeight - inWeight;

                saleWeighingModel.ticketNo = ticketNo;
                saleWeighingModel.deliveryScheduleMasterID = deliveryScheduleMasterID;
                saleWeighingModel.deliveryScheduleDetailID = deliveryScheduleDetailID;
                saleWeighingModel.remarks = remarks;
                saleWeighingModel.outWeight = outWeight;
                saleWeighingModel.outTime = outTime;
                saleWeighingModel.outWeighedBy = Globals.currentUserName;
                saleWeighingModel.isOutWeighed = isOutWeighed;
                saleWeighingModel.netWeight = netWeight;
                saleWeighingModel.isCancelled = false;

                isSucceeded = saleWeighingService.SaveOutTicket(Globals.conn, saleWeighingModel);

                if (isSucceeded == true)
                {
                    txtDeliveryOrderNo.BackColor = SystemColors.Info;
                    txtDeliveryOrderNo.ReadOnly = true;

                    txtRemarks.BackColor = SystemColors.Info;
                    txtRemarks.ReadOnly = true;

                    //txtOutWeight.Text = outWeight.ToString() + " " + "KG";
                    txtOutWeight.Text = outWeight.ToString();

                    txtOutTime.Text = outTime.ToString("HH:mm");

                    //txtNetWeight.Text = netWeight.ToString() + " " + "KG";
                    txtNetWeight.Text = netWeight.ToString();

                    txtOutWeighedBy.Text = Globals.currentUserName;

                    btnCapture.Enabled = false;
                    btnClear.Enabled = false;

                    //if (deliveryOrderNo != "")
                    //{
                    //    btnPrint.Enabled = true;
                    //}
                    //else
                    //{
                    //    btnPrint.Enabled = false;
                    //}

                    btnPrint.Enabled = true;

                    btnCancel.Visible = false;
                    btnNext.Visible = true;
                    btnClose.Enabled = true;

                    btnSave.Enabled = false;

                    isTicketPendingOut = false;

                    txtBufferIN.Clear();
                    //txtBufferIN.ReadOnly = true;
                    //txtBufferIN.BackColor = SystemColors.Info;

                    isContinueWeighIn = true;

                    saleDeliveryScheduleService.UpdateDeliveryScheduleDetailDeliveryOrderNo(Globals.conn, deliveryScheduleMasterID, deliveryScheduleDetailID, deliveryOrderNo);

                }

                // Update Schedule Document Status -> Completed
                saleDeliveryScheduleService.CheckAndUpdateStatus(Globals.conn, deliveryScheduleMasterID);

            }
        }

        private void txtLPRVehicleNo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtLPRVehicleNo_KeyDown(object sender, KeyEventArgs e)
        {
            string lprVehicleNo;

            if (e.KeyData == Keys.Enter)
            {
                lprVehicleNo = txtLPRVehicleNo.Text.Trim();
                txtLPRDetectionTime.Text = DateTime.Now.ToString("HH:mm");

                isManualInputVehicleNo = true;

                ValidateVehicleNo(lprVehicleNo, isManualInputVehicleNo);
            }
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

            string customerCode = "";
            string customerName = "";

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
            customerCode = txtCustomerCode.Text.Trim();
            customerName = txtCustomerName.Text.Trim();

            remarks = txtRemarks.Text.Trim();

            // Weight IN
            purchaseOrderNo = cbxPurchaseOrderNo.Text.Trim();
            deliveryOrderNo = txtDeliveryOrderNo.Text.Trim();

            materialCode = cbxMaterialCode.Text.Trim();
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
                weightTicketModel.supplierCustomerCode = customerCode;
                weightTicketModel.supplierCustomerName = customerName;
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

                frmCrystalReportViewer frmCrystalReportViewer = new frmCrystalReportViewer("SWT", weightTicketList);

                frmCrystalReportViewer.ShowDialog();
            }
            else
            {
                MessageBox.Show("Ticket can only be printed when Delivery Order No is available", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void txtBufferIN_TextChanged(object sender, EventArgs e)
        {
            String bufferIN = txtBufferIN.Text.Trim();

            txtLiveWeight.Text = bufferIN;
            lblLiveWeight.Text = bufferIN + " " + "KG";
        }



        private void tmrSimulateLiveWeight_Tick(object sender, EventArgs e)
        {
            //char[] outBuffer = new char[] { 212 };

            char[] outBuffer;

            try
            {
                if (isTicketPendingOut == false)
                {
                    outBuffer = new char[] { 'S', 'T', ',', 'G', 'S', ',', '+', '0', '0', '0', '2', '0', '1', '7', 'k', 'g', '\r', '\n' };

                    if (serialPort.IsOpen == true)
                    {
                        //"{212}{172}GS{172}+0000060{235}{231}{141}{LF}S"
                        //serialPort.WriteLine(outBuffer);

                        serialPort.Write(outBuffer, 0, outBuffer.Length);
                    }


                    Application.DoEvents();


                    outBuffer = new char[] { 'S', 'T', ',', 'G', 'S', ',', '+', '0', '0', '0', '2', '0', '1', '8', 'k', 'g', '\r', '\n' };

                    if (serialPort.IsOpen == true)
                    {
                        //"{212}{172}GS{172}+0000060{235}{231}{141}{LF}S"
                        //serialPort.WriteLine(outBuffer);

                        serialPort.Write(outBuffer, 0, outBuffer.Length);
                    }


                    Application.DoEvents();


                    outBuffer = new char[] { 'S', 'T', ',', 'G', 'S', ',', '+', '0', '0', '0', '2', '0', '1', '6', 'k', 'g', '\r', '\n' };



                    if (serialPort.IsOpen == true)
                    {
                        //"{212}{172}GS{172}+0000060{235}{231}{141}{LF}S"
                        //serialPort.WriteLine(outBuffer);

                        serialPort.Write(outBuffer, 0, outBuffer.Length);
                    }


                    Application.DoEvents();

                }
                else
                {


                    outBuffer = new char[] { 'S', 'T', ',', 'G', 'S', ',', '+', '0', '0', '0', '0', '9', '3', '8', 'k', 'g', '\r', '\n' };


                    if (serialPort.IsOpen == true)
                    {
                        //"{212}{172}GS{172}+0000060{235}{231}{141}{LF}S"
                        //serialPort.WriteLine(outBuffer);

                        serialPort.Write(outBuffer, 0, outBuffer.Length);
                    }


                    Application.DoEvents();


                    outBuffer = new char[] { 'S', 'T', ',', 'G', 'S', ',', '+', '0', '0', '0', '0', '9', '3', '9', 'k', 'g', '\r', '\n' };

                    if (serialPort.IsOpen == true)
                    {
                        //"{212}{172}GS{172}+0000060{235}{231}{141}{LF}S"
                        //serialPort.WriteLine(outBuffer);

                        serialPort.Write(outBuffer, 0, outBuffer.Length);
                    }


                    Application.DoEvents();


                    outBuffer = new char[] { 'S', 'T', ',', 'G', 'S', ',', '+', '0', '0', '0', '0', '9', '3', '8', 'k', 'g', '\r', '\n' };



                    if (serialPort.IsOpen == true)
                    {
                        //"{212}{172}GS{172}+0000060{235}{231}{141}{LF}S"
                        //serialPort.WriteLine(outBuffer);

                        serialPort.Write(outBuffer, 0, outBuffer.Length);
                    }

                    Application.DoEvents();
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            string lprVehicleNo;

            try
            {
                if (isContinueWeighIn == true)
                {
                    lprVehicleNo = txtLPRVehicleNo.Text.Trim();
                    ResetFormDisplayUI();
                    ValidateVehicleNo(lprVehicleNo, isManualInputVehicleNo);
                }
                else
                {
                    if (itos.SendDataToLPRDisplay(Globals.lprDisplayCOMSetting, " ", " ", 2) == true)
                    {
                        // 0 : Yellow, 1 : Red, 2 : Green
                        itos.SendDataToLPRDisplay(Globals.lprDisplayCOMSetting, "Sale", " ", 2);

                    }

                    ResetLPRDisplayUI();
                    ResetFormDisplayUI();

                    //CloseSerialPort();

                    if (serialPort.IsOpen == true)
                    {
                        serialPort.Close();
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void lblLiveWeight_Click(object sender, EventArgs e)
        {

        }



        private void chkManualInputVehicleNo_CheckedChanged(object sender, EventArgs e)
        {

            txtLPRVehicleNo.Clear();
            txtLPRDetectionTime.Clear();

            if (chkManualInputVehicleNo.Checked == true)
            {
                txtLPRVehicleNo.ReadOnly = false;
                txtLPRVehicleNo.BackColor = Color.White;
                txtLPRVehicleNo.Focus();

            }
            else
            {
                txtLPRVehicleNo.ReadOnly = true;
                txtLPRVehicleNo.BackColor = SystemColors.Info;
            }
        }

        private void chkChangeDriverNRIC_CheckedChanged(object sender, EventArgs e)
        {

            string customerCode = "";
            string transporterCode = "";

            string driverNRIC = "";
            string driverName = "";
            string driverContactNo = "";
            string driverStatus = "";

            if (chkChangeDriverNRIC.Checked == true)
            {
                lblCaption13.Text = "Driver NRIC* :";

                customerCode = txtCustomerCode.Text;
                transporterCode = txtTransporterCode.Text;
                driverNRIC = txtDriverNRIC.Text;

                txtDriverNRIC.Visible = false;
                cbxDriverNRIC.Visible = true;

                FilterDriverNRIC(customerCode, transporterCode, cbxDriverNRIC);

                if (cbxDriverNRIC.Items.Count > 0)
                {
                    int idx = cbxDriverNRIC.FindString(driverNRIC);
                    cbxDriverNRIC.SelectedIndex = idx;
                }

            }
            else
            {

                lblCaption13.Text = "Driver NRIC :";

                // Restore original
                txtDriverNRIC.Visible = true;
                cbxDriverNRIC.Visible = false;

                driverNRIC = txtOriginalDriverNRIC.Text;

                DataView dv = dtCustomerTransporterDriver.DefaultView;

                dv.RowFilter = $"DriverNRIC='{driverNRIC}'";

                foreach (DataRowView rowView in dv)
                {
                    driverName = rowView["DriverName"].ToString();
                    driverContactNo = rowView["DriverContactNo"].ToString();
                    driverStatus = rowView["DriverStatus"].ToString();

                }

                txtDriverName.Text = driverName;
                txtDriverContactNo.Text = driverContactNo;
                txtDriverStatus.Text = driverStatus;

            }
        }


        private void FilterDriverNRIC(String customerCode, String transporterCode, MTGCComboBox cbx)
        {

            cbx.Text = "";

            cbx.Enabled = false;
            cbx.Items.Clear();

            if (customerCode.Length > 0)
            {
                dtCustomerTransporterDriver = customerTransporterDriverService.ListCustomerTransporterDriver(Globals.conn, customerCode, transporterCode);
                DataView dvCustomerTransporterDriver = dtCustomerTransporterDriver.DefaultView;

                dvCustomerTransporterDriver.RowFilter = "IsActive=1";

                if (dvCustomerTransporterDriver.Count > 0)
                {
                    cbx.Enabled = true;
                    cbx.LoadingType = MTGCComboBox.CaricamentoCombo.DataTable;
                    cbx.SourceDataString = new string[2] { "DriverNRIC", "DriverName" };
                    cbx.SourceDataTable = dvCustomerTransporterDriver.ToTable();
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

        private void cbxDriverNRIC_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        private void cbxDriverNRIC_SelectedValueChanged(object sender, EventArgs e)
        {
            MTGCComboBox cbx = (MTGCComboBox)sender;

            string driverNRIC = "";
            string driverName = "";
            string driverContactNo = "";
            string driverStatus = "";

            MTGCComboBoxItem itm;
            itm = (MTGCComboBoxItem)cbx.SelectedItem;

            DataView dv = dtCustomerTransporterDriver.DefaultView;

            if (itm != null)
            {
                driverNRIC = itm.Col1.ToString();
                driverName = itm.Col2.ToString();

                dv.RowFilter = $"DriverNRIC='{driverNRIC}'";

                foreach (DataRowView rowView in dv)
                {
                    driverName = rowView["DriverName"].ToString();
                    driverContactNo = rowView["DriverContactNo"].ToString();
                    driverStatus = rowView["DriverStatus"].ToString();

                }

            }

            txtDriverName.Text = driverName;
            txtDriverContactNo.Text = driverContactNo;
            txtDriverStatus.Text = driverStatus;

        }

        private void txtBufferIN_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true; // Omit/cancel the non-numeric key press
            }
        }
    }
}
