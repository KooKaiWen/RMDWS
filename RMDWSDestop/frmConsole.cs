using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.AspNetCore.SignalR.Client;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RMDWSDesktop.Services;

using RMDWSLib;

namespace RMDWSDesktop
{
    public partial class frmConsole : Form
    {
        private HubConnection lprHub;
        public bool isUserAuthenticated = false;

        //private LPRService lprService = new LPRService();

        private ITOS itos = new ITOS();

        public frmConsole()
        {
            InitializeComponent();

            tsSection01.MouseHover += new EventHandler(tsPurchase_MouseHover);
        }

        private void tsPurchase_MouseHover(object sender, EventArgs e)
        {
            // Safely cast sender back to ToolStripMenuItem
            //ToolStripMenuItem menuItem = sender as ToolStripMenuItem;

            //if (menuItem != null)
            //{
            //    // Add your custom logic here
            //    menuItem.BackColor = Color.LightBlue;
            //}
        }

        private void tsLogout_Click(object sender, EventArgs e)
        {

            DialogResult = MessageBox.Show("Logout", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);


            if (DialogResult == DialogResult.Yes)
            {
                frmLogin frm = new frmLogin();

                if (isUserAuthenticated == false)
                {
                    //frm.MdiParent = this;
                    frm.ShowDialog(this);
                }
            }
        }



        private void tsSaleMaterial_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmSaleMaterial>();
        }

        public Image ByteArrayToImage(byte[] byteArrayIn)
        {
            MemoryStream ms = new MemoryStream(byteArrayIn);
            Image returnImage = Image.FromStream(ms); //  <-- Error here
            return returnImage;
        }

        private void frmConsole_Load(object sender, EventArgs e)
        {

            // Set background color

            Globals.conn = Properties.Settings.Default.DBConnStr;
            Globals.lprAPIServerIP = Properties.Settings.Default.LPRAPIServerIP;
            Globals.lprDisplayCOMSetting = Properties.Settings.Default.LPRDisplayCOMSetting;
            Globals.barrierGateCOMSetting = Properties.Settings.Default.BarrierGateCOMSetting;
            Globals.barrierGateRelay = Properties.Settings.Default.BarrierGateRelay;
            Globals.weigherCOMSetting = Properties.Settings.Default.WeigherCOMSetting;
            Globals.trafficeLightCOMSetting = Properties.Settings.Default.TrafficLightCOMSetting;
            Globals.isAllowedManualWeightInput = Properties.Settings.Default.IsAllowedManualInputWeight;

            foreach (Control ctl in this.Controls)
            {
                if (ctl is MdiClient)
                {
                    //ctl.BackgroundImage = ByteArrayToImage(Properties.Resources.MCFLogo);

                    ctl.BackgroundImageLayout = ImageLayout.Center;

                    ctl.BackColor = Color.Black;

                    break;
                }
            }


            frmLogin frm = new frmLogin();

            if (isUserAuthenticated == false)
            {
                //EstablishSignalR();
                frm.ShowDialog(this);
            }


            if (itos.SendDataToLPRDisplay(Globals.lprDisplayCOMSetting, " ", " ", 2) == true)
            {
                itos.SendDataToLPRDisplay(Globals.lprDisplayCOMSetting, "Welcome To MCF RMD", " ", 2);
            }


        }


