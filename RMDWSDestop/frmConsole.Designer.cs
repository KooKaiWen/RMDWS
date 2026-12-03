
namespace RMDWSDesktop
{
    partial class frmConsole
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmConsole));
            this.menuConsole = new System.Windows.Forms.MenuStrip();
            this.tsFile = new System.Windows.Forms.ToolStripMenuItem();
            this.tsChangePassword = new System.Windows.Forms.ToolStripMenuItem();
            this.tsLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.tsEnd = new System.Windows.Forms.ToolStripMenuItem();
            this.tsPurchase = new System.Windows.Forms.ToolStripMenuItem();
            this.tsPurchaseDeliverySchedule = new System.Windows.Forms.ToolStripMenuItem();
            this.tsPurchaseWeighing = new System.Windows.Forms.ToolStripMenuItem();
            this.tsPurchaseWeightTicket = new System.Windows.Forms.ToolStripMenuItem();
            this.tsPurchaseWeightTicketListReprint = new System.Windows.Forms.ToolStripMenuItem();
            this.tsPurchaseWeightTicketAmendment = new System.Windows.Forms.ToolStripMenuItem();
            this.tsPurchaseWeightTicketCancellation = new System.Windows.Forms.ToolStripMenuItem();
            this.tsSale = new System.Windows.Forms.ToolStripMenuItem();
            this.tsSaleDeliverySchedule = new System.Windows.Forms.ToolStripMenuItem();
            this.tsSaleWeighing = new System.Windows.Forms.ToolStripMenuItem();
            this.tsSaleWeighingTicket = new System.Windows.Forms.ToolStripMenuItem();
            this.tsSaleWeightTicketListReprint = new System.Windows.Forms.ToolStripMenuItem();
            this.tsSaleWeightTicketAmendment = new System.Windows.Forms.ToolStripMenuItem();
            this.tsSaleWeightTicketCancellation = new System.Windows.Forms.ToolStripMenuItem();
            this.tSDeliveryOrder = new System.Windows.Forms.ToolStripMenuItem();
            this.tsReport = new System.Windows.Forms.ToolStripMenuItem();
            this.tsMasterList = new System.Windows.Forms.ToolStripMenuItem();
            this.tsSection01 = new System.Windows.Forms.ToolStripMenuItem();
            this.tsSupplier = new System.Windows.Forms.ToolStripMenuItem();
            this.tsSupplierTransporter = new System.Windows.Forms.ToolStripMenuItem();
            this.tsSupplierTransporterVehicle = new System.Windows.Forms.ToolStripMenuItem();
            this.tsSupplierTransporterDriver = new System.Windows.Forms.ToolStripMenuItem();
            this.tsPurchaseMaterial = new System.Windows.Forms.ToolStripMenuItem();
            this.tsSection02 = new System.Windows.Forms.ToolStripMenuItem();
            this.tsCustomer = new System.Windows.Forms.ToolStripMenuItem();
            this.tsCustomerTransporter = new System.Windows.Forms.ToolStripMenuItem();
            this.tsCustomerTransporterVehicle = new System.Windows.Forms.ToolStripMenuItem();
            this.tsCustomerTransporterDriver = new System.Windows.Forms.ToolStripMenuItem();
            this.tsSaleMaterial = new System.Windows.Forms.ToolStripMenuItem();
            this.tsOthers = new System.Windows.Forms.ToolStripMenuItem();
            this.tsUser = new System.Windows.Forms.ToolStripMenuItem();
            this.tcDeliveryPIC = new System.Windows.Forms.ToolStripMenuItem();
            this.tsDestination = new System.Windows.Forms.ToolStripMenuItem();
            this.tsSetting = new System.Windows.Forms.ToolStripMenuItem();
            this.txtLPRVehicleNo = new System.Windows.Forms.TextBox();
            this.menuConsole.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuConsole
            // 
            this.menuConsole.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuConsole.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuConsole.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsFile,
            this.tsPurchase,
            this.tsSale,
            this.tsReport,
            this.tsMasterList,
            this.tsSetting});
            this.menuConsole.Location = new System.Drawing.Point(0, 0);
            this.menuConsole.Name = "menuConsole";
            this.menuConsole.Size = new System.Drawing.Size(1070, 31);
            this.menuConsole.TabIndex = 1;
            this.menuConsole.Text = "menuStrip1";
            // 
            // tsFile
            // 
            this.tsFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsChangePassword,
            this.tsLogout,
            this.tsEnd});
            this.tsFile.Name = "tsFile";
            this.tsFile.Size = new System.Drawing.Size(49, 27);
            this.tsFile.Text = "File";
            // 
            // tsChangePassword
            // 
            this.tsChangePassword.Name = "tsChangePassword";
            this.tsChangePassword.Size = new System.Drawing.Size(228, 28);
            this.tsChangePassword.Text = "Change Password";
            this.tsChangePassword.Click += new System.EventHandler(this.tsChangePassword_Click);
            // 
            // tsLogout
            // 
            this.tsLogout.Name = "tsLogout";
            this.tsLogout.Size = new System.Drawing.Size(228, 28);
            this.tsLogout.Text = "Logout";
            this.tsLogout.Click += new System.EventHandler(this.tsLogout_Click);
            // 
            // tsEnd
            // 
            this.tsEnd.Name = "tsEnd";
            this.tsEnd.Size = new System.Drawing.Size(228, 28);
            this.tsEnd.Text = "End";
            this.tsEnd.Click += new System.EventHandler(this.tsEnd_Click);
            // 
            // tsPurchase
            // 
            this.tsPurchase.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsPurchaseDeliverySchedule,
            this.tsPurchaseWeighing,
            this.tsPurchaseWeightTicket});
            this.tsPurchase.Name = "tsPurchase";
            this.tsPurchase.Size = new System.Drawing.Size(93, 27);
            this.tsPurchase.Text = "Purchase";
            // 
            // tsPurchaseDeliverySchedule
            // 
            this.tsPurchaseDeliverySchedule.Name = "tsPurchaseDeliverySchedule";
            this.tsPurchaseDeliverySchedule.Size = new System.Drawing.Size(228, 28);
            this.tsPurchaseDeliverySchedule.Text = "Delivery Schedule";
            this.tsPurchaseDeliverySchedule.Click += new System.EventHandler(this.tsPurchaseDeliverySchedule_Click);
            // 
            // tsPurchaseWeighing
            // 
            this.tsPurchaseWeighing.Name = "tsPurchaseWeighing";
            this.tsPurchaseWeighing.Size = new System.Drawing.Size(228, 28);
            this.tsPurchaseWeighing.Text = "Weighing";
            this.tsPurchaseWeighing.Click += new System.EventHandler(this.tsPurchaseWeighing_Click);
            // 
            // tsPurchaseWeightTicket
            // 
            this.tsPurchaseWeightTicket.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsPurchaseWeightTicketListReprint,
            this.tsPurchaseWeightTicketAmendment,
            this.tsPurchaseWeightTicketCancellation});
            this.tsPurchaseWeightTicket.Name = "tsPurchaseWeightTicket";
            this.tsPurchaseWeightTicket.Size = new System.Drawing.Size(228, 28);
            this.tsPurchaseWeightTicket.Text = "Ticket";
            this.tsPurchaseWeightTicket.Click += new System.EventHandler(this.tsPurchaseWeightTicket_Click);
            // 
            // tsPurchaseWeightTicketListReprint
            // 
            this.tsPurchaseWeightTicketListReprint.Name = "tsPurchaseWeightTicketListReprint";
            this.tsPurchaseWeightTicketListReprint.Size = new System.Drawing.Size(189, 28);
            this.tsPurchaseWeightTicketListReprint.Text = "List";
            this.tsPurchaseWeightTicketListReprint.Click += new System.EventHandler(this.listReprintToolStripMenuItem_Click);
            // 
            // tsPurchaseWeightTicketAmendment
            // 
            this.tsPurchaseWeightTicketAmendment.Name = "tsPurchaseWeightTicketAmendment";
            this.tsPurchaseWeightTicketAmendment.Size = new System.Drawing.Size(189, 28);
            this.tsPurchaseWeightTicketAmendment.Text = "Amendment";
            this.tsPurchaseWeightTicketAmendment.Click += new System.EventHandler(this.tsPurchaseWeightTicketAmendment_Click);
            // 
            // tsPurchaseWeightTicketCancellation
            // 
            this.tsPurchaseWeightTicketCancellation.Name = "tsPurchaseWeightTicketCancellation";
            this.tsPurchaseWeightTicketCancellation.Size = new System.Drawing.Size(189, 28);
            this.tsPurchaseWeightTicketCancellation.Text = "Cancellation";
            this.tsPurchaseWeightTicketCancellation.Click += new System.EventHandler(this.tsPurchaseWeightTicketCancellation_Click);
            // 
            // tsSale
            // 
            this.tsSale.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsSaleDeliverySchedule,
            this.tsSaleWeighing,
            this.tsSaleWeighingTicket,
            this.tSDeliveryOrder});
            this.tsSale.Name = "tsSale";
            this.tsSale.Size = new System.Drawing.Size(55, 27);
            this.tsSale.Text = "Sale";
            // 
            // tsSaleDeliverySchedule
            // 
            this.tsSaleDeliverySchedule.Name = "tsSaleDeliverySchedule";
            this.tsSaleDeliverySchedule.Size = new System.Drawing.Size(228, 28);
            this.tsSaleDeliverySchedule.Text = "Delivery Schedule";
            this.tsSaleDeliverySchedule.Click += new System.EventHandler(this.tsSaleDeliverySchedule_Click);
            // 
            // tsSaleWeighing
            // 
            this.tsSaleWeighing.Name = "tsSaleWeighing";
            this.tsSaleWeighing.Size = new System.Drawing.Size(228, 28);
            this.tsSaleWeighing.Text = "Weighing";
            this.tsSaleWeighing.Click += new System.EventHandler(this.tsSaleWeighing_Click);
            // 
            // tsSaleWeighingTicket
            // 
            this.tsSaleWeighingTicket.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsSaleWeightTicketListReprint,
            this.tsSaleWeightTicketAmendment,
            this.tsSaleWeightTicketCancellation});
            this.tsSaleWeighingTicket.Name = "tsSaleWeighingTicket";
            this.tsSaleWeighingTicket.Size = new System.Drawing.Size(228, 28);
            this.tsSaleWeighingTicket.Text = "Ticket";
            // 
            // tsSaleWeightTicketListReprint
            // 
            this.tsSaleWeightTicketListReprint.Name = "tsSaleWeightTicketListReprint";
            this.tsSaleWeightTicketListReprint.Size = new System.Drawing.Size(189, 28);
            this.tsSaleWeightTicketListReprint.Text = "List";
            this.tsSaleWeightTicketListReprint.Click += new System.EventHandler(this.tsSaleWeightTicketListReprint_Click);
            // 
            // tsSaleWeightTicketAmendment
            // 
            this.tsSaleWeightTicketAmendment.Name = "tsSaleWeightTicketAmendment";
            this.tsSaleWeightTicketAmendment.Size = new System.Drawing.Size(189, 28);
            this.tsSaleWeightTicketAmendment.Text = "Amendment";
            this.tsSaleWeightTicketAmendment.Click += new System.EventHandler(this.tsSaleWeightTicketAmendment_Click);
            // 
            // tsSaleWeightTicketCancellation
            // 
            this.tsSaleWeightTicketCancellation.Name = "tsSaleWeightTicketCancellation";
            this.tsSaleWeightTicketCancellation.Size = new System.Drawing.Size(189, 28);
            this.tsSaleWeightTicketCancellation.Text = "Cancellation";
            this.tsSaleWeightTicketCancellation.Click += new System.EventHandler(this.tsSaleWeightTicketCancellation_Click);
            // 
            // tSDeliveryOrder
            // 
            this.tSDeliveryOrder.Name = "tSDeliveryOrder";
            this.tSDeliveryOrder.Size = new System.Drawing.Size(228, 28);
            this.tSDeliveryOrder.Text = "Delivery Order";
            this.tSDeliveryOrder.Click += new System.EventHandler(this.tSDeliveryOrder_Click);
            // 
            // tsReport
            // 
            this.tsReport.Name = "tsReport";
            this.tsReport.Size = new System.Drawing.Size(75, 27);
            this.tsReport.Text = "Report";
            this.tsReport.Visible = false;
            // 
            // tsMasterList
            // 
            this.tsMasterList.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsSection01,
            this.tsSupplier,
            this.tsSupplierTransporter,
            this.tsSupplierTransporterVehicle,
            this.tsSupplierTransporterDriver,
            this.tsPurchaseMaterial,
            this.tsSection02,
            this.tsCustomer,
            this.tsCustomerTransporter,
            this.tsCustomerTransporterVehicle,
            this.tsCustomerTransporterDriver,
            this.tsSaleMaterial,
            this.tsOthers,
            this.tsUser,
            this.tcDeliveryPIC,
            this.tsDestination});
            this.tsMasterList.Name = "tsMasterList";
            this.tsMasterList.Size = new System.Drawing.Size(106, 27);
            this.tsMasterList.Text = "Master List";
            // 
            // tsSection01
            // 
            this.tsSection01.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.tsSection01.ForeColor = System.Drawing.Color.White;
            this.tsSection01.Name = "tsSection01";
            this.tsSection01.ShowShortcutKeys = false;
            this.tsSection01.Size = new System.Drawing.Size(185, 28);
            this.tsSection01.Text = "Purchase";
            this.tsSection01.TextDirection = System.Windows.Forms.ToolStripTextDirection.Horizontal;
            this.tsSection01.Click += new System.EventHandler(this.tsPurchase_Click);
            // 
            // tsSupplier
            // 
            this.tsSupplier.Name = "tsSupplier";
            this.tsSupplier.Size = new System.Drawing.Size(185, 28);
            this.tsSupplier.Text = "Supplier";
            this.tsSupplier.Click += new System.EventHandler(this.tsSupplier_Click);
            // 
            // tsSupplierTransporter
            // 
            this.tsSupplierTransporter.Name = "tsSupplierTransporter";
            this.tsSupplierTransporter.Size = new System.Drawing.Size(185, 28);
            this.tsSupplierTransporter.Text = "Transporter";
            this.tsSupplierTransporter.Click += new System.EventHandler(this.tsSupplierTransporter_Click);
            // 
            // tsSupplierTransporterVehicle
            // 
            this.tsSupplierTransporterVehicle.Name = "tsSupplierTransporterVehicle";
            this.tsSupplierTransporterVehicle.Size = new System.Drawing.Size(185, 28);
            this.tsSupplierTransporterVehicle.Text = "Vehicle";
            this.tsSupplierTransporterVehicle.Click += new System.EventHandler(this.tsSupplierTransporterVehicle_Click);
            // 
            // tsSupplierTransporterDriver
            // 
            this.tsSupplierTransporterDriver.Name = "tsSupplierTransporterDriver";
            this.tsSupplierTransporterDriver.Size = new System.Drawing.Size(185, 28);
            this.tsSupplierTransporterDriver.Text = "Driver";
            this.tsSupplierTransporterDriver.Click += new System.EventHandler(this.tsSupplierTransporterDriver_Click);
            // 
            // tsPurchaseMaterial
            // 
            this.tsPurchaseMaterial.Name = "tsPurchaseMaterial";
            this.tsPurchaseMaterial.Size = new System.Drawing.Size(185, 28);
            this.tsPurchaseMaterial.Text = "Material";
            this.tsPurchaseMaterial.Click += new System.EventHandler(this.tsPurchaseMaterial_Click);
            // 
            // tsSection02
            // 
            this.tsSection02.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.tsSection02.ForeColor = System.Drawing.Color.White;
            this.tsSection02.Name = "tsSection02";
            this.tsSection02.ShowShortcutKeys = false;
            this.tsSection02.Size = new System.Drawing.Size(185, 28);
            this.tsSection02.Text = "Sale";
            this.tsSection02.Click += new System.EventHandler(this.tsSale_Click);
            // 
            // tsCustomer
            // 
            this.tsCustomer.Name = "tsCustomer";
            this.tsCustomer.Size = new System.Drawing.Size(185, 28);
            this.tsCustomer.Text = "Customer";
            this.tsCustomer.Click += new System.EventHandler(this.tsCustomer_Click);
            // 
            // tsCustomerTransporter
            // 
            this.tsCustomerTransporter.Name = "tsCustomerTransporter";
            this.tsCustomerTransporter.Size = new System.Drawing.Size(185, 28);
            this.tsCustomerTransporter.Text = "Transporter";
            this.tsCustomerTransporter.Click += new System.EventHandler(this.tsCustomerTransporter_Click);
            // 
            // tsCustomerTransporterVehicle
            // 
            this.tsCustomerTransporterVehicle.Name = "tsCustomerTransporterVehicle";
            this.tsCustomerTransporterVehicle.Size = new System.Drawing.Size(185, 28);
            this.tsCustomerTransporterVehicle.Text = "Vehicle";
            this.tsCustomerTransporterVehicle.Click += new System.EventHandler(this.tsCustomerTransporterVehicle_Click);
            // 
            // tsCustomerTransporterDriver
            // 
            this.tsCustomerTransporterDriver.Name = "tsCustomerTransporterDriver";
            this.tsCustomerTransporterDriver.Size = new System.Drawing.Size(185, 28);
            this.tsCustomerTransporterDriver.Text = "Driver";
            this.tsCustomerTransporterDriver.Click += new System.EventHandler(this.tsCustomerTransporterDriver_Click);
            // 
            // tsSaleMaterial
            // 
            this.tsSaleMaterial.Name = "tsSaleMaterial";
            this.tsSaleMaterial.Size = new System.Drawing.Size(185, 28);
            this.tsSaleMaterial.Text = "Material";
            this.tsSaleMaterial.Click += new System.EventHandler(this.tsSaleMaterial_Click);
            // 
            // tsOthers
            // 
            this.tsOthers.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.tsOthers.ForeColor = System.Drawing.Color.White;
            this.tsOthers.Name = "tsOthers";
            this.tsOthers.ShowShortcutKeys = false;
            this.tsOthers.Size = new System.Drawing.Size(185, 28);
            this.tsOthers.Text = "Others";
            this.tsOthers.Click += new System.EventHandler(this.tsOthers_Click);
            // 
            // tsUser
            // 
            this.tsUser.Name = "tsUser";
            this.tsUser.Size = new System.Drawing.Size(185, 28);
            this.tsUser.Text = "User";
            this.tsUser.Click += new System.EventHandler(this.tsUser_Click);
            // 
            // tcDeliveryPIC
            // 
            this.tcDeliveryPIC.Name = "tcDeliveryPIC";
            this.tcDeliveryPIC.Size = new System.Drawing.Size(185, 28);
            this.tcDeliveryPIC.Text = "Delivery PIC";
            this.tcDeliveryPIC.Click += new System.EventHandler(this.tcDeliveryPIC_Click);
            // 
            // tsDestination
            // 
            this.tsDestination.Name = "tsDestination";
            this.tsDestination.Size = new System.Drawing.Size(185, 28);
            this.tsDestination.Text = "Destination";
            this.tsDestination.Click += new System.EventHandler(this.tsDestination_Click);
            // 
            // tsSetting
            // 
            this.tsSetting.Name = "tsSetting";
            this.tsSetting.Size = new System.Drawing.Size(78, 27);
            this.tsSetting.Text = "Setting";
            this.tsSetting.Visible = false;
            this.tsSetting.Click += new System.EventHandler(this.tsSetting_Click);
            // 
            // txtLPRVehicleNo
            // 
            this.txtLPRVehicleNo.Location = new System.Drawing.Point(0, 38);
            this.txtLPRVehicleNo.Name = "txtLPRVehicleNo";
            this.txtLPRVehicleNo.Size = new System.Drawing.Size(124, 26);
            this.txtLPRVehicleNo.TabIndex = 3;
            this.txtLPRVehicleNo.Visible = false;
            this.txtLPRVehicleNo.TextChanged += new System.EventHandler(this.txtVehicleNoFromLPR_TextChanged);
            // 
            // frmConsole
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ClientSize = new System.Drawing.Size(1070, 623);
            this.Controls.Add(this.txtLPRVehicleNo);
            this.Controls.Add(this.menuConsole);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuConsole;
            this.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Name = "frmConsole";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RMD Weighing System Desktop";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmConsole_Closing);
            this.Load += new System.EventHandler(this.frmConsole_Load);
            this.menuConsole.ResumeLayout(false);
            this.menuConsole.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuConsole;
        private System.Windows.Forms.ToolStripMenuItem tsFile;
        private System.Windows.Forms.ToolStripMenuItem tsLogout;
        private System.Windows.Forms.ToolStripMenuItem tsMasterList;
        private System.Windows.Forms.ToolStripMenuItem tsUser;
        private System.Windows.Forms.ToolStripMenuItem tsCustomer;
        private System.Windows.Forms.ToolStripMenuItem tsSupplier;
        private System.Windows.Forms.ToolStripMenuItem tsSaleMaterial;
        private System.Windows.Forms.ToolStripMenuItem tsPurchaseMaterial;
        private System.Windows.Forms.ToolStripMenuItem tsDestination;
        private System.Windows.Forms.ToolStripMenuItem tsSupplierTransporter;
        private System.Windows.Forms.ToolStripMenuItem tsSetting;
        private System.Windows.Forms.ToolStripMenuItem endToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tsEnd;
        private System.Windows.Forms.ToolStripMenuItem tsSection01;
        private System.Windows.Forms.ToolStripMenuItem tsSection02;
        private System.Windows.Forms.ToolStripMenuItem tsOthers;
        private System.Windows.Forms.ToolStripMenuItem tsSupplierTransporterDriver;
        private System.Windows.Forms.ToolStripMenuItem tsSupplierTransporterVehicle;
        private System.Windows.Forms.ToolStripMenuItem tsCustomerTransporter;
        private System.Windows.Forms.ToolStripMenuItem tsCustomerTransporterVehicle;
        private System.Windows.Forms.ToolStripMenuItem tsCustomerTransporterDriver;
        private System.Windows.Forms.ToolStripMenuItem tsPurchase;
        private System.Windows.Forms.ToolStripMenuItem tsPurchaseDeliverySchedule;
        private System.Windows.Forms.ToolStripMenuItem tsPurchaseWeighing;
        private System.Windows.Forms.ToolStripMenuItem tsSale;
        private System.Windows.Forms.ToolStripMenuItem tsSaleWeighing;
        private System.Windows.Forms.ToolStripMenuItem tsPurchaseWeightTicket;
        private System.Windows.Forms.ToolStripMenuItem tsSaleWeighingTicket;
        private System.Windows.Forms.ToolStripMenuItem tsReport;
        private System.Windows.Forms.TextBox txtLPRVehicleNo;
        private System.Windows.Forms.ToolStripMenuItem tsPurchaseWeightTicketListReprint;
        private System.Windows.Forms.ToolStripMenuItem tsPurchaseWeightTicketCancellation;
        private System.Windows.Forms.ToolStripMenuItem tsSaleDeliverySchedule;
        private System.Windows.Forms.ToolStripMenuItem tsSaleWeightTicketListReprint;
        private System.Windows.Forms.ToolStripMenuItem tsSaleWeightTicketCancellation;
        private System.Windows.Forms.ToolStripMenuItem tsChangePassword;
        private System.Windows.Forms.ToolStripMenuItem tcDeliveryPIC;
        private System.Windows.Forms.ToolStripMenuItem tsPurchaseWeightTicketAmendment;
        private System.Windows.Forms.ToolStripMenuItem tsSaleWeightTicketAmendment;
        private System.Windows.Forms.ToolStripMenuItem tSDeliveryOrder;
    }
}

