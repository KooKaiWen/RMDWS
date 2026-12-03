namespace RMDWSDesktop
{
    partial class frmPurchaseDeliverySchedule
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblFunction = new System.Windows.Forms.Label();
            this.pnlList = new System.Windows.Forms.Panel();
            this.lblMaterialRowCount = new System.Windows.Forms.Label();
            this.lblSubFunction = new System.Windows.Forms.Label();
            this.dgViewDetail = new System.Windows.Forms.DataGridView();
            this.colDeliveryScheduleDetailID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeliveryStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPurchaseOrder = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeliveryOrder = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaterialDeliveryScheduleMasterID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaterialCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaterialName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDestinationCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDestinationName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTicketNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIsTicketCompleted = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colIsInWeighed = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colIsOutWeighed = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.lblRowCount = new System.Windows.Forms.Label();
            this.lblListCaption01 = new System.Windows.Forms.Label();
            this.txtKeyword = new System.Windows.Forms.TextBox();
            this.dgViewMaster = new System.Windows.Forms.DataGridView();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeliveryScheduleMasterID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeliveryDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeliveryDateRemarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeliveryPICContactID1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeliveryPICContactName1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeliveryPICContactNo1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeliveryPICContactID2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeliveryPICContactName2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeliveryPICContactNo2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSupplierCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSupplierName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSupplierContactPerson = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSupplierContactNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTransporterCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTransporterName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVehicleNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDriverNRIC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDriverName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDriverContactNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDriverStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOriginalDriverNRIC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRemarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCreatedOn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCreatedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUpdatedOn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUpdatedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIsCancelled = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCancelledOn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCancelledBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnModeList = new System.Windows.Forms.Button();
            this.btnModeDelete = new System.Windows.Forms.Button();
            this.btnModeEdit = new System.Windows.Forms.Button();
            this.btnModeAdd = new System.Windows.Forms.Button();
            this.pnlAdd = new System.Windows.Forms.Panel();
            this.gbxAdd = new System.Windows.Forms.GroupBox();
            this.txtAddDeliveryPICContactID2 = new System.Windows.Forms.TextBox();
            this.txtAddDeliveryPICContactID1 = new System.Windows.Forms.TextBox();
            this.txtAddDeliveryPICContactNo2 = new System.Windows.Forms.TextBox();
            this.txtAddDeliveryPICContactNo1 = new System.Windows.Forms.TextBox();
            this.cbxAddDeliveryPICContactName2 = new MTGCComboBox();
            this.cbxAddDeliveryPICContactName1 = new MTGCComboBox();
            this.lblAddCaption26 = new System.Windows.Forms.Label();
            this.lblAddCaption25 = new System.Windows.Forms.Label();
            this.btnAddCancel = new System.Windows.Forms.Button();
            this.txtAddDriverContactNo = new System.Windows.Forms.TextBox();
            this.lblAddCaption05 = new System.Windows.Forms.Label();
            this.btnAddSave = new System.Windows.Forms.Button();
            this.cbxAddVehicleNo = new MTGCComboBox();
            this.lblAddCaption16 = new System.Windows.Forms.Label();
            this.cbxAddSupplierCode = new MTGCComboBox();
            this.cbxAddDriverNRIC = new MTGCComboBox();
            this.txtAddDriverStatus = new System.Windows.Forms.TextBox();
            this.lblAddCaption14 = new System.Windows.Forms.Label();
            this.txtAddDeliveryDateRemarks = new System.Windows.Forms.TextBox();
            this.lblAddCaption13 = new System.Windows.Forms.Label();
            this.dtpAddDeliveryDate = new System.Windows.Forms.DateTimePicker();
            this.lblAddCaption12 = new System.Windows.Forms.Label();
            this.txtAddCreatedOn = new System.Windows.Forms.TextBox();
            this.txtAddDeliveryScheduleMasterID = new System.Windows.Forms.TextBox();
            this.lblAddCaption11 = new System.Windows.Forms.Label();
            this.lblAddCaption10 = new System.Windows.Forms.Label();
            this.txtAddTransporterName = new System.Windows.Forms.TextBox();
            this.lblAddCaption09 = new System.Windows.Forms.Label();
            this.txtAddSupplierName = new System.Windows.Forms.TextBox();
            this.lblAddCaption08 = new System.Windows.Forms.Label();
            this.lblAddCaption07 = new System.Windows.Forms.Label();
            this.lblAddCaption06 = new System.Windows.Forms.Label();
            this.txtAddRemarks = new System.Windows.Forms.TextBox();
            this.lblAddCaption04 = new System.Windows.Forms.Label();
            this.lblAddCaption02 = new System.Windows.Forms.Label();
            this.lblAddCaption01 = new System.Windows.Forms.Label();
            this.txtAddDriverName = new System.Windows.Forms.TextBox();
            this.lblAddCaption03 = new System.Windows.Forms.Label();
            this.pnlAddDeliveryMaterial = new System.Windows.Forms.Panel();
            this.lblAddMaterialRowCount = new System.Windows.Forms.Label();
            this.btnAddDeliveryMaterialList = new System.Windows.Forms.Button();
            this.lblAddCaption18 = new System.Windows.Forms.Label();
            this.btnAddDeliveryMaterialAdd = new System.Windows.Forms.Button();
            this.pnlAddDeliveryMaterialList = new System.Windows.Forms.Panel();
            this.dgViewAddDeliveryMaterial = new System.Windows.Forms.DataGridView();
            this.colAddRemove = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colAddDeliveryScheduleDetailID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAddDeliveryScheduleMasterID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAddPurchaseOrderNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAddDeliveryOrderNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAddMaterialCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAddMaterialName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAddDestinationCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAddDestinationName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAddTicketNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAddIsCompleted = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colAddIsInWeighed = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colAddIsOutWeighed = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.pnlAddDeliveryMaterialAdd = new System.Windows.Forms.Panel();
            this.btnAddDeliveryMaterialSave = new System.Windows.Forms.Button();
            this.cbxAddDestinationCode = new MTGCComboBox();
            this.cbxAddMaterialCode = new MTGCComboBox();
            this.txtAddDestinationName = new System.Windows.Forms.TextBox();
            this.txtAddMaterialName = new System.Windows.Forms.TextBox();
            this.lblAddCaption24 = new System.Windows.Forms.Label();
            this.lblAddCaption22 = new System.Windows.Forms.Label();
            this.lblAddCaption23 = new System.Windows.Forms.Label();
            this.lblAddCaption21 = new System.Windows.Forms.Label();
            this.txtAddDeliveryOrderNo = new System.Windows.Forms.TextBox();
            this.lblAddCaption20 = new System.Windows.Forms.Label();
            this.txtAddPurchaseOrderNo = new System.Windows.Forms.TextBox();
            this.lblAddCaption19 = new System.Windows.Forms.Label();
            this.cbxAddTransporterCode = new MTGCComboBox();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlDelete = new System.Windows.Forms.Panel();
            this.gbxDelete = new System.Windows.Forms.GroupBox();
            this.txtDeleteDeliveryPICContactID2 = new System.Windows.Forms.TextBox();
            this.txtDeleteDeliveryPICContactID1 = new System.Windows.Forms.TextBox();
            this.txtDeleteDeliveryPICContactNo2 = new System.Windows.Forms.TextBox();
            this.txtDeleteDeliveryPICContactNo1 = new System.Windows.Forms.TextBox();
            this.lblDeleteCaption22 = new System.Windows.Forms.Label();
            this.txtDeleteDeliveryPICContactName2 = new System.Windows.Forms.TextBox();
            this.lblDeleteCaption21 = new System.Windows.Forms.Label();
            this.txtDeleteCancellationReason = new System.Windows.Forms.TextBox();
            this.btnDeleteCancel = new System.Windows.Forms.Button();
            this.lblDeleteCaption15 = new System.Windows.Forms.Label();
            this.btnDeleteConfirm = new System.Windows.Forms.Button();
            this.lblDeleteCaption11 = new System.Windows.Forms.Label();
            this.txtDeleteDriverStatus = new System.Windows.Forms.TextBox();
            this.lblDeleteCaption05 = new System.Windows.Forms.Label();
            this.lblDeleteCaption04 = new System.Windows.Forms.Label();
            this.lblDeleteCaption03 = new System.Windows.Forms.Label();
            this.txtDeleteCreatedOn = new System.Windows.Forms.TextBox();
            this.txtDeleteDeliveryScheduleMasterID = new System.Windows.Forms.TextBox();
            this.lblDeleteCaption02 = new System.Windows.Forms.Label();
            this.lblDeleteCaption01 = new System.Windows.Forms.Label();
            this.txtDeleteTransporterName = new System.Windows.Forms.TextBox();
            this.lblDeleteCaption09 = new System.Windows.Forms.Label();
            this.txtDeleteSupplierName = new System.Windows.Forms.TextBox();
            this.lblDeleteCaption07 = new System.Windows.Forms.Label();
            this.lblDeleteCaption06 = new System.Windows.Forms.Label();
            this.lblDeleteCaption18 = new System.Windows.Forms.Label();
            this.lblDeleteCaption16 = new System.Windows.Forms.Label();
            this.lblDeleteCaption14 = new System.Windows.Forms.Label();
            this.lblDeleteCaption08 = new System.Windows.Forms.Label();
            this.txtDeleteDriverName = new System.Windows.Forms.TextBox();
            this.lblDeleteCaption13 = new System.Windows.Forms.Label();
            this.txtDeleteDeliveryDate = new System.Windows.Forms.TextBox();
            this.txtDeleteDeliveryPICContactName1 = new System.Windows.Forms.TextBox();
            this.txtDeleteDeliveryDateRemarks = new System.Windows.Forms.TextBox();
            this.txtDeleteDriverNRIC = new System.Windows.Forms.TextBox();
            this.txtDeleteVehicleNo = new System.Windows.Forms.TextBox();
            this.txtDeleteTransporterCode = new System.Windows.Forms.TextBox();
            this.txtDeleteSupplierCode = new System.Windows.Forms.TextBox();
            this.txtDeleteDriverContactNo = new System.Windows.Forms.TextBox();
            this.txtDeleteRemarks = new System.Windows.Forms.TextBox();
            this.lblDeleteCaption20 = new System.Windows.Forms.Label();
            this.pnlDeleteDeliveryMaterial = new System.Windows.Forms.Panel();
            this.lblDeleteMaterialRowCount = new System.Windows.Forms.Label();
            this.lblDeleteCaption19 = new System.Windows.Forms.Label();
            this.pnlDeleteDeliveryMaterialList = new System.Windows.Forms.Panel();
            this.dgViewDeleteDeliveryMaterial = new System.Windows.Forms.DataGridView();
            this.colDeleteDeliveryScheduleDetailID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeleteDeliveryScheduleMasterID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeletePurchaseOrderNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeleteDeliveryOrderNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeleteMaterialCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeleteMaterialName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeleteDestinationCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeleteDestinationName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeleteTicketNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeleteIsCompleted = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colDeleteIsInWeighed = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colDeleteIsOutWeighed = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.pnlEdit = new System.Windows.Forms.Panel();
            this.gbxEdit = new System.Windows.Forms.GroupBox();
            this.txtEditDeliveryPICContactID2 = new System.Windows.Forms.TextBox();
            this.txtEditDeliveryPICContactID1 = new System.Windows.Forms.TextBox();
            this.lblEditCaption26 = new System.Windows.Forms.Label();
            this.lblEditCaption25 = new System.Windows.Forms.Label();
            this.dtpEditDeliveryDate = new System.Windows.Forms.DateTimePicker();
            this.btnEditCancel = new System.Windows.Forms.Button();
            this.txtEditDriverContactNo = new System.Windows.Forms.TextBox();
            this.lblEditCaption14 = new System.Windows.Forms.Label();
            this.btnEditSave = new System.Windows.Forms.Button();
            this.lblEditCaption10 = new System.Windows.Forms.Label();
            this.cbxEditDriverNRIC = new MTGCComboBox();
            this.txtEditDriverStatus = new System.Windows.Forms.TextBox();
            this.lblEditCaption05 = new System.Windows.Forms.Label();
            this.txtEditDeliveryDateRemarks = new System.Windows.Forms.TextBox();
            this.lblEditCaption04 = new System.Windows.Forms.Label();
            this.lblEditCaption03 = new System.Windows.Forms.Label();
            this.txtEditCreatedOn = new System.Windows.Forms.TextBox();
            this.txtEditDeliveryScheduleMasterID = new System.Windows.Forms.TextBox();
            this.lblEditCaption02 = new System.Windows.Forms.Label();
            this.lblEditCaption01 = new System.Windows.Forms.Label();
            this.cbxEditTransporterCode = new MTGCComboBox();
            this.txtEditTransporterName = new System.Windows.Forms.TextBox();
            this.lblEditCaption09 = new System.Windows.Forms.Label();
            this.txtEditSupplierName = new System.Windows.Forms.TextBox();
            this.lblEditCaption07 = new System.Windows.Forms.Label();
            this.lblEditCaption06 = new System.Windows.Forms.Label();
            this.lblEditCaption17 = new System.Windows.Forms.Label();
            this.txtEditRemarks = new System.Windows.Forms.TextBox();
            this.lblEditCaption15 = new System.Windows.Forms.Label();
            this.lblEditCaption13 = new System.Windows.Forms.Label();
            this.lblEditCaption08 = new System.Windows.Forms.Label();
            this.txtEditDriverName = new System.Windows.Forms.TextBox();
            this.lblEditCaption12 = new System.Windows.Forms.Label();
            this.txtEditSupplierCode = new System.Windows.Forms.TextBox();
            this.txtEditDeliveryDate = new System.Windows.Forms.TextBox();
            this.txtEditDriverNRIC = new System.Windows.Forms.TextBox();
            this.txtEditTransporterCode = new System.Windows.Forms.TextBox();
            this.cbxEditVehicleNo = new MTGCComboBox();
            this.txtEditVehicleNo = new System.Windows.Forms.TextBox();
            this.txtEditDeliveryPICContactNo2 = new System.Windows.Forms.TextBox();
            this.cbxEditDeliveryPICContactName2 = new MTGCComboBox();
            this.txtEditDeliveryPICContactNo1 = new System.Windows.Forms.TextBox();
            this.cbxEditDeliveryPICContactName1 = new MTGCComboBox();
            this.pnlEditDeliveryMaterial = new System.Windows.Forms.Panel();
            this.lblEditMaterialRowCount = new System.Windows.Forms.Label();
            this.btnEditDeliveryMaterialList = new System.Windows.Forms.Button();
            this.lblEditCaption18 = new System.Windows.Forms.Label();
            this.btnEditDeliveryMaterialAdd = new System.Windows.Forms.Button();
            this.pnlEditDeliveryMaterialList = new System.Windows.Forms.Panel();
            this.dgViewEditDeliveryMaterial = new System.Windows.Forms.DataGridView();
            this.colEditRemove = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colEditDeliveryScheduleDetailID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEditDeliveryScheduleMasterID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEditPurchaseOrderNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEditDeliveryOrderNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEditMaterialCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEditMaterialName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEditDestinationCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEditDestinationName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEditTicketNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEditIsCompleted = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colEditIsInWeighed = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colEditIsOutWeighed = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.pnlEditDeliveryMaterialAdd = new System.Windows.Forms.Panel();
            this.btnEditDeliveryMaterialSave = new System.Windows.Forms.Button();
            this.cbxEditDestinationCode = new MTGCComboBox();
            this.cbxEditMaterialCode = new MTGCComboBox();
            this.txtEditDestinationName = new System.Windows.Forms.TextBox();
            this.txtEditMaterialName = new System.Windows.Forms.TextBox();
            this.lblEditCaption24 = new System.Windows.Forms.Label();
            this.lblEditCaption22 = new System.Windows.Forms.Label();
            this.lblEditCaption23 = new System.Windows.Forms.Label();
            this.lblEditCaption21 = new System.Windows.Forms.Label();
            this.txtEditDeliveryOrderNo = new System.Windows.Forms.TextBox();
            this.lblEditCaption20 = new System.Windows.Forms.Label();
            this.txtEditPurchaseOrderNo = new System.Windows.Forms.TextBox();
            this.lblEditCaption19 = new System.Windows.Forms.Label();
            this.txtEditDeliveryPICContactName2 = new System.Windows.Forms.TextBox();
            this.txtEditDeliveryPICContactName1 = new System.Windows.Forms.TextBox();
            this.pnlCriterion = new System.Windows.Forms.Panel();
            this.btnNext = new System.Windows.Forms.Button();
            this.lblCriterionCaption03 = new System.Windows.Forms.Label();
            this.cbxStatus = new System.Windows.Forms.ComboBox();
            this.btnSelect = new System.Windows.Forms.Button();
            this.lblCriterionCaption02 = new System.Windows.Forms.Label();
            this.lblCriterionCaption01 = new System.Windows.Forms.Label();
            this.cbxMonth = new System.Windows.Forms.ComboBox();
            this.txtMonth = new System.Windows.Forms.TextBox();
            this.cbxYear = new System.Windows.Forms.ComboBox();
            this.txtYear = new System.Windows.Forms.TextBox();
            this.txtStatus = new System.Windows.Forms.TextBox();
            this.pnlList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgViewDetail)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgViewMaster)).BeginInit();
            this.pnlAdd.SuspendLayout();
            this.gbxAdd.SuspendLayout();
            this.pnlAddDeliveryMaterial.SuspendLayout();
            this.pnlAddDeliveryMaterialList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgViewAddDeliveryMaterial)).BeginInit();
            this.pnlAddDeliveryMaterialAdd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.pnlDelete.SuspendLayout();
            this.gbxDelete.SuspendLayout();
            this.pnlDeleteDeliveryMaterial.SuspendLayout();
            this.pnlDeleteDeliveryMaterialList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgViewDeleteDeliveryMaterial)).BeginInit();
            this.pnlEdit.SuspendLayout();
            this.gbxEdit.SuspendLayout();
            this.pnlEditDeliveryMaterial.SuspendLayout();
            this.pnlEditDeliveryMaterialList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgViewEditDeliveryMaterial)).BeginInit();
            this.pnlEditDeliveryMaterialAdd.SuspendLayout();
            this.pnlCriterion.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblFunction
            // 
            this.lblFunction.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFunction.AutoSize = true;
            this.lblFunction.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFunction.ForeColor = System.Drawing.Color.White;
            this.lblFunction.Location = new System.Drawing.Point(132, 25);
            this.lblFunction.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFunction.Name = "lblFunction";
            this.lblFunction.Size = new System.Drawing.Size(427, 29);
            this.lblFunction.TabIndex = 9;
            this.lblFunction.Text = "PURCHASE DELIVERY SCHEDULE";
            this.lblFunction.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlList
            // 
            this.pnlList.BackColor = System.Drawing.Color.Black;
            this.pnlList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlList.Controls.Add(this.lblMaterialRowCount);
            this.pnlList.Controls.Add(this.lblSubFunction);
            this.pnlList.Controls.Add(this.dgViewDetail);
            this.pnlList.Controls.Add(this.lblRowCount);
            this.pnlList.Controls.Add(this.lblListCaption01);
            this.pnlList.Controls.Add(this.txtKeyword);
            this.pnlList.Controls.Add(this.dgViewMaster);
            this.pnlList.Location = new System.Drawing.Point(132, 166);
            this.pnlList.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlList.Name = "pnlList";
            this.pnlList.Size = new System.Drawing.Size(1317, 751);
            this.pnlList.TabIndex = 8;
            // 
            // lblMaterialRowCount
            // 
            this.lblMaterialRowCount.AutoSize = true;
            this.lblMaterialRowCount.ForeColor = System.Drawing.Color.White;
            this.lblMaterialRowCount.Location = new System.Drawing.Point(1179, 446);
            this.lblMaterialRowCount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblMaterialRowCount.Name = "lblMaterialRowCount";
            this.lblMaterialRowCount.Size = new System.Drawing.Size(115, 20);
            this.lblMaterialRowCount.TabIndex = 11;
            this.lblMaterialRowCount.Text = "Row Count : 0";
            this.lblMaterialRowCount.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblSubFunction
            // 
            this.lblSubFunction.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSubFunction.AutoSize = true;
            this.lblSubFunction.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubFunction.ForeColor = System.Drawing.Color.White;
            this.lblSubFunction.Location = new System.Drawing.Point(42, 438);
            this.lblSubFunction.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSubFunction.Name = "lblSubFunction";
            this.lblSubFunction.Size = new System.Drawing.Size(270, 29);
            this.lblSubFunction.TabIndex = 10;
            this.lblSubFunction.Text = "DELIVERY MATERIAL";
            this.lblSubFunction.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dgViewDetail
            // 
            this.dgViewDetail.AllowUserToAddRows = false;
            this.dgViewDetail.AllowUserToDeleteRows = false;
            this.dgViewDetail.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            this.dgViewDetail.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgViewDetail.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgViewDetail.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgViewDetail.ColumnHeadersHeight = 34;
            this.dgViewDetail.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDeliveryScheduleDetailID,
            this.colDeliveryStatus,
            this.colPurchaseOrder,
            this.colDeliveryOrder,
            this.colMaterialDeliveryScheduleMasterID,
            this.colMaterialCode,
            this.colMaterialName,
            this.colDestinationCode,
            this.colDestinationName,
            this.colTicketNo,
            this.colIsTicketCompleted,
            this.colIsInWeighed,
            this.colIsOutWeighed});
            this.dgViewDetail.Location = new System.Drawing.Point(42, 482);
            this.dgViewDetail.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgViewDetail.MultiSelect = false;
            this.dgViewDetail.Name = "dgViewDetail";
            this.dgViewDetail.RowHeadersWidth = 62;
            this.dgViewDetail.RowTemplate.Height = 28;
            this.dgViewDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgViewDetail.Size = new System.Drawing.Size(1250, 242);
            this.dgViewDetail.TabIndex = 5;
            this.dgViewDetail.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgViewDetail_CellContentClick);
            // 
            // colDeliveryScheduleDetailID
            // 
            this.colDeliveryScheduleDetailID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeliveryScheduleDetailID.DataPropertyName = "DeliveryScheduleDetailID";
            this.colDeliveryScheduleDetailID.HeaderText = "Delivery Schedule Detail ID";
            this.colDeliveryScheduleDetailID.MinimumWidth = 8;
            this.colDeliveryScheduleDetailID.Name = "colDeliveryScheduleDetailID";
            this.colDeliveryScheduleDetailID.ReadOnly = true;
            this.colDeliveryScheduleDetailID.Visible = false;
            this.colDeliveryScheduleDetailID.Width = 200;
            // 
            // colDeliveryStatus
            // 
            this.colDeliveryStatus.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeliveryStatus.DataPropertyName = "Status";
            this.colDeliveryStatus.HeaderText = "Delivery Status";
            this.colDeliveryStatus.MinimumWidth = 8;
            this.colDeliveryStatus.Name = "colDeliveryStatus";
            this.colDeliveryStatus.ReadOnly = true;
            this.colDeliveryStatus.Width = 152;
            // 
            // colPurchaseOrder
            // 
            this.colPurchaseOrder.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colPurchaseOrder.DataPropertyName = "PurchaseOrderNo";
            this.colPurchaseOrder.HeaderText = "Purchase Order No";
            this.colPurchaseOrder.MinimumWidth = 8;
            this.colPurchaseOrder.Name = "colPurchaseOrder";
            this.colPurchaseOrder.ReadOnly = true;
            this.colPurchaseOrder.Width = 183;
            // 
            // colDeliveryOrder
            // 
            this.colDeliveryOrder.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeliveryOrder.DataPropertyName = "DeliveryOrderNo";
            this.colDeliveryOrder.HeaderText = "Delivery Order No";
            this.colDeliveryOrder.MinimumWidth = 8;
            this.colDeliveryOrder.Name = "colDeliveryOrder";
            this.colDeliveryOrder.ReadOnly = true;
            this.colDeliveryOrder.Width = 173;
            // 
            // colMaterialDeliveryScheduleMasterID
            // 
            this.colMaterialDeliveryScheduleMasterID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colMaterialDeliveryScheduleMasterID.DataPropertyName = "DeliveryScheduleMasterID";
            this.colMaterialDeliveryScheduleMasterID.HeaderText = "Document No";
            this.colMaterialDeliveryScheduleMasterID.MinimumWidth = 8;
            this.colMaterialDeliveryScheduleMasterID.Name = "colMaterialDeliveryScheduleMasterID";
            this.colMaterialDeliveryScheduleMasterID.ReadOnly = true;
            this.colMaterialDeliveryScheduleMasterID.Visible = false;
            this.colMaterialDeliveryScheduleMasterID.Width = 118;
            // 
            // colMaterialCode
            // 
            this.colMaterialCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colMaterialCode.DataPropertyName = "MaterialCode";
            this.colMaterialCode.HeaderText = "Material Code";
            this.colMaterialCode.MinimumWidth = 8;
            this.colMaterialCode.Name = "colMaterialCode";
            this.colMaterialCode.ReadOnly = true;
            this.colMaterialCode.Width = 142;
            // 
            // colMaterialName
            // 
            this.colMaterialName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colMaterialName.DataPropertyName = "MaterialName";
            this.colMaterialName.HeaderText = "Material Name";
            this.colMaterialName.MinimumWidth = 8;
            this.colMaterialName.Name = "colMaterialName";
            this.colMaterialName.ReadOnly = true;
            this.colMaterialName.Width = 147;
            // 
            // colDestinationCode
            // 
            this.colDestinationCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDestinationCode.DataPropertyName = "DestinationCode";
            this.colDestinationCode.HeaderText = "Destination Code";
            this.colDestinationCode.MinimumWidth = 8;
            this.colDestinationCode.Name = "colDestinationCode";
            this.colDestinationCode.ReadOnly = true;
            this.colDestinationCode.Width = 167;
            // 
            // colDestinationName
            // 
            this.colDestinationName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDestinationName.DataPropertyName = "DestinationName";
            this.colDestinationName.HeaderText = "Destination Name";
            this.colDestinationName.MinimumWidth = 8;
            this.colDestinationName.Name = "colDestinationName";
            this.colDestinationName.ReadOnly = true;
            this.colDestinationName.Width = 172;
            // 
            // colTicketNo
            // 
            this.colTicketNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colTicketNo.DataPropertyName = "TicketNo";
            this.colTicketNo.HeaderText = "Weight Ticket No";
            this.colTicketNo.MinimumWidth = 8;
            this.colTicketNo.Name = "colTicketNo";
            this.colTicketNo.ReadOnly = true;
            this.colTicketNo.Width = 166;
            // 
            // colIsTicketCompleted
            // 
            this.colIsTicketCompleted.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colIsTicketCompleted.DataPropertyName = "IsCompleted";
            this.colIsTicketCompleted.HeaderText = "Delivered";
            this.colIsTicketCompleted.MinimumWidth = 8;
            this.colIsTicketCompleted.Name = "colIsTicketCompleted";
            this.colIsTicketCompleted.ReadOnly = true;
            this.colIsTicketCompleted.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colIsTicketCompleted.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.colIsTicketCompleted.Visible = false;
            this.colIsTicketCompleted.Width = 95;
            // 
            // colIsInWeighed
            // 
            this.colIsInWeighed.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colIsInWeighed.DataPropertyName = "IsInWeighed";
            this.colIsInWeighed.HeaderText = "In Weighed";
            this.colIsInWeighed.MinimumWidth = 8;
            this.colIsInWeighed.Name = "colIsInWeighed";
            this.colIsInWeighed.ReadOnly = true;
            this.colIsInWeighed.Width = 98;
            // 
            // colIsOutWeighed
            // 
            this.colIsOutWeighed.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colIsOutWeighed.DataPropertyName = "IsOutWeighed";
            this.colIsOutWeighed.HeaderText = "Out Weighed";
            this.colIsOutWeighed.MinimumWidth = 8;
            this.colIsOutWeighed.Name = "colIsOutWeighed";
            this.colIsOutWeighed.ReadOnly = true;
            this.colIsOutWeighed.Width = 112;
            // 
            // lblRowCount
            // 
            this.lblRowCount.AutoSize = true;
            this.lblRowCount.ForeColor = System.Drawing.Color.White;
            this.lblRowCount.Location = new System.Drawing.Point(1179, 33);
            this.lblRowCount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRowCount.Name = "lblRowCount";
            this.lblRowCount.Size = new System.Drawing.Size(115, 20);
            this.lblRowCount.TabIndex = 4;
            this.lblRowCount.Text = "Row Count : 0";
            this.lblRowCount.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.lblRowCount.Click += new System.EventHandler(this.lblRowCount_Click);
            // 
            // lblListCaption01
            // 
            this.lblListCaption01.AutoSize = true;
            this.lblListCaption01.ForeColor = System.Drawing.Color.White;
            this.lblListCaption01.Location = new System.Drawing.Point(42, 33);
            this.lblListCaption01.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblListCaption01.Name = "lblListCaption01";
            this.lblListCaption01.Size = new System.Drawing.Size(83, 20);
            this.lblListCaption01.TabIndex = 2;
            this.lblListCaption01.Text = "Keyword :";
            // 
            // txtKeyword
            // 
            this.txtKeyword.Location = new System.Drawing.Point(137, 32);
            this.txtKeyword.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Size = new System.Drawing.Size(251, 26);
            this.txtKeyword.TabIndex = 1;
            this.txtKeyword.TextChanged += new System.EventHandler(this.txtKeyword_TextChanged);
            // 
            // dgViewMaster
            // 
            this.dgViewMaster.AllowUserToAddRows = false;
            this.dgViewMaster.AllowUserToDeleteRows = false;
            this.dgViewMaster.AllowUserToOrderColumns = true;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            this.dgViewMaster.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dgViewMaster.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgViewMaster.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgViewMaster.ColumnHeadersHeight = 34;
            this.dgViewMaster.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colStatus,
            this.colDeliveryScheduleMasterID,
            this.colDeliveryDate,
            this.colDeliveryDateRemarks,
            this.colDeliveryPICContactID1,
            this.colDeliveryPICContactName1,
            this.colDeliveryPICContactNo1,
            this.colDeliveryPICContactID2,
            this.colDeliveryPICContactName2,
            this.colDeliveryPICContactNo2,
            this.colSupplierCode,
            this.colSupplierName,
            this.colSupplierContactPerson,
            this.colSupplierContactNo,
            this.colTransporterCode,
            this.colTransporterName,
            this.colVehicleNo,
            this.colDriverNRIC,
            this.colDriverName,
            this.colDriverContactNo,
            this.colDriverStatus,
            this.colOriginalDriverNRIC,
            this.colRemarks,
            this.colCreatedOn,
            this.colCreatedBy,
            this.colUpdatedOn,
            this.colUpdatedBy,
            this.colIsCancelled,
            this.colCancelledOn,
            this.colCancelledBy});
            this.dgViewMaster.Location = new System.Drawing.Point(42, 83);
            this.dgViewMaster.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgViewMaster.MultiSelect = false;
            this.dgViewMaster.Name = "dgViewMaster";
            this.dgViewMaster.RowHeadersWidth = 62;
            this.dgViewMaster.RowTemplate.Height = 28;
            this.dgViewMaster.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgViewMaster.Size = new System.Drawing.Size(1250, 322);
            this.dgViewMaster.TabIndex = 2;
            this.dgViewMaster.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgView_CellContentClick);
            this.dgViewMaster.SelectionChanged += new System.EventHandler(this.dgView_SelectionChanged);
            // 
            // colStatus
            // 
            this.colStatus.DataPropertyName = "Status";
            this.colStatus.Frozen = true;
            this.colStatus.HeaderText = "Document Status";
            this.colStatus.MinimumWidth = 8;
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            this.colStatus.Width = 168;
            // 
            // colDeliveryScheduleMasterID
            // 
            this.colDeliveryScheduleMasterID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeliveryScheduleMasterID.DataPropertyName = "DeliveryScheduleMasterID";
            this.colDeliveryScheduleMasterID.Frozen = true;
            this.colDeliveryScheduleMasterID.HeaderText = "Document No";
            this.colDeliveryScheduleMasterID.MinimumWidth = 8;
            this.colDeliveryScheduleMasterID.Name = "colDeliveryScheduleMasterID";
            this.colDeliveryScheduleMasterID.ReadOnly = true;
            this.colDeliveryScheduleMasterID.Width = 141;
            // 
            // colDeliveryDate
            // 
            this.colDeliveryDate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeliveryDate.DataPropertyName = "DeliveryDate";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.Format = "dd/MM/yyyy";
            this.colDeliveryDate.DefaultCellStyle = dataGridViewCellStyle3;
            this.colDeliveryDate.Frozen = true;
            this.colDeliveryDate.HeaderText = "Delivery Date";
            this.colDeliveryDate.MinimumWidth = 8;
            this.colDeliveryDate.Name = "colDeliveryDate";
            this.colDeliveryDate.ReadOnly = true;
            this.colDeliveryDate.Width = 140;
            // 
            // colDeliveryDateRemarks
            // 
            this.colDeliveryDateRemarks.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeliveryDateRemarks.DataPropertyName = "DeliveryDateRemarks";
            this.colDeliveryDateRemarks.Frozen = true;
            this.colDeliveryDateRemarks.HeaderText = "Delivery Date Remarks";
            this.colDeliveryDateRemarks.MinimumWidth = 8;
            this.colDeliveryDateRemarks.Name = "colDeliveryDateRemarks";
            this.colDeliveryDateRemarks.ReadOnly = true;
            this.colDeliveryDateRemarks.Width = 212;
            // 
            // colDeliveryPICContactID1
            // 
            this.colDeliveryPICContactID1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeliveryPICContactID1.DataPropertyName = "DeliveryPICContactID1";
            this.colDeliveryPICContactID1.HeaderText = "Delivery PIC Contact ID1";
            this.colDeliveryPICContactID1.MinimumWidth = 8;
            this.colDeliveryPICContactID1.Name = "colDeliveryPICContactID1";
            this.colDeliveryPICContactID1.ReadOnly = true;
            this.colDeliveryPICContactID1.Visible = false;
            this.colDeliveryPICContactID1.Width = 181;
            // 
            // colDeliveryPICContactName1
            // 
            this.colDeliveryPICContactName1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeliveryPICContactName1.DataPropertyName = "DeliveryPICContactName1";
            this.colDeliveryPICContactName1.HeaderText = "Delivery PIC Contact Name 1";
            this.colDeliveryPICContactName1.MinimumWidth = 8;
            this.colDeliveryPICContactName1.Name = "colDeliveryPICContactName1";
            this.colDeliveryPICContactName1.ReadOnly = true;
            this.colDeliveryPICContactName1.Width = 257;
            // 
            // colDeliveryPICContactNo1
            // 
            this.colDeliveryPICContactNo1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeliveryPICContactNo1.DataPropertyName = "DeliveryPICContactNo1";
            this.colDeliveryPICContactNo1.HeaderText = "Delivery PIC Contact No 1";
            this.colDeliveryPICContactNo1.MinimumWidth = 8;
            this.colDeliveryPICContactNo1.Name = "colDeliveryPICContactNo1";
            this.colDeliveryPICContactNo1.ReadOnly = true;
            this.colDeliveryPICContactNo1.Width = 234;
            // 
            // colDeliveryPICContactID2
            // 
            this.colDeliveryPICContactID2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeliveryPICContactID2.DataPropertyName = "DeliveryPICContactID2";
            this.colDeliveryPICContactID2.HeaderText = "Delivery PIC Contact ID2";
            this.colDeliveryPICContactID2.MinimumWidth = 8;
            this.colDeliveryPICContactID2.Name = "colDeliveryPICContactID2";
            this.colDeliveryPICContactID2.ReadOnly = true;
            this.colDeliveryPICContactID2.Visible = false;
            this.colDeliveryPICContactID2.Width = 181;
            // 
            // colDeliveryPICContactName2
            // 
            this.colDeliveryPICContactName2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeliveryPICContactName2.DataPropertyName = "DeliveryPICContactName2";
            this.colDeliveryPICContactName2.HeaderText = "Delivery PIC Contact Name 2";
            this.colDeliveryPICContactName2.MinimumWidth = 8;
            this.colDeliveryPICContactName2.Name = "colDeliveryPICContactName2";
            this.colDeliveryPICContactName2.ReadOnly = true;
            this.colDeliveryPICContactName2.Width = 257;
            // 
            // colDeliveryPICContactNo2
            // 
            this.colDeliveryPICContactNo2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeliveryPICContactNo2.DataPropertyName = "DeliveryPICContactNo2";
            this.colDeliveryPICContactNo2.HeaderText = "Delivery PIC Contact No 2";
            this.colDeliveryPICContactNo2.MinimumWidth = 8;
            this.colDeliveryPICContactNo2.Name = "colDeliveryPICContactNo2";
            this.colDeliveryPICContactNo2.ReadOnly = true;
            this.colDeliveryPICContactNo2.Width = 234;
            // 
            // colSupplierCode
            // 
            this.colSupplierCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colSupplierCode.DataPropertyName = "SupplierCode";
            this.colSupplierCode.HeaderText = "Supplier Code";
            this.colSupplierCode.MinimumWidth = 8;
            this.colSupplierCode.Name = "colSupplierCode";
            this.colSupplierCode.ReadOnly = true;
            this.colSupplierCode.Width = 143;
            // 
            // colSupplierName
            // 
            this.colSupplierName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colSupplierName.DataPropertyName = "SupplierName";
            this.colSupplierName.HeaderText = "Supplier Name";
            this.colSupplierName.MinimumWidth = 8;
            this.colSupplierName.Name = "colSupplierName";
            this.colSupplierName.ReadOnly = true;
            this.colSupplierName.Width = 148;
            // 
            // colSupplierContactPerson
            // 
            this.colSupplierContactPerson.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colSupplierContactPerson.DataPropertyName = "SupplierContactPerson";
            this.colSupplierContactPerson.HeaderText = "Supplier Contact Person";
            this.colSupplierContactPerson.MinimumWidth = 8;
            this.colSupplierContactPerson.Name = "colSupplierContactPerson";
            this.colSupplierContactPerson.ReadOnly = true;
            this.colSupplierContactPerson.Visible = false;
            this.colSupplierContactPerson.Width = 180;
            // 
            // colSupplierContactNo
            // 
            this.colSupplierContactNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colSupplierContactNo.DataPropertyName = "SupplierContactNo";
            this.colSupplierContactNo.HeaderText = "Supplier Contact No";
            this.colSupplierContactNo.MinimumWidth = 8;
            this.colSupplierContactNo.Name = "colSupplierContactNo";
            this.colSupplierContactNo.ReadOnly = true;
            this.colSupplierContactNo.Visible = false;
            this.colSupplierContactNo.Width = 155;
            // 
            // colTransporterCode
            // 
            this.colTransporterCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colTransporterCode.DataPropertyName = "TransporterCode";
            this.colTransporterCode.HeaderText = "Transporter Code";
            this.colTransporterCode.MinimumWidth = 8;
            this.colTransporterCode.Name = "colTransporterCode";
            this.colTransporterCode.ReadOnly = true;
            this.colTransporterCode.Width = 169;
            // 
            // colTransporterName
            // 
            this.colTransporterName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colTransporterName.DataPropertyName = "TransporterName";
            this.colTransporterName.HeaderText = "Transporter Name";
            this.colTransporterName.MinimumWidth = 8;
            this.colTransporterName.Name = "colTransporterName";
            this.colTransporterName.ReadOnly = true;
            this.colTransporterName.Width = 174;
            // 
            // colVehicleNo
            // 
            this.colVehicleNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colVehicleNo.DataPropertyName = "VehicleNo";
            this.colVehicleNo.HeaderText = "Vehicle No";
            this.colVehicleNo.MinimumWidth = 8;
            this.colVehicleNo.Name = "colVehicleNo";
            this.colVehicleNo.ReadOnly = true;
            this.colVehicleNo.Width = 119;
            // 
            // colDriverNRIC
            // 
            this.colDriverNRIC.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDriverNRIC.DataPropertyName = "DriverNRIC";
            this.colDriverNRIC.HeaderText = "Driver NRIC";
            this.colDriverNRIC.MinimumWidth = 8;
            this.colDriverNRIC.Name = "colDriverNRIC";
            this.colDriverNRIC.ReadOnly = true;
            this.colDriverNRIC.Width = 129;
            // 
            // colDriverName
            // 
            this.colDriverName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDriverName.DataPropertyName = "DriverName";
            this.colDriverName.HeaderText = "Driver Name";
            this.colDriverName.MinimumWidth = 8;
            this.colDriverName.Name = "colDriverName";
            this.colDriverName.ReadOnly = true;
            this.colDriverName.Width = 133;
            // 
            // colDriverContactNo
            // 
            this.colDriverContactNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDriverContactNo.DataPropertyName = "DriverContactNo";
            this.colDriverContactNo.HeaderText = "Driver Contact No";
            this.colDriverContactNo.MinimumWidth = 8;
            this.colDriverContactNo.Name = "colDriverContactNo";
            this.colDriverContactNo.ReadOnly = true;
            this.colDriverContactNo.Width = 173;
            // 
            // colDriverStatus
            // 
            this.colDriverStatus.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDriverStatus.DataPropertyName = "DriverStatus";
            this.colDriverStatus.HeaderText = "Driver Status";
            this.colDriverStatus.MinimumWidth = 8;
            this.colDriverStatus.Name = "colDriverStatus";
            this.colDriverStatus.ReadOnly = true;
            this.colDriverStatus.Width = 137;
            // 
            // colOriginalDriverNRIC
            // 
            this.colOriginalDriverNRIC.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colOriginalDriverNRIC.DataPropertyName = "OriginalDriverNRIC";
            this.colOriginalDriverNRIC.HeaderText = "Original Driver NRIC";
            this.colOriginalDriverNRIC.MinimumWidth = 8;
            this.colOriginalDriverNRIC.Name = "colOriginalDriverNRIC";
            this.colOriginalDriverNRIC.ReadOnly = true;
            this.colOriginalDriverNRIC.Visible = false;
            this.colOriginalDriverNRIC.Width = 156;
            // 
            // colRemarks
            // 
            this.colRemarks.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colRemarks.DataPropertyName = "Remarks";
            this.colRemarks.HeaderText = "Remarks";
            this.colRemarks.MinimumWidth = 8;
            this.colRemarks.Name = "colRemarks";
            this.colRemarks.ReadOnly = true;
            this.colRemarks.Width = 105;
            // 
            // colCreatedOn
            // 
            this.colCreatedOn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colCreatedOn.DataPropertyName = "CreatedOn";
            dataGridViewCellStyle4.Format = "dd/MM/yyyy";
            this.colCreatedOn.DefaultCellStyle = dataGridViewCellStyle4;
            this.colCreatedOn.HeaderText = "Created On";
            this.colCreatedOn.MinimumWidth = 8;
            this.colCreatedOn.Name = "colCreatedOn";
            this.colCreatedOn.ReadOnly = true;
            this.colCreatedOn.Width = 124;
            // 
            // colCreatedBy
            // 
            this.colCreatedBy.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colCreatedBy.DataPropertyName = "CreatedBy";
            this.colCreatedBy.HeaderText = "Created By";
            this.colCreatedBy.MinimumWidth = 8;
            this.colCreatedBy.Name = "colCreatedBy";
            this.colCreatedBy.ReadOnly = true;
            this.colCreatedBy.Width = 122;
            // 
            // colUpdatedOn
            // 
            this.colUpdatedOn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colUpdatedOn.DataPropertyName = "UpdatedOn";
            dataGridViewCellStyle5.Format = "dd/MM/yyyy";
            this.colUpdatedOn.DefaultCellStyle = dataGridViewCellStyle5;
            this.colUpdatedOn.HeaderText = "Updated On";
            this.colUpdatedOn.MinimumWidth = 8;
            this.colUpdatedOn.Name = "colUpdatedOn";
            this.colUpdatedOn.ReadOnly = true;
            this.colUpdatedOn.Width = 127;
            // 
            // colUpdatedBy
            // 
            this.colUpdatedBy.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colUpdatedBy.DataPropertyName = "UpdatedBy";
            this.colUpdatedBy.HeaderText = "Updated By";
            this.colUpdatedBy.MinimumWidth = 8;
            this.colUpdatedBy.Name = "colUpdatedBy";
            this.colUpdatedBy.ReadOnly = true;
            this.colUpdatedBy.Width = 125;
            // 
            // colIsCancelled
            // 
            this.colIsCancelled.DataPropertyName = "IsCancelled";
            this.colIsCancelled.HeaderText = "Is Cancelled";
            this.colIsCancelled.MinimumWidth = 8;
            this.colIsCancelled.Name = "colIsCancelled";
            this.colIsCancelled.ReadOnly = true;
            this.colIsCancelled.Width = 130;
            // 
            // colCancelledOn
            // 
            this.colCancelledOn.DataPropertyName = "CancelledOn";
            this.colCancelledOn.HeaderText = "CancelledOn";
            this.colCancelledOn.MinimumWidth = 8;
            this.colCancelledOn.Name = "colCancelledOn";
            this.colCancelledOn.ReadOnly = true;
            this.colCancelledOn.Width = 134;
            // 
            // colCancelledBy
            // 
            this.colCancelledBy.DataPropertyName = "CancelledBy";
            this.colCancelledBy.HeaderText = "Cancelled By";
            this.colCancelledBy.MinimumWidth = 8;
            this.colCancelledBy.Name = "colCancelledBy";
            this.colCancelledBy.ReadOnly = true;
            this.colCancelledBy.Width = 137;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Red;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(1466, 260);
            this.btnClose.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(112, 42);
            this.btnClose.TabIndex = 16;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnModeList
            // 
            this.btnModeList.BackColor = System.Drawing.Color.Blue;
            this.btnModeList.ForeColor = System.Drawing.Color.White;
            this.btnModeList.Location = new System.Drawing.Point(1466, 60);
            this.btnModeList.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnModeList.Name = "btnModeList";
            this.btnModeList.Size = new System.Drawing.Size(112, 42);
            this.btnModeList.TabIndex = 12;
            this.btnModeList.Text = "List";
            this.btnModeList.UseVisualStyleBackColor = false;
            this.btnModeList.Click += new System.EventHandler(this.btnModeList_Click);
            // 
            // btnModeDelete
            // 
            this.btnModeDelete.BackColor = System.Drawing.Color.Blue;
            this.btnModeDelete.ForeColor = System.Drawing.Color.White;
            this.btnModeDelete.Location = new System.Drawing.Point(1466, 210);
            this.btnModeDelete.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnModeDelete.Name = "btnModeDelete";
            this.btnModeDelete.Size = new System.Drawing.Size(112, 42);
            this.btnModeDelete.TabIndex = 15;
            this.btnModeDelete.Text = "Cancellation";
            this.btnModeDelete.UseVisualStyleBackColor = false;
            this.btnModeDelete.Click += new System.EventHandler(this.btnModeDelete_Click);
            // 
            // btnModeEdit
            // 
            this.btnModeEdit.BackColor = System.Drawing.Color.Blue;
            this.btnModeEdit.ForeColor = System.Drawing.Color.White;
            this.btnModeEdit.Location = new System.Drawing.Point(1466, 160);
            this.btnModeEdit.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnModeEdit.Name = "btnModeEdit";
            this.btnModeEdit.Size = new System.Drawing.Size(112, 42);
            this.btnModeEdit.TabIndex = 14;
            this.btnModeEdit.Text = "Edit";
            this.btnModeEdit.UseVisualStyleBackColor = false;
            this.btnModeEdit.Click += new System.EventHandler(this.btnModeEdit_Click);
            // 
            // btnModeAdd
            // 
            this.btnModeAdd.BackColor = System.Drawing.Color.Blue;
            this.btnModeAdd.ForeColor = System.Drawing.Color.White;
            this.btnModeAdd.Location = new System.Drawing.Point(1466, 110);
            this.btnModeAdd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnModeAdd.Name = "btnModeAdd";
            this.btnModeAdd.Size = new System.Drawing.Size(112, 42);
            this.btnModeAdd.TabIndex = 13;
            this.btnModeAdd.Text = "Add";
            this.btnModeAdd.UseVisualStyleBackColor = false;
            this.btnModeAdd.Click += new System.EventHandler(this.btnModeAdd_Click);
            // 
            // pnlAdd
            // 
            this.pnlAdd.BackColor = System.Drawing.Color.Black;
            this.pnlAdd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAdd.Controls.Add(this.gbxAdd);
            this.pnlAdd.Location = new System.Drawing.Point(132, 60);
            this.pnlAdd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlAdd.Name = "pnlAdd";
            this.pnlAdd.Size = new System.Drawing.Size(1317, 859);
            this.pnlAdd.TabIndex = 17;
            // 
            // gbxAdd
            // 
            this.gbxAdd.BackColor = System.Drawing.Color.Black;
            this.gbxAdd.Controls.Add(this.txtAddDeliveryPICContactID2);
            this.gbxAdd.Controls.Add(this.txtAddDeliveryPICContactID1);
            this.gbxAdd.Controls.Add(this.txtAddDeliveryPICContactNo2);
            this.gbxAdd.Controls.Add(this.txtAddDeliveryPICContactNo1);
            this.gbxAdd.Controls.Add(this.cbxAddDeliveryPICContactName2);
            this.gbxAdd.Controls.Add(this.cbxAddDeliveryPICContactName1);
            this.gbxAdd.Controls.Add(this.lblAddCaption26);
            this.gbxAdd.Controls.Add(this.lblAddCaption25);
            this.gbxAdd.Controls.Add(this.btnAddCancel);
            this.gbxAdd.Controls.Add(this.txtAddDriverContactNo);
            this.gbxAdd.Controls.Add(this.lblAddCaption05);
            this.gbxAdd.Controls.Add(this.btnAddSave);
            this.gbxAdd.Controls.Add(this.cbxAddVehicleNo);
            this.gbxAdd.Controls.Add(this.lblAddCaption16);
            this.gbxAdd.Controls.Add(this.cbxAddSupplierCode);
            this.gbxAdd.Controls.Add(this.cbxAddDriverNRIC);
            this.gbxAdd.Controls.Add(this.txtAddDriverStatus);
            this.gbxAdd.Controls.Add(this.lblAddCaption14);
            this.gbxAdd.Controls.Add(this.txtAddDeliveryDateRemarks);
            this.gbxAdd.Controls.Add(this.lblAddCaption13);
            this.gbxAdd.Controls.Add(this.dtpAddDeliveryDate);
            this.gbxAdd.Controls.Add(this.lblAddCaption12);
            this.gbxAdd.Controls.Add(this.txtAddCreatedOn);
            this.gbxAdd.Controls.Add(this.txtAddDeliveryScheduleMasterID);
            this.gbxAdd.Controls.Add(this.lblAddCaption11);
            this.gbxAdd.Controls.Add(this.lblAddCaption10);
            this.gbxAdd.Controls.Add(this.txtAddTransporterName);
            this.gbxAdd.Controls.Add(this.lblAddCaption09);
            this.gbxAdd.Controls.Add(this.txtAddSupplierName);
            this.gbxAdd.Controls.Add(this.lblAddCaption08);
            this.gbxAdd.Controls.Add(this.lblAddCaption07);
            this.gbxAdd.Controls.Add(this.lblAddCaption06);
            this.gbxAdd.Controls.Add(this.txtAddRemarks);
            this.gbxAdd.Controls.Add(this.lblAddCaption04);
            this.gbxAdd.Controls.Add(this.lblAddCaption02);
            this.gbxAdd.Controls.Add(this.lblAddCaption01);
            this.gbxAdd.Controls.Add(this.txtAddDriverName);
            this.gbxAdd.Controls.Add(this.lblAddCaption03);
            this.gbxAdd.Controls.Add(this.pnlAddDeliveryMaterial);
            this.gbxAdd.Controls.Add(this.cbxAddTransporterCode);
            this.gbxAdd.Location = new System.Drawing.Point(42, 17);
            this.gbxAdd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.gbxAdd.Name = "gbxAdd";
            this.gbxAdd.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.gbxAdd.Size = new System.Drawing.Size(1233, 815);
            this.gbxAdd.TabIndex = 1;
            this.gbxAdd.TabStop = false;
            this.gbxAdd.Enter += new System.EventHandler(this.gbxAdd_Enter);
            // 
            // txtAddDeliveryPICContactID2
            // 
            this.txtAddDeliveryPICContactID2.BackColor = System.Drawing.SystemColors.Info;
            this.txtAddDeliveryPICContactID2.Location = new System.Drawing.Point(1092, 142);
            this.txtAddDeliveryPICContactID2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAddDeliveryPICContactID2.Name = "txtAddDeliveryPICContactID2";
            this.txtAddDeliveryPICContactID2.ReadOnly = true;
            this.txtAddDeliveryPICContactID2.Size = new System.Drawing.Size(26, 26);
            this.txtAddDeliveryPICContactID2.TabIndex = 46;
            this.txtAddDeliveryPICContactID2.TabStop = false;
            this.txtAddDeliveryPICContactID2.Visible = false;
            // 
            // txtAddDeliveryPICContactID1
            // 
            this.txtAddDeliveryPICContactID1.BackColor = System.Drawing.SystemColors.Info;
            this.txtAddDeliveryPICContactID1.Location = new System.Drawing.Point(1092, 102);
            this.txtAddDeliveryPICContactID1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAddDeliveryPICContactID1.Name = "txtAddDeliveryPICContactID1";
            this.txtAddDeliveryPICContactID1.ReadOnly = true;
            this.txtAddDeliveryPICContactID1.Size = new System.Drawing.Size(26, 26);
            this.txtAddDeliveryPICContactID1.TabIndex = 45;
            this.txtAddDeliveryPICContactID1.TabStop = false;
            this.txtAddDeliveryPICContactID1.Visible = false;
            // 
            // txtAddDeliveryPICContactNo2
            // 
            this.txtAddDeliveryPICContactNo2.BackColor = System.Drawing.SystemColors.Info;
            this.txtAddDeliveryPICContactNo2.Location = new System.Drawing.Point(967, 142);
            this.txtAddDeliveryPICContactNo2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAddDeliveryPICContactNo2.Name = "txtAddDeliveryPICContactNo2";
            this.txtAddDeliveryPICContactNo2.ReadOnly = true;
            this.txtAddDeliveryPICContactNo2.Size = new System.Drawing.Size(126, 26);
            this.txtAddDeliveryPICContactNo2.TabIndex = 44;
            this.txtAddDeliveryPICContactNo2.TabStop = false;
            // 
            // txtAddDeliveryPICContactNo1
            // 
            this.txtAddDeliveryPICContactNo1.BackColor = System.Drawing.SystemColors.Info;
            this.txtAddDeliveryPICContactNo1.Location = new System.Drawing.Point(967, 102);
            this.txtAddDeliveryPICContactNo1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAddDeliveryPICContactNo1.Name = "txtAddDeliveryPICContactNo1";
            this.txtAddDeliveryPICContactNo1.ReadOnly = true;
            this.txtAddDeliveryPICContactNo1.Size = new System.Drawing.Size(126, 26);
            this.txtAddDeliveryPICContactNo1.TabIndex = 43;
            this.txtAddDeliveryPICContactNo1.TabStop = false;
            // 
            // cbxAddDeliveryPICContactName2
            // 
            this.cbxAddDeliveryPICContactName2.BorderStyle = MTGCComboBox.TipiBordi.Fixed3D;
            this.cbxAddDeliveryPICContactName2.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.cbxAddDeliveryPICContactName2.ColumnNum = 1;
            this.cbxAddDeliveryPICContactName2.ColumnWidth = "120";
            this.cbxAddDeliveryPICContactName2.DisplayMember = "Text";
            this.cbxAddDeliveryPICContactName2.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbxAddDeliveryPICContactName2.DropDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.cbxAddDeliveryPICContactName2.DropDownForeColor = System.Drawing.Color.Black;
            this.cbxAddDeliveryPICContactName2.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
            this.cbxAddDeliveryPICContactName2.DropDownWidth = 150;
            this.cbxAddDeliveryPICContactName2.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxAddDeliveryPICContactName2.GridLineColor = System.Drawing.Color.LightGray;
            this.cbxAddDeliveryPICContactName2.GridLineHorizontal = false;
            this.cbxAddDeliveryPICContactName2.GridLineVertical = true;
            this.cbxAddDeliveryPICContactName2.LoadingType = MTGCComboBox.CaricamentoCombo.ComboBoxItem;
            this.cbxAddDeliveryPICContactName2.Location = new System.Drawing.Point(699, 142);
            this.cbxAddDeliveryPICContactName2.ManagingFastMouseMoving = true;
            this.cbxAddDeliveryPICContactName2.ManagingFastMouseMovingInterval = 30;
            this.cbxAddDeliveryPICContactName2.Name = "cbxAddDeliveryPICContactName2";
            this.cbxAddDeliveryPICContactName2.Size = new System.Drawing.Size(257, 27);
            this.cbxAddDeliveryPICContactName2.TabIndex = 6;
            this.cbxAddDeliveryPICContactName2.SelectedIndexChanged += new System.EventHandler(this.cbxAddDeliveryPICContactName2_SelectedIndexChanged);
            this.cbxAddDeliveryPICContactName2.SelectedValueChanged += new System.EventHandler(this.cbxAddDeliveryPICContactName2_SelectedValueChanged);
            this.cbxAddDeliveryPICContactName2.TextChanged += new System.EventHandler(this.cbxAddDeliveryPICContactName2_TextChanged);
            // 
            // cbxAddDeliveryPICContactName1
            // 
            this.cbxAddDeliveryPICContactName1.BorderStyle = MTGCComboBox.TipiBordi.Fixed3D;
            this.cbxAddDeliveryPICContactName1.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.cbxAddDeliveryPICContactName1.ColumnNum = 1;
            this.cbxAddDeliveryPICContactName1.ColumnWidth = "120";
            this.cbxAddDeliveryPICContactName1.DisplayMember = "Text";
            this.cbxAddDeliveryPICContactName1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbxAddDeliveryPICContactName1.DropDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.cbxAddDeliveryPICContactName1.DropDownForeColor = System.Drawing.Color.Black;
            this.cbxAddDeliveryPICContactName1.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
            this.cbxAddDeliveryPICContactName1.DropDownWidth = 150;
            this.cbxAddDeliveryPICContactName1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxAddDeliveryPICContactName1.GridLineColor = System.Drawing.Color.LightGray;
            this.cbxAddDeliveryPICContactName1.GridLineHorizontal = false;
            this.cbxAddDeliveryPICContactName1.GridLineVertical = true;
            this.cbxAddDeliveryPICContactName1.LoadingType = MTGCComboBox.CaricamentoCombo.ComboBoxItem;
            this.cbxAddDeliveryPICContactName1.Location = new System.Drawing.Point(699, 101);
            this.cbxAddDeliveryPICContactName1.ManagingFastMouseMoving = true;
            this.cbxAddDeliveryPICContactName1.ManagingFastMouseMovingInterval = 30;
            this.cbxAddDeliveryPICContactName1.Name = "cbxAddDeliveryPICContactName1";
            this.cbxAddDeliveryPICContactName1.Size = new System.Drawing.Size(257, 27);
            this.cbxAddDeliveryPICContactName1.TabIndex = 5;
            this.cbxAddDeliveryPICContactName1.SelectedIndexChanged += new System.EventHandler(this.cbxAddDeliveryPICContactName1_SelectedIndexChanged);
            this.cbxAddDeliveryPICContactName1.SelectedValueChanged += new System.EventHandler(this.cbxAddDeliveryPICContactName1_SelectedValueChanged);
            this.cbxAddDeliveryPICContactName1.TextChanged += new System.EventHandler(this.cbxAddDeliveryPICContactName1_TextChanged);
            // 
            // lblAddCaption26
            // 
            this.lblAddCaption26.AutoSize = true;
            this.lblAddCaption26.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption26.Location = new System.Drawing.Point(675, 145);
            this.lblAddCaption26.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption26.Name = "lblAddCaption26";
            this.lblAddCaption26.Size = new System.Drawing.Size(22, 20);
            this.lblAddCaption26.TabIndex = 42;
            this.lblAddCaption26.Text = "2.";
            // 
            // lblAddCaption25
            // 
            this.lblAddCaption25.AutoSize = true;
            this.lblAddCaption25.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption25.Location = new System.Drawing.Point(675, 103);
            this.lblAddCaption25.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption25.Name = "lblAddCaption25";
            this.lblAddCaption25.Size = new System.Drawing.Size(22, 20);
            this.lblAddCaption25.TabIndex = 40;
            this.lblAddCaption25.Text = "1.";
            // 
            // btnAddCancel
            // 
            this.btnAddCancel.BackColor = System.Drawing.Color.Blue;
            this.btnAddCancel.ForeColor = System.Drawing.Color.White;
            this.btnAddCancel.Location = new System.Drawing.Point(1122, 102);
            this.btnAddCancel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAddCancel.Name = "btnAddCancel";
            this.btnAddCancel.Size = new System.Drawing.Size(95, 42);
            this.btnAddCancel.TabIndex = 21;
            this.btnAddCancel.Text = "Cancel";
            this.btnAddCancel.UseVisualStyleBackColor = false;
            this.btnAddCancel.Click += new System.EventHandler(this.btnAddCancel_Click);
            // 
            // txtAddDriverContactNo
            // 
            this.txtAddDriverContactNo.BackColor = System.Drawing.SystemColors.Info;
            this.txtAddDriverContactNo.Location = new System.Drawing.Point(198, 350);
            this.txtAddDriverContactNo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAddDriverContactNo.Name = "txtAddDriverContactNo";
            this.txtAddDriverContactNo.ReadOnly = true;
            this.txtAddDriverContactNo.Size = new System.Drawing.Size(167, 26);
            this.txtAddDriverContactNo.TabIndex = 38;
            this.txtAddDriverContactNo.TabStop = false;
            // 
            // lblAddCaption05
            // 
            this.lblAddCaption05.AutoSize = true;
            this.lblAddCaption05.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption05.Location = new System.Drawing.Point(17, 353);
            this.lblAddCaption05.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption05.Name = "lblAddCaption05";
            this.lblAddCaption05.Size = new System.Drawing.Size(154, 20);
            this.lblAddCaption05.TabIndex = 37;
            this.lblAddCaption05.Text = "Driver Contact No :";
            // 
            // btnAddSave
            // 
            this.btnAddSave.BackColor = System.Drawing.Color.Blue;
            this.btnAddSave.ForeColor = System.Drawing.Color.White;
            this.btnAddSave.Location = new System.Drawing.Point(1122, 52);
            this.btnAddSave.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAddSave.Name = "btnAddSave";
            this.btnAddSave.Size = new System.Drawing.Size(95, 42);
            this.btnAddSave.TabIndex = 20;
            this.btnAddSave.Text = "Save";
            this.btnAddSave.UseVisualStyleBackColor = false;
            this.btnAddSave.Click += new System.EventHandler(this.btnAddSave_Click);
            // 
            // cbxAddVehicleNo
            // 
            this.cbxAddVehicleNo.BorderStyle = MTGCComboBox.TipiBordi.Fixed3D;
            this.cbxAddVehicleNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.cbxAddVehicleNo.ColumnNum = 1;
            this.cbxAddVehicleNo.ColumnWidth = "120";
            this.cbxAddVehicleNo.DisplayMember = "Text";
            this.cbxAddVehicleNo.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbxAddVehicleNo.DropDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.cbxAddVehicleNo.DropDownForeColor = System.Drawing.Color.Black;
            this.cbxAddVehicleNo.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
            this.cbxAddVehicleNo.DropDownWidth = 150;
            this.cbxAddVehicleNo.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxAddVehicleNo.GridLineColor = System.Drawing.Color.LightGray;
            this.cbxAddVehicleNo.GridLineHorizontal = false;
            this.cbxAddVehicleNo.GridLineVertical = true;
            this.cbxAddVehicleNo.LoadingType = MTGCComboBox.CaricamentoCombo.ComboBoxItem;
            this.cbxAddVehicleNo.Location = new System.Drawing.Point(198, 268);
            this.cbxAddVehicleNo.ManagingFastMouseMoving = true;
            this.cbxAddVehicleNo.ManagingFastMouseMovingInterval = 30;
            this.cbxAddVehicleNo.Name = "cbxAddVehicleNo";
            this.cbxAddVehicleNo.Size = new System.Drawing.Size(174, 27);
            this.cbxAddVehicleNo.TabIndex = 10;
            this.cbxAddVehicleNo.SelectedIndexChanged += new System.EventHandler(this.cbxAddVehicleNo_SelectedIndexChanged);
            this.cbxAddVehicleNo.SelectedValueChanged += new System.EventHandler(this.cbxAddVehicleNo_SelectedValueChanged);
            // 
            // lblAddCaption16
            // 
            this.lblAddCaption16.AutoSize = true;
            this.lblAddCaption16.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption16.Location = new System.Drawing.Point(17, 272);
            this.lblAddCaption16.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption16.Name = "lblAddCaption16";
            this.lblAddCaption16.Size = new System.Drawing.Size(106, 20);
            this.lblAddCaption16.TabIndex = 32;
            this.lblAddCaption16.Text = "Vehicle No* :";
            // 
            // cbxAddSupplierCode
            // 
            this.cbxAddSupplierCode.BorderStyle = MTGCComboBox.TipiBordi.Fixed3D;
            this.cbxAddSupplierCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.cbxAddSupplierCode.ColumnNum = 1;
            this.cbxAddSupplierCode.ColumnWidth = "120";
            this.cbxAddSupplierCode.DisplayMember = "Text";
            this.cbxAddSupplierCode.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbxAddSupplierCode.DropDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.cbxAddSupplierCode.DropDownForeColor = System.Drawing.Color.Black;
            this.cbxAddSupplierCode.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
            this.cbxAddSupplierCode.DropDownWidth = 150;
            this.cbxAddSupplierCode.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxAddSupplierCode.GridLineColor = System.Drawing.Color.LightGray;
            this.cbxAddSupplierCode.GridLineHorizontal = false;
            this.cbxAddSupplierCode.GridLineVertical = true;
            this.cbxAddSupplierCode.LoadingType = MTGCComboBox.CaricamentoCombo.ComboBoxItem;
            this.cbxAddSupplierCode.Location = new System.Drawing.Point(198, 185);
            this.cbxAddSupplierCode.ManagingFastMouseMoving = true;
            this.cbxAddSupplierCode.ManagingFastMouseMovingInterval = 30;
            this.cbxAddSupplierCode.Name = "cbxAddSupplierCode";
            this.cbxAddSupplierCode.Size = new System.Drawing.Size(174, 27);
            this.cbxAddSupplierCode.TabIndex = 8;
            this.cbxAddSupplierCode.SelectedIndexChanged += new System.EventHandler(this.cbxAddSupplierCode_SelectedIndexChanged);
            this.cbxAddSupplierCode.SelectedValueChanged += new System.EventHandler(this.cbxAddSupplierCode_SelectedValueChanged);
            // 
            // cbxAddDriverNRIC
            // 
            this.cbxAddDriverNRIC.BorderStyle = MTGCComboBox.TipiBordi.Fixed3D;
            this.cbxAddDriverNRIC.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.cbxAddDriverNRIC.ColumnNum = 1;
            this.cbxAddDriverNRIC.ColumnWidth = "120";
            this.cbxAddDriverNRIC.DisplayMember = "Text";
            this.cbxAddDriverNRIC.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbxAddDriverNRIC.DropDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.cbxAddDriverNRIC.DropDownForeColor = System.Drawing.Color.Black;
            this.cbxAddDriverNRIC.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
            this.cbxAddDriverNRIC.DropDownWidth = 150;
            this.cbxAddDriverNRIC.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxAddDriverNRIC.GridLineColor = System.Drawing.Color.LightGray;
            this.cbxAddDriverNRIC.GridLineHorizontal = false;
            this.cbxAddDriverNRIC.GridLineVertical = true;
            this.cbxAddDriverNRIC.LoadingType = MTGCComboBox.CaricamentoCombo.ComboBoxItem;
            this.cbxAddDriverNRIC.Location = new System.Drawing.Point(198, 308);
            this.cbxAddDriverNRIC.ManagingFastMouseMoving = true;
            this.cbxAddDriverNRIC.ManagingFastMouseMovingInterval = 30;
            this.cbxAddDriverNRIC.Name = "cbxAddDriverNRIC";
            this.cbxAddDriverNRIC.Size = new System.Drawing.Size(174, 27);
            this.cbxAddDriverNRIC.TabIndex = 11;
            this.cbxAddDriverNRIC.SelectedIndexChanged += new System.EventHandler(this.cbxAddDriverNRIC_SelectedIndexChanged);
            this.cbxAddDriverNRIC.SelectedValueChanged += new System.EventHandler(this.cbxAddDriverNRIC_SelectedValueChanged);
            // 
            // txtAddDriverStatus
            // 
            this.txtAddDriverStatus.BackColor = System.Drawing.SystemColors.Info;
            this.txtAddDriverStatus.Location = new System.Drawing.Point(675, 350);
            this.txtAddDriverStatus.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAddDriverStatus.Name = "txtAddDriverStatus";
            this.txtAddDriverStatus.ReadOnly = true;
            this.txtAddDriverStatus.Size = new System.Drawing.Size(167, 26);
            this.txtAddDriverStatus.TabIndex = 28;
            this.txtAddDriverStatus.TabStop = false;
            // 
            // lblAddCaption14
            // 
            this.lblAddCaption14.AutoSize = true;
            this.lblAddCaption14.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption14.Location = new System.Drawing.Point(17, 147);
            this.lblAddCaption14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption14.Name = "lblAddCaption14";
            this.lblAddCaption14.Size = new System.Drawing.Size(193, 20);
            this.lblAddCaption14.TabIndex = 26;
            this.lblAddCaption14.Text = "Delivery Date Remarks :";
            // 
            // txtAddDeliveryDateRemarks
            // 
            this.txtAddDeliveryDateRemarks.BackColor = System.Drawing.SystemColors.Window;
            this.txtAddDeliveryDateRemarks.Location = new System.Drawing.Point(212, 142);
            this.txtAddDeliveryDateRemarks.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAddDeliveryDateRemarks.Name = "txtAddDeliveryDateRemarks";
            this.txtAddDeliveryDateRemarks.Size = new System.Drawing.Size(417, 26);
            this.txtAddDeliveryDateRemarks.TabIndex = 7;
            this.txtAddDeliveryDateRemarks.TextChanged += new System.EventHandler(this.txtAddDeliveryDateRemarks_TextChanged);
            // 
            // lblAddCaption13
            // 
            this.lblAddCaption13.AutoSize = true;
            this.lblAddCaption13.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption13.Location = new System.Drawing.Point(417, 103);
            this.lblAddCaption13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption13.Name = "lblAddCaption13";
            this.lblAddCaption13.Size = new System.Drawing.Size(260, 20);
            this.lblAddCaption13.TabIndex = 24;
            this.lblAddCaption13.Text = "Delivery PIC Contact Name / No :";
            // 
            // dtpAddDeliveryDate
            // 
            this.dtpAddDeliveryDate.CustomFormat = "dd/MM/yyyy";
            this.dtpAddDeliveryDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpAddDeliveryDate.Location = new System.Drawing.Point(198, 100);
            this.dtpAddDeliveryDate.Name = "dtpAddDeliveryDate";
            this.dtpAddDeliveryDate.Size = new System.Drawing.Size(174, 26);
            this.dtpAddDeliveryDate.TabIndex = 4;
            // 
            // lblAddCaption12
            // 
            this.lblAddCaption12.AutoSize = true;
            this.lblAddCaption12.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption12.Location = new System.Drawing.Point(17, 103);
            this.lblAddCaption12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption12.Name = "lblAddCaption12";
            this.lblAddCaption12.Size = new System.Drawing.Size(121, 20);
            this.lblAddCaption12.TabIndex = 22;
            this.lblAddCaption12.Text = "Delivery Date :";
            // 
            // txtAddCreatedOn
            // 
            this.txtAddCreatedOn.BackColor = System.Drawing.SystemColors.Info;
            this.txtAddCreatedOn.Location = new System.Drawing.Point(675, 58);
            this.txtAddCreatedOn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAddCreatedOn.Name = "txtAddCreatedOn";
            this.txtAddCreatedOn.ReadOnly = true;
            this.txtAddCreatedOn.Size = new System.Drawing.Size(167, 26);
            this.txtAddCreatedOn.TabIndex = 21;
            this.txtAddCreatedOn.TabStop = false;
            this.txtAddCreatedOn.Visible = false;
            // 
            // txtAddDeliveryScheduleMasterID
            // 
            this.txtAddDeliveryScheduleMasterID.BackColor = System.Drawing.SystemColors.Info;
            this.txtAddDeliveryScheduleMasterID.Location = new System.Drawing.Point(198, 58);
            this.txtAddDeliveryScheduleMasterID.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAddDeliveryScheduleMasterID.Name = "txtAddDeliveryScheduleMasterID";
            this.txtAddDeliveryScheduleMasterID.ReadOnly = true;
            this.txtAddDeliveryScheduleMasterID.Size = new System.Drawing.Size(167, 26);
            this.txtAddDeliveryScheduleMasterID.TabIndex = 20;
            this.txtAddDeliveryScheduleMasterID.TabStop = false;
            // 
            // lblAddCaption11
            // 
            this.lblAddCaption11.AutoSize = true;
            this.lblAddCaption11.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption11.Location = new System.Drawing.Point(493, 62);
            this.lblAddCaption11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption11.Name = "lblAddCaption11";
            this.lblAddCaption11.Size = new System.Drawing.Size(137, 20);
            this.lblAddCaption11.TabIndex = 19;
            this.lblAddCaption11.Text = "Document Date :";
            this.lblAddCaption11.Visible = false;
            // 
            // lblAddCaption10
            // 
            this.lblAddCaption10.AutoSize = true;
            this.lblAddCaption10.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption10.Location = new System.Drawing.Point(17, 62);
            this.lblAddCaption10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption10.Name = "lblAddCaption10";
            this.lblAddCaption10.Size = new System.Drawing.Size(122, 20);
            this.lblAddCaption10.TabIndex = 18;
            this.lblAddCaption10.Text = "Document No :";
            // 
            // txtAddTransporterName
            // 
            this.txtAddTransporterName.BackColor = System.Drawing.SystemColors.Info;
            this.txtAddTransporterName.Location = new System.Drawing.Point(675, 227);
            this.txtAddTransporterName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAddTransporterName.Name = "txtAddTransporterName";
            this.txtAddTransporterName.ReadOnly = true;
            this.txtAddTransporterName.Size = new System.Drawing.Size(417, 26);
            this.txtAddTransporterName.TabIndex = 16;
            this.txtAddTransporterName.TabStop = false;
            // 
            // lblAddCaption09
            // 
            this.lblAddCaption09.AutoSize = true;
            this.lblAddCaption09.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption09.Location = new System.Drawing.Point(493, 230);
            this.lblAddCaption09.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption09.Name = "lblAddCaption09";
            this.lblAddCaption09.Size = new System.Drawing.Size(155, 20);
            this.lblAddCaption09.TabIndex = 17;
            this.lblAddCaption09.Text = "Transporter Name :";
            // 
            // txtAddSupplierName
            // 
            this.txtAddSupplierName.BackColor = System.Drawing.SystemColors.Info;
            this.txtAddSupplierName.Location = new System.Drawing.Point(675, 185);
            this.txtAddSupplierName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAddSupplierName.Name = "txtAddSupplierName";
            this.txtAddSupplierName.ReadOnly = true;
            this.txtAddSupplierName.Size = new System.Drawing.Size(417, 26);
            this.txtAddSupplierName.TabIndex = 5;
            this.txtAddSupplierName.TabStop = false;
            // 
            // lblAddCaption08
            // 
            this.lblAddCaption08.AutoSize = true;
            this.lblAddCaption08.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption08.Location = new System.Drawing.Point(493, 188);
            this.lblAddCaption08.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption08.Name = "lblAddCaption08";
            this.lblAddCaption08.Size = new System.Drawing.Size(129, 20);
            this.lblAddCaption08.TabIndex = 13;
            this.lblAddCaption08.Text = "Supplier Name :";
            // 
            // lblAddCaption07
            // 
            this.lblAddCaption07.AutoSize = true;
            this.lblAddCaption07.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption07.Location = new System.Drawing.Point(17, 188);
            this.lblAddCaption07.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption07.Name = "lblAddCaption07";
            this.lblAddCaption07.Size = new System.Drawing.Size(130, 20);
            this.lblAddCaption07.TabIndex = 6;
            this.lblAddCaption07.Text = "Supplier Code* :";
            // 
            // lblAddCaption06
            // 
            this.lblAddCaption06.AutoSize = true;
            this.lblAddCaption06.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption06.Location = new System.Drawing.Point(17, 395);
            this.lblAddCaption06.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption06.Name = "lblAddCaption06";
            this.lblAddCaption06.Size = new System.Drawing.Size(86, 20);
            this.lblAddCaption06.TabIndex = 12;
            this.lblAddCaption06.Text = "Remarks :";
            // 
            // txtAddRemarks
            // 
            this.txtAddRemarks.Location = new System.Drawing.Point(198, 392);
            this.txtAddRemarks.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAddRemarks.Name = "txtAddRemarks";
            this.txtAddRemarks.Size = new System.Drawing.Size(417, 26);
            this.txtAddRemarks.TabIndex = 12;
            // 
            // lblAddCaption04
            // 
            this.lblAddCaption04.AutoSize = true;
            this.lblAddCaption04.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption04.Location = new System.Drawing.Point(493, 353);
            this.lblAddCaption04.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption04.Name = "lblAddCaption04";
            this.lblAddCaption04.Size = new System.Drawing.Size(118, 20);
            this.lblAddCaption04.TabIndex = 3;
            this.lblAddCaption04.Text = "Driver Status :";
            // 
            // lblAddCaption02
            // 
            this.lblAddCaption02.AutoSize = true;
            this.lblAddCaption02.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption02.Location = new System.Drawing.Point(493, 312);
            this.lblAddCaption02.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption02.Name = "lblAddCaption02";
            this.lblAddCaption02.Size = new System.Drawing.Size(114, 20);
            this.lblAddCaption02.TabIndex = 1;
            this.lblAddCaption02.Text = "Driver Name :";
            // 
            // lblAddCaption01
            // 
            this.lblAddCaption01.AutoSize = true;
            this.lblAddCaption01.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption01.Location = new System.Drawing.Point(17, 230);
            this.lblAddCaption01.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption01.Name = "lblAddCaption01";
            this.lblAddCaption01.Size = new System.Drawing.Size(156, 20);
            this.lblAddCaption01.TabIndex = 0;
            this.lblAddCaption01.Text = "Transporter Code* :";
            // 
            // txtAddDriverName
            // 
            this.txtAddDriverName.BackColor = System.Drawing.SystemColors.Info;
            this.txtAddDriverName.Location = new System.Drawing.Point(675, 308);
            this.txtAddDriverName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAddDriverName.Name = "txtAddDriverName";
            this.txtAddDriverName.ReadOnly = true;
            this.txtAddDriverName.Size = new System.Drawing.Size(417, 26);
            this.txtAddDriverName.TabIndex = 7;
            this.txtAddDriverName.TabStop = false;
            // 
            // lblAddCaption03
            // 
            this.lblAddCaption03.AutoSize = true;
            this.lblAddCaption03.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption03.Location = new System.Drawing.Point(17, 312);
            this.lblAddCaption03.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption03.Name = "lblAddCaption03";
            this.lblAddCaption03.Size = new System.Drawing.Size(116, 20);
            this.lblAddCaption03.TabIndex = 2;
            this.lblAddCaption03.Text = "Driver NRIC* :";
            this.lblAddCaption03.Click += new System.EventHandler(this.lblAddCaption03_Click);
            // 
            // pnlAddDeliveryMaterial
            // 
            this.pnlAddDeliveryMaterial.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAddDeliveryMaterial.Controls.Add(this.lblAddMaterialRowCount);
            this.pnlAddDeliveryMaterial.Controls.Add(this.btnAddDeliveryMaterialList);
            this.pnlAddDeliveryMaterial.Controls.Add(this.lblAddCaption18);
            this.pnlAddDeliveryMaterial.Controls.Add(this.btnAddDeliveryMaterialAdd);
            this.pnlAddDeliveryMaterial.Controls.Add(this.pnlAddDeliveryMaterialList);
            this.pnlAddDeliveryMaterial.Controls.Add(this.pnlAddDeliveryMaterialAdd);
            this.pnlAddDeliveryMaterial.Location = new System.Drawing.Point(17, 442);
            this.pnlAddDeliveryMaterial.Name = "pnlAddDeliveryMaterial";
            this.pnlAddDeliveryMaterial.Size = new System.Drawing.Size(1200, 354);
            this.pnlAddDeliveryMaterial.TabIndex = 36;
            // 
            // lblAddMaterialRowCount
            // 
            this.lblAddMaterialRowCount.AutoSize = true;
            this.lblAddMaterialRowCount.ForeColor = System.Drawing.Color.White;
            this.lblAddMaterialRowCount.Location = new System.Drawing.Point(1074, 22);
            this.lblAddMaterialRowCount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddMaterialRowCount.Name = "lblAddMaterialRowCount";
            this.lblAddMaterialRowCount.Size = new System.Drawing.Size(115, 20);
            this.lblAddMaterialRowCount.TabIndex = 48;
            this.lblAddMaterialRowCount.Text = "Row Count : 0";
            this.lblAddMaterialRowCount.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // btnAddDeliveryMaterialList
            // 
            this.btnAddDeliveryMaterialList.BackColor = System.Drawing.Color.Blue;
            this.btnAddDeliveryMaterialList.ForeColor = System.Drawing.Color.White;
            this.btnAddDeliveryMaterialList.Location = new System.Drawing.Point(392, 12);
            this.btnAddDeliveryMaterialList.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAddDeliveryMaterialList.Name = "btnAddDeliveryMaterialList";
            this.btnAddDeliveryMaterialList.Size = new System.Drawing.Size(88, 42);
            this.btnAddDeliveryMaterialList.TabIndex = 13;
            this.btnAddDeliveryMaterialList.Text = "List";
            this.btnAddDeliveryMaterialList.UseVisualStyleBackColor = false;
            this.btnAddDeliveryMaterialList.Click += new System.EventHandler(this.btnAddDeliveryMaterialList_Click);
            // 
            // lblAddCaption18
            // 
            this.lblAddCaption18.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAddCaption18.AutoSize = true;
            this.lblAddCaption18.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddCaption18.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption18.Location = new System.Drawing.Point(12, 17);
            this.lblAddCaption18.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption18.Name = "lblAddCaption18";
            this.lblAddCaption18.Size = new System.Drawing.Size(332, 29);
            this.lblAddCaption18.TabIndex = 43;
            this.lblAddCaption18.Text = "LIST DELIVERY MATERIAL";
            this.lblAddCaption18.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnAddDeliveryMaterialAdd
            // 
            this.btnAddDeliveryMaterialAdd.BackColor = System.Drawing.Color.Blue;
            this.btnAddDeliveryMaterialAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddDeliveryMaterialAdd.ForeColor = System.Drawing.Color.White;
            this.btnAddDeliveryMaterialAdd.Location = new System.Drawing.Point(488, 12);
            this.btnAddDeliveryMaterialAdd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAddDeliveryMaterialAdd.Name = "btnAddDeliveryMaterialAdd";
            this.btnAddDeliveryMaterialAdd.Size = new System.Drawing.Size(88, 42);
            this.btnAddDeliveryMaterialAdd.TabIndex = 14;
            this.btnAddDeliveryMaterialAdd.Text = "+";
            this.btnAddDeliveryMaterialAdd.UseVisualStyleBackColor = false;
            this.btnAddDeliveryMaterialAdd.Click += new System.EventHandler(this.btnAddDeliveryMaterialAdd_Click);
            // 
            // pnlAddDeliveryMaterialList
            // 
            this.pnlAddDeliveryMaterialList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAddDeliveryMaterialList.Controls.Add(this.dgViewAddDeliveryMaterial);
            this.pnlAddDeliveryMaterialList.Location = new System.Drawing.Point(12, 58);
            this.pnlAddDeliveryMaterialList.Name = "pnlAddDeliveryMaterialList";
            this.pnlAddDeliveryMaterialList.Size = new System.Drawing.Size(1175, 280);
            this.pnlAddDeliveryMaterialList.TabIndex = 46;
            // 
            // dgViewAddDeliveryMaterial
            // 
            this.dgViewAddDeliveryMaterial.AllowUserToAddRows = false;
            this.dgViewAddDeliveryMaterial.AllowUserToDeleteRows = false;
            this.dgViewAddDeliveryMaterial.AllowUserToOrderColumns = true;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.Black;
            this.dgViewAddDeliveryMaterial.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
            this.dgViewAddDeliveryMaterial.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgViewAddDeliveryMaterial.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgViewAddDeliveryMaterial.ColumnHeadersHeight = 34;
            this.dgViewAddDeliveryMaterial.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colAddRemove,
            this.colAddDeliveryScheduleDetailID,
            this.colAddDeliveryScheduleMasterID,
            this.colAddPurchaseOrderNo,
            this.colAddDeliveryOrderNo,
            this.colAddMaterialCode,
            this.colAddMaterialName,
            this.colAddDestinationCode,
            this.colAddDestinationName,
            this.colAddTicketNo,
            this.colAddIsCompleted,
            this.colAddIsInWeighed,
            this.colAddIsOutWeighed});
            this.dgViewAddDeliveryMaterial.Location = new System.Drawing.Point(17, 12);
            this.dgViewAddDeliveryMaterial.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgViewAddDeliveryMaterial.MultiSelect = false;
            this.dgViewAddDeliveryMaterial.Name = "dgViewAddDeliveryMaterial";
            this.dgViewAddDeliveryMaterial.RowHeadersWidth = 62;
            this.dgViewAddDeliveryMaterial.RowTemplate.Height = 28;
            this.dgViewAddDeliveryMaterial.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgViewAddDeliveryMaterial.Size = new System.Drawing.Size(1145, 253);
            this.dgViewAddDeliveryMaterial.TabIndex = 40;
            this.dgViewAddDeliveryMaterial.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgViewAddDeliveryMaterial_CellContentClick);
            // 
            // colAddRemove
            // 
            this.colAddRemove.HeaderText = "";
            this.colAddRemove.MinimumWidth = 8;
            this.colAddRemove.Name = "colAddRemove";
            this.colAddRemove.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colAddRemove.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.colAddRemove.Text = "Remove";
            this.colAddRemove.UseColumnTextForButtonValue = true;
            this.colAddRemove.Width = 23;
            // 
            // colAddDeliveryScheduleDetailID
            // 
            this.colAddDeliveryScheduleDetailID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colAddDeliveryScheduleDetailID.DataPropertyName = "DeliveryScheduleDetailID";
            this.colAddDeliveryScheduleDetailID.HeaderText = "Delivery Schedule Detail ID";
            this.colAddDeliveryScheduleDetailID.MinimumWidth = 8;
            this.colAddDeliveryScheduleDetailID.Name = "colAddDeliveryScheduleDetailID";
            this.colAddDeliveryScheduleDetailID.ReadOnly = true;
            this.colAddDeliveryScheduleDetailID.Visible = false;
            this.colAddDeliveryScheduleDetailID.Width = 200;
            // 
            // colAddDeliveryScheduleMasterID
            // 
            this.colAddDeliveryScheduleMasterID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colAddDeliveryScheduleMasterID.DataPropertyName = "DeliveryScheduleMasterID";
            this.colAddDeliveryScheduleMasterID.HeaderText = "Ducoment No";
            this.colAddDeliveryScheduleMasterID.MinimumWidth = 8;
            this.colAddDeliveryScheduleMasterID.Name = "colAddDeliveryScheduleMasterID";
            this.colAddDeliveryScheduleMasterID.ReadOnly = true;
            this.colAddDeliveryScheduleMasterID.Visible = false;
            this.colAddDeliveryScheduleMasterID.Width = 118;
            // 
            // colAddPurchaseOrderNo
            // 
            this.colAddPurchaseOrderNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colAddPurchaseOrderNo.DataPropertyName = "PurchaseOrderNo";
            this.colAddPurchaseOrderNo.HeaderText = "Purchase Order No";
            this.colAddPurchaseOrderNo.MinimumWidth = 8;
            this.colAddPurchaseOrderNo.Name = "colAddPurchaseOrderNo";
            this.colAddPurchaseOrderNo.ReadOnly = true;
            this.colAddPurchaseOrderNo.Width = 183;
            // 
            // colAddDeliveryOrderNo
            // 
            this.colAddDeliveryOrderNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colAddDeliveryOrderNo.DataPropertyName = "DeliveryOrderNo";
            this.colAddDeliveryOrderNo.HeaderText = "Delivery Order No";
            this.colAddDeliveryOrderNo.MinimumWidth = 8;
            this.colAddDeliveryOrderNo.Name = "colAddDeliveryOrderNo";
            this.colAddDeliveryOrderNo.ReadOnly = true;
            this.colAddDeliveryOrderNo.Width = 173;
            // 
            // colAddMaterialCode
            // 
            this.colAddMaterialCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colAddMaterialCode.DataPropertyName = "MaterialCode";
            this.colAddMaterialCode.HeaderText = "Material Code";
            this.colAddMaterialCode.MinimumWidth = 8;
            this.colAddMaterialCode.Name = "colAddMaterialCode";
            this.colAddMaterialCode.ReadOnly = true;
            this.colAddMaterialCode.Width = 142;
            // 
            // colAddMaterialName
            // 
            this.colAddMaterialName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colAddMaterialName.DataPropertyName = "MaterialName";
            this.colAddMaterialName.HeaderText = "Material Name";
            this.colAddMaterialName.MinimumWidth = 8;
            this.colAddMaterialName.Name = "colAddMaterialName";
            this.colAddMaterialName.ReadOnly = true;
            this.colAddMaterialName.Width = 147;
            // 
            // colAddDestinationCode
            // 
            this.colAddDestinationCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colAddDestinationCode.DataPropertyName = "DestinationCode";
            this.colAddDestinationCode.HeaderText = "Destination Code";
            this.colAddDestinationCode.MinimumWidth = 8;
            this.colAddDestinationCode.Name = "colAddDestinationCode";
            this.colAddDestinationCode.ReadOnly = true;
            this.colAddDestinationCode.Width = 167;
            // 
            // colAddDestinationName
            // 
            this.colAddDestinationName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colAddDestinationName.DataPropertyName = "DestinationName";
            this.colAddDestinationName.HeaderText = "Destination Name";
            this.colAddDestinationName.MinimumWidth = 8;
            this.colAddDestinationName.Name = "colAddDestinationName";
            this.colAddDestinationName.ReadOnly = true;
            this.colAddDestinationName.Width = 172;
            // 
            // colAddTicketNo
            // 
            this.colAddTicketNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colAddTicketNo.DataPropertyName = "TicketNo";
            this.colAddTicketNo.HeaderText = "Weight Ticket No";
            this.colAddTicketNo.MinimumWidth = 8;
            this.colAddTicketNo.Name = "colAddTicketNo";
            this.colAddTicketNo.ReadOnly = true;
            this.colAddTicketNo.Visible = false;
            this.colAddTicketNo.Width = 139;
            // 
            // colAddIsCompleted
            // 
            this.colAddIsCompleted.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colAddIsCompleted.DataPropertyName = "IsCompleted";
            this.colAddIsCompleted.HeaderText = "Delivered";
            this.colAddIsCompleted.MinimumWidth = 8;
            this.colAddIsCompleted.Name = "colAddIsCompleted";
            this.colAddIsCompleted.ReadOnly = true;
            this.colAddIsCompleted.Visible = false;
            this.colAddIsCompleted.Width = 72;
            // 
            // colAddIsInWeighed
            // 
            this.colAddIsInWeighed.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colAddIsInWeighed.DataPropertyName = "IsInWeighed";
            this.colAddIsInWeighed.HeaderText = "In Weighed";
            this.colAddIsInWeighed.MinimumWidth = 8;
            this.colAddIsInWeighed.Name = "colAddIsInWeighed";
            this.colAddIsInWeighed.ReadOnly = true;
            this.colAddIsInWeighed.Width = 98;
            // 
            // colAddIsOutWeighed
            // 
            this.colAddIsOutWeighed.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colAddIsOutWeighed.DataPropertyName = "IsOutWeighed";
            this.colAddIsOutWeighed.HeaderText = "Out Weighed";
            this.colAddIsOutWeighed.MinimumWidth = 8;
            this.colAddIsOutWeighed.Name = "colAddIsOutWeighed";
            this.colAddIsOutWeighed.ReadOnly = true;
            this.colAddIsOutWeighed.Width = 112;
            // 
            // pnlAddDeliveryMaterialAdd
            // 
            this.pnlAddDeliveryMaterialAdd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAddDeliveryMaterialAdd.Controls.Add(this.btnAddDeliveryMaterialSave);
            this.pnlAddDeliveryMaterialAdd.Controls.Add(this.cbxAddDestinationCode);
            this.pnlAddDeliveryMaterialAdd.Controls.Add(this.cbxAddMaterialCode);
            this.pnlAddDeliveryMaterialAdd.Controls.Add(this.txtAddDestinationName);
            this.pnlAddDeliveryMaterialAdd.Controls.Add(this.txtAddMaterialName);
            this.pnlAddDeliveryMaterialAdd.Controls.Add(this.lblAddCaption24);
            this.pnlAddDeliveryMaterialAdd.Controls.Add(this.lblAddCaption22);
            this.pnlAddDeliveryMaterialAdd.Controls.Add(this.lblAddCaption23);
            this.pnlAddDeliveryMaterialAdd.Controls.Add(this.lblAddCaption21);
            this.pnlAddDeliveryMaterialAdd.Controls.Add(this.txtAddDeliveryOrderNo);
            this.pnlAddDeliveryMaterialAdd.Controls.Add(this.lblAddCaption20);
            this.pnlAddDeliveryMaterialAdd.Controls.Add(this.txtAddPurchaseOrderNo);
            this.pnlAddDeliveryMaterialAdd.Controls.Add(this.lblAddCaption19);
            this.pnlAddDeliveryMaterialAdd.Location = new System.Drawing.Point(12, 58);
            this.pnlAddDeliveryMaterialAdd.Name = "pnlAddDeliveryMaterialAdd";
            this.pnlAddDeliveryMaterialAdd.Size = new System.Drawing.Size(1175, 224);
            this.pnlAddDeliveryMaterialAdd.TabIndex = 47;
            // 
            // btnAddDeliveryMaterialSave
            // 
            this.btnAddDeliveryMaterialSave.BackColor = System.Drawing.Color.Blue;
            this.btnAddDeliveryMaterialSave.ForeColor = System.Drawing.Color.White;
            this.btnAddDeliveryMaterialSave.Location = new System.Drawing.Point(202, 145);
            this.btnAddDeliveryMaterialSave.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnAddDeliveryMaterialSave.Name = "btnAddDeliveryMaterialSave";
            this.btnAddDeliveryMaterialSave.Size = new System.Drawing.Size(95, 42);
            this.btnAddDeliveryMaterialSave.TabIndex = 19;
            this.btnAddDeliveryMaterialSave.Text = "OK";
            this.btnAddDeliveryMaterialSave.UseVisualStyleBackColor = false;
            this.btnAddDeliveryMaterialSave.Click += new System.EventHandler(this.btnAddDeliveryMaterialSave_Click);
            // 
            // cbxAddDestinationCode
            // 
            this.cbxAddDestinationCode.BorderStyle = MTGCComboBox.TipiBordi.Fixed3D;
            this.cbxAddDestinationCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.cbxAddDestinationCode.ColumnNum = 1;
            this.cbxAddDestinationCode.ColumnWidth = "120";
            this.cbxAddDestinationCode.DisplayMember = "Text";
            this.cbxAddDestinationCode.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbxAddDestinationCode.DropDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.cbxAddDestinationCode.DropDownForeColor = System.Drawing.Color.Black;
            this.cbxAddDestinationCode.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
            this.cbxAddDestinationCode.DropDownWidth = 150;
            this.cbxAddDestinationCode.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxAddDestinationCode.GridLineColor = System.Drawing.Color.LightGray;
            this.cbxAddDestinationCode.GridLineHorizontal = false;
            this.cbxAddDestinationCode.GridLineVertical = true;
            this.cbxAddDestinationCode.LoadingType = MTGCComboBox.CaricamentoCombo.ComboBoxItem;
            this.cbxAddDestinationCode.Location = new System.Drawing.Point(202, 98);
            this.cbxAddDestinationCode.ManagingFastMouseMoving = true;
            this.cbxAddDestinationCode.ManagingFastMouseMovingInterval = 30;
            this.cbxAddDestinationCode.Name = "cbxAddDestinationCode";
            this.cbxAddDestinationCode.Size = new System.Drawing.Size(174, 27);
            this.cbxAddDestinationCode.TabIndex = 18;
            this.cbxAddDestinationCode.SelectedIndexChanged += new System.EventHandler(this.cbxAddDestinationCode_SelectedIndexChanged);
            this.cbxAddDestinationCode.SelectedValueChanged += new System.EventHandler(this.cbxAddDestinationCode_SelectedValueChanged);
            // 
            // cbxAddMaterialCode
            // 
            this.cbxAddMaterialCode.BorderStyle = MTGCComboBox.TipiBordi.Fixed3D;
            this.cbxAddMaterialCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.cbxAddMaterialCode.ColumnNum = 1;
            this.cbxAddMaterialCode.ColumnWidth = "120";
            this.cbxAddMaterialCode.DisplayMember = "Text";
            this.cbxAddMaterialCode.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbxAddMaterialCode.DropDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.cbxAddMaterialCode.DropDownForeColor = System.Drawing.Color.Black;
            this.cbxAddMaterialCode.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
            this.cbxAddMaterialCode.DropDownWidth = 150;
            this.cbxAddMaterialCode.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxAddMaterialCode.GridLineColor = System.Drawing.Color.LightGray;
            this.cbxAddMaterialCode.GridLineHorizontal = false;
            this.cbxAddMaterialCode.GridLineVertical = true;
            this.cbxAddMaterialCode.LoadingType = MTGCComboBox.CaricamentoCombo.ComboBoxItem;
            this.cbxAddMaterialCode.Location = new System.Drawing.Point(202, 57);
            this.cbxAddMaterialCode.ManagingFastMouseMoving = true;
            this.cbxAddMaterialCode.ManagingFastMouseMovingInterval = 30;
            this.cbxAddMaterialCode.Name = "cbxAddMaterialCode";
            this.cbxAddMaterialCode.Size = new System.Drawing.Size(174, 27);
            this.cbxAddMaterialCode.TabIndex = 17;
            this.cbxAddMaterialCode.SelectedIndexChanged += new System.EventHandler(this.cbxAddMaterialCode_SelectedIndexChanged);
            this.cbxAddMaterialCode.SelectedValueChanged += new System.EventHandler(this.cbxAddMaterialCode_SelectedValueChanged);
            // 
            // txtAddDestinationName
            // 
            this.txtAddDestinationName.BackColor = System.Drawing.SystemColors.Info;
            this.txtAddDestinationName.Location = new System.Drawing.Point(675, 98);
            this.txtAddDestinationName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAddDestinationName.Name = "txtAddDestinationName";
            this.txtAddDestinationName.ReadOnly = true;
            this.txtAddDestinationName.Size = new System.Drawing.Size(417, 26);
            this.txtAddDestinationName.TabIndex = 41;
            this.txtAddDestinationName.TabStop = false;
            // 
            // txtAddMaterialName
            // 
            this.txtAddMaterialName.BackColor = System.Drawing.SystemColors.Info;
            this.txtAddMaterialName.Location = new System.Drawing.Point(675, 57);
            this.txtAddMaterialName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAddMaterialName.Name = "txtAddMaterialName";
            this.txtAddMaterialName.ReadOnly = true;
            this.txtAddMaterialName.Size = new System.Drawing.Size(417, 26);
            this.txtAddMaterialName.TabIndex = 40;
            this.txtAddMaterialName.TabStop = false;
            // 
            // lblAddCaption24
            // 
            this.lblAddCaption24.AutoSize = true;
            this.lblAddCaption24.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption24.Location = new System.Drawing.Point(493, 102);
            this.lblAddCaption24.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption24.Name = "lblAddCaption24";
            this.lblAddCaption24.Size = new System.Drawing.Size(153, 20);
            this.lblAddCaption24.TabIndex = 39;
            this.lblAddCaption24.Text = "Destination Name :";
            // 
            // lblAddCaption22
            // 
            this.lblAddCaption22.AutoSize = true;
            this.lblAddCaption22.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption22.Location = new System.Drawing.Point(493, 60);
            this.lblAddCaption22.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption22.Name = "lblAddCaption22";
            this.lblAddCaption22.Size = new System.Drawing.Size(128, 20);
            this.lblAddCaption22.TabIndex = 38;
            this.lblAddCaption22.Text = "Material Name :";
            // 
            // lblAddCaption23
            // 
            this.lblAddCaption23.AutoSize = true;
            this.lblAddCaption23.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption23.Location = new System.Drawing.Point(17, 102);
            this.lblAddCaption23.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption23.Name = "lblAddCaption23";
            this.lblAddCaption23.Size = new System.Drawing.Size(154, 20);
            this.lblAddCaption23.TabIndex = 37;
            this.lblAddCaption23.Text = "Destination Code* :";
            // 
            // lblAddCaption21
            // 
            this.lblAddCaption21.AutoSize = true;
            this.lblAddCaption21.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption21.Location = new System.Drawing.Point(17, 60);
            this.lblAddCaption21.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption21.Name = "lblAddCaption21";
            this.lblAddCaption21.Size = new System.Drawing.Size(129, 20);
            this.lblAddCaption21.TabIndex = 36;
            this.lblAddCaption21.Text = "Material Code* :";
            // 
            // txtAddDeliveryOrderNo
            // 
            this.txtAddDeliveryOrderNo.Location = new System.Drawing.Point(675, 15);
            this.txtAddDeliveryOrderNo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAddDeliveryOrderNo.Name = "txtAddDeliveryOrderNo";
            this.txtAddDeliveryOrderNo.Size = new System.Drawing.Size(167, 26);
            this.txtAddDeliveryOrderNo.TabIndex = 16;
            this.txtAddDeliveryOrderNo.TextChanged += new System.EventHandler(this.txtAddDeliveryOrderNo_TextChanged);
            // 
            // lblAddCaption20
            // 
            this.lblAddCaption20.AutoSize = true;
            this.lblAddCaption20.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption20.Location = new System.Drawing.Point(493, 18);
            this.lblAddCaption20.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption20.Name = "lblAddCaption20";
            this.lblAddCaption20.Size = new System.Drawing.Size(154, 20);
            this.lblAddCaption20.TabIndex = 35;
            this.lblAddCaption20.Text = "Delivery Order No :";
            // 
            // txtAddPurchaseOrderNo
            // 
            this.txtAddPurchaseOrderNo.Location = new System.Drawing.Point(202, 15);
            this.txtAddPurchaseOrderNo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAddPurchaseOrderNo.Name = "txtAddPurchaseOrderNo";
            this.txtAddPurchaseOrderNo.Size = new System.Drawing.Size(167, 26);
            this.txtAddPurchaseOrderNo.TabIndex = 15;
            this.txtAddPurchaseOrderNo.TextChanged += new System.EventHandler(this.txtAddPurchaseOrderNo_TextChanged);
            // 
            // lblAddCaption19
            // 
            this.lblAddCaption19.AutoSize = true;
            this.lblAddCaption19.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption19.Location = new System.Drawing.Point(17, 18);
            this.lblAddCaption19.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption19.Name = "lblAddCaption19";
            this.lblAddCaption19.Size = new System.Drawing.Size(170, 20);
            this.lblAddCaption19.TabIndex = 33;
            this.lblAddCaption19.Text = "Purchase Order No* :";
            // 
            // cbxAddTransporterCode
            // 
            this.cbxAddTransporterCode.BorderStyle = MTGCComboBox.TipiBordi.Fixed3D;
            this.cbxAddTransporterCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.cbxAddTransporterCode.ColumnNum = 1;
            this.cbxAddTransporterCode.ColumnWidth = "120";
            this.cbxAddTransporterCode.DisplayMember = "Text";
            this.cbxAddTransporterCode.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbxAddTransporterCode.DropDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.cbxAddTransporterCode.DropDownForeColor = System.Drawing.Color.Black;
            this.cbxAddTransporterCode.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
            this.cbxAddTransporterCode.DropDownWidth = 150;
            this.cbxAddTransporterCode.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxAddTransporterCode.GridLineColor = System.Drawing.Color.LightGray;
            this.cbxAddTransporterCode.GridLineHorizontal = false;
            this.cbxAddTransporterCode.GridLineVertical = true;
            this.cbxAddTransporterCode.LoadingType = MTGCComboBox.CaricamentoCombo.ComboBoxItem;
            this.cbxAddTransporterCode.Location = new System.Drawing.Point(198, 227);
            this.cbxAddTransporterCode.ManagingFastMouseMoving = true;
            this.cbxAddTransporterCode.ManagingFastMouseMovingInterval = 30;
            this.cbxAddTransporterCode.Name = "cbxAddTransporterCode";
            this.cbxAddTransporterCode.Size = new System.Drawing.Size(174, 27);
            this.cbxAddTransporterCode.TabIndex = 9;
            this.cbxAddTransporterCode.SelectedIndexChanged += new System.EventHandler(this.cbxAddTransporterCode_SelectedIndexChanged);
            this.cbxAddTransporterCode.SelectedValueChanged += new System.EventHandler(this.cbxAddTransporterCode_SelectedValueChanged);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // pnlDelete
            // 
            this.pnlDelete.BackColor = System.Drawing.Color.Black;
            this.pnlDelete.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDelete.Controls.Add(this.gbxDelete);
            this.pnlDelete.Location = new System.Drawing.Point(132, 60);
            this.pnlDelete.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlDelete.Name = "pnlDelete";
            this.pnlDelete.Size = new System.Drawing.Size(1317, 857);
            this.pnlDelete.TabIndex = 18;
            // 
            // gbxDelete
            // 
            this.gbxDelete.BackColor = System.Drawing.Color.Black;
            this.gbxDelete.Controls.Add(this.txtDeleteDeliveryPICContactID2);
            this.gbxDelete.Controls.Add(this.txtDeleteDeliveryPICContactID1);
            this.gbxDelete.Controls.Add(this.txtDeleteDeliveryPICContactNo2);
            this.gbxDelete.Controls.Add(this.txtDeleteDeliveryPICContactNo1);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption22);
            this.gbxDelete.Controls.Add(this.txtDeleteDeliveryPICContactName2);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption21);
            this.gbxDelete.Controls.Add(this.txtDeleteCancellationReason);
            this.gbxDelete.Controls.Add(this.btnDeleteCancel);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption15);
            this.gbxDelete.Controls.Add(this.btnDeleteConfirm);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption11);
            this.gbxDelete.Controls.Add(this.txtDeleteDriverStatus);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption05);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption04);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption03);
            this.gbxDelete.Controls.Add(this.txtDeleteCreatedOn);
            this.gbxDelete.Controls.Add(this.txtDeleteDeliveryScheduleMasterID);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption02);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption01);
            this.gbxDelete.Controls.Add(this.txtDeleteTransporterName);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption09);
            this.gbxDelete.Controls.Add(this.txtDeleteSupplierName);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption07);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption06);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption18);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption16);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption14);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption08);
            this.gbxDelete.Controls.Add(this.txtDeleteDriverName);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption13);
            this.gbxDelete.Controls.Add(this.txtDeleteDeliveryDate);
            this.gbxDelete.Controls.Add(this.txtDeleteDeliveryPICContactName1);
            this.gbxDelete.Controls.Add(this.txtDeleteDeliveryDateRemarks);
            this.gbxDelete.Controls.Add(this.txtDeleteDriverNRIC);
            this.gbxDelete.Controls.Add(this.txtDeleteVehicleNo);
            this.gbxDelete.Controls.Add(this.txtDeleteTransporterCode);
            this.gbxDelete.Controls.Add(this.txtDeleteSupplierCode);
            this.gbxDelete.Controls.Add(this.txtDeleteDriverContactNo);
            this.gbxDelete.Controls.Add(this.txtDeleteRemarks);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption20);
            this.gbxDelete.Controls.Add(this.pnlDeleteDeliveryMaterial);
            this.gbxDelete.Location = new System.Drawing.Point(42, 17);
            this.gbxDelete.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.gbxDelete.Name = "gbxDelete";
            this.gbxDelete.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.gbxDelete.Size = new System.Drawing.Size(1233, 815);
            this.gbxDelete.TabIndex = 1;
            this.gbxDelete.TabStop = false;
            // 
            // txtDeleteDeliveryPICContactID2
            // 
            this.txtDeleteDeliveryPICContactID2.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteDeliveryPICContactID2.Location = new System.Drawing.Point(1092, 142);
            this.txtDeleteDeliveryPICContactID2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDeleteDeliveryPICContactID2.Name = "txtDeleteDeliveryPICContactID2";
            this.txtDeleteDeliveryPICContactID2.ReadOnly = true;
            this.txtDeleteDeliveryPICContactID2.Size = new System.Drawing.Size(26, 26);
            this.txtDeleteDeliveryPICContactID2.TabIndex = 55;
            this.txtDeleteDeliveryPICContactID2.TabStop = false;
            this.txtDeleteDeliveryPICContactID2.Visible = false;
            // 
            // txtDeleteDeliveryPICContactID1
            // 
            this.txtDeleteDeliveryPICContactID1.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteDeliveryPICContactID1.Location = new System.Drawing.Point(1092, 101);
            this.txtDeleteDeliveryPICContactID1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDeleteDeliveryPICContactID1.Name = "txtDeleteDeliveryPICContactID1";
            this.txtDeleteDeliveryPICContactID1.ReadOnly = true;
            this.txtDeleteDeliveryPICContactID1.Size = new System.Drawing.Size(26, 26);
            this.txtDeleteDeliveryPICContactID1.TabIndex = 54;
            this.txtDeleteDeliveryPICContactID1.TabStop = false;
            this.txtDeleteDeliveryPICContactID1.Visible = false;
            // 
            // txtDeleteDeliveryPICContactNo2
            // 
            this.txtDeleteDeliveryPICContactNo2.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteDeliveryPICContactNo2.Location = new System.Drawing.Point(967, 142);
            this.txtDeleteDeliveryPICContactNo2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDeleteDeliveryPICContactNo2.Name = "txtDeleteDeliveryPICContactNo2";
            this.txtDeleteDeliveryPICContactNo2.ReadOnly = true;
            this.txtDeleteDeliveryPICContactNo2.Size = new System.Drawing.Size(126, 26);
            this.txtDeleteDeliveryPICContactNo2.TabIndex = 53;
            this.txtDeleteDeliveryPICContactNo2.TabStop = false;
            // 
            // txtDeleteDeliveryPICContactNo1
            // 
            this.txtDeleteDeliveryPICContactNo1.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteDeliveryPICContactNo1.Location = new System.Drawing.Point(967, 101);
            this.txtDeleteDeliveryPICContactNo1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDeleteDeliveryPICContactNo1.Name = "txtDeleteDeliveryPICContactNo1";
            this.txtDeleteDeliveryPICContactNo1.ReadOnly = true;
            this.txtDeleteDeliveryPICContactNo1.Size = new System.Drawing.Size(126, 26);
            this.txtDeleteDeliveryPICContactNo1.TabIndex = 52;
            this.txtDeleteDeliveryPICContactNo1.TabStop = false;
            // 
            // lblDeleteCaption22
            // 
            this.lblDeleteCaption22.AutoSize = true;
            this.lblDeleteCaption22.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption22.Location = new System.Drawing.Point(675, 145);
            this.lblDeleteCaption22.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption22.Name = "lblDeleteCaption22";
            this.lblDeleteCaption22.Size = new System.Drawing.Size(22, 20);
            this.lblDeleteCaption22.TabIndex = 51;
            this.lblDeleteCaption22.Text = "2.";
            // 
            // txtDeleteDeliveryPICContactName2
            // 
            this.txtDeleteDeliveryPICContactName2.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteDeliveryPICContactName2.Location = new System.Drawing.Point(699, 142);
            this.txtDeleteDeliveryPICContactName2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDeleteDeliveryPICContactName2.Name = "txtDeleteDeliveryPICContactName2";
            this.txtDeleteDeliveryPICContactName2.ReadOnly = true;
            this.txtDeleteDeliveryPICContactName2.Size = new System.Drawing.Size(251, 26);
            this.txtDeleteDeliveryPICContactName2.TabIndex = 50;
            this.txtDeleteDeliveryPICContactName2.TabStop = false;
            // 
            // lblDeleteCaption21
            // 
            this.lblDeleteCaption21.AutoSize = true;
            this.lblDeleteCaption21.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption21.Location = new System.Drawing.Point(675, 103);
            this.lblDeleteCaption21.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption21.Name = "lblDeleteCaption21";
            this.lblDeleteCaption21.Size = new System.Drawing.Size(22, 20);
            this.lblDeleteCaption21.TabIndex = 49;
            this.lblDeleteCaption21.Text = "1.";
            // 
            // txtDeleteCancellationReason
            // 
            this.txtDeleteCancellationReason.BackColor = System.Drawing.Color.White;
            this.txtDeleteCancellationReason.Location = new System.Drawing.Point(281, 434);
            this.txtDeleteCancellationReason.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDeleteCancellationReason.Name = "txtDeleteCancellationReason";
            this.txtDeleteCancellationReason.Size = new System.Drawing.Size(417, 26);
            this.txtDeleteCancellationReason.TabIndex = 0;
            this.txtDeleteCancellationReason.TextChanged += new System.EventHandler(this.txtDeleteCancellationReason_TextChanged);
            // 
            // btnDeleteCancel
            // 
            this.btnDeleteCancel.BackColor = System.Drawing.Color.Blue;
            this.btnDeleteCancel.ForeColor = System.Drawing.Color.White;
            this.btnDeleteCancel.Location = new System.Drawing.Point(1122, 102);
            this.btnDeleteCancel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnDeleteCancel.Name = "btnDeleteCancel";
            this.btnDeleteCancel.Size = new System.Drawing.Size(95, 42);
            this.btnDeleteCancel.TabIndex = 2;
            this.btnDeleteCancel.Text = "Cancel";
            this.btnDeleteCancel.UseVisualStyleBackColor = false;
            this.btnDeleteCancel.Click += new System.EventHandler(this.btnDeleteCancel_Click);
            // 
            // lblDeleteCaption15
            // 
            this.lblDeleteCaption15.AutoSize = true;
            this.lblDeleteCaption15.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption15.Location = new System.Drawing.Point(17, 353);
            this.lblDeleteCaption15.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption15.Name = "lblDeleteCaption15";
            this.lblDeleteCaption15.Size = new System.Drawing.Size(154, 20);
            this.lblDeleteCaption15.TabIndex = 37;
            this.lblDeleteCaption15.Text = "Driver Contact No :";
            // 
            // btnDeleteConfirm
            // 
            this.btnDeleteConfirm.BackColor = System.Drawing.Color.Red;
            this.btnDeleteConfirm.ForeColor = System.Drawing.Color.White;
            this.btnDeleteConfirm.Location = new System.Drawing.Point(1122, 52);
            this.btnDeleteConfirm.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnDeleteConfirm.Name = "btnDeleteConfirm";
            this.btnDeleteConfirm.Size = new System.Drawing.Size(95, 42);
            this.btnDeleteConfirm.TabIndex = 1;
            this.btnDeleteConfirm.Text = "Proceed";
            this.btnDeleteConfirm.UseVisualStyleBackColor = false;
            this.btnDeleteConfirm.Click += new System.EventHandler(this.btnDeleteConfirm_Click);
            // 
            // lblDeleteCaption11
            // 
            this.lblDeleteCaption11.AutoSize = true;
            this.lblDeleteCaption11.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption11.Location = new System.Drawing.Point(17, 272);
            this.lblDeleteCaption11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption11.Name = "lblDeleteCaption11";
            this.lblDeleteCaption11.Size = new System.Drawing.Size(100, 20);
            this.lblDeleteCaption11.TabIndex = 32;
            this.lblDeleteCaption11.Text = "Vehicle No :";
            // 
            // txtDeleteDriverStatus
            // 
            this.txtDeleteDriverStatus.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteDriverStatus.Location = new System.Drawing.Point(675, 350);
            this.txtDeleteDriverStatus.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDeleteDriverStatus.Name = "txtDeleteDriverStatus";
            this.txtDeleteDriverStatus.ReadOnly = true;
            this.txtDeleteDriverStatus.Size = new System.Drawing.Size(167, 26);
            this.txtDeleteDriverStatus.TabIndex = 28;
            this.txtDeleteDriverStatus.TabStop = false;
            // 
            // lblDeleteCaption05
            // 
            this.lblDeleteCaption05.AutoSize = true;
            this.lblDeleteCaption05.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption05.Location = new System.Drawing.Point(17, 147);
            this.lblDeleteCaption05.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption05.Name = "lblDeleteCaption05";
            this.lblDeleteCaption05.Size = new System.Drawing.Size(193, 20);
            this.lblDeleteCaption05.TabIndex = 26;
            this.lblDeleteCaption05.Text = "Delivery Date Remarks :";
            // 
            // lblDeleteCaption04
            // 
            this.lblDeleteCaption04.AutoSize = true;
            this.lblDeleteCaption04.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption04.Location = new System.Drawing.Point(417, 103);
            this.lblDeleteCaption04.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption04.Name = "lblDeleteCaption04";
            this.lblDeleteCaption04.Size = new System.Drawing.Size(260, 20);
            this.lblDeleteCaption04.TabIndex = 24;
            this.lblDeleteCaption04.Text = "Delivery PIC Contact Name / No :";
            // 
            // lblDeleteCaption03
            // 
            this.lblDeleteCaption03.AutoSize = true;
            this.lblDeleteCaption03.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption03.Location = new System.Drawing.Point(17, 103);
            this.lblDeleteCaption03.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption03.Name = "lblDeleteCaption03";
            this.lblDeleteCaption03.Size = new System.Drawing.Size(121, 20);
            this.lblDeleteCaption03.TabIndex = 22;
            this.lblDeleteCaption03.Text = "Delivery Date :";
            // 
            // txtDeleteCreatedOn
            // 
            this.txtDeleteCreatedOn.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteCreatedOn.Location = new System.Drawing.Point(675, 58);
            this.txtDeleteCreatedOn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDeleteCreatedOn.Name = "txtDeleteCreatedOn";
            this.txtDeleteCreatedOn.ReadOnly = true;
            this.txtDeleteCreatedOn.Size = new System.Drawing.Size(167, 26);
            this.txtDeleteCreatedOn.TabIndex = 21;
            this.txtDeleteCreatedOn.TabStop = false;
            this.txtDeleteCreatedOn.Visible = false;
            // 
            // txtDeleteDeliveryScheduleMasterID
            // 
            this.txtDeleteDeliveryScheduleMasterID.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteDeliveryScheduleMasterID.Location = new System.Drawing.Point(198, 58);
            this.txtDeleteDeliveryScheduleMasterID.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDeleteDeliveryScheduleMasterID.Name = "txtDeleteDeliveryScheduleMasterID";
            this.txtDeleteDeliveryScheduleMasterID.ReadOnly = true;
            this.txtDeleteDeliveryScheduleMasterID.Size = new System.Drawing.Size(167, 26);
            this.txtDeleteDeliveryScheduleMasterID.TabIndex = 20;
            this.txtDeleteDeliveryScheduleMasterID.TabStop = false;
            // 
            // lblDeleteCaption02
            // 
            this.lblDeleteCaption02.AutoSize = true;
            this.lblDeleteCaption02.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption02.Location = new System.Drawing.Point(493, 62);
            this.lblDeleteCaption02.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption02.Name = "lblDeleteCaption02";
            this.lblDeleteCaption02.Size = new System.Drawing.Size(137, 20);
            this.lblDeleteCaption02.TabIndex = 19;
            this.lblDeleteCaption02.Text = "Document Date :";
            this.lblDeleteCaption02.Visible = false;
            // 
            // lblDeleteCaption01
            // 
            this.lblDeleteCaption01.AutoSize = true;
            this.lblDeleteCaption01.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption01.Location = new System.Drawing.Point(17, 62);
            this.lblDeleteCaption01.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption01.Name = "lblDeleteCaption01";
            this.lblDeleteCaption01.Size = new System.Drawing.Size(122, 20);
            this.lblDeleteCaption01.TabIndex = 18;
            this.lblDeleteCaption01.Text = "Document No :";
            // 
            // txtDeleteTransporterName
            // 
            this.txtDeleteTransporterName.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteTransporterName.Location = new System.Drawing.Point(675, 227);
            this.txtDeleteTransporterName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDeleteTransporterName.Name = "txtDeleteTransporterName";
            this.txtDeleteTransporterName.ReadOnly = true;
            this.txtDeleteTransporterName.Size = new System.Drawing.Size(417, 26);
            this.txtDeleteTransporterName.TabIndex = 16;
            this.txtDeleteTransporterName.TabStop = false;
            // 
            // lblDeleteCaption09
            // 
            this.lblDeleteCaption09.AutoSize = true;
            this.lblDeleteCaption09.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption09.Location = new System.Drawing.Point(493, 230);
            this.lblDeleteCaption09.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption09.Name = "lblDeleteCaption09";
            this.lblDeleteCaption09.Size = new System.Drawing.Size(155, 20);
            this.lblDeleteCaption09.TabIndex = 17;
            this.lblDeleteCaption09.Text = "Transporter Name :";
            // 
            // txtDeleteSupplierName
            // 
            this.txtDeleteSupplierName.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteSupplierName.Location = new System.Drawing.Point(675, 185);
            this.txtDeleteSupplierName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDeleteSupplierName.Name = "txtDeleteSupplierName";
            this.txtDeleteSupplierName.ReadOnly = true;
            this.txtDeleteSupplierName.Size = new System.Drawing.Size(417, 26);
            this.txtDeleteSupplierName.TabIndex = 5;
            this.txtDeleteSupplierName.TabStop = false;
            // 
            // lblDeleteCaption07
            // 
            this.lblDeleteCaption07.AutoSize = true;
            this.lblDeleteCaption07.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption07.Location = new System.Drawing.Point(493, 188);
            this.lblDeleteCaption07.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption07.Name = "lblDeleteCaption07";
            this.lblDeleteCaption07.Size = new System.Drawing.Size(129, 20);
            this.lblDeleteCaption07.TabIndex = 13;
            this.lblDeleteCaption07.Text = "Supplier Name :";
            // 
            // lblDeleteCaption06
            // 
            this.lblDeleteCaption06.AutoSize = true;
            this.lblDeleteCaption06.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption06.Location = new System.Drawing.Point(17, 188);
            this.lblDeleteCaption06.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption06.Name = "lblDeleteCaption06";
            this.lblDeleteCaption06.Size = new System.Drawing.Size(130, 20);
            this.lblDeleteCaption06.TabIndex = 6;
            this.lblDeleteCaption06.Text = "Supplier Code* :";
            // 
            // lblDeleteCaption18
            // 
            this.lblDeleteCaption18.AutoSize = true;
            this.lblDeleteCaption18.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption18.Location = new System.Drawing.Point(17, 395);
            this.lblDeleteCaption18.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption18.Name = "lblDeleteCaption18";
            this.lblDeleteCaption18.Size = new System.Drawing.Size(86, 20);
            this.lblDeleteCaption18.TabIndex = 12;
            this.lblDeleteCaption18.Text = "Remarks :";
            // 
            // lblDeleteCaption16
            // 
            this.lblDeleteCaption16.AutoSize = true;
            this.lblDeleteCaption16.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption16.Location = new System.Drawing.Point(493, 353);
            this.lblDeleteCaption16.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption16.Name = "lblDeleteCaption16";
            this.lblDeleteCaption16.Size = new System.Drawing.Size(118, 20);
            this.lblDeleteCaption16.TabIndex = 3;
            this.lblDeleteCaption16.Text = "Driver Status :";
            // 
            // lblDeleteCaption14
            // 
            this.lblDeleteCaption14.AutoSize = true;
            this.lblDeleteCaption14.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption14.Location = new System.Drawing.Point(493, 312);
            this.lblDeleteCaption14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption14.Name = "lblDeleteCaption14";
            this.lblDeleteCaption14.Size = new System.Drawing.Size(114, 20);
            this.lblDeleteCaption14.TabIndex = 1;
            this.lblDeleteCaption14.Text = "Driver Name :";
            // 
            // lblDeleteCaption08
            // 
            this.lblDeleteCaption08.AutoSize = true;
            this.lblDeleteCaption08.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption08.Location = new System.Drawing.Point(17, 230);
            this.lblDeleteCaption08.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption08.Name = "lblDeleteCaption08";
            this.lblDeleteCaption08.Size = new System.Drawing.Size(150, 20);
            this.lblDeleteCaption08.TabIndex = 0;
            this.lblDeleteCaption08.Text = "Transporter Code :";
            // 
            // txtDeleteDriverName
            // 
            this.txtDeleteDriverName.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteDriverName.Location = new System.Drawing.Point(675, 308);
            this.txtDeleteDriverName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDeleteDriverName.Name = "txtDeleteDriverName";
            this.txtDeleteDriverName.ReadOnly = true;
            this.txtDeleteDriverName.Size = new System.Drawing.Size(417, 26);
            this.txtDeleteDriverName.TabIndex = 7;
            this.txtDeleteDriverName.TabStop = false;
            // 
            // lblDeleteCaption13
            // 
            this.lblDeleteCaption13.AutoSize = true;
            this.lblDeleteCaption13.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption13.Location = new System.Drawing.Point(17, 312);
            this.lblDeleteCaption13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption13.Name = "lblDeleteCaption13";
            this.lblDeleteCaption13.Size = new System.Drawing.Size(110, 20);
            this.lblDeleteCaption13.TabIndex = 2;
            this.lblDeleteCaption13.Text = "Driver NRIC :";
            // 
            // txtDeleteDeliveryDate
            // 
            this.txtDeleteDeliveryDate.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteDeliveryDate.Location = new System.Drawing.Point(198, 100);
            this.txtDeleteDeliveryDate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDeleteDeliveryDate.Name = "txtDeleteDeliveryDate";
            this.txtDeleteDeliveryDate.ReadOnly = true;
            this.txtDeleteDeliveryDate.Size = new System.Drawing.Size(167, 26);
            this.txtDeleteDeliveryDate.TabIndex = 39;
            this.txtDeleteDeliveryDate.TabStop = false;
            // 
            // txtDeleteDeliveryPICContactName1
            // 
            this.txtDeleteDeliveryPICContactName1.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteDeliveryPICContactName1.Location = new System.Drawing.Point(699, 101);
            this.txtDeleteDeliveryPICContactName1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDeleteDeliveryPICContactName1.Name = "txtDeleteDeliveryPICContactName1";
            this.txtDeleteDeliveryPICContactName1.ReadOnly = true;
            this.txtDeleteDeliveryPICContactName1.Size = new System.Drawing.Size(251, 26);
            this.txtDeleteDeliveryPICContactName1.TabIndex = 40;
            this.txtDeleteDeliveryPICContactName1.TabStop = false;
            // 
            // txtDeleteDeliveryDateRemarks
            // 
            this.txtDeleteDeliveryDateRemarks.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteDeliveryDateRemarks.Location = new System.Drawing.Point(212, 142);
            this.txtDeleteDeliveryDateRemarks.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDeleteDeliveryDateRemarks.Name = "txtDeleteDeliveryDateRemarks";
            this.txtDeleteDeliveryDateRemarks.ReadOnly = true;
            this.txtDeleteDeliveryDateRemarks.Size = new System.Drawing.Size(417, 26);
            this.txtDeleteDeliveryDateRemarks.TabIndex = 41;
            this.txtDeleteDeliveryDateRemarks.TabStop = false;
            // 
            // txtDeleteDriverNRIC
            // 
            this.txtDeleteDriverNRIC.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteDriverNRIC.Location = new System.Drawing.Point(198, 308);
            this.txtDeleteDriverNRIC.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDeleteDriverNRIC.Name = "txtDeleteDriverNRIC";
            this.txtDeleteDriverNRIC.ReadOnly = true;
            this.txtDeleteDriverNRIC.Size = new System.Drawing.Size(167, 26);
            this.txtDeleteDriverNRIC.TabIndex = 45;
            this.txtDeleteDriverNRIC.TabStop = false;
            // 
            // txtDeleteVehicleNo
            // 
            this.txtDeleteVehicleNo.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteVehicleNo.Location = new System.Drawing.Point(198, 268);
            this.txtDeleteVehicleNo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDeleteVehicleNo.Name = "txtDeleteVehicleNo";
            this.txtDeleteVehicleNo.ReadOnly = true;
            this.txtDeleteVehicleNo.Size = new System.Drawing.Size(167, 26);
            this.txtDeleteVehicleNo.TabIndex = 44;
            this.txtDeleteVehicleNo.TabStop = false;
            // 
            // txtDeleteTransporterCode
            // 
            this.txtDeleteTransporterCode.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteTransporterCode.Location = new System.Drawing.Point(198, 227);
            this.txtDeleteTransporterCode.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDeleteTransporterCode.Name = "txtDeleteTransporterCode";
            this.txtDeleteTransporterCode.ReadOnly = true;
            this.txtDeleteTransporterCode.Size = new System.Drawing.Size(167, 26);
            this.txtDeleteTransporterCode.TabIndex = 43;
            this.txtDeleteTransporterCode.TabStop = false;
            // 
            // txtDeleteSupplierCode
            // 
            this.txtDeleteSupplierCode.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteSupplierCode.Location = new System.Drawing.Point(198, 185);
            this.txtDeleteSupplierCode.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDeleteSupplierCode.Name = "txtDeleteSupplierCode";
            this.txtDeleteSupplierCode.ReadOnly = true;
            this.txtDeleteSupplierCode.Size = new System.Drawing.Size(167, 26);
            this.txtDeleteSupplierCode.TabIndex = 42;
            this.txtDeleteSupplierCode.TabStop = false;
            // 
            // txtDeleteDriverContactNo
            // 
            this.txtDeleteDriverContactNo.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteDriverContactNo.Location = new System.Drawing.Point(198, 350);
            this.txtDeleteDriverContactNo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDeleteDriverContactNo.Name = "txtDeleteDriverContactNo";
            this.txtDeleteDriverContactNo.ReadOnly = true;
            this.txtDeleteDriverContactNo.Size = new System.Drawing.Size(167, 26);
            this.txtDeleteDriverContactNo.TabIndex = 38;
            this.txtDeleteDriverContactNo.TabStop = false;
            // 
            // txtDeleteRemarks
            // 
            this.txtDeleteRemarks.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteRemarks.Location = new System.Drawing.Point(198, 392);
            this.txtDeleteRemarks.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDeleteRemarks.Name = "txtDeleteRemarks";
            this.txtDeleteRemarks.ReadOnly = true;
            this.txtDeleteRemarks.Size = new System.Drawing.Size(417, 26);
            this.txtDeleteRemarks.TabIndex = 47;
            this.txtDeleteRemarks.TabStop = false;
            // 
            // lblDeleteCaption20
            // 
            this.lblDeleteCaption20.AutoSize = true;
            this.lblDeleteCaption20.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption20.Location = new System.Drawing.Point(17, 437);
            this.lblDeleteCaption20.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption20.Name = "lblDeleteCaption20";
            this.lblDeleteCaption20.Size = new System.Drawing.Size(261, 20);
            this.lblDeleteCaption20.TabIndex = 48;
            this.lblDeleteCaption20.Text = "Document Cancellation Reason* :";
            // 
            // pnlDeleteDeliveryMaterial
            // 
            this.pnlDeleteDeliveryMaterial.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDeleteDeliveryMaterial.Controls.Add(this.lblDeleteMaterialRowCount);
            this.pnlDeleteDeliveryMaterial.Controls.Add(this.lblDeleteCaption19);
            this.pnlDeleteDeliveryMaterial.Controls.Add(this.pnlDeleteDeliveryMaterialList);
            this.pnlDeleteDeliveryMaterial.Location = new System.Drawing.Point(17, 484);
            this.pnlDeleteDeliveryMaterial.Name = "pnlDeleteDeliveryMaterial";
            this.pnlDeleteDeliveryMaterial.Size = new System.Drawing.Size(1200, 321);
            this.pnlDeleteDeliveryMaterial.TabIndex = 36;
            // 
            // lblDeleteMaterialRowCount
            // 
            this.lblDeleteMaterialRowCount.AutoSize = true;
            this.lblDeleteMaterialRowCount.ForeColor = System.Drawing.Color.White;
            this.lblDeleteMaterialRowCount.Location = new System.Drawing.Point(1074, 22);
            this.lblDeleteMaterialRowCount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteMaterialRowCount.Name = "lblDeleteMaterialRowCount";
            this.lblDeleteMaterialRowCount.Size = new System.Drawing.Size(115, 20);
            this.lblDeleteMaterialRowCount.TabIndex = 48;
            this.lblDeleteMaterialRowCount.Text = "Row Count : 0";
            this.lblDeleteMaterialRowCount.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblDeleteCaption19
            // 
            this.lblDeleteCaption19.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDeleteCaption19.AutoSize = true;
            this.lblDeleteCaption19.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeleteCaption19.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption19.Location = new System.Drawing.Point(12, 17);
            this.lblDeleteCaption19.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption19.Name = "lblDeleteCaption19";
            this.lblDeleteCaption19.Size = new System.Drawing.Size(332, 29);
            this.lblDeleteCaption19.TabIndex = 43;
            this.lblDeleteCaption19.Text = "LIST DELIVERY MATERIAL";
            this.lblDeleteCaption19.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlDeleteDeliveryMaterialList
            // 
            this.pnlDeleteDeliveryMaterialList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDeleteDeliveryMaterialList.Controls.Add(this.dgViewDeleteDeliveryMaterial);
            this.pnlDeleteDeliveryMaterialList.Location = new System.Drawing.Point(12, 58);
            this.pnlDeleteDeliveryMaterialList.Name = "pnlDeleteDeliveryMaterialList";
            this.pnlDeleteDeliveryMaterialList.Size = new System.Drawing.Size(1175, 238);
            this.pnlDeleteDeliveryMaterialList.TabIndex = 46;
            // 
            // dgViewDeleteDeliveryMaterial
            // 
            this.dgViewDeleteDeliveryMaterial.AllowUserToAddRows = false;
            this.dgViewDeleteDeliveryMaterial.AllowUserToDeleteRows = false;
            this.dgViewDeleteDeliveryMaterial.AllowUserToOrderColumns = true;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.Black;
            this.dgViewDeleteDeliveryMaterial.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle8;
            this.dgViewDeleteDeliveryMaterial.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgViewDeleteDeliveryMaterial.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgViewDeleteDeliveryMaterial.ColumnHeadersHeight = 34;
            this.dgViewDeleteDeliveryMaterial.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDeleteDeliveryScheduleDetailID,
            this.colDeleteDeliveryScheduleMasterID,
            this.colDeletePurchaseOrderNo,
            this.colDeleteDeliveryOrderNo,
            this.colDeleteMaterialCode,
            this.colDeleteMaterialName,
            this.colDeleteDestinationCode,
            this.colDeleteDestinationName,
            this.colDeleteTicketNo,
            this.colDeleteIsCompleted,
            this.colDeleteIsInWeighed,
            this.colDeleteIsOutWeighed});
            this.dgViewDeleteDeliveryMaterial.Location = new System.Drawing.Point(17, 12);
            this.dgViewDeleteDeliveryMaterial.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgViewDeleteDeliveryMaterial.MultiSelect = false;
            this.dgViewDeleteDeliveryMaterial.Name = "dgViewDeleteDeliveryMaterial";
            this.dgViewDeleteDeliveryMaterial.RowHeadersWidth = 62;
            this.dgViewDeleteDeliveryMaterial.RowTemplate.Height = 28;
            this.dgViewDeleteDeliveryMaterial.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgViewDeleteDeliveryMaterial.Size = new System.Drawing.Size(1145, 212);
            this.dgViewDeleteDeliveryMaterial.TabIndex = 40;
            this.dgViewDeleteDeliveryMaterial.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgViewDeleteDeliveryMaterial_CellContentClick);
            // 
            // colDeleteDeliveryScheduleDetailID
            // 
            this.colDeleteDeliveryScheduleDetailID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeleteDeliveryScheduleDetailID.DataPropertyName = "DeliveryScheduleDetailID";
            this.colDeleteDeliveryScheduleDetailID.HeaderText = "Delivery Schedule Detail ID";
            this.colDeleteDeliveryScheduleDetailID.MinimumWidth = 8;
            this.colDeleteDeliveryScheduleDetailID.Name = "colDeleteDeliveryScheduleDetailID";
            this.colDeleteDeliveryScheduleDetailID.ReadOnly = true;
            this.colDeleteDeliveryScheduleDetailID.Visible = false;
            this.colDeleteDeliveryScheduleDetailID.Width = 200;
            // 
            // colDeleteDeliveryScheduleMasterID
            // 
            this.colDeleteDeliveryScheduleMasterID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeleteDeliveryScheduleMasterID.DataPropertyName = "DeliveryScheduleMasterID";
            this.colDeleteDeliveryScheduleMasterID.HeaderText = "Ducoment No";
            this.colDeleteDeliveryScheduleMasterID.MinimumWidth = 8;
            this.colDeleteDeliveryScheduleMasterID.Name = "colDeleteDeliveryScheduleMasterID";
            this.colDeleteDeliveryScheduleMasterID.ReadOnly = true;
            this.colDeleteDeliveryScheduleMasterID.Visible = false;
            this.colDeleteDeliveryScheduleMasterID.Width = 118;
            // 
            // colDeletePurchaseOrderNo
            // 
            this.colDeletePurchaseOrderNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeletePurchaseOrderNo.DataPropertyName = "PurchaseOrderNo";
            this.colDeletePurchaseOrderNo.HeaderText = "Purchase Order No";
            this.colDeletePurchaseOrderNo.MinimumWidth = 8;
            this.colDeletePurchaseOrderNo.Name = "colDeletePurchaseOrderNo";
            this.colDeletePurchaseOrderNo.ReadOnly = true;
            this.colDeletePurchaseOrderNo.Width = 183;
            // 
            // colDeleteDeliveryOrderNo
            // 
            this.colDeleteDeliveryOrderNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeleteDeliveryOrderNo.DataPropertyName = "DeliveryOrderNo";
            this.colDeleteDeliveryOrderNo.HeaderText = "Delivery Order No";
            this.colDeleteDeliveryOrderNo.MinimumWidth = 8;
            this.colDeleteDeliveryOrderNo.Name = "colDeleteDeliveryOrderNo";
            this.colDeleteDeliveryOrderNo.ReadOnly = true;
            this.colDeleteDeliveryOrderNo.Width = 173;
            // 
            // colDeleteMaterialCode
            // 
            this.colDeleteMaterialCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeleteMaterialCode.DataPropertyName = "MaterialCode";
            this.colDeleteMaterialCode.HeaderText = "Material Code";
            this.colDeleteMaterialCode.MinimumWidth = 8;
            this.colDeleteMaterialCode.Name = "colDeleteMaterialCode";
            this.colDeleteMaterialCode.ReadOnly = true;
            this.colDeleteMaterialCode.Width = 142;
            // 
            // colDeleteMaterialName
            // 
            this.colDeleteMaterialName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeleteMaterialName.DataPropertyName = "MaterialName";
            this.colDeleteMaterialName.HeaderText = "Material Name";
            this.colDeleteMaterialName.MinimumWidth = 8;
            this.colDeleteMaterialName.Name = "colDeleteMaterialName";
            this.colDeleteMaterialName.ReadOnly = true;
            this.colDeleteMaterialName.Width = 147;
            // 
            // colDeleteDestinationCode
            // 
            this.colDeleteDestinationCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeleteDestinationCode.DataPropertyName = "DestinationCode";
            this.colDeleteDestinationCode.HeaderText = "Destination Code";
            this.colDeleteDestinationCode.MinimumWidth = 8;
            this.colDeleteDestinationCode.Name = "colDeleteDestinationCode";
            this.colDeleteDestinationCode.ReadOnly = true;
            this.colDeleteDestinationCode.Width = 167;
            // 
            // colDeleteDestinationName
            // 
            this.colDeleteDestinationName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeleteDestinationName.DataPropertyName = "DestinationName";
            this.colDeleteDestinationName.HeaderText = "Destination Name";
            this.colDeleteDestinationName.MinimumWidth = 8;
            this.colDeleteDestinationName.Name = "colDeleteDestinationName";
            this.colDeleteDestinationName.ReadOnly = true;
            this.colDeleteDestinationName.Width = 172;
            // 
            // colDeleteTicketNo
            // 
            this.colDeleteTicketNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeleteTicketNo.DataPropertyName = "TicketNo";
            this.colDeleteTicketNo.HeaderText = "Weight Ticket No";
            this.colDeleteTicketNo.MinimumWidth = 8;
            this.colDeleteTicketNo.Name = "colDeleteTicketNo";
            this.colDeleteTicketNo.ReadOnly = true;
            this.colDeleteTicketNo.Width = 166;
            // 
            // colDeleteIsCompleted
            // 
            this.colDeleteIsCompleted.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeleteIsCompleted.DataPropertyName = "IsCompleted";
            this.colDeleteIsCompleted.HeaderText = "Delivered";
            this.colDeleteIsCompleted.MinimumWidth = 8;
            this.colDeleteIsCompleted.Name = "colDeleteIsCompleted";
            this.colDeleteIsCompleted.ReadOnly = true;
            this.colDeleteIsCompleted.Visible = false;
            this.colDeleteIsCompleted.Width = 72;
            // 
            // colDeleteIsInWeighed
            // 
            this.colDeleteIsInWeighed.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeleteIsInWeighed.DataPropertyName = "IsInWeighed";
            this.colDeleteIsInWeighed.HeaderText = "In Weighed";
            this.colDeleteIsInWeighed.MinimumWidth = 8;
            this.colDeleteIsInWeighed.Name = "colDeleteIsInWeighed";
            this.colDeleteIsInWeighed.ReadOnly = true;
            this.colDeleteIsInWeighed.Width = 98;
            // 
            // colDeleteIsOutWeighed
            // 
            this.colDeleteIsOutWeighed.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeleteIsOutWeighed.DataPropertyName = "IsOutWeighed";
            this.colDeleteIsOutWeighed.HeaderText = "Out Weighed";
            this.colDeleteIsOutWeighed.MinimumWidth = 8;
            this.colDeleteIsOutWeighed.Name = "colDeleteIsOutWeighed";
            this.colDeleteIsOutWeighed.ReadOnly = true;
            this.colDeleteIsOutWeighed.Width = 112;
            // 
            // pnlEdit
            // 
            this.pnlEdit.BackColor = System.Drawing.Color.Black;
            this.pnlEdit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEdit.Controls.Add(this.gbxEdit);
            this.pnlEdit.Location = new System.Drawing.Point(132, 60);
            this.pnlEdit.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlEdit.Name = "pnlEdit";
            this.pnlEdit.Size = new System.Drawing.Size(1317, 859);
            this.pnlEdit.TabIndex = 19;
            this.pnlEdit.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlEdit_Paint);
            // 
            // gbxEdit
            // 
            this.gbxEdit.BackColor = System.Drawing.Color.Black;
            this.gbxEdit.Controls.Add(this.txtEditDeliveryPICContactID2);
            this.gbxEdit.Controls.Add(this.txtEditDeliveryPICContactID1);
            this.gbxEdit.Controls.Add(this.lblEditCaption26);
            this.gbxEdit.Controls.Add(this.lblEditCaption25);
            this.gbxEdit.Controls.Add(this.dtpEditDeliveryDate);
            this.gbxEdit.Controls.Add(this.btnEditCancel);
            this.gbxEdit.Controls.Add(this.txtEditDriverContactNo);
            this.gbxEdit.Controls.Add(this.lblEditCaption14);
            this.gbxEdit.Controls.Add(this.btnEditSave);
            this.gbxEdit.Controls.Add(this.lblEditCaption10);
            this.gbxEdit.Controls.Add(this.cbxEditDriverNRIC);
            this.gbxEdit.Controls.Add(this.txtEditDriverStatus);
            this.gbxEdit.Controls.Add(this.lblEditCaption05);
            this.gbxEdit.Controls.Add(this.txtEditDeliveryDateRemarks);
            this.gbxEdit.Controls.Add(this.lblEditCaption04);
            this.gbxEdit.Controls.Add(this.lblEditCaption03);
            this.gbxEdit.Controls.Add(this.txtEditCreatedOn);
            this.gbxEdit.Controls.Add(this.txtEditDeliveryScheduleMasterID);
            this.gbxEdit.Controls.Add(this.lblEditCaption02);
            this.gbxEdit.Controls.Add(this.lblEditCaption01);
            this.gbxEdit.Controls.Add(this.cbxEditTransporterCode);
            this.gbxEdit.Controls.Add(this.txtEditTransporterName);
            this.gbxEdit.Controls.Add(this.lblEditCaption09);
            this.gbxEdit.Controls.Add(this.txtEditSupplierName);
            this.gbxEdit.Controls.Add(this.lblEditCaption07);
            this.gbxEdit.Controls.Add(this.lblEditCaption06);
            this.gbxEdit.Controls.Add(this.lblEditCaption17);
            this.gbxEdit.Controls.Add(this.txtEditRemarks);
            this.gbxEdit.Controls.Add(this.lblEditCaption15);
            this.gbxEdit.Controls.Add(this.lblEditCaption13);
            this.gbxEdit.Controls.Add(this.lblEditCaption08);
            this.gbxEdit.Controls.Add(this.txtEditDriverName);
            this.gbxEdit.Controls.Add(this.lblEditCaption12);
            this.gbxEdit.Controls.Add(this.txtEditSupplierCode);
            this.gbxEdit.Controls.Add(this.txtEditDeliveryDate);
            this.gbxEdit.Controls.Add(this.txtEditDriverNRIC);
            this.gbxEdit.Controls.Add(this.txtEditTransporterCode);
            this.gbxEdit.Controls.Add(this.cbxEditVehicleNo);
            this.gbxEdit.Controls.Add(this.txtEditVehicleNo);
            this.gbxEdit.Controls.Add(this.txtEditDeliveryPICContactNo2);
            this.gbxEdit.Controls.Add(this.cbxEditDeliveryPICContactName2);
            this.gbxEdit.Controls.Add(this.txtEditDeliveryPICContactNo1);
            this.gbxEdit.Controls.Add(this.cbxEditDeliveryPICContactName1);
            this.gbxEdit.Controls.Add(this.pnlEditDeliveryMaterial);
            this.gbxEdit.Controls.Add(this.txtEditDeliveryPICContactName2);
            this.gbxEdit.Controls.Add(this.txtEditDeliveryPICContactName1);
            this.gbxEdit.Location = new System.Drawing.Point(42, 17);
            this.gbxEdit.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.gbxEdit.Name = "gbxEdit";
            this.gbxEdit.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.gbxEdit.Size = new System.Drawing.Size(1233, 815);
            this.gbxEdit.TabIndex = 1;
            this.gbxEdit.TabStop = false;
            this.gbxEdit.Enter += new System.EventHandler(this.gbxEdit_Enter);
            // 
            // txtEditDeliveryPICContactID2
            // 
            this.txtEditDeliveryPICContactID2.BackColor = System.Drawing.SystemColors.Info;
            this.txtEditDeliveryPICContactID2.Location = new System.Drawing.Point(1092, 142);
            this.txtEditDeliveryPICContactID2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEditDeliveryPICContactID2.Name = "txtEditDeliveryPICContactID2";
            this.txtEditDeliveryPICContactID2.ReadOnly = true;
            this.txtEditDeliveryPICContactID2.Size = new System.Drawing.Size(26, 26);
            this.txtEditDeliveryPICContactID2.TabIndex = 61;
            this.txtEditDeliveryPICContactID2.TabStop = false;
            this.txtEditDeliveryPICContactID2.Visible = false;
            // 
            // txtEditDeliveryPICContactID1
            // 
            this.txtEditDeliveryPICContactID1.BackColor = System.Drawing.SystemColors.Info;
            this.txtEditDeliveryPICContactID1.Location = new System.Drawing.Point(1092, 101);
            this.txtEditDeliveryPICContactID1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEditDeliveryPICContactID1.Name = "txtEditDeliveryPICContactID1";
            this.txtEditDeliveryPICContactID1.ReadOnly = true;
            this.txtEditDeliveryPICContactID1.Size = new System.Drawing.Size(26, 26);
            this.txtEditDeliveryPICContactID1.TabIndex = 60;
            this.txtEditDeliveryPICContactID1.TabStop = false;
            this.txtEditDeliveryPICContactID1.Visible = false;
            // 
            // lblEditCaption26
            // 
            this.lblEditCaption26.AutoSize = true;
            this.lblEditCaption26.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption26.Location = new System.Drawing.Point(675, 145);
            this.lblEditCaption26.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption26.Name = "lblEditCaption26";
            this.lblEditCaption26.Size = new System.Drawing.Size(22, 20);
            this.lblEditCaption26.TabIndex = 46;
            this.lblEditCaption26.Text = "2.";
            // 
            // lblEditCaption25
            // 
            this.lblEditCaption25.AutoSize = true;
            this.lblEditCaption25.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption25.Location = new System.Drawing.Point(675, 103);
            this.lblEditCaption25.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption25.Name = "lblEditCaption25";
            this.lblEditCaption25.Size = new System.Drawing.Size(22, 20);
            this.lblEditCaption25.TabIndex = 45;
            this.lblEditCaption25.Text = "1.";
            this.lblEditCaption25.Click += new System.EventHandler(this.lblEditCaption25_Click);
            // 
            // dtpEditDeliveryDate
            // 
            this.dtpEditDeliveryDate.CustomFormat = "dd/MM/yyyy";
            this.dtpEditDeliveryDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEditDeliveryDate.Location = new System.Drawing.Point(198, 100);
            this.dtpEditDeliveryDate.Name = "dtpEditDeliveryDate";
            this.dtpEditDeliveryDate.Size = new System.Drawing.Size(174, 26);
            this.dtpEditDeliveryDate.TabIndex = 41;
            // 
            // btnEditCancel
            // 
            this.btnEditCancel.BackColor = System.Drawing.Color.Blue;
            this.btnEditCancel.ForeColor = System.Drawing.Color.White;
            this.btnEditCancel.Location = new System.Drawing.Point(1122, 102);
            this.btnEditCancel.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnEditCancel.Name = "btnEditCancel";
            this.btnEditCancel.Size = new System.Drawing.Size(95, 42);
            this.btnEditCancel.TabIndex = 57;
            this.btnEditCancel.Text = "Cancel";
            this.btnEditCancel.UseVisualStyleBackColor = false;
            this.btnEditCancel.Click += new System.EventHandler(this.btnEditCancel_Click);
            // 
            // txtEditDriverContactNo
            // 
            this.txtEditDriverContactNo.BackColor = System.Drawing.SystemColors.Info;
            this.txtEditDriverContactNo.Location = new System.Drawing.Point(198, 350);
            this.txtEditDriverContactNo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEditDriverContactNo.Name = "txtEditDriverContactNo";
            this.txtEditDriverContactNo.ReadOnly = true;
            this.txtEditDriverContactNo.Size = new System.Drawing.Size(167, 26);
            this.txtEditDriverContactNo.TabIndex = 38;
            this.txtEditDriverContactNo.TabStop = false;
            // 
            // lblEditCaption14
            // 
            this.lblEditCaption14.AutoSize = true;
            this.lblEditCaption14.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption14.Location = new System.Drawing.Point(17, 353);
            this.lblEditCaption14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption14.Name = "lblEditCaption14";
            this.lblEditCaption14.Size = new System.Drawing.Size(154, 20);
            this.lblEditCaption14.TabIndex = 37;
            this.lblEditCaption14.Text = "Driver Contact No :";
            // 
            // btnEditSave
            // 
            this.btnEditSave.BackColor = System.Drawing.Color.Blue;
            this.btnEditSave.ForeColor = System.Drawing.Color.White;
            this.btnEditSave.Location = new System.Drawing.Point(1122, 52);
            this.btnEditSave.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnEditSave.Name = "btnEditSave";
            this.btnEditSave.Size = new System.Drawing.Size(95, 42);
            this.btnEditSave.TabIndex = 56;
            this.btnEditSave.Text = "Save";
            this.btnEditSave.UseVisualStyleBackColor = false;
            this.btnEditSave.Click += new System.EventHandler(this.btnEditSave_Click);
            // 
            // lblEditCaption10
            // 
            this.lblEditCaption10.AutoSize = true;
            this.lblEditCaption10.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption10.Location = new System.Drawing.Point(17, 272);
            this.lblEditCaption10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption10.Name = "lblEditCaption10";
            this.lblEditCaption10.Size = new System.Drawing.Size(106, 20);
            this.lblEditCaption10.TabIndex = 32;
            this.lblEditCaption10.Text = "Vehicle No* :";
            // 
            // cbxEditDriverNRIC
            // 
            this.cbxEditDriverNRIC.BorderStyle = MTGCComboBox.TipiBordi.Fixed3D;
            this.cbxEditDriverNRIC.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.cbxEditDriverNRIC.ColumnNum = 1;
            this.cbxEditDriverNRIC.ColumnWidth = "120";
            this.cbxEditDriverNRIC.DisplayMember = "Text";
            this.cbxEditDriverNRIC.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbxEditDriverNRIC.DropDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.cbxEditDriverNRIC.DropDownForeColor = System.Drawing.Color.Black;
            this.cbxEditDriverNRIC.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
            this.cbxEditDriverNRIC.DropDownWidth = 150;
            this.cbxEditDriverNRIC.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxEditDriverNRIC.GridLineColor = System.Drawing.Color.LightGray;
            this.cbxEditDriverNRIC.GridLineHorizontal = false;
            this.cbxEditDriverNRIC.GridLineVertical = true;
            this.cbxEditDriverNRIC.LoadingType = MTGCComboBox.CaricamentoCombo.ComboBoxItem;
            this.cbxEditDriverNRIC.Location = new System.Drawing.Point(198, 308);
            this.cbxEditDriverNRIC.ManagingFastMouseMoving = true;
            this.cbxEditDriverNRIC.ManagingFastMouseMovingInterval = 30;
            this.cbxEditDriverNRIC.Name = "cbxEditDriverNRIC";
            this.cbxEditDriverNRIC.Size = new System.Drawing.Size(174, 27);
            this.cbxEditDriverNRIC.TabIndex = 47;
            this.cbxEditDriverNRIC.SelectedIndexChanged += new System.EventHandler(this.cbxEditDriverNRIC_SelectedIndexChanged);
            this.cbxEditDriverNRIC.SelectedValueChanged += new System.EventHandler(this.cbxEditDriverNRIC_SelectedValueChanged);
            // 
            // txtEditDriverStatus
            // 
            this.txtEditDriverStatus.BackColor = System.Drawing.SystemColors.Info;
            this.txtEditDriverStatus.Location = new System.Drawing.Point(675, 350);
            this.txtEditDriverStatus.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEditDriverStatus.Name = "txtEditDriverStatus";
            this.txtEditDriverStatus.ReadOnly = true;
            this.txtEditDriverStatus.Size = new System.Drawing.Size(167, 26);
            this.txtEditDriverStatus.TabIndex = 28;
            this.txtEditDriverStatus.TabStop = false;
            // 
            // lblEditCaption05
            // 
            this.lblEditCaption05.AutoSize = true;
            this.lblEditCaption05.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption05.Location = new System.Drawing.Point(17, 147);
            this.lblEditCaption05.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption05.Name = "lblEditCaption05";
            this.lblEditCaption05.Size = new System.Drawing.Size(193, 20);
            this.lblEditCaption05.TabIndex = 26;
            this.lblEditCaption05.Text = "Delivery Date Remarks :";
            // 
            // txtEditDeliveryDateRemarks
            // 
            this.txtEditDeliveryDateRemarks.BackColor = System.Drawing.SystemColors.Window;
            this.txtEditDeliveryDateRemarks.Location = new System.Drawing.Point(212, 142);
            this.txtEditDeliveryDateRemarks.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEditDeliveryDateRemarks.Name = "txtEditDeliveryDateRemarks";
            this.txtEditDeliveryDateRemarks.Size = new System.Drawing.Size(417, 26);
            this.txtEditDeliveryDateRemarks.TabIndex = 44;
            this.txtEditDeliveryDateRemarks.TextChanged += new System.EventHandler(this.txtEditDeliveryDateRemarks_TextChanged);
            // 
            // lblEditCaption04
            // 
            this.lblEditCaption04.AutoSize = true;
            this.lblEditCaption04.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption04.Location = new System.Drawing.Point(417, 103);
            this.lblEditCaption04.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption04.Name = "lblEditCaption04";
            this.lblEditCaption04.Size = new System.Drawing.Size(260, 20);
            this.lblEditCaption04.TabIndex = 24;
            this.lblEditCaption04.Text = "Delivery PIC Contact Name / No :";
            // 
            // lblEditCaption03
            // 
            this.lblEditCaption03.AutoSize = true;
            this.lblEditCaption03.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption03.Location = new System.Drawing.Point(17, 103);
            this.lblEditCaption03.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption03.Name = "lblEditCaption03";
            this.lblEditCaption03.Size = new System.Drawing.Size(121, 20);
            this.lblEditCaption03.TabIndex = 22;
            this.lblEditCaption03.Text = "Delivery Date :";
            // 
            // txtEditCreatedOn
            // 
            this.txtEditCreatedOn.BackColor = System.Drawing.SystemColors.Info;
            this.txtEditCreatedOn.Location = new System.Drawing.Point(699, 58);
            this.txtEditCreatedOn.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEditCreatedOn.Name = "txtEditCreatedOn";
            this.txtEditCreatedOn.ReadOnly = true;
            this.txtEditCreatedOn.Size = new System.Drawing.Size(167, 26);
            this.txtEditCreatedOn.TabIndex = 21;
            this.txtEditCreatedOn.TabStop = false;
            this.txtEditCreatedOn.Visible = false;
            // 
            // txtEditDeliveryScheduleMasterID
            // 
            this.txtEditDeliveryScheduleMasterID.BackColor = System.Drawing.SystemColors.Info;
            this.txtEditDeliveryScheduleMasterID.Location = new System.Drawing.Point(198, 58);
            this.txtEditDeliveryScheduleMasterID.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEditDeliveryScheduleMasterID.Name = "txtEditDeliveryScheduleMasterID";
            this.txtEditDeliveryScheduleMasterID.ReadOnly = true;
            this.txtEditDeliveryScheduleMasterID.Size = new System.Drawing.Size(167, 26);
            this.txtEditDeliveryScheduleMasterID.TabIndex = 20;
            this.txtEditDeliveryScheduleMasterID.TabStop = false;
            this.txtEditDeliveryScheduleMasterID.TextChanged += new System.EventHandler(this.txtEditDeliveryScheduleMasterID_TextChanged);
            // 
            // lblEditCaption02
            // 
            this.lblEditCaption02.AutoSize = true;
            this.lblEditCaption02.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption02.Location = new System.Drawing.Point(493, 62);
            this.lblEditCaption02.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption02.Name = "lblEditCaption02";
            this.lblEditCaption02.Size = new System.Drawing.Size(137, 20);
            this.lblEditCaption02.TabIndex = 19;
            this.lblEditCaption02.Text = "Document Date :";
            this.lblEditCaption02.Visible = false;
            // 
            // lblEditCaption01
            // 
            this.lblEditCaption01.AutoSize = true;
            this.lblEditCaption01.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption01.Location = new System.Drawing.Point(17, 62);
            this.lblEditCaption01.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption01.Name = "lblEditCaption01";
            this.lblEditCaption01.Size = new System.Drawing.Size(122, 20);
            this.lblEditCaption01.TabIndex = 18;
            this.lblEditCaption01.Text = "Document No :";
            // 
            // cbxEditTransporterCode
            // 
            this.cbxEditTransporterCode.BorderStyle = MTGCComboBox.TipiBordi.Fixed3D;
            this.cbxEditTransporterCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.cbxEditTransporterCode.ColumnNum = 1;
            this.cbxEditTransporterCode.ColumnWidth = "120";
            this.cbxEditTransporterCode.DisplayMember = "Text";
            this.cbxEditTransporterCode.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbxEditTransporterCode.DropDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.cbxEditTransporterCode.DropDownForeColor = System.Drawing.Color.Black;
            this.cbxEditTransporterCode.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
            this.cbxEditTransporterCode.DropDownWidth = 150;
            this.cbxEditTransporterCode.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxEditTransporterCode.GridLineColor = System.Drawing.Color.LightGray;
            this.cbxEditTransporterCode.GridLineHorizontal = false;
            this.cbxEditTransporterCode.GridLineVertical = true;
            this.cbxEditTransporterCode.LoadingType = MTGCComboBox.CaricamentoCombo.ComboBoxItem;
            this.cbxEditTransporterCode.Location = new System.Drawing.Point(198, 227);
            this.cbxEditTransporterCode.ManagingFastMouseMoving = true;
            this.cbxEditTransporterCode.ManagingFastMouseMovingInterval = 30;
            this.cbxEditTransporterCode.Name = "cbxEditTransporterCode";
            this.cbxEditTransporterCode.Size = new System.Drawing.Size(174, 27);
            this.cbxEditTransporterCode.TabIndex = 45;
            this.cbxEditTransporterCode.SelectedIndexChanged += new System.EventHandler(this.cbxEditTransporterCode_SelectedIndexChanged);
            this.cbxEditTransporterCode.SelectedValueChanged += new System.EventHandler(this.cbxEditTransporterCode_SelectedValueChanged);
            // 
            // txtEditTransporterName
            // 
            this.txtEditTransporterName.BackColor = System.Drawing.SystemColors.Info;
            this.txtEditTransporterName.Location = new System.Drawing.Point(675, 227);
            this.txtEditTransporterName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEditTransporterName.Name = "txtEditTransporterName";
            this.txtEditTransporterName.ReadOnly = true;
            this.txtEditTransporterName.Size = new System.Drawing.Size(417, 26);
            this.txtEditTransporterName.TabIndex = 16;
            this.txtEditTransporterName.TabStop = false;
            // 
            // lblEditCaption09
            // 
            this.lblEditCaption09.AutoSize = true;
            this.lblEditCaption09.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption09.Location = new System.Drawing.Point(493, 230);
            this.lblEditCaption09.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption09.Name = "lblEditCaption09";
            this.lblEditCaption09.Size = new System.Drawing.Size(155, 20);
            this.lblEditCaption09.TabIndex = 17;
            this.lblEditCaption09.Text = "Transporter Name :";
            // 
            // txtEditSupplierName
            // 
            this.txtEditSupplierName.BackColor = System.Drawing.SystemColors.Info;
            this.txtEditSupplierName.Location = new System.Drawing.Point(675, 185);
            this.txtEditSupplierName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEditSupplierName.Name = "txtEditSupplierName";
            this.txtEditSupplierName.ReadOnly = true;
            this.txtEditSupplierName.Size = new System.Drawing.Size(417, 26);
            this.txtEditSupplierName.TabIndex = 5;
            this.txtEditSupplierName.TabStop = false;
            // 
            // lblEditCaption07
            // 
            this.lblEditCaption07.AutoSize = true;
            this.lblEditCaption07.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption07.Location = new System.Drawing.Point(493, 188);
            this.lblEditCaption07.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption07.Name = "lblEditCaption07";
            this.lblEditCaption07.Size = new System.Drawing.Size(129, 20);
            this.lblEditCaption07.TabIndex = 13;
            this.lblEditCaption07.Text = "Supplier Name :";
            // 
            // lblEditCaption06
            // 
            this.lblEditCaption06.AutoSize = true;
            this.lblEditCaption06.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption06.Location = new System.Drawing.Point(17, 188);
            this.lblEditCaption06.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption06.Name = "lblEditCaption06";
            this.lblEditCaption06.Size = new System.Drawing.Size(124, 20);
            this.lblEditCaption06.TabIndex = 6;
            this.lblEditCaption06.Text = "Supplier Code :";
            // 
            // lblEditCaption17
            // 
            this.lblEditCaption17.AutoSize = true;
            this.lblEditCaption17.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption17.Location = new System.Drawing.Point(17, 395);
            this.lblEditCaption17.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption17.Name = "lblEditCaption17";
            this.lblEditCaption17.Size = new System.Drawing.Size(86, 20);
            this.lblEditCaption17.TabIndex = 12;
            this.lblEditCaption17.Text = "Remarks :";
            // 
            // txtEditRemarks
            // 
            this.txtEditRemarks.Location = new System.Drawing.Point(198, 392);
            this.txtEditRemarks.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEditRemarks.Name = "txtEditRemarks";
            this.txtEditRemarks.Size = new System.Drawing.Size(417, 26);
            this.txtEditRemarks.TabIndex = 48;
            // 
            // lblEditCaption15
            // 
            this.lblEditCaption15.AutoSize = true;
            this.lblEditCaption15.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption15.Location = new System.Drawing.Point(493, 353);
            this.lblEditCaption15.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption15.Name = "lblEditCaption15";
            this.lblEditCaption15.Size = new System.Drawing.Size(118, 20);
            this.lblEditCaption15.TabIndex = 3;
            this.lblEditCaption15.Text = "Driver Status :";
            // 
            // lblEditCaption13
            // 
            this.lblEditCaption13.AutoSize = true;
            this.lblEditCaption13.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption13.Location = new System.Drawing.Point(493, 312);
            this.lblEditCaption13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption13.Name = "lblEditCaption13";
            this.lblEditCaption13.Size = new System.Drawing.Size(114, 20);
            this.lblEditCaption13.TabIndex = 1;
            this.lblEditCaption13.Text = "Driver Name :";
            // 
            // lblEditCaption08
            // 
            this.lblEditCaption08.AutoSize = true;
            this.lblEditCaption08.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption08.Location = new System.Drawing.Point(17, 230);
            this.lblEditCaption08.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption08.Name = "lblEditCaption08";
            this.lblEditCaption08.Size = new System.Drawing.Size(156, 20);
            this.lblEditCaption08.TabIndex = 0;
            this.lblEditCaption08.Text = "Transporter Code* :";
            // 
            // txtEditDriverName
            // 
            this.txtEditDriverName.BackColor = System.Drawing.SystemColors.Info;
            this.txtEditDriverName.Location = new System.Drawing.Point(675, 308);
            this.txtEditDriverName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEditDriverName.Name = "txtEditDriverName";
            this.txtEditDriverName.ReadOnly = true;
            this.txtEditDriverName.Size = new System.Drawing.Size(417, 26);
            this.txtEditDriverName.TabIndex = 7;
            this.txtEditDriverName.TabStop = false;
            // 
            // lblEditCaption12
            // 
            this.lblEditCaption12.AutoSize = true;
            this.lblEditCaption12.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption12.Location = new System.Drawing.Point(17, 312);
            this.lblEditCaption12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption12.Name = "lblEditCaption12";
            this.lblEditCaption12.Size = new System.Drawing.Size(116, 20);
            this.lblEditCaption12.TabIndex = 2;
            this.lblEditCaption12.Text = "Driver NRIC* :";
            // 
            // txtEditSupplierCode
            // 
            this.txtEditSupplierCode.BackColor = System.Drawing.SystemColors.Info;
            this.txtEditSupplierCode.Location = new System.Drawing.Point(198, 185);
            this.txtEditSupplierCode.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEditSupplierCode.Name = "txtEditSupplierCode";
            this.txtEditSupplierCode.ReadOnly = true;
            this.txtEditSupplierCode.Size = new System.Drawing.Size(167, 26);
            this.txtEditSupplierCode.TabIndex = 40;
            this.txtEditSupplierCode.TabStop = false;
            // 
            // txtEditDeliveryDate
            // 
            this.txtEditDeliveryDate.BackColor = System.Drawing.SystemColors.Info;
            this.txtEditDeliveryDate.Location = new System.Drawing.Point(198, 100);
            this.txtEditDeliveryDate.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEditDeliveryDate.Name = "txtEditDeliveryDate";
            this.txtEditDeliveryDate.ReadOnly = true;
            this.txtEditDeliveryDate.Size = new System.Drawing.Size(167, 26);
            this.txtEditDeliveryDate.TabIndex = 39;
            this.txtEditDeliveryDate.TabStop = false;
            // 
            // txtEditDriverNRIC
            // 
            this.txtEditDriverNRIC.BackColor = System.Drawing.SystemColors.Info;
            this.txtEditDriverNRIC.Location = new System.Drawing.Point(198, 308);
            this.txtEditDriverNRIC.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEditDriverNRIC.Name = "txtEditDriverNRIC";
            this.txtEditDriverNRIC.ReadOnly = true;
            this.txtEditDriverNRIC.Size = new System.Drawing.Size(167, 26);
            this.txtEditDriverNRIC.TabIndex = 44;
            this.txtEditDriverNRIC.TabStop = false;
            // 
            // txtEditTransporterCode
            // 
            this.txtEditTransporterCode.BackColor = System.Drawing.SystemColors.Info;
            this.txtEditTransporterCode.Location = new System.Drawing.Point(198, 227);
            this.txtEditTransporterCode.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEditTransporterCode.Name = "txtEditTransporterCode";
            this.txtEditTransporterCode.ReadOnly = true;
            this.txtEditTransporterCode.Size = new System.Drawing.Size(167, 26);
            this.txtEditTransporterCode.TabIndex = 42;
            this.txtEditTransporterCode.TabStop = false;
            // 
            // cbxEditVehicleNo
            // 
            this.cbxEditVehicleNo.BorderStyle = MTGCComboBox.TipiBordi.Fixed3D;
            this.cbxEditVehicleNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.cbxEditVehicleNo.ColumnNum = 1;
            this.cbxEditVehicleNo.ColumnWidth = "120";
            this.cbxEditVehicleNo.DisplayMember = "Text";
            this.cbxEditVehicleNo.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbxEditVehicleNo.DropDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.cbxEditVehicleNo.DropDownForeColor = System.Drawing.Color.Black;
            this.cbxEditVehicleNo.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
            this.cbxEditVehicleNo.DropDownWidth = 150;
            this.cbxEditVehicleNo.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxEditVehicleNo.GridLineColor = System.Drawing.Color.LightGray;
            this.cbxEditVehicleNo.GridLineHorizontal = false;
            this.cbxEditVehicleNo.GridLineVertical = true;
            this.cbxEditVehicleNo.LoadingType = MTGCComboBox.CaricamentoCombo.ComboBoxItem;
            this.cbxEditVehicleNo.Location = new System.Drawing.Point(198, 268);
            this.cbxEditVehicleNo.ManagingFastMouseMoving = true;
            this.cbxEditVehicleNo.ManagingFastMouseMovingInterval = 30;
            this.cbxEditVehicleNo.Name = "cbxEditVehicleNo";
            this.cbxEditVehicleNo.Size = new System.Drawing.Size(174, 27);
            this.cbxEditVehicleNo.TabIndex = 46;
            this.cbxEditVehicleNo.SelectedIndexChanged += new System.EventHandler(this.cbxEditVehicleNo_SelectedIndexChanged);
            this.cbxEditVehicleNo.SelectedValueChanged += new System.EventHandler(this.cbxEditVehicleNo_SelectedValueChanged);
            // 
            // txtEditVehicleNo
            // 
            this.txtEditVehicleNo.BackColor = System.Drawing.SystemColors.Info;
            this.txtEditVehicleNo.Location = new System.Drawing.Point(198, 268);
            this.txtEditVehicleNo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEditVehicleNo.Name = "txtEditVehicleNo";
            this.txtEditVehicleNo.ReadOnly = true;
            this.txtEditVehicleNo.Size = new System.Drawing.Size(167, 26);
            this.txtEditVehicleNo.TabIndex = 43;
            this.txtEditVehicleNo.TabStop = false;
            // 
            // txtEditDeliveryPICContactNo2
            // 
            this.txtEditDeliveryPICContactNo2.BackColor = System.Drawing.SystemColors.Info;
            this.txtEditDeliveryPICContactNo2.Location = new System.Drawing.Point(967, 142);
            this.txtEditDeliveryPICContactNo2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEditDeliveryPICContactNo2.Name = "txtEditDeliveryPICContactNo2";
            this.txtEditDeliveryPICContactNo2.ReadOnly = true;
            this.txtEditDeliveryPICContactNo2.Size = new System.Drawing.Size(126, 26);
            this.txtEditDeliveryPICContactNo2.TabIndex = 58;
            this.txtEditDeliveryPICContactNo2.TabStop = false;
            // 
            // cbxEditDeliveryPICContactName2
            // 
            this.cbxEditDeliveryPICContactName2.BorderStyle = MTGCComboBox.TipiBordi.Fixed3D;
            this.cbxEditDeliveryPICContactName2.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.cbxEditDeliveryPICContactName2.ColumnNum = 1;
            this.cbxEditDeliveryPICContactName2.ColumnWidth = "120";
            this.cbxEditDeliveryPICContactName2.DisplayMember = "Text";
            this.cbxEditDeliveryPICContactName2.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbxEditDeliveryPICContactName2.DropDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.cbxEditDeliveryPICContactName2.DropDownForeColor = System.Drawing.Color.Black;
            this.cbxEditDeliveryPICContactName2.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
            this.cbxEditDeliveryPICContactName2.DropDownWidth = 150;
            this.cbxEditDeliveryPICContactName2.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxEditDeliveryPICContactName2.GridLineColor = System.Drawing.Color.LightGray;
            this.cbxEditDeliveryPICContactName2.GridLineHorizontal = false;
            this.cbxEditDeliveryPICContactName2.GridLineVertical = true;
            this.cbxEditDeliveryPICContactName2.LoadingType = MTGCComboBox.CaricamentoCombo.ComboBoxItem;
            this.cbxEditDeliveryPICContactName2.Location = new System.Drawing.Point(699, 142);
            this.cbxEditDeliveryPICContactName2.ManagingFastMouseMoving = true;
            this.cbxEditDeliveryPICContactName2.ManagingFastMouseMovingInterval = 30;
            this.cbxEditDeliveryPICContactName2.Name = "cbxEditDeliveryPICContactName2";
            this.cbxEditDeliveryPICContactName2.Size = new System.Drawing.Size(257, 27);
            this.cbxEditDeliveryPICContactName2.TabIndex = 43;
            this.cbxEditDeliveryPICContactName2.SelectedIndexChanged += new System.EventHandler(this.cbxEditDeliveryPICContactName2_SelectedIndexChanged);
            this.cbxEditDeliveryPICContactName2.SelectedValueChanged += new System.EventHandler(this.cbxEditDeliveryPICContactName2_SelectedValueChanged);
            this.cbxEditDeliveryPICContactName2.TextChanged += new System.EventHandler(this.cbxEditDeliveryPICContactName2_TextChanged);
            // 
            // txtEditDeliveryPICContactNo1
            // 
            this.txtEditDeliveryPICContactNo1.BackColor = System.Drawing.SystemColors.Info;
            this.txtEditDeliveryPICContactNo1.Location = new System.Drawing.Point(967, 101);
            this.txtEditDeliveryPICContactNo1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEditDeliveryPICContactNo1.Name = "txtEditDeliveryPICContactNo1";
            this.txtEditDeliveryPICContactNo1.ReadOnly = true;
            this.txtEditDeliveryPICContactNo1.Size = new System.Drawing.Size(126, 26);
            this.txtEditDeliveryPICContactNo1.TabIndex = 59;
            this.txtEditDeliveryPICContactNo1.TabStop = false;
            // 
            // cbxEditDeliveryPICContactName1
            // 
            this.cbxEditDeliveryPICContactName1.BorderStyle = MTGCComboBox.TipiBordi.Fixed3D;
            this.cbxEditDeliveryPICContactName1.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.cbxEditDeliveryPICContactName1.ColumnNum = 1;
            this.cbxEditDeliveryPICContactName1.ColumnWidth = "120";
            this.cbxEditDeliveryPICContactName1.DisplayMember = "Text";
            this.cbxEditDeliveryPICContactName1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbxEditDeliveryPICContactName1.DropDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.cbxEditDeliveryPICContactName1.DropDownForeColor = System.Drawing.Color.Black;
            this.cbxEditDeliveryPICContactName1.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
            this.cbxEditDeliveryPICContactName1.DropDownWidth = 150;
            this.cbxEditDeliveryPICContactName1.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxEditDeliveryPICContactName1.GridLineColor = System.Drawing.Color.LightGray;
            this.cbxEditDeliveryPICContactName1.GridLineHorizontal = false;
            this.cbxEditDeliveryPICContactName1.GridLineVertical = true;
            this.cbxEditDeliveryPICContactName1.LoadingType = MTGCComboBox.CaricamentoCombo.ComboBoxItem;
            this.cbxEditDeliveryPICContactName1.Location = new System.Drawing.Point(699, 101);
            this.cbxEditDeliveryPICContactName1.ManagingFastMouseMoving = true;
            this.cbxEditDeliveryPICContactName1.ManagingFastMouseMovingInterval = 30;
            this.cbxEditDeliveryPICContactName1.Name = "cbxEditDeliveryPICContactName1";
            this.cbxEditDeliveryPICContactName1.Size = new System.Drawing.Size(257, 27);
            this.cbxEditDeliveryPICContactName1.TabIndex = 42;
            this.cbxEditDeliveryPICContactName1.SelectedIndexChanged += new System.EventHandler(this.cbxEditDeliveryPICContactName1_SelectedIndexChanged_1);
            this.cbxEditDeliveryPICContactName1.SelectedValueChanged += new System.EventHandler(this.cbxEditDeliveryPICContactName1_SelectedValueChanged);
            this.cbxEditDeliveryPICContactName1.TextChanged += new System.EventHandler(this.cbxEditDeliveryPICContactName1_TextChanged);
            // 
            // pnlEditDeliveryMaterial
            // 
            this.pnlEditDeliveryMaterial.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEditDeliveryMaterial.Controls.Add(this.lblEditMaterialRowCount);
            this.pnlEditDeliveryMaterial.Controls.Add(this.btnEditDeliveryMaterialList);
            this.pnlEditDeliveryMaterial.Controls.Add(this.lblEditCaption18);
            this.pnlEditDeliveryMaterial.Controls.Add(this.btnEditDeliveryMaterialAdd);
            this.pnlEditDeliveryMaterial.Controls.Add(this.pnlEditDeliveryMaterialList);
            this.pnlEditDeliveryMaterial.Controls.Add(this.pnlEditDeliveryMaterialAdd);
            this.pnlEditDeliveryMaterial.Location = new System.Drawing.Point(17, 442);
            this.pnlEditDeliveryMaterial.Name = "pnlEditDeliveryMaterial";
            this.pnlEditDeliveryMaterial.Size = new System.Drawing.Size(1200, 354);
            this.pnlEditDeliveryMaterial.TabIndex = 36;
            // 
            // lblEditMaterialRowCount
            // 
            this.lblEditMaterialRowCount.AutoSize = true;
            this.lblEditMaterialRowCount.ForeColor = System.Drawing.Color.White;
            this.lblEditMaterialRowCount.Location = new System.Drawing.Point(1074, 22);
            this.lblEditMaterialRowCount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditMaterialRowCount.Name = "lblEditMaterialRowCount";
            this.lblEditMaterialRowCount.Size = new System.Drawing.Size(115, 20);
            this.lblEditMaterialRowCount.TabIndex = 48;
            this.lblEditMaterialRowCount.Text = "Row Count : 0";
            this.lblEditMaterialRowCount.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // btnEditDeliveryMaterialList
            // 
            this.btnEditDeliveryMaterialList.BackColor = System.Drawing.Color.Blue;
            this.btnEditDeliveryMaterialList.ForeColor = System.Drawing.Color.White;
            this.btnEditDeliveryMaterialList.Location = new System.Drawing.Point(392, 12);
            this.btnEditDeliveryMaterialList.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnEditDeliveryMaterialList.Name = "btnEditDeliveryMaterialList";
            this.btnEditDeliveryMaterialList.Size = new System.Drawing.Size(88, 42);
            this.btnEditDeliveryMaterialList.TabIndex = 49;
            this.btnEditDeliveryMaterialList.Text = "List";
            this.btnEditDeliveryMaterialList.UseVisualStyleBackColor = false;
            this.btnEditDeliveryMaterialList.Click += new System.EventHandler(this.btnEditDeliveryMaterialList_Click);
            // 
            // lblEditCaption18
            // 
            this.lblEditCaption18.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEditCaption18.AutoSize = true;
            this.lblEditCaption18.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEditCaption18.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption18.Location = new System.Drawing.Point(12, 17);
            this.lblEditCaption18.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption18.Name = "lblEditCaption18";
            this.lblEditCaption18.Size = new System.Drawing.Size(332, 29);
            this.lblEditCaption18.TabIndex = 43;
            this.lblEditCaption18.Text = "LIST DELIVERY MATERIAL";
            this.lblEditCaption18.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnEditDeliveryMaterialAdd
            // 
            this.btnEditDeliveryMaterialAdd.BackColor = System.Drawing.Color.Blue;
            this.btnEditDeliveryMaterialAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditDeliveryMaterialAdd.ForeColor = System.Drawing.Color.White;
            this.btnEditDeliveryMaterialAdd.Location = new System.Drawing.Point(488, 12);
            this.btnEditDeliveryMaterialAdd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnEditDeliveryMaterialAdd.Name = "btnEditDeliveryMaterialAdd";
            this.btnEditDeliveryMaterialAdd.Size = new System.Drawing.Size(88, 42);
            this.btnEditDeliveryMaterialAdd.TabIndex = 50;
            this.btnEditDeliveryMaterialAdd.Text = "+";
            this.btnEditDeliveryMaterialAdd.UseVisualStyleBackColor = false;
            this.btnEditDeliveryMaterialAdd.Click += new System.EventHandler(this.btnEditDeliveryMaterialAdd_Click);
            // 
            // pnlEditDeliveryMaterialList
            // 
            this.pnlEditDeliveryMaterialList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEditDeliveryMaterialList.Controls.Add(this.dgViewEditDeliveryMaterial);
            this.pnlEditDeliveryMaterialList.Location = new System.Drawing.Point(12, 58);
            this.pnlEditDeliveryMaterialList.Name = "pnlEditDeliveryMaterialList";
            this.pnlEditDeliveryMaterialList.Size = new System.Drawing.Size(1175, 280);
            this.pnlEditDeliveryMaterialList.TabIndex = 46;
            // 
            // dgViewEditDeliveryMaterial
            // 
            this.dgViewEditDeliveryMaterial.AllowUserToAddRows = false;
            this.dgViewEditDeliveryMaterial.AllowUserToDeleteRows = false;
            this.dgViewEditDeliveryMaterial.AllowUserToOrderColumns = true;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.Black;
            this.dgViewEditDeliveryMaterial.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            this.dgViewEditDeliveryMaterial.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgViewEditDeliveryMaterial.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgViewEditDeliveryMaterial.ColumnHeadersHeight = 34;
            this.dgViewEditDeliveryMaterial.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colEditRemove,
            this.colEditDeliveryScheduleDetailID,
            this.colEditDeliveryScheduleMasterID,
            this.colEditPurchaseOrderNo,
            this.colEditDeliveryOrderNo,
            this.colEditMaterialCode,
            this.colEditMaterialName,
            this.colEditDestinationCode,
            this.colEditDestinationName,
            this.colEditTicketNo,
            this.colEditIsCompleted,
            this.colEditIsInWeighed,
            this.colEditIsOutWeighed});
            this.dgViewEditDeliveryMaterial.Location = new System.Drawing.Point(17, 12);
            this.dgViewEditDeliveryMaterial.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgViewEditDeliveryMaterial.MultiSelect = false;
            this.dgViewEditDeliveryMaterial.Name = "dgViewEditDeliveryMaterial";
            this.dgViewEditDeliveryMaterial.RowHeadersWidth = 62;
            this.dgViewEditDeliveryMaterial.RowTemplate.Height = 28;
            this.dgViewEditDeliveryMaterial.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgViewEditDeliveryMaterial.Size = new System.Drawing.Size(1145, 253);
            this.dgViewEditDeliveryMaterial.TabIndex = 40;
            this.dgViewEditDeliveryMaterial.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgViewEditDeliveryMaterial_CellContentClick);
            // 
            // colEditRemove
            // 
            this.colEditRemove.Frozen = true;
            this.colEditRemove.HeaderText = "";
            this.colEditRemove.MinimumWidth = 8;
            this.colEditRemove.Name = "colEditRemove";
            this.colEditRemove.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.colEditRemove.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.colEditRemove.Text = "Remove";
            this.colEditRemove.UseColumnTextForButtonValue = true;
            this.colEditRemove.Width = 23;
            // 
            // colEditDeliveryScheduleDetailID
            // 
            this.colEditDeliveryScheduleDetailID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colEditDeliveryScheduleDetailID.DataPropertyName = "DeliveryScheduleDetailID";
            this.colEditDeliveryScheduleDetailID.HeaderText = "Delivery Schedule Detail ID";
            this.colEditDeliveryScheduleDetailID.MinimumWidth = 8;
            this.colEditDeliveryScheduleDetailID.Name = "colEditDeliveryScheduleDetailID";
            this.colEditDeliveryScheduleDetailID.ReadOnly = true;
            this.colEditDeliveryScheduleDetailID.Visible = false;
            this.colEditDeliveryScheduleDetailID.Width = 200;
            // 
            // colEditDeliveryScheduleMasterID
            // 
            this.colEditDeliveryScheduleMasterID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colEditDeliveryScheduleMasterID.DataPropertyName = "DeliveryScheduleMasterID";
            this.colEditDeliveryScheduleMasterID.HeaderText = "Ducoment No";
            this.colEditDeliveryScheduleMasterID.MinimumWidth = 8;
            this.colEditDeliveryScheduleMasterID.Name = "colEditDeliveryScheduleMasterID";
            this.colEditDeliveryScheduleMasterID.ReadOnly = true;
            this.colEditDeliveryScheduleMasterID.Visible = false;
            this.colEditDeliveryScheduleMasterID.Width = 118;
            // 
            // colEditPurchaseOrderNo
            // 
            this.colEditPurchaseOrderNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colEditPurchaseOrderNo.DataPropertyName = "PurchaseOrderNo";
            this.colEditPurchaseOrderNo.HeaderText = "Purchase Order No";
            this.colEditPurchaseOrderNo.MinimumWidth = 8;
            this.colEditPurchaseOrderNo.Name = "colEditPurchaseOrderNo";
            this.colEditPurchaseOrderNo.ReadOnly = true;
            this.colEditPurchaseOrderNo.Width = 183;
            // 
            // colEditDeliveryOrderNo
            // 
            this.colEditDeliveryOrderNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colEditDeliveryOrderNo.DataPropertyName = "DeliveryOrderNo";
            this.colEditDeliveryOrderNo.HeaderText = "Delivery Order No";
            this.colEditDeliveryOrderNo.MinimumWidth = 8;
            this.colEditDeliveryOrderNo.Name = "colEditDeliveryOrderNo";
            this.colEditDeliveryOrderNo.ReadOnly = true;
            this.colEditDeliveryOrderNo.Width = 173;
            // 
            // colEditMaterialCode
            // 
            this.colEditMaterialCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colEditMaterialCode.DataPropertyName = "MaterialCode";
            this.colEditMaterialCode.HeaderText = "Material Code";
            this.colEditMaterialCode.MinimumWidth = 8;
            this.colEditMaterialCode.Name = "colEditMaterialCode";
            this.colEditMaterialCode.ReadOnly = true;
            this.colEditMaterialCode.Width = 142;
            // 
            // colEditMaterialName
            // 
            this.colEditMaterialName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colEditMaterialName.DataPropertyName = "MaterialName";
            this.colEditMaterialName.HeaderText = "Material Name";
            this.colEditMaterialName.MinimumWidth = 8;
            this.colEditMaterialName.Name = "colEditMaterialName";
            this.colEditMaterialName.ReadOnly = true;
            this.colEditMaterialName.Width = 147;
            // 
            // colEditDestinationCode
            // 
            this.colEditDestinationCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colEditDestinationCode.DataPropertyName = "DestinationCode";
            this.colEditDestinationCode.HeaderText = "Destination Code";
            this.colEditDestinationCode.MinimumWidth = 8;
            this.colEditDestinationCode.Name = "colEditDestinationCode";
            this.colEditDestinationCode.ReadOnly = true;
            this.colEditDestinationCode.Width = 167;
            // 
            // colEditDestinationName
            // 
            this.colEditDestinationName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colEditDestinationName.DataPropertyName = "DestinationName";
            this.colEditDestinationName.HeaderText = "Destination Name";
            this.colEditDestinationName.MinimumWidth = 8;
            this.colEditDestinationName.Name = "colEditDestinationName";
            this.colEditDestinationName.ReadOnly = true;
            this.colEditDestinationName.Width = 172;
            // 
            // colEditTicketNo
            // 
            this.colEditTicketNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colEditTicketNo.DataPropertyName = "TicketNo";
            this.colEditTicketNo.HeaderText = "Weight Ticket No";
            this.colEditTicketNo.MinimumWidth = 8;
            this.colEditTicketNo.Name = "colEditTicketNo";
            this.colEditTicketNo.ReadOnly = true;
            this.colEditTicketNo.Width = 166;
            // 
            // colEditIsCompleted
            // 
            this.colEditIsCompleted.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colEditIsCompleted.DataPropertyName = "IsCompleted";
            this.colEditIsCompleted.HeaderText = "Delivered";
            this.colEditIsCompleted.MinimumWidth = 8;
            this.colEditIsCompleted.Name = "colEditIsCompleted";
            this.colEditIsCompleted.ReadOnly = true;
            this.colEditIsCompleted.Visible = false;
            this.colEditIsCompleted.Width = 72;
            // 
            // colEditIsInWeighed
            // 
            this.colEditIsInWeighed.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colEditIsInWeighed.DataPropertyName = "IsInWeighed";
            this.colEditIsInWeighed.HeaderText = "In Weighed";
            this.colEditIsInWeighed.MinimumWidth = 8;
            this.colEditIsInWeighed.Name = "colEditIsInWeighed";
            this.colEditIsInWeighed.ReadOnly = true;
            this.colEditIsInWeighed.Width = 98;
            // 
            // colEditIsOutWeighed
            // 
            this.colEditIsOutWeighed.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colEditIsOutWeighed.DataPropertyName = "IsOutWeighed";
            this.colEditIsOutWeighed.HeaderText = "Out Weighed";
            this.colEditIsOutWeighed.MinimumWidth = 8;
            this.colEditIsOutWeighed.Name = "colEditIsOutWeighed";
            this.colEditIsOutWeighed.ReadOnly = true;
            this.colEditIsOutWeighed.Width = 112;
            // 
            // pnlEditDeliveryMaterialAdd
            // 
            this.pnlEditDeliveryMaterialAdd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEditDeliveryMaterialAdd.Controls.Add(this.btnEditDeliveryMaterialSave);
            this.pnlEditDeliveryMaterialAdd.Controls.Add(this.cbxEditDestinationCode);
            this.pnlEditDeliveryMaterialAdd.Controls.Add(this.cbxEditMaterialCode);
            this.pnlEditDeliveryMaterialAdd.Controls.Add(this.txtEditDestinationName);
            this.pnlEditDeliveryMaterialAdd.Controls.Add(this.txtEditMaterialName);
            this.pnlEditDeliveryMaterialAdd.Controls.Add(this.lblEditCaption24);
            this.pnlEditDeliveryMaterialAdd.Controls.Add(this.lblEditCaption22);
            this.pnlEditDeliveryMaterialAdd.Controls.Add(this.lblEditCaption23);
            this.pnlEditDeliveryMaterialAdd.Controls.Add(this.lblEditCaption21);
            this.pnlEditDeliveryMaterialAdd.Controls.Add(this.txtEditDeliveryOrderNo);
            this.pnlEditDeliveryMaterialAdd.Controls.Add(this.lblEditCaption20);
            this.pnlEditDeliveryMaterialAdd.Controls.Add(this.txtEditPurchaseOrderNo);
            this.pnlEditDeliveryMaterialAdd.Controls.Add(this.lblEditCaption19);
            this.pnlEditDeliveryMaterialAdd.Location = new System.Drawing.Point(12, 58);
            this.pnlEditDeliveryMaterialAdd.Name = "pnlEditDeliveryMaterialAdd";
            this.pnlEditDeliveryMaterialAdd.Size = new System.Drawing.Size(1175, 224);
            this.pnlEditDeliveryMaterialAdd.TabIndex = 47;
            // 
            // btnEditDeliveryMaterialSave
            // 
            this.btnEditDeliveryMaterialSave.BackColor = System.Drawing.Color.Blue;
            this.btnEditDeliveryMaterialSave.ForeColor = System.Drawing.Color.White;
            this.btnEditDeliveryMaterialSave.Location = new System.Drawing.Point(202, 145);
            this.btnEditDeliveryMaterialSave.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnEditDeliveryMaterialSave.Name = "btnEditDeliveryMaterialSave";
            this.btnEditDeliveryMaterialSave.Size = new System.Drawing.Size(95, 42);
            this.btnEditDeliveryMaterialSave.TabIndex = 55;
            this.btnEditDeliveryMaterialSave.Text = "OK";
            this.btnEditDeliveryMaterialSave.UseVisualStyleBackColor = false;
            this.btnEditDeliveryMaterialSave.Click += new System.EventHandler(this.btnEditDeliveryMaterialSave_Click);
            // 
            // cbxEditDestinationCode
            // 
            this.cbxEditDestinationCode.BorderStyle = MTGCComboBox.TipiBordi.Fixed3D;
            this.cbxEditDestinationCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.cbxEditDestinationCode.ColumnNum = 1;
            this.cbxEditDestinationCode.ColumnWidth = "120";
            this.cbxEditDestinationCode.DisplayMember = "Text";
            this.cbxEditDestinationCode.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbxEditDestinationCode.DropDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.cbxEditDestinationCode.DropDownForeColor = System.Drawing.Color.Black;
            this.cbxEditDestinationCode.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
            this.cbxEditDestinationCode.DropDownWidth = 150;
            this.cbxEditDestinationCode.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxEditDestinationCode.GridLineColor = System.Drawing.Color.LightGray;
            this.cbxEditDestinationCode.GridLineHorizontal = false;
            this.cbxEditDestinationCode.GridLineVertical = true;
            this.cbxEditDestinationCode.LoadingType = MTGCComboBox.CaricamentoCombo.ComboBoxItem;
            this.cbxEditDestinationCode.Location = new System.Drawing.Point(202, 98);
            this.cbxEditDestinationCode.ManagingFastMouseMoving = true;
            this.cbxEditDestinationCode.ManagingFastMouseMovingInterval = 30;
            this.cbxEditDestinationCode.Name = "cbxEditDestinationCode";
            this.cbxEditDestinationCode.Size = new System.Drawing.Size(174, 27);
            this.cbxEditDestinationCode.TabIndex = 54;
            this.cbxEditDestinationCode.SelectedIndexChanged += new System.EventHandler(this.cbxEditDestinationCode_SelectedIndexChanged);
            this.cbxEditDestinationCode.SelectedValueChanged += new System.EventHandler(this.cbxEditDestinationCode_SelectedValueChanged);
            // 
            // cbxEditMaterialCode
            // 
            this.cbxEditMaterialCode.BorderStyle = MTGCComboBox.TipiBordi.Fixed3D;
            this.cbxEditMaterialCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.cbxEditMaterialCode.ColumnNum = 1;
            this.cbxEditMaterialCode.ColumnWidth = "120";
            this.cbxEditMaterialCode.DisplayMember = "Text";
            this.cbxEditMaterialCode.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbxEditMaterialCode.DropDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.cbxEditMaterialCode.DropDownForeColor = System.Drawing.Color.Black;
            this.cbxEditMaterialCode.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
            this.cbxEditMaterialCode.DropDownWidth = 150;
            this.cbxEditMaterialCode.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxEditMaterialCode.GridLineColor = System.Drawing.Color.LightGray;
            this.cbxEditMaterialCode.GridLineHorizontal = false;
            this.cbxEditMaterialCode.GridLineVertical = true;
            this.cbxEditMaterialCode.LoadingType = MTGCComboBox.CaricamentoCombo.ComboBoxItem;
            this.cbxEditMaterialCode.Location = new System.Drawing.Point(202, 57);
            this.cbxEditMaterialCode.ManagingFastMouseMoving = true;
            this.cbxEditMaterialCode.ManagingFastMouseMovingInterval = 30;
            this.cbxEditMaterialCode.Name = "cbxEditMaterialCode";
            this.cbxEditMaterialCode.Size = new System.Drawing.Size(174, 27);
            this.cbxEditMaterialCode.TabIndex = 53;
            this.cbxEditMaterialCode.SelectedIndexChanged += new System.EventHandler(this.cbxEditMaterialCode_SelectedIndexChanged);
            this.cbxEditMaterialCode.SelectedValueChanged += new System.EventHandler(this.cbxEditMaterialCode_SelectedValueChanged);
            // 
            // txtEditDestinationName
            // 
            this.txtEditDestinationName.BackColor = System.Drawing.SystemColors.Info;
            this.txtEditDestinationName.Location = new System.Drawing.Point(675, 98);
            this.txtEditDestinationName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEditDestinationName.Name = "txtEditDestinationName";
            this.txtEditDestinationName.ReadOnly = true;
            this.txtEditDestinationName.Size = new System.Drawing.Size(417, 26);
            this.txtEditDestinationName.TabIndex = 41;
            this.txtEditDestinationName.TabStop = false;
            // 
            // txtEditMaterialName
            // 
            this.txtEditMaterialName.BackColor = System.Drawing.SystemColors.Info;
            this.txtEditMaterialName.Location = new System.Drawing.Point(675, 57);
            this.txtEditMaterialName.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEditMaterialName.Name = "txtEditMaterialName";
            this.txtEditMaterialName.ReadOnly = true;
            this.txtEditMaterialName.Size = new System.Drawing.Size(417, 26);
            this.txtEditMaterialName.TabIndex = 40;
            this.txtEditMaterialName.TabStop = false;
            // 
            // lblEditCaption24
            // 
            this.lblEditCaption24.AutoSize = true;
            this.lblEditCaption24.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption24.Location = new System.Drawing.Point(493, 102);
            this.lblEditCaption24.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption24.Name = "lblEditCaption24";
            this.lblEditCaption24.Size = new System.Drawing.Size(153, 20);
            this.lblEditCaption24.TabIndex = 39;
            this.lblEditCaption24.Text = "Destination Name :";
            // 
            // lblEditCaption22
            // 
            this.lblEditCaption22.AutoSize = true;
            this.lblEditCaption22.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption22.Location = new System.Drawing.Point(493, 60);
            this.lblEditCaption22.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption22.Name = "lblEditCaption22";
            this.lblEditCaption22.Size = new System.Drawing.Size(128, 20);
            this.lblEditCaption22.TabIndex = 38;
            this.lblEditCaption22.Text = "Material Name :";
            // 
            // lblEditCaption23
            // 
            this.lblEditCaption23.AutoSize = true;
            this.lblEditCaption23.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption23.Location = new System.Drawing.Point(17, 102);
            this.lblEditCaption23.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption23.Name = "lblEditCaption23";
            this.lblEditCaption23.Size = new System.Drawing.Size(154, 20);
            this.lblEditCaption23.TabIndex = 37;
            this.lblEditCaption23.Text = "Destination Code* :";
            // 
            // lblEditCaption21
            // 
            this.lblEditCaption21.AutoSize = true;
            this.lblEditCaption21.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption21.Location = new System.Drawing.Point(17, 60);
            this.lblEditCaption21.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption21.Name = "lblEditCaption21";
            this.lblEditCaption21.Size = new System.Drawing.Size(129, 20);
            this.lblEditCaption21.TabIndex = 36;
            this.lblEditCaption21.Text = "Material Code* :";
            // 
            // txtEditDeliveryOrderNo
            // 
            this.txtEditDeliveryOrderNo.Location = new System.Drawing.Point(675, 15);
            this.txtEditDeliveryOrderNo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEditDeliveryOrderNo.Name = "txtEditDeliveryOrderNo";
            this.txtEditDeliveryOrderNo.Size = new System.Drawing.Size(167, 26);
            this.txtEditDeliveryOrderNo.TabIndex = 52;
            this.txtEditDeliveryOrderNo.Visible = false;
            this.txtEditDeliveryOrderNo.TextChanged += new System.EventHandler(this.txtEditDeliveryOrderNo_TextChanged);
            // 
            // lblEditCaption20
            // 
            this.lblEditCaption20.AutoSize = true;
            this.lblEditCaption20.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption20.Location = new System.Drawing.Point(493, 18);
            this.lblEditCaption20.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption20.Name = "lblEditCaption20";
            this.lblEditCaption20.Size = new System.Drawing.Size(154, 20);
            this.lblEditCaption20.TabIndex = 35;
            this.lblEditCaption20.Text = "Delivery Order No :";
            this.lblEditCaption20.Visible = false;
            // 
            // txtEditPurchaseOrderNo
            // 
            this.txtEditPurchaseOrderNo.Location = new System.Drawing.Point(202, 15);
            this.txtEditPurchaseOrderNo.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEditPurchaseOrderNo.Name = "txtEditPurchaseOrderNo";
            this.txtEditPurchaseOrderNo.Size = new System.Drawing.Size(167, 26);
            this.txtEditPurchaseOrderNo.TabIndex = 51;
            this.txtEditPurchaseOrderNo.TextChanged += new System.EventHandler(this.txtEditPurchaseOrderNo_TextChanged);
            // 
            // lblEditCaption19
            // 
            this.lblEditCaption19.AutoSize = true;
            this.lblEditCaption19.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption19.Location = new System.Drawing.Point(17, 18);
            this.lblEditCaption19.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption19.Name = "lblEditCaption19";
            this.lblEditCaption19.Size = new System.Drawing.Size(170, 20);
            this.lblEditCaption19.TabIndex = 33;
            this.lblEditCaption19.Text = "Purchase Order No* :";
            // 
            // txtEditDeliveryPICContactName2
            // 
            this.txtEditDeliveryPICContactName2.BackColor = System.Drawing.SystemColors.Info;
            this.txtEditDeliveryPICContactName2.Location = new System.Drawing.Point(699, 142);
            this.txtEditDeliveryPICContactName2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEditDeliveryPICContactName2.Name = "txtEditDeliveryPICContactName2";
            this.txtEditDeliveryPICContactName2.ReadOnly = true;
            this.txtEditDeliveryPICContactName2.Size = new System.Drawing.Size(251, 26);
            this.txtEditDeliveryPICContactName2.TabIndex = 63;
            this.txtEditDeliveryPICContactName2.TabStop = false;
            // 
            // txtEditDeliveryPICContactName1
            // 
            this.txtEditDeliveryPICContactName1.BackColor = System.Drawing.SystemColors.Info;
            this.txtEditDeliveryPICContactName1.Location = new System.Drawing.Point(699, 101);
            this.txtEditDeliveryPICContactName1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEditDeliveryPICContactName1.Name = "txtEditDeliveryPICContactName1";
            this.txtEditDeliveryPICContactName1.ReadOnly = true;
            this.txtEditDeliveryPICContactName1.Size = new System.Drawing.Size(251, 26);
            this.txtEditDeliveryPICContactName1.TabIndex = 62;
            this.txtEditDeliveryPICContactName1.TabStop = false;
            // 
            // pnlCriterion
            // 
            this.pnlCriterion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCriterion.Controls.Add(this.btnNext);
            this.pnlCriterion.Controls.Add(this.lblCriterionCaption03);
            this.pnlCriterion.Controls.Add(this.cbxStatus);
            this.pnlCriterion.Controls.Add(this.btnSelect);
            this.pnlCriterion.Controls.Add(this.lblCriterionCaption02);
            this.pnlCriterion.Controls.Add(this.lblCriterionCaption01);
            this.pnlCriterion.Controls.Add(this.cbxMonth);
            this.pnlCriterion.Controls.Add(this.txtMonth);
            this.pnlCriterion.Controls.Add(this.cbxYear);
            this.pnlCriterion.Controls.Add(this.txtYear);
            this.pnlCriterion.Controls.Add(this.txtStatus);
            this.pnlCriterion.Location = new System.Drawing.Point(132, 60);
            this.pnlCriterion.Name = "pnlCriterion";
            this.pnlCriterion.Size = new System.Drawing.Size(1317, 100);
            this.pnlCriterion.TabIndex = 20;
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.Blue;
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.Location = new System.Drawing.Point(1107, 28);
            this.btnNext.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(95, 42);
            this.btnNext.TabIndex = 60;
            this.btnNext.Text = "Next";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // lblCriterionCaption03
            // 
            this.lblCriterionCaption03.AutoSize = true;
            this.lblCriterionCaption03.ForeColor = System.Drawing.Color.White;
            this.lblCriterionCaption03.Location = new System.Drawing.Point(662, 38);
            this.lblCriterionCaption03.Name = "lblCriterionCaption03";
            this.lblCriterionCaption03.Size = new System.Drawing.Size(67, 20);
            this.lblCriterionCaption03.TabIndex = 59;
            this.lblCriterionCaption03.Text = "Status :";
            // 
            // cbxStatus
            // 
            this.cbxStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxStatus.FormattingEnabled = true;
            this.cbxStatus.Items.AddRange(new object[] {
            "All",
            "Open",
            "Completed",
            "Cancelled"});
            this.cbxStatus.Location = new System.Drawing.Point(762, 33);
            this.cbxStatus.Name = "cbxStatus";
            this.cbxStatus.Size = new System.Drawing.Size(174, 28);
            this.cbxStatus.TabIndex = 2;
            // 
            // btnSelect
            // 
            this.btnSelect.BackColor = System.Drawing.Color.Blue;
            this.btnSelect.ForeColor = System.Drawing.Color.White;
            this.btnSelect.Location = new System.Drawing.Point(982, 27);
            this.btnSelect.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(95, 42);
            this.btnSelect.TabIndex = 3;
            this.btnSelect.Text = "Select";
            this.btnSelect.UseVisualStyleBackColor = false;
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // lblCriterionCaption02
            // 
            this.lblCriterionCaption02.AutoSize = true;
            this.lblCriterionCaption02.ForeColor = System.Drawing.Color.White;
            this.lblCriterionCaption02.Location = new System.Drawing.Point(352, 38);
            this.lblCriterionCaption02.Name = "lblCriterionCaption02";
            this.lblCriterionCaption02.Size = new System.Drawing.Size(65, 20);
            this.lblCriterionCaption02.TabIndex = 6;
            this.lblCriterionCaption02.Text = "Month :";
            // 
            // lblCriterionCaption01
            // 
            this.lblCriterionCaption01.AutoSize = true;
            this.lblCriterionCaption01.ForeColor = System.Drawing.Color.White;
            this.lblCriterionCaption01.Location = new System.Drawing.Point(42, 38);
            this.lblCriterionCaption01.Name = "lblCriterionCaption01";
            this.lblCriterionCaption01.Size = new System.Drawing.Size(53, 20);
            this.lblCriterionCaption01.TabIndex = 0;
            this.lblCriterionCaption01.Text = "Year :";
            // 
            // cbxMonth
            // 
            this.cbxMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxMonth.FormattingEnabled = true;
            this.cbxMonth.Items.AddRange(new object[] {
            "01",
            "02",
            "03",
            "04",
            "05",
            "06",
            "07",
            "08",
            "09",
            "10",
            "11",
            "12"});
            this.cbxMonth.Location = new System.Drawing.Point(452, 33);
            this.cbxMonth.Name = "cbxMonth";
            this.cbxMonth.Size = new System.Drawing.Size(174, 28);
            this.cbxMonth.TabIndex = 1;
            // 
            // txtMonth
            // 
            this.txtMonth.BackColor = System.Drawing.SystemColors.Info;
            this.txtMonth.Location = new System.Drawing.Point(452, 33);
            this.txtMonth.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtMonth.Name = "txtMonth";
            this.txtMonth.ReadOnly = true;
            this.txtMonth.Size = new System.Drawing.Size(167, 26);
            this.txtMonth.TabIndex = 57;
            this.txtMonth.TabStop = false;
            // 
            // cbxYear
            // 
            this.cbxYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxYear.FormattingEnabled = true;
            this.cbxYear.Location = new System.Drawing.Point(142, 33);
            this.cbxYear.Name = "cbxYear";
            this.cbxYear.Size = new System.Drawing.Size(174, 28);
            this.cbxYear.TabIndex = 0;
            // 
            // txtYear
            // 
            this.txtYear.BackColor = System.Drawing.SystemColors.Info;
            this.txtYear.Location = new System.Drawing.Point(142, 33);
            this.txtYear.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtYear.Name = "txtYear";
            this.txtYear.ReadOnly = true;
            this.txtYear.Size = new System.Drawing.Size(167, 26);
            this.txtYear.TabIndex = 56;
            this.txtYear.TabStop = false;
            // 
            // txtStatus
            // 
            this.txtStatus.BackColor = System.Drawing.SystemColors.Info;
            this.txtStatus.Location = new System.Drawing.Point(762, 34);
            this.txtStatus.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtStatus.Name = "txtStatus";
            this.txtStatus.ReadOnly = true;
            this.txtStatus.Size = new System.Drawing.Size(167, 26);
            this.txtStatus.TabIndex = 63;
            this.txtStatus.TabStop = false;
            // 
            // frmPurchaseDeliverySchedule
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.BackColor = System.Drawing.SystemColors.Desktop;
            this.ClientSize = new System.Drawing.Size(1603, 879);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblFunction);
            this.Controls.Add(this.btnModeList);
            this.Controls.Add(this.btnModeDelete);
            this.Controls.Add(this.btnModeEdit);
            this.Controls.Add(this.btnModeAdd);
            this.Controls.Add(this.pnlEdit);
            this.Controls.Add(this.pnlAdd);
            this.Controls.Add(this.pnlDelete);
            this.Controls.Add(this.pnlCriterion);
            this.Controls.Add(this.pnlList);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "frmPurchaseDeliverySchedule";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Purchase Delivery Schedule";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmPurchaseDeliverySchedule_Load);
            this.pnlList.ResumeLayout(false);
            this.pnlList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgViewDetail)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgViewMaster)).EndInit();
            this.pnlAdd.ResumeLayout(false);
            this.gbxAdd.ResumeLayout(false);
            this.gbxAdd.PerformLayout();
            this.pnlAddDeliveryMaterial.ResumeLayout(false);
            this.pnlAddDeliveryMaterial.PerformLayout();
            this.pnlAddDeliveryMaterialList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgViewAddDeliveryMaterial)).EndInit();
            this.pnlAddDeliveryMaterialAdd.ResumeLayout(false);
            this.pnlAddDeliveryMaterialAdd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.pnlDelete.ResumeLayout(false);
            this.gbxDelete.ResumeLayout(false);
            this.gbxDelete.PerformLayout();
            this.pnlDeleteDeliveryMaterial.ResumeLayout(false);
            this.pnlDeleteDeliveryMaterial.PerformLayout();
            this.pnlDeleteDeliveryMaterialList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgViewDeleteDeliveryMaterial)).EndInit();
            this.pnlEdit.ResumeLayout(false);
            this.gbxEdit.ResumeLayout(false);
            this.gbxEdit.PerformLayout();
            this.pnlEditDeliveryMaterial.ResumeLayout(false);
            this.pnlEditDeliveryMaterial.PerformLayout();
            this.pnlEditDeliveryMaterialList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgViewEditDeliveryMaterial)).EndInit();
            this.pnlEditDeliveryMaterialAdd.ResumeLayout(false);
            this.pnlEditDeliveryMaterialAdd.PerformLayout();
            this.pnlCriterion.ResumeLayout(false);
            this.pnlCriterion.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblFunction;
        private System.Windows.Forms.Panel pnlList;
        private System.Windows.Forms.Label lblRowCount;
        private System.Windows.Forms.Label lblListCaption01;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.DataGridView dgViewMaster;
        private System.Windows.Forms.DataGridView dgViewDetail;
        private System.Windows.Forms.Label lblSubFunction;
        private System.Windows.Forms.Label lblMaterialRowCount;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnModeList;
        private System.Windows.Forms.Button btnModeDelete;
        private System.Windows.Forms.Button btnModeEdit;
        private System.Windows.Forms.Button btnModeAdd;
        private System.Windows.Forms.Panel pnlAdd;
        private System.Windows.Forms.GroupBox gbxAdd;
        internal MTGCComboBox cbxAddTransporterCode;
        private System.Windows.Forms.TextBox txtAddTransporterName;
        private System.Windows.Forms.Label lblAddCaption09;
        private System.Windows.Forms.TextBox txtAddSupplierName;
        private System.Windows.Forms.Label lblAddCaption08;
        private System.Windows.Forms.Label lblAddCaption07;
        private System.Windows.Forms.Label lblAddCaption06;
        private System.Windows.Forms.TextBox txtAddRemarks;
        private System.Windows.Forms.Label lblAddCaption04;
        private System.Windows.Forms.Label lblAddCaption02;
        private System.Windows.Forms.Label lblAddCaption01;
        private System.Windows.Forms.TextBox txtAddDriverName;
        private System.Windows.Forms.Label lblAddCaption03;
        private System.Windows.Forms.TextBox txtAddDeliveryScheduleMasterID;
        private System.Windows.Forms.Label lblAddCaption11;
        private System.Windows.Forms.Label lblAddCaption10;
        private System.Windows.Forms.TextBox txtAddCreatedOn;
        private System.Windows.Forms.DateTimePicker dtpAddDeliveryDate;
        private System.Windows.Forms.Label lblAddCaption12;
        private System.Windows.Forms.TextBox txtAddDeliveryDateRemarks;
        private System.Windows.Forms.Label lblAddCaption13;
        private System.Windows.Forms.Label lblAddCaption14;
        private System.Windows.Forms.TextBox txtAddDriverStatus;
        internal MTGCComboBox cbxAddDriverNRIC;
        internal MTGCComboBox cbxAddSupplierCode;
        internal MTGCComboBox cbxAddVehicleNo;
        private System.Windows.Forms.Label lblAddCaption16;
        private System.Windows.Forms.Panel pnlAddDeliveryMaterial;
        private System.Windows.Forms.Button btnAddSave;
        private System.Windows.Forms.Label lblAddCaption18;
        private System.Windows.Forms.Button btnAddDeliveryMaterialAdd;
        private System.Windows.Forms.Button btnAddDeliveryMaterialList;
        private System.Windows.Forms.Panel pnlAddDeliveryMaterialList;
        private System.Windows.Forms.DataGridView dgViewAddDeliveryMaterial;
        private System.Windows.Forms.Panel pnlAddDeliveryMaterialAdd;
        private System.Windows.Forms.TextBox txtAddPurchaseOrderNo;
        private System.Windows.Forms.Label lblAddCaption19;
        private System.Windows.Forms.TextBox txtAddDeliveryOrderNo;
        private System.Windows.Forms.Label lblAddCaption20;
        private System.Windows.Forms.Label lblAddCaption24;
        private System.Windows.Forms.Label lblAddCaption22;
        private System.Windows.Forms.Label lblAddCaption23;
        private System.Windows.Forms.Label lblAddCaption21;
        internal MTGCComboBox cbxAddDestinationCode;
        internal MTGCComboBox cbxAddMaterialCode;
        private System.Windows.Forms.TextBox txtAddDestinationName;
        private System.Windows.Forms.TextBox txtAddMaterialName;
        private System.Windows.Forms.Button btnAddDeliveryMaterialSave;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.TextBox txtAddDriverContactNo;
        private System.Windows.Forms.Label lblAddCaption05;
        private System.Windows.Forms.Label lblAddMaterialRowCount;
        private System.Windows.Forms.Panel pnlDelete;
        private System.Windows.Forms.GroupBox gbxDelete;
        private System.Windows.Forms.TextBox txtDeleteDriverContactNo;
        private System.Windows.Forms.Label lblDeleteCaption15;
        private System.Windows.Forms.Button btnDeleteConfirm;
        private System.Windows.Forms.Label lblDeleteCaption11;
        private System.Windows.Forms.TextBox txtDeleteDriverStatus;
        private System.Windows.Forms.Label lblDeleteCaption05;
        private System.Windows.Forms.Label lblDeleteCaption04;
        private System.Windows.Forms.Label lblDeleteCaption03;
        private System.Windows.Forms.TextBox txtDeleteCreatedOn;
        private System.Windows.Forms.TextBox txtDeleteDeliveryScheduleMasterID;
        private System.Windows.Forms.Label lblDeleteCaption02;
        private System.Windows.Forms.Label lblDeleteCaption01;
        private System.Windows.Forms.TextBox txtDeleteTransporterName;
        private System.Windows.Forms.Label lblDeleteCaption09;
        private System.Windows.Forms.TextBox txtDeleteSupplierName;
        private System.Windows.Forms.Label lblDeleteCaption07;
        private System.Windows.Forms.Label lblDeleteCaption06;
        private System.Windows.Forms.Label lblDeleteCaption18;
        private System.Windows.Forms.Label lblDeleteCaption16;
        private System.Windows.Forms.Label lblDeleteCaption14;
        private System.Windows.Forms.Label lblDeleteCaption08;
        private System.Windows.Forms.TextBox txtDeleteDriverName;
        private System.Windows.Forms.Label lblDeleteCaption13;
        private System.Windows.Forms.Panel pnlDeleteDeliveryMaterial;
        private System.Windows.Forms.Label lblDeleteMaterialRowCount;
        private System.Windows.Forms.Label lblDeleteCaption19;
        private System.Windows.Forms.Panel pnlDeleteDeliveryMaterialList;
        private System.Windows.Forms.DataGridView dgViewDeleteDeliveryMaterial;
        private System.Windows.Forms.TextBox txtDeleteDeliveryDate;
        private System.Windows.Forms.TextBox txtDeleteDeliveryPICContactName1;
        private System.Windows.Forms.TextBox txtDeleteDeliveryDateRemarks;
        private System.Windows.Forms.TextBox txtDeleteDriverNRIC;
        private System.Windows.Forms.TextBox txtDeleteVehicleNo;
        private System.Windows.Forms.TextBox txtDeleteTransporterCode;
        private System.Windows.Forms.TextBox txtDeleteSupplierCode;
        private System.Windows.Forms.TextBox txtDeleteRemarks;
        private System.Windows.Forms.Panel pnlEdit;
        private System.Windows.Forms.GroupBox gbxEdit;
        private System.Windows.Forms.TextBox txtEditDriverContactNo;
        private System.Windows.Forms.Label lblEditCaption14;
        private System.Windows.Forms.Button btnEditSave;
        internal MTGCComboBox cbxEditVehicleNo;
        private System.Windows.Forms.Label lblEditCaption10;
        internal MTGCComboBox cbxEditDriverNRIC;
        private System.Windows.Forms.TextBox txtEditDriverStatus;
        private System.Windows.Forms.Label lblEditCaption05;
        private System.Windows.Forms.TextBox txtEditDeliveryDateRemarks;
        private System.Windows.Forms.Label lblEditCaption04;
        private System.Windows.Forms.Label lblEditCaption03;
        private System.Windows.Forms.TextBox txtEditCreatedOn;
        private System.Windows.Forms.TextBox txtEditDeliveryScheduleMasterID;
        private System.Windows.Forms.Label lblEditCaption02;
        private System.Windows.Forms.Label lblEditCaption01;
        internal MTGCComboBox cbxEditTransporterCode;
        private System.Windows.Forms.TextBox txtEditTransporterName;
        private System.Windows.Forms.Label lblEditCaption09;
        private System.Windows.Forms.TextBox txtEditSupplierName;
        private System.Windows.Forms.Label lblEditCaption07;
        private System.Windows.Forms.Label lblEditCaption06;
        private System.Windows.Forms.Label lblEditCaption17;
        private System.Windows.Forms.TextBox txtEditRemarks;
        private System.Windows.Forms.Label lblEditCaption15;
        private System.Windows.Forms.Label lblEditCaption13;
        private System.Windows.Forms.Label lblEditCaption08;
        private System.Windows.Forms.TextBox txtEditDriverName;
        private System.Windows.Forms.Label lblEditCaption12;
        private System.Windows.Forms.Panel pnlEditDeliveryMaterial;
        private System.Windows.Forms.Label lblEditMaterialRowCount;
        private System.Windows.Forms.Button btnEditDeliveryMaterialList;
        private System.Windows.Forms.Label lblEditCaption18;
        private System.Windows.Forms.Button btnEditDeliveryMaterialAdd;
        private System.Windows.Forms.Panel pnlEditDeliveryMaterialList;
        private System.Windows.Forms.DataGridView dgViewEditDeliveryMaterial;
        private System.Windows.Forms.Panel pnlEditDeliveryMaterialAdd;
        private System.Windows.Forms.Button btnEditDeliveryMaterialSave;
        internal MTGCComboBox cbxEditDestinationCode;
        internal MTGCComboBox cbxEditMaterialCode;
        private System.Windows.Forms.TextBox txtEditDestinationName;
        private System.Windows.Forms.TextBox txtEditMaterialName;
        private System.Windows.Forms.Label lblEditCaption24;
        private System.Windows.Forms.Label lblEditCaption22;
        private System.Windows.Forms.Label lblEditCaption23;
        private System.Windows.Forms.Label lblEditCaption21;
        private System.Windows.Forms.TextBox txtEditDeliveryOrderNo;
        private System.Windows.Forms.Label lblEditCaption20;
        private System.Windows.Forms.TextBox txtEditPurchaseOrderNo;
        private System.Windows.Forms.Label lblEditCaption19;
        private System.Windows.Forms.TextBox txtEditSupplierCode;
        private System.Windows.Forms.TextBox txtEditDeliveryDate;
        private System.Windows.Forms.Button btnAddCancel;
        private System.Windows.Forms.Button btnDeleteCancel;
        private System.Windows.Forms.Button btnEditCancel;
        private System.Windows.Forms.DateTimePicker dtpEditDeliveryDate;
        private System.Windows.Forms.TextBox txtEditDriverNRIC;
        private System.Windows.Forms.TextBox txtEditVehicleNo;
        private System.Windows.Forms.TextBox txtEditTransporterCode;
        private System.Windows.Forms.TextBox txtDeleteCancellationReason;
        private System.Windows.Forms.Label lblDeleteCaption20;
        private System.Windows.Forms.Panel pnlCriterion;
        private System.Windows.Forms.Button btnSelect;
        private System.Windows.Forms.Label lblCriterionCaption02;
        private System.Windows.Forms.Label lblCriterionCaption01;
        private System.Windows.Forms.ComboBox cbxMonth;
        private System.Windows.Forms.ComboBox cbxYear;
        private System.Windows.Forms.TextBox txtMonth;
        private System.Windows.Forms.TextBox txtYear;
        private System.Windows.Forms.Label lblCriterionCaption03;
        private System.Windows.Forms.ComboBox cbxStatus;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.TextBox txtStatus;
        private System.Windows.Forms.Label lblAddCaption26;
        private System.Windows.Forms.Label lblAddCaption25;
        internal MTGCComboBox cbxAddDeliveryPICContactName2;
        internal MTGCComboBox cbxAddDeliveryPICContactName1;
        internal MTGCComboBox cbxEditDeliveryPICContactName2;
        internal MTGCComboBox cbxEditDeliveryPICContactName1;
        private System.Windows.Forms.Label lblEditCaption26;
        private System.Windows.Forms.Label lblEditCaption25;
        private System.Windows.Forms.Label lblDeleteCaption21;
        private System.Windows.Forms.Label lblDeleteCaption22;
        private System.Windows.Forms.TextBox txtDeleteDeliveryPICContactName2;
        private System.Windows.Forms.TextBox txtEditDeliveryPICContactNo1;
        private System.Windows.Forms.TextBox txtEditDeliveryPICContactNo2;
        private System.Windows.Forms.TextBox txtAddDeliveryPICContactNo2;
        private System.Windows.Forms.TextBox txtAddDeliveryPICContactNo1;
        private System.Windows.Forms.TextBox txtAddDeliveryPICContactID2;
        private System.Windows.Forms.TextBox txtAddDeliveryPICContactID1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeliveryScheduleMasterID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeliveryDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeliveryDateRemarks;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeliveryPICContactID1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeliveryPICContactName1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeliveryPICContactNo1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeliveryPICContactID2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeliveryPICContactName2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeliveryPICContactNo2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSupplierCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSupplierName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSupplierContactPerson;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSupplierContactNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTransporterCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTransporterName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehicleNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDriverNRIC;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDriverName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDriverContactNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDriverStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOriginalDriverNRIC;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRemarks;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCreatedOn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCreatedBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUpdatedOn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUpdatedBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIsCancelled;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCancelledOn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCancelledBy;
        private System.Windows.Forms.TextBox txtEditDeliveryPICContactID1;
        private System.Windows.Forms.TextBox txtEditDeliveryPICContactID2;
        private System.Windows.Forms.TextBox txtEditDeliveryPICContactName1;
        private System.Windows.Forms.TextBox txtEditDeliveryPICContactName2;
        private System.Windows.Forms.TextBox txtDeleteDeliveryPICContactID1;
        private System.Windows.Forms.TextBox txtDeleteDeliveryPICContactNo2;
        private System.Windows.Forms.TextBox txtDeleteDeliveryPICContactNo1;
        private System.Windows.Forms.TextBox txtDeleteDeliveryPICContactID2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeliveryScheduleDetailID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeliveryStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPurchaseOrder;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeliveryOrder;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaterialDeliveryScheduleMasterID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaterialCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaterialName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDestinationCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDestinationName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTicketNo;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colIsTicketCompleted;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colIsInWeighed;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colIsOutWeighed;
        private System.Windows.Forms.DataGridViewButtonColumn colEditRemove;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEditDeliveryScheduleDetailID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEditDeliveryScheduleMasterID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEditPurchaseOrderNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEditDeliveryOrderNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEditMaterialCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEditMaterialName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEditDestinationCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEditDestinationName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEditTicketNo;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colEditIsCompleted;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colEditIsInWeighed;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colEditIsOutWeighed;
        private System.Windows.Forms.DataGridViewButtonColumn colAddRemove;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAddDeliveryScheduleDetailID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAddDeliveryScheduleMasterID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAddPurchaseOrderNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAddDeliveryOrderNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAddMaterialCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAddMaterialName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAddDestinationCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAddDestinationName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAddTicketNo;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colAddIsCompleted;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colAddIsInWeighed;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colAddIsOutWeighed;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeleteDeliveryScheduleDetailID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeleteDeliveryScheduleMasterID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeletePurchaseOrderNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeleteDeliveryOrderNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeleteMaterialCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeleteMaterialName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeleteDestinationCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeleteDestinationName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeleteTicketNo;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colDeleteIsCompleted;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colDeleteIsInWeighed;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colDeleteIsOutWeighed;
    }
}