        private async void EstablishSignalR()
        {
            lprHub = new HubConnectionBuilder()

           .WithUrl($"http://{Globals.lprAPIServerIP}:8082/LprHub")
           .WithAutomaticReconnect() // Keeps the WinForm client resilient
           .Build();

            lprHub.On<string, string>("ReceiveMessage", (user, message) =>
            {
                if (txtLPRVehicleNo.InvokeRequired)
                {
                    if (txtLPRVehicleNo != null && !txtLPRVehicleNo.IsDisposed && txtLPRVehicleNo.IsHandleCreated)
                    {
                        txtLPRVehicleNo.Invoke(new Action(() =>
                        {
                            var json = JObject.Parse(message);

                            var plateInfo = json["AlarmInfoPlate"]["result"]["PlateResult"]["license"];
                            var timeInfo = json["AlarmInfoPlate"]["result"]["PlateResult"]["start_time"];
                            var ctrlTypeInfo = json["AlarmInfoPlate"]["result"]["PlateResult"]["gioouts"][0]["ctrltype"];

                            txtLPRVehicleNo.Text = plateInfo.ToString();

                        }));
                    }

                }
                else
                {
                    txtLPRVehicleNo.Text = message;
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

        private async void frmConsole_Closing(object sender, FormClosingEventArgs e)
        {
            if (lprHub != null)
            {
                await lprHub.StopAsync();
                await lprHub.DisposeAsync();
            }
        }

        //private async void btnSendSignalR_Click(object sender, EventArgs e)
        //{
        //    // 4. Send payloads utilizing SendAsync
        //    if (_connection.State == HubConnectionState.Connected)
        //    {
        //        await _connection.SendAsync("SendMessage", "WinFormUser", txtInput.Text);
        //        txtInput.Clear();
        //    }
        //}

        private void tsEnd_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("End program ?", "Question", MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void tsUser_Click(object sender, EventArgs e)
        {

            OpenChildForm<frmUserList>();

        }

        private void tsSupplier_Click(object sender, EventArgs e)
        {

            OpenChildForm<frmSupplierList>();
        }

        private void tsCustomer_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmCustomerList>();
        }

        private void tsDestination_Click(object sender, EventArgs e)
        {

            OpenChildForm<frmDestinationList>();
        }

        private void tsPurchaseMaterial_Click(object sender, EventArgs e)
        {

            OpenChildForm<frmPurchaseMaterial>();
        }

        private void tsPurchase_Click(object sender, EventArgs e)
        {
            return;
        }

        private void tsSale_Click(object sender, EventArgs e)
        {
            return;
        }

        private void tsOthers_Click(object sender, EventArgs e)
        {
            return;
        }

        private void tsSupplierTransporter_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmSupplierTransporter>();
        }


        private void tsSupplierTransporterDriver_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmSupplierTransporterDriver>();
        }

        private void tsSupplierTransporterVehicle_Click(object sender, EventArgs e)
        {

            OpenChildForm<frmSupplierTransporterVehicle>();

        }

        private void tsCustomerTransporter_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmCustomerTransporter>();
        }

        private void tsCustomerTransporterDriver_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmCustomerTransporterDriver>();
        }

        private void tsCustomerTransporterVehicle_Click(object sender, EventArgs e)
        {

            OpenChildForm<frmCustomerTransporterVehicle>();
        }

        private void tsPurchaseDeliverySchedule_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmPurchaseDeliverySchedule>();
        }

        private void OpenChildForm<T>() where T : Form, new()
        {
            // Search the collection for an already open instance of the form type
            foreach (Form openForm in Application.OpenForms)
            {
                if (openForm is T)
                {
                    // Restore form if it is minimized
                    if (openForm.WindowState == FormWindowState.Minimized)
                    {
                        openForm.WindowState = FormWindowState.Normal;
                    }

                    // Bring the existing instance to focus
                    openForm.Activate();
                    return;
                }
            }

            // No existing instance found; create and show a new one
            T newForm = new T();
            newForm.MdiParent = this;
            newForm.Show();
        }

        private void txtVehicleNoFromLPR_TextChanged(object sender, EventArgs e)
        {

        }

        private void tsPurchaseWeighing_Click(object sender, EventArgs e)
        {
            bool isSaleWeighingOpened = false;

            foreach (Form openForm in Application.OpenForms)
            {
                if (openForm is frmSaleWeighing)
                {
                    isSaleWeighingOpened = true;
                    break;
                }
            }

            if (isSaleWeighingOpened == false)
            {
                OpenChildForm<frmPurchaseWeighing>();
            }
            else
            {
                MessageBox.Show("Please close the Sale Weighing Screen first", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void tsPurchaseWeightTicket_Click(object sender, EventArgs e)
        {

        }

        private void listReprintToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmPurchaseWeightTicket>();
        }

        private void tsPurchaseWeightTicketCancellation_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmPurchaseWeightTicketCancellation>();
        }

        private void tsSaleDeliverySchedule_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmSaleDeliverySchedule>();
        }

        private void tsSaleWeighing_Click(object sender, EventArgs e)
        {
            bool isPurchaseWeighingOpened = false;

            foreach (Form openForm in Application.OpenForms)
            {
                if (openForm is frmPurchaseWeighing)
                {
                    isPurchaseWeighingOpened = true;
                    break;
                }
            }

            if (isPurchaseWeighingOpened == false)
            {
                OpenChildForm<frmSaleWeighing>();
            }
            else
            {
                MessageBox.Show("Please close the Purchase Weighing Screen first", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void tsSaleWeightTicketListReprint_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmSaleWeightTicket>();
        }

        private void tsSaleWeightTicketCancellation_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmSaleWeightTicketCancellation>();
        }

        private void tsChangePassword_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmChangePassword>();
        }

        private void tsAbout_Click(object sender, EventArgs e)
        {
            DialogResult = MessageBox.Show("About", "Software Built : 1.0.0", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void tcDeliveryPIC_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmDeliveryPICList>();
        }

        private void tsPurchaseWeightTicketAmendment_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmPurchaseWeightTicketAmendment>();
        }

        private void tsSaleWeightTicketAmendment_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmSaleWeightTicketAmendment>();
        }

        private void tsSetting_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmSetting>();
        }

        private void tSDeliveryOrder_Click(object sender, EventArgs e)
        {
            OpenChildForm<frmDeliveryOrder>();
        }
    }
}
