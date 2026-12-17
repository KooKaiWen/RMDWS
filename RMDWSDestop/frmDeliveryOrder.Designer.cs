namespace RMDWSDesktop
{
    partial class frmDeliveryOrder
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblFunction = new System.Windows.Forms.Label();
            this.pnlList = new System.Windows.Forms.Panel();
            this.lblRowCount = new System.Windows.Forms.Label();
            this.lblListCaption01 = new System.Windows.Forms.Label();
            this.txtKeyword = new System.Windows.Forms.TextBox();
            this.dgView = new System.Windows.Forms.DataGridView();
            this.colViewItems = new System.Windows.Forms.DataGridViewButtonColumn();
            this.pnlDetail = new System.Windows.Forms.Panel();
            this.lblDetailCaption = new System.Windows.Forms.Label();
            this.lblDetailRowCount = new System.Windows.Forms.Label();
            this.dgViewDetail = new System.Windows.Forms.DataGridView();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnPrintDeliveryOrder = new System.Windows.Forms.Button();
            this.btnPrintGatePass = new System.Windows.Forms.Button();
            this.btnCancelDeliveryOrder = new System.Windows.Forms.Button();
            this.pnlCancelDO = new System.Windows.Forms.Panel();
            this.lblCancelDOTitle = new System.Windows.Forms.Label();
            this.gbxCancelDOInfo = new System.Windows.Forms.GroupBox();
            this.lblCancelDONo = new System.Windows.Forms.Label();
            this.txtCancelDONo = new System.Windows.Forms.TextBox();
            this.lblCancelDate = new System.Windows.Forms.Label();
            this.txtCancelDate = new System.Windows.Forms.TextBox();
            this.lblCancelCustomer = new System.Windows.Forms.Label();
            this.txtCancelCustomer = new System.Windows.Forms.TextBox();
            this.lblCancelLorryNo = new System.Windows.Forms.Label();
            this.txtCancelLorryNo = new System.Windows.Forms.TextBox();
            this.lblCancelDriver = new System.Windows.Forms.Label();
            this.txtCancelDriver = new System.Windows.Forms.TextBox();
            this.lblCancelICNo = new System.Windows.Forms.Label();
            this.txtCancelICNo = new System.Windows.Forms.TextBox();
            this.gbxCancelDOItems = new System.Windows.Forms.GroupBox();
            this.dgvCancelDOItems = new System.Windows.Forms.DataGridView();
            this.gbxCancelReason = new System.Windows.Forms.GroupBox();
            this.txtCancelReason = new System.Windows.Forms.TextBox();
            this.btnCancelDOConfirm = new System.Windows.Forms.Button();
            this.btnCancelDOBack = new System.Windows.Forms.Button();
            this.colReprint = new System.Windows.Forms.DataGridViewButtonColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTicketNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTicketDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeliveryScheduleMasterID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeliveryScheduleDetailID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeliveryDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeliveryDateRemarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeliveryPICContactID1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeliveryPICContactName1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeliveryPICContactNo1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeliveryPICContactID2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeliveryPICContactName2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeliveryPICContactNo2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVehicleNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDriverNRIC = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDriverName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDriverContactNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDriverStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTransporterCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTransporterName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustomerCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustomerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustomerContactPerson = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustomerContactNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPurchaseOrderNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDeliveryOrderNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRemarks = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaterialCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaterialName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDestinationCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDestinationName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colINWeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colINTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colINWeighedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOUTWeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOUTTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOUTWeighedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIsOUTWeighed = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNETWeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIsINWeighed = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIsCompleted = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIsCancelled = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCancellationReason = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlCriterion = new System.Windows.Forms.Panel();
            this.tlpCriterion = new System.Windows.Forms.TableLayoutPanel();
            this.lblCriterionCaption01 = new System.Windows.Forms.Label();
            this.pnlYearValue = new System.Windows.Forms.Panel();
            this.cbxYear = new System.Windows.Forms.ComboBox();
            this.txtYear = new System.Windows.Forms.TextBox();
            this.lblCriterionCaption02 = new System.Windows.Forms.Label();
            this.pnlMonthValue = new System.Windows.Forms.Panel();
            this.cbxMonth = new System.Windows.Forms.ComboBox();
            this.txtMonth = new System.Windows.Forms.TextBox();
            this.lblCriterionCaption03 = new System.Windows.Forms.Label();
            this.pnlStatusValue = new System.Windows.Forms.Panel();
            this.cbxStatus = new System.Windows.Forms.ComboBox();
            this.txtStatus = new System.Windows.Forms.TextBox();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnSelect = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlCreate = new System.Windows.Forms.Panel();
            this.tlpCreatePage = new System.Windows.Forms.TableLayoutPanel();
            this.lblCreateTitle = new System.Windows.Forms.Label();
            this.pnlCreateInput = new System.Windows.Forms.Panel();
            this.txtCreateDONo = new System.Windows.Forms.TextBox();
            this.lblCreateDONo = new System.Windows.Forms.Label();
            this.lblIssueVehicle = new System.Windows.Forms.Label();
            this.cbxIssueVehicle = new System.Windows.Forms.ComboBox();
            this.cbxIssueCustomer = new System.Windows.Forms.ComboBox();
            this.dtpIssueDateFrom = new System.Windows.Forms.DateTimePicker();
            this.lblIssueDateFrom = new System.Windows.Forms.Label();
            this.lblIssueCustomer = new System.Windows.Forms.Label();
            this.btnIssueFilter = new System.Windows.Forms.Button();
            this.pnlCreateScheduleHost = new System.Windows.Forms.Panel();
            this.dgvCreateSchedules = new System.Windows.Forms.DataGridView();
            this.flpCreateButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCreateBack = new System.Windows.Forms.Button();
            this.btnCreateSubmit = new System.Windows.Forms.Button();
            this.pnlOrderDetail = new System.Windows.Forms.Panel();
            this.tlpOrderDetailPage = new System.Windows.Forms.TableLayoutPanel();
            this.lblOrderDetailTitle = new System.Windows.Forms.Label();
            this.gbxOrderInfo = new System.Windows.Forms.GroupBox();
            this.lblOrderDONo = new System.Windows.Forms.Label();
            this.txtOrderDONo = new System.Windows.Forms.TextBox();
            this.lblOrderDate = new System.Windows.Forms.Label();
            this.txtOrderDate = new System.Windows.Forms.TextBox();
            this.lblOrderCustomer = new System.Windows.Forms.Label();
            this.txtOrderCustomer = new System.Windows.Forms.TextBox();
            this.lblOrderLorryNo = new System.Windows.Forms.Label();
            this.txtOrderLorryNo = new System.Windows.Forms.TextBox();
            this.lblOrderDriver = new System.Windows.Forms.Label();
            this.txtOrderDriver = new System.Windows.Forms.TextBox();
            this.lblOrderICNo = new System.Windows.Forms.Label();
            this.txtOrderICNo = new System.Windows.Forms.TextBox();
            this.dgvOrderItems = new System.Windows.Forms.DataGridView();
            this.flpOrderDetailButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnOrderDetailBack = new System.Windows.Forms.Button();
            this.btnOrderItemAdd = new System.Windows.Forms.Button();
            this.btnOrderItemEdit = new System.Windows.Forms.Button();
            this.btnOrderItemDelete = new System.Windows.Forms.Button();
            this.btnOrderPreview = new System.Windows.Forms.Button();
            this.pnlItemEditor = new System.Windows.Forms.Panel();
            this.tlpItemPage = new System.Windows.Forms.TableLayoutPanel();
            this.flpItemButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnItemBack = new System.Windows.Forms.Button();
            this.btnItemSave = new System.Windows.Forms.Button();
            this.pnlItemContent = new System.Windows.Forms.Panel();
            this.gbxExistingItemInfo = new System.Windows.Forms.GroupBox();
            this.lblExistingDONo = new System.Windows.Forms.Label();
            this.txtExistingDONo = new System.Windows.Forms.TextBox();
            this.lblExistingDeliveryDate = new System.Windows.Forms.Label();
            this.txtExistingDeliveryDate = new System.Windows.Forms.TextBox();
            this.lblExistingCustomer = new System.Windows.Forms.Label();
            this.txtExistingCustomer = new System.Windows.Forms.TextBox();
            this.lblExistingScheduleNo = new System.Windows.Forms.Label();
            this.txtExistingScheduleNo = new System.Windows.Forms.TextBox();
            this.lblExistingItemCode = new System.Windows.Forms.Label();
            this.txtExistingItemCode = new System.Windows.Forms.TextBox();
            this.lblExistingDescription = new System.Windows.Forms.Label();
            this.txtExistingDescription = new System.Windows.Forms.TextBox();
            this.dgvAvailableItems = new System.Windows.Forms.DataGridView();
            this.pnlItemInput = new System.Windows.Forms.Panel();
            this.lblActualQuantity = new System.Windows.Forms.Label();
            this.txtActualQuantity = new System.Windows.Forms.TextBox();
            this.lblActualUnit = new System.Windows.Forms.Label();
            this.txtActualUnit = new System.Windows.Forms.TextBox();
            this.lblItemEditorTitle = new System.Windows.Forms.Label();
            this.pnlList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgView)).BeginInit();
            this.pnlDetail.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgViewDetail)).BeginInit();
            this.pnlCancelDO.SuspendLayout();
            this.gbxCancelDOInfo.SuspendLayout();
            this.gbxCancelDOItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCancelDOItems)).BeginInit();
            this.gbxCancelReason.SuspendLayout();
            this.pnlCriterion.SuspendLayout();
            this.tlpCriterion.SuspendLayout();
            this.pnlYearValue.SuspendLayout();
            this.pnlMonthValue.SuspendLayout();
            this.pnlStatusValue.SuspendLayout();
            this.pnlCreate.SuspendLayout();
            this.tlpCreatePage.SuspendLayout();
            this.pnlCreateInput.SuspendLayout();
            this.pnlCreateScheduleHost.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCreateSchedules)).BeginInit();
            this.flpCreateButtons.SuspendLayout();
            this.pnlOrderDetail.SuspendLayout();
            this.tlpOrderDetailPage.SuspendLayout();
            this.gbxOrderInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderItems)).BeginInit();
            this.flpOrderDetailButtons.SuspendLayout();
            this.pnlItemEditor.SuspendLayout();
            this.tlpItemPage.SuspendLayout();
            this.flpItemButtons.SuspendLayout();
            this.pnlItemContent.SuspendLayout();
            this.gbxExistingItemInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAvailableItems)).BeginInit();
            this.pnlItemInput.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblFunction
            // 
            this.lblFunction.AutoSize = true;
            this.lblFunction.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFunction.ForeColor = System.Drawing.Color.White;
            this.lblFunction.Location = new System.Drawing.Point(132, 25);
            this.lblFunction.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFunction.Name = "lblFunction";
            this.lblFunction.Size = new System.Drawing.Size(235, 29);
            this.lblFunction.TabIndex = 9;
            this.lblFunction.Text = "DELIVERY ORDER";
            this.lblFunction.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblFunction.Click += new System.EventHandler(this.lblFunction_Click);
            // 
            // pnlList
            // 
            this.pnlList.BackColor = System.Drawing.Color.Black;
            this.pnlList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlList.Controls.Add(this.lblRowCount);
            this.pnlList.Controls.Add(this.lblListCaption01);
            this.pnlList.Controls.Add(this.txtKeyword);
            this.pnlList.Controls.Add(this.dgView);
            this.pnlList.Location = new System.Drawing.Point(132, 166);
            this.pnlList.Margin = new System.Windows.Forms.Padding(2);
            this.pnlList.Name = "pnlList";
            this.pnlList.Size = new System.Drawing.Size(1317, 300);
            this.pnlList.TabIndex = 8;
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
            this.txtKeyword.Enabled = false;
            this.txtKeyword.Location = new System.Drawing.Point(137, 32);
            this.txtKeyword.Margin = new System.Windows.Forms.Padding(2);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Size = new System.Drawing.Size(251, 26);
            this.txtKeyword.TabIndex = 5;
            this.txtKeyword.TextChanged += new System.EventHandler(this.txtKeyword_TextChanged);
            // 
            // dgView
            // 
            this.dgView.AllowUserToAddRows = false;
            this.dgView.AllowUserToDeleteRows = false;
            this.dgView.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            this.dgView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgView.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgView.ColumnHeadersHeight = 34;
            this.dgView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colViewItems});
            this.dgView.Location = new System.Drawing.Point(42, 83);
            this.dgView.Margin = new System.Windows.Forms.Padding(2);
            this.dgView.MultiSelect = false;
            this.dgView.Name = "dgView";
            this.dgView.ReadOnly = true;
            this.dgView.RowHeadersWidth = 62;
            this.dgView.RowTemplate.Height = 28;
            this.dgView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgView.Size = new System.Drawing.Size(1250, 200);
            this.dgView.TabIndex = 6;
            this.dgView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgView_CellContentClick);
            this.dgView.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgView_CellDoubleClick);
            this.dgView.SelectionChanged += new System.EventHandler(this.dgView_SelectionChanged);
            // 
            // colViewItems
            // 
            this.colViewItems.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colViewItems.HeaderText = "";
            this.colViewItems.MinimumWidth = 6;
            this.colViewItems.Name = "colViewItems";
            this.colViewItems.ReadOnly = true;
            this.colViewItems.Text = "View";
            this.colViewItems.UseColumnTextForButtonValue = true;
            this.colViewItems.Width = 6;
            // 
            // pnlDetail
            // 
            this.pnlDetail.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlDetail.BackColor = System.Drawing.Color.Black;
            this.pnlDetail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDetail.Controls.Add(this.lblDetailCaption);
            this.pnlDetail.Controls.Add(this.lblDetailRowCount);
            this.pnlDetail.Controls.Add(this.dgViewDetail);
            this.pnlDetail.Location = new System.Drawing.Point(132, 481);
            this.pnlDetail.Name = "pnlDetail";
            this.pnlDetail.Size = new System.Drawing.Size(1317, 352);
            this.pnlDetail.TabIndex = 11;
            // 
            // lblDetailCaption
            // 
            this.lblDetailCaption.AutoSize = true;
            this.lblDetailCaption.ForeColor = System.Drawing.Color.White;
            this.lblDetailCaption.Location = new System.Drawing.Point(42, 20);
            this.lblDetailCaption.Name = "lblDetailCaption";
            this.lblDetailCaption.Size = new System.Drawing.Size(164, 20);
            this.lblDetailCaption.TabIndex = 0;
            this.lblDetailCaption.Text = "Delivery Order Items";
            // 
            // lblDetailRowCount
            // 
            this.lblDetailRowCount.AutoSize = true;
            this.lblDetailRowCount.ForeColor = System.Drawing.Color.White;
            this.lblDetailRowCount.Location = new System.Drawing.Point(1179, 20);
            this.lblDetailRowCount.Name = "lblDetailRowCount";
            this.lblDetailRowCount.Size = new System.Drawing.Size(112, 20);
            this.lblDetailRowCount.TabIndex = 1;
            this.lblDetailRowCount.Text = "Row Count : -";
            this.lblDetailRowCount.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // dgViewDetail
            // 
            this.dgViewDetail.AllowUserToAddRows = false;
            this.dgViewDetail.AllowUserToDeleteRows = false;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Black;
            this.dgViewDetail.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dgViewDetail.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgViewDetail.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgViewDetail.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgViewDetail.ColumnHeadersHeight = 34;
            this.dgViewDetail.EnableHeadersVisualStyles = false;
            this.dgViewDetail.Location = new System.Drawing.Point(42, 53);
            this.dgViewDetail.MultiSelect = false;
            this.dgViewDetail.Name = "dgViewDetail";
            this.dgViewDetail.ReadOnly = true;
            this.dgViewDetail.RowHeadersVisible = false;
            this.dgViewDetail.RowHeadersWidth = 51;
            this.dgViewDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgViewDetail.Size = new System.Drawing.Size(1250, 279);
            this.dgViewDetail.TabIndex = 2;
            this.dgViewDetail.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgViewDetail_CellContentClick);
            // 
            // btnAddItem
            // 
            this.btnAddItem.BackColor = System.Drawing.Color.Blue;
            this.btnAddItem.Enabled = false;
            this.btnAddItem.ForeColor = System.Drawing.Color.White;
            this.btnAddItem.Location = new System.Drawing.Point(1460, 60);
            this.btnAddItem.Margin = new System.Windows.Forms.Padding(2);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(112, 42);
            this.btnAddItem.TabIndex = 8;
            this.btnAddItem.Text = "Issue";
            this.btnAddItem.UseVisualStyleBackColor = false;
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.Blue;
            this.btnPrint.Enabled = false;
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.Location = new System.Drawing.Point(1460, 160);
            this.btnPrint.Margin = new System.Windows.Forms.Padding(2);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(112, 42);
            this.btnPrint.TabIndex = 7;
            this.btnPrint.Text = "Edit";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnPrintDeliveryOrder
            // 
            this.btnPrintDeliveryOrder.BackColor = System.Drawing.Color.Blue;
            this.btnPrintDeliveryOrder.Enabled = false;
            this.btnPrintDeliveryOrder.ForeColor = System.Drawing.Color.White;
            this.btnPrintDeliveryOrder.Location = new System.Drawing.Point(1460, 210);
            this.btnPrintDeliveryOrder.Margin = new System.Windows.Forms.Padding(2);
            this.btnPrintDeliveryOrder.Name = "btnPrintDeliveryOrder";
            this.btnPrintDeliveryOrder.Size = new System.Drawing.Size(112, 70);
            this.btnPrintDeliveryOrder.TabIndex = 9;
            this.btnPrintDeliveryOrder.Text = "Print Delivery Order";
            this.btnPrintDeliveryOrder.UseVisualStyleBackColor = false;
            this.btnPrintDeliveryOrder.Click += new System.EventHandler(this.btnPrintDeliveryOrder_Click);
            // 
            // btnPrintGatePass
            // 
            this.btnPrintGatePass.BackColor = System.Drawing.Color.Blue;
            this.btnPrintGatePass.Enabled = false;
            this.btnPrintGatePass.ForeColor = System.Drawing.Color.White;
            this.btnPrintGatePass.Location = new System.Drawing.Point(1460, 290);
            this.btnPrintGatePass.Margin = new System.Windows.Forms.Padding(2);
            this.btnPrintGatePass.Name = "btnPrintGatePass";
            this.btnPrintGatePass.Size = new System.Drawing.Size(112, 70);
            this.btnPrintGatePass.TabIndex = 10;
            this.btnPrintGatePass.Text = "Print Gate Pass";
            this.btnPrintGatePass.UseVisualStyleBackColor = false;
            this.btnPrintGatePass.Click += new System.EventHandler(this.btnPrintGatePass_Click);
            // 
            // btnCancelDeliveryOrder
            // 
            this.btnCancelDeliveryOrder.BackColor = System.Drawing.Color.Blue;
            this.btnCancelDeliveryOrder.Enabled = false;
            this.btnCancelDeliveryOrder.ForeColor = System.Drawing.Color.White;
            this.btnCancelDeliveryOrder.Location = new System.Drawing.Point(1460, 110);
            this.btnCancelDeliveryOrder.Margin = new System.Windows.Forms.Padding(2);
            this.btnCancelDeliveryOrder.Name = "btnCancelDeliveryOrder";
            this.btnCancelDeliveryOrder.Size = new System.Drawing.Size(112, 42);
            this.btnCancelDeliveryOrder.TabIndex = 11;
            this.btnCancelDeliveryOrder.Text = "Cancellation";
            this.btnCancelDeliveryOrder.UseVisualStyleBackColor = false;
            this.btnCancelDeliveryOrder.Click += new System.EventHandler(this.btnCancelDeliveryOrder_Click);
            // 
            // pnlCancelDO
            // 
            this.pnlCancelDO.BackColor = System.Drawing.Color.Black;
            this.pnlCancelDO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCancelDO.Controls.Add(this.lblCancelDOTitle);
            this.pnlCancelDO.Controls.Add(this.gbxCancelDOInfo);
            this.pnlCancelDO.Controls.Add(this.gbxCancelDOItems);
            this.pnlCancelDO.Controls.Add(this.gbxCancelReason);
            this.pnlCancelDO.Controls.Add(this.btnCancelDOConfirm);
            this.pnlCancelDO.Controls.Add(this.btnCancelDOBack);
            this.pnlCancelDO.Location = new System.Drawing.Point(132, 166);
            this.pnlCancelDO.Name = "pnlCancelDO";
            this.pnlCancelDO.Size = new System.Drawing.Size(1317, 751);
            this.pnlCancelDO.TabIndex = 15;
            this.pnlCancelDO.Visible = false;
            // 
            // lblCancelDOTitle
            // 
            this.lblCancelDOTitle.AutoSize = true;
            this.lblCancelDOTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCancelDOTitle.ForeColor = System.Drawing.Color.White;
            this.lblCancelDOTitle.Location = new System.Drawing.Point(35, 25);
            this.lblCancelDOTitle.Name = "lblCancelDOTitle";
            this.lblCancelDOTitle.Size = new System.Drawing.Size(394, 31);
            this.lblCancelDOTitle.TabIndex = 0;
            this.lblCancelDOTitle.Text = "CANCEL DELIVERY ORDER";
            // 
            // gbxCancelDOInfo
            // 
            this.gbxCancelDOInfo.BackColor = System.Drawing.Color.Black;
            this.gbxCancelDOInfo.Controls.Add(this.lblCancelDONo);
            this.gbxCancelDOInfo.Controls.Add(this.txtCancelDONo);
            this.gbxCancelDOInfo.Controls.Add(this.lblCancelDate);
            this.gbxCancelDOInfo.Controls.Add(this.txtCancelDate);
            this.gbxCancelDOInfo.Controls.Add(this.lblCancelCustomer);
            this.gbxCancelDOInfo.Controls.Add(this.txtCancelCustomer);
            this.gbxCancelDOInfo.Controls.Add(this.lblCancelLorryNo);
            this.gbxCancelDOInfo.Controls.Add(this.txtCancelLorryNo);
            this.gbxCancelDOInfo.Controls.Add(this.lblCancelDriver);
            this.gbxCancelDOInfo.Controls.Add(this.txtCancelDriver);
            this.gbxCancelDOInfo.Controls.Add(this.lblCancelICNo);
            this.gbxCancelDOInfo.Controls.Add(this.txtCancelICNo);
            this.gbxCancelDOInfo.ForeColor = System.Drawing.Color.White;
            this.gbxCancelDOInfo.Location = new System.Drawing.Point(36, 70);
            this.gbxCancelDOInfo.Name = "gbxCancelDOInfo";
            this.gbxCancelDOInfo.Size = new System.Drawing.Size(1240, 142);
            this.gbxCancelDOInfo.TabIndex = 1;
            this.gbxCancelDOInfo.TabStop = false;
            this.gbxCancelDOInfo.Text = "Delivery Order Information";
            // 
            // lblCancelDONo
            // 
            this.lblCancelDONo.AutoSize = true;
            this.lblCancelDONo.ForeColor = System.Drawing.Color.White;
            this.lblCancelDONo.Location = new System.Drawing.Point(18, 37);
            this.lblCancelDONo.Name = "lblCancelDONo";
            this.lblCancelDONo.Size = new System.Drawing.Size(153, 20);
            this.lblCancelDONo.TabIndex = 0;
            this.lblCancelDONo.Text = "Delivery Order No.:";
            // 
            // txtCancelDONo
            // 
            this.txtCancelDONo.BackColor = System.Drawing.SystemColors.Info;
            this.txtCancelDONo.Location = new System.Drawing.Point(188, 31);
            this.txtCancelDONo.Name = "txtCancelDONo";
            this.txtCancelDONo.ReadOnly = true;
            this.txtCancelDONo.Size = new System.Drawing.Size(245, 26);
            this.txtCancelDONo.TabIndex = 1;
            this.txtCancelDONo.TabStop = false;
            // 
            // lblCancelDate
            // 
            this.lblCancelDate.AutoSize = true;
            this.lblCancelDate.ForeColor = System.Drawing.Color.White;
            this.lblCancelDate.Location = new System.Drawing.Point(442, 37);
            this.lblCancelDate.Name = "lblCancelDate";
            this.lblCancelDate.Size = new System.Drawing.Size(124, 20);
            this.lblCancelDate.TabIndex = 2;
            this.lblCancelDate.Text = "Schedule Date:";
            // 
            // txtCancelDate
            // 
            this.txtCancelDate.BackColor = System.Drawing.SystemColors.Info;
            this.txtCancelDate.Location = new System.Drawing.Point(578, 31);
            this.txtCancelDate.Name = "txtCancelDate";
            this.txtCancelDate.ReadOnly = true;
            this.txtCancelDate.Size = new System.Drawing.Size(180, 26);
            this.txtCancelDate.TabIndex = 3;
            this.txtCancelDate.TabStop = false;
            // 
            // lblCancelCustomer
            // 
            this.lblCancelCustomer.AutoSize = true;
            this.lblCancelCustomer.ForeColor = System.Drawing.Color.White;
            this.lblCancelCustomer.Location = new System.Drawing.Point(774, 37);
            this.lblCancelCustomer.Name = "lblCancelCustomer";
            this.lblCancelCustomer.Size = new System.Drawing.Size(87, 20);
            this.lblCancelCustomer.TabIndex = 4;
            this.lblCancelCustomer.Text = "Customer:";
            // 
            // txtCancelCustomer
            // 
            this.txtCancelCustomer.BackColor = System.Drawing.SystemColors.Info;
            this.txtCancelCustomer.Location = new System.Drawing.Point(876, 33);
            this.txtCancelCustomer.Name = "txtCancelCustomer";
            this.txtCancelCustomer.ReadOnly = true;
            this.txtCancelCustomer.Size = new System.Drawing.Size(336, 26);
            this.txtCancelCustomer.TabIndex = 5;
            this.txtCancelCustomer.TabStop = false;
            // 
            // lblCancelLorryNo
            // 
            this.lblCancelLorryNo.AutoSize = true;
            this.lblCancelLorryNo.ForeColor = System.Drawing.Color.White;
            this.lblCancelLorryNo.Location = new System.Drawing.Point(18, 87);
            this.lblCancelLorryNo.Name = "lblCancelLorryNo";
            this.lblCancelLorryNo.Size = new System.Drawing.Size(83, 20);
            this.lblCancelLorryNo.TabIndex = 6;
            this.lblCancelLorryNo.Text = "Lorry No.:";
            // 
            // txtCancelLorryNo
            // 
            this.txtCancelLorryNo.BackColor = System.Drawing.SystemColors.Info;
            this.txtCancelLorryNo.Location = new System.Drawing.Point(188, 80);
            this.txtCancelLorryNo.Name = "txtCancelLorryNo";
            this.txtCancelLorryNo.ReadOnly = true;
            this.txtCancelLorryNo.Size = new System.Drawing.Size(245, 26);
            this.txtCancelLorryNo.TabIndex = 7;
            this.txtCancelLorryNo.TabStop = false;
            // 
            // lblCancelDriver
            // 
            this.lblCancelDriver.AutoSize = true;
            this.lblCancelDriver.ForeColor = System.Drawing.Color.White;
            this.lblCancelDriver.Location = new System.Drawing.Point(506, 83);
            this.lblCancelDriver.Name = "lblCancelDriver";
            this.lblCancelDriver.Size = new System.Drawing.Size(60, 20);
            this.lblCancelDriver.TabIndex = 8;
            this.lblCancelDriver.Text = "Driver:";
            // 
            // txtCancelDriver
            // 
            this.txtCancelDriver.BackColor = System.Drawing.SystemColors.Info;
            this.txtCancelDriver.Location = new System.Drawing.Point(578, 83);
            this.txtCancelDriver.Name = "txtCancelDriver";
            this.txtCancelDriver.ReadOnly = true;
            this.txtCancelDriver.Size = new System.Drawing.Size(280, 26);
            this.txtCancelDriver.TabIndex = 9;
            this.txtCancelDriver.TabStop = false;
            // 
            // lblCancelICNo
            // 
            this.lblCancelICNo.AutoSize = true;
            this.lblCancelICNo.ForeColor = System.Drawing.Color.White;
            this.lblCancelICNo.Location = new System.Drawing.Point(867, 87);
            this.lblCancelICNo.Name = "lblCancelICNo";
            this.lblCancelICNo.Size = new System.Drawing.Size(65, 20);
            this.lblCancelICNo.TabIndex = 10;
            this.lblCancelICNo.Text = "I/C No.:";
            // 
            // txtCancelICNo
            // 
            this.txtCancelICNo.BackColor = System.Drawing.SystemColors.Info;
            this.txtCancelICNo.Location = new System.Drawing.Point(947, 83);
            this.txtCancelICNo.Name = "txtCancelICNo";
            this.txtCancelICNo.ReadOnly = true;
            this.txtCancelICNo.Size = new System.Drawing.Size(265, 26);
            this.txtCancelICNo.TabIndex = 11;
            this.txtCancelICNo.TabStop = false;
            // 
            // gbxCancelDOItems
            // 
            this.gbxCancelDOItems.BackColor = System.Drawing.Color.Black;
            this.gbxCancelDOItems.Controls.Add(this.dgvCancelDOItems);
            this.gbxCancelDOItems.ForeColor = System.Drawing.Color.White;
            this.gbxCancelDOItems.Location = new System.Drawing.Point(36, 220);
            this.gbxCancelDOItems.Name = "gbxCancelDOItems";
            this.gbxCancelDOItems.Size = new System.Drawing.Size(1240, 340);
            this.gbxCancelDOItems.TabIndex = 2;
            this.gbxCancelDOItems.TabStop = false;
            this.gbxCancelDOItems.Text = "Delivery Order Items";
            // 
            // dgvCancelDOItems
            // 
            this.dgvCancelDOItems.AllowUserToAddRows = false;
            this.dgvCancelDOItems.AllowUserToDeleteRows = false;
            this.dgvCancelDOItems.AllowUserToResizeRows = false;
            this.dgvCancelDOItems.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCancelDOItems.ColumnHeadersHeight = 29;
            this.dgvCancelDOItems.Location = new System.Drawing.Point(14, 28);
            this.dgvCancelDOItems.MultiSelect = false;
            this.dgvCancelDOItems.Name = "dgvCancelDOItems";
            this.dgvCancelDOItems.ReadOnly = true;
            this.dgvCancelDOItems.RowHeadersVisible = false;
            this.dgvCancelDOItems.RowHeadersWidth = 51;
            this.dgvCancelDOItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCancelDOItems.Size = new System.Drawing.Size(2250, 535);
            this.dgvCancelDOItems.TabIndex = 0;
            // 
            // gbxCancelReason
            // 
            this.gbxCancelReason.BackColor = System.Drawing.Color.Black;
            this.gbxCancelReason.Controls.Add(this.txtCancelReason);
            this.gbxCancelReason.ForeColor = System.Drawing.Color.White;
            this.gbxCancelReason.Location = new System.Drawing.Point(36, 570);
            this.gbxCancelReason.Name = "gbxCancelReason";
            this.gbxCancelReason.Size = new System.Drawing.Size(1240, 71);
            this.gbxCancelReason.TabIndex = 3;
            this.gbxCancelReason.TabStop = false;
            this.gbxCancelReason.Text = "Cancellation Reason *";
            // 
            // txtCancelReason
            // 
            this.txtCancelReason.Location = new System.Drawing.Point(14, 25);
            this.txtCancelReason.MaxLength = 500;
            this.txtCancelReason.Multiline = true;
            this.txtCancelReason.Name = "txtCancelReason";
            this.txtCancelReason.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtCancelReason.Size = new System.Drawing.Size(566, 33);
            this.txtCancelReason.TabIndex = 1;
            // 
            // btnCancelDOConfirm
            // 
            this.btnCancelDOConfirm.BackColor = System.Drawing.Color.Red;
            this.btnCancelDOConfirm.ForeColor = System.Drawing.Color.White;
            this.btnCancelDOConfirm.Location = new System.Drawing.Point(1066, 20);
            this.btnCancelDOConfirm.Name = "btnCancelDOConfirm";
            this.btnCancelDOConfirm.Size = new System.Drawing.Size(105, 40);
            this.btnCancelDOConfirm.TabIndex = 4;
            this.btnCancelDOConfirm.Text = "Confirm";
            this.btnCancelDOConfirm.UseVisualStyleBackColor = false;
            this.btnCancelDOConfirm.Click += new System.EventHandler(this.btnCancelDOConfirm_Click);
            // 
            // btnCancelDOBack
            // 
            this.btnCancelDOBack.BackColor = System.Drawing.Color.Blue;
            this.btnCancelDOBack.ForeColor = System.Drawing.Color.White;
            this.btnCancelDOBack.Location = new System.Drawing.Point(1177, 20);
            this.btnCancelDOBack.Name = "btnCancelDOBack";
            this.btnCancelDOBack.Size = new System.Drawing.Size(99, 40);
            this.btnCancelDOBack.TabIndex = 5;
            this.btnCancelDOBack.Text = "Cancel";
            this.btnCancelDOBack.UseVisualStyleBackColor = false;
            this.btnCancelDOBack.Click += new System.EventHandler(this.btnCancelDOBack_Click);
            // 
            // colReprint
            // 
            this.colReprint.Frozen = true;
            this.colReprint.HeaderText = "";
            this.colReprint.MinimumWidth = 8;
            this.colReprint.Name = "colReprint";
            this.colReprint.Text = "Reprint";
            this.colReprint.UseColumnTextForButtonValue = true;
            this.colReprint.Width = 8;
            // 
            // colStatus
            // 
            this.colStatus.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colStatus.DataPropertyName = "Status";
            this.colStatus.Frozen = true;
            this.colStatus.HeaderText = "Ticket Status";
            this.colStatus.MinimumWidth = 8;
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            this.colStatus.Width = 125;
            // 
            // colTicketNo
            // 
            this.colTicketNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colTicketNo.DataPropertyName = "ticketNo";
            this.colTicketNo.Frozen = true;
            this.colTicketNo.HeaderText = "Ticket No";
            this.colTicketNo.MinimumWidth = 8;
            this.colTicketNo.Name = "colTicketNo";
            this.colTicketNo.ReadOnly = true;
            this.colTicketNo.Width = 125;
            // 
            // colTicketDate
            // 
            this.colTicketDate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colTicketDate.DataPropertyName = "TicketDate";
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.TopCenter;
            dataGridViewCellStyle4.Format = "dd/MM/yyyy";
            this.colTicketDate.DefaultCellStyle = dataGridViewCellStyle4;
            this.colTicketDate.Frozen = true;
            this.colTicketDate.HeaderText = "Ticket Date";
            this.colTicketDate.MinimumWidth = 8;
            this.colTicketDate.Name = "colTicketDate";
            this.colTicketDate.ReadOnly = true;
            this.colTicketDate.Width = 125;
            // 
            // colDeliveryScheduleMasterID
            // 
            this.colDeliveryScheduleMasterID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeliveryScheduleMasterID.DataPropertyName = "DeliveryScheduleMasterID";
            this.colDeliveryScheduleMasterID.Frozen = true;
            this.colDeliveryScheduleMasterID.HeaderText = "Delivery Schedule Master ID";
            this.colDeliveryScheduleMasterID.MinimumWidth = 8;
            this.colDeliveryScheduleMasterID.Name = "colDeliveryScheduleMasterID";
            this.colDeliveryScheduleMasterID.ReadOnly = true;
            this.colDeliveryScheduleMasterID.Visible = false;
            this.colDeliveryScheduleMasterID.Width = 125;
            // 
            // colDeliveryScheduleDetailID
            // 
            this.colDeliveryScheduleDetailID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeliveryScheduleDetailID.DataPropertyName = "DeliveryScheduleDetailID";
            this.colDeliveryScheduleDetailID.Frozen = true;
            this.colDeliveryScheduleDetailID.HeaderText = "Delivery Schedule Detail ID";
            this.colDeliveryScheduleDetailID.MinimumWidth = 8;
            this.colDeliveryScheduleDetailID.Name = "colDeliveryScheduleDetailID";
            this.colDeliveryScheduleDetailID.ReadOnly = true;
            this.colDeliveryScheduleDetailID.Visible = false;
            this.colDeliveryScheduleDetailID.Width = 125;
            // 
            // colDeliveryDate
            // 
            this.colDeliveryDate.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeliveryDate.DataPropertyName = "DeliveryDate";
            this.colDeliveryDate.HeaderText = "Delivery Date";
            this.colDeliveryDate.MinimumWidth = 8;
            this.colDeliveryDate.Name = "colDeliveryDate";
            this.colDeliveryDate.ReadOnly = true;
            this.colDeliveryDate.Visible = false;
            this.colDeliveryDate.Width = 125;
            // 
            // colDeliveryDateRemarks
            // 
            this.colDeliveryDateRemarks.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeliveryDateRemarks.DataPropertyName = "DeliveryDateRemarks";
            this.colDeliveryDateRemarks.HeaderText = "Delivery Date Remarks";
            this.colDeliveryDateRemarks.MinimumWidth = 8;
            this.colDeliveryDateRemarks.Name = "colDeliveryDateRemarks";
            this.colDeliveryDateRemarks.ReadOnly = true;
            this.colDeliveryDateRemarks.Visible = false;
            this.colDeliveryDateRemarks.Width = 125;
            // 
            // colDeliveryPICContactID1
            // 
            this.colDeliveryPICContactID1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeliveryPICContactID1.DataPropertyName = "DeliveryPICContactID1";
            this.colDeliveryPICContactID1.HeaderText = "Delivery PIC Contact ID 1";
            this.colDeliveryPICContactID1.MinimumWidth = 8;
            this.colDeliveryPICContactID1.Name = "colDeliveryPICContactID1";
            this.colDeliveryPICContactID1.ReadOnly = true;
            this.colDeliveryPICContactID1.Visible = false;
            this.colDeliveryPICContactID1.Width = 125;
            // 
            // colDeliveryPICContactName1
            // 
            this.colDeliveryPICContactName1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeliveryPICContactName1.DataPropertyName = "DeliveryPICContactName1";
            this.colDeliveryPICContactName1.HeaderText = "Delivery PIC Contact Name 1";
            this.colDeliveryPICContactName1.MinimumWidth = 8;
            this.colDeliveryPICContactName1.Name = "colDeliveryPICContactName1";
            this.colDeliveryPICContactName1.ReadOnly = true;
            this.colDeliveryPICContactName1.Width = 125;
            // 
            // colDeliveryPICContactNo1
            // 
            this.colDeliveryPICContactNo1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeliveryPICContactNo1.DataPropertyName = "DeliveryPICContactNo1";
            this.colDeliveryPICContactNo1.HeaderText = "Delivery PIC Contact No1";
            this.colDeliveryPICContactNo1.MinimumWidth = 8;
            this.colDeliveryPICContactNo1.Name = "colDeliveryPICContactNo1";
            this.colDeliveryPICContactNo1.ReadOnly = true;
            this.colDeliveryPICContactNo1.Width = 125;
            // 
            // colDeliveryPICContactID2
            // 
            this.colDeliveryPICContactID2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeliveryPICContactID2.DataPropertyName = "DeliveryPICContactID2";
            this.colDeliveryPICContactID2.HeaderText = "Delivery PIC Contact ID 2";
            this.colDeliveryPICContactID2.MinimumWidth = 8;
            this.colDeliveryPICContactID2.Name = "colDeliveryPICContactID2";
            this.colDeliveryPICContactID2.ReadOnly = true;
            this.colDeliveryPICContactID2.Visible = false;
            this.colDeliveryPICContactID2.Width = 125;
            // 
            // colDeliveryPICContactName2
            // 
            this.colDeliveryPICContactName2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeliveryPICContactName2.DataPropertyName = "DeliveryPICContactName2";
            this.colDeliveryPICContactName2.HeaderText = "Delivery PIC Contact Name 2";
            this.colDeliveryPICContactName2.MinimumWidth = 8;
            this.colDeliveryPICContactName2.Name = "colDeliveryPICContactName2";
            this.colDeliveryPICContactName2.ReadOnly = true;
            this.colDeliveryPICContactName2.Width = 125;
            // 
            // colDeliveryPICContactNo2
            // 
            this.colDeliveryPICContactNo2.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeliveryPICContactNo2.DataPropertyName = "DeliveryPICContactNo2";
            this.colDeliveryPICContactNo2.HeaderText = "Delivery PIC Contact No 2";
            this.colDeliveryPICContactNo2.MinimumWidth = 8;
            this.colDeliveryPICContactNo2.Name = "colDeliveryPICContactNo2";
            this.colDeliveryPICContactNo2.ReadOnly = true;
            this.colDeliveryPICContactNo2.Width = 125;
            // 
            // colVehicleNo
            // 
            this.colVehicleNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colVehicleNo.DataPropertyName = "VehicleNo";
            this.colVehicleNo.HeaderText = "Vehicle No";
            this.colVehicleNo.MinimumWidth = 8;
            this.colVehicleNo.Name = "colVehicleNo";
            this.colVehicleNo.ReadOnly = true;
            this.colVehicleNo.Width = 125;
            // 
            // colDriverNRIC
            // 
            this.colDriverNRIC.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDriverNRIC.DataPropertyName = "DriverNRIC";
            this.colDriverNRIC.HeaderText = "Driver NRIC";
            this.colDriverNRIC.MinimumWidth = 8;
            this.colDriverNRIC.Name = "colDriverNRIC";
            this.colDriverNRIC.ReadOnly = true;
            this.colDriverNRIC.Width = 125;
            // 
            // colDriverName
            // 
            this.colDriverName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDriverName.DataPropertyName = "DriverName";
            this.colDriverName.HeaderText = "Driver Name";
            this.colDriverName.MinimumWidth = 8;
            this.colDriverName.Name = "colDriverName";
            this.colDriverName.ReadOnly = true;
            this.colDriverName.Width = 125;
            // 
            // colDriverContactNo
            // 
            this.colDriverContactNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDriverContactNo.DataPropertyName = "DriverContactNo";
            this.colDriverContactNo.HeaderText = "Driver Contact No";
            this.colDriverContactNo.MinimumWidth = 8;
            this.colDriverContactNo.Name = "colDriverContactNo";
            this.colDriverContactNo.ReadOnly = true;
            this.colDriverContactNo.Visible = false;
            this.colDriverContactNo.Width = 125;
            // 
            // colDriverStatus
            // 
            this.colDriverStatus.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDriverStatus.DataPropertyName = "DriverStatus";
            this.colDriverStatus.HeaderText = "DriverStatus";
            this.colDriverStatus.MinimumWidth = 8;
            this.colDriverStatus.Name = "colDriverStatus";
            this.colDriverStatus.ReadOnly = true;
            this.colDriverStatus.Visible = false;
            this.colDriverStatus.Width = 125;
            // 
            // colTransporterCode
            // 
            this.colTransporterCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colTransporterCode.DataPropertyName = "TransporterCode";
            this.colTransporterCode.HeaderText = "Transporter Code";
            this.colTransporterCode.MinimumWidth = 8;
            this.colTransporterCode.Name = "colTransporterCode";
            this.colTransporterCode.ReadOnly = true;
            this.colTransporterCode.Width = 125;
            // 
            // colTransporterName
            // 
            this.colTransporterName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colTransporterName.DataPropertyName = "TransporterName";
            this.colTransporterName.HeaderText = "Transporter Name";
            this.colTransporterName.MinimumWidth = 8;
            this.colTransporterName.Name = "colTransporterName";
            this.colTransporterName.ReadOnly = true;
            this.colTransporterName.Width = 125;
            // 
            // colCustomerCode
            // 
            this.colCustomerCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colCustomerCode.DataPropertyName = "CustomerCode";
            this.colCustomerCode.HeaderText = "Customer Code";
            this.colCustomerCode.MinimumWidth = 8;
            this.colCustomerCode.Name = "colCustomerCode";
            this.colCustomerCode.ReadOnly = true;
            this.colCustomerCode.Width = 125;
            // 
            // colCustomerName
            // 
            this.colCustomerName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colCustomerName.DataPropertyName = "CustomerName";
            this.colCustomerName.HeaderText = "Customer Name";
            this.colCustomerName.MinimumWidth = 8;
            this.colCustomerName.Name = "colCustomerName";
            this.colCustomerName.ReadOnly = true;
            this.colCustomerName.Width = 125;
            // 
            // colCustomerContactPerson
            // 
            this.colCustomerContactPerson.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colCustomerContactPerson.DataPropertyName = "CustomerContactPerson";
            this.colCustomerContactPerson.HeaderText = "Customer Contact Person";
            this.colCustomerContactPerson.MinimumWidth = 8;
            this.colCustomerContactPerson.Name = "colCustomerContactPerson";
            this.colCustomerContactPerson.ReadOnly = true;
            this.colCustomerContactPerson.Visible = false;
            this.colCustomerContactPerson.Width = 125;
            // 
            // colCustomerContactNo
            // 
            this.colCustomerContactNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colCustomerContactNo.DataPropertyName = "CustomerContactNo";
            this.colCustomerContactNo.HeaderText = "Customer Contact No";
            this.colCustomerContactNo.MinimumWidth = 8;
            this.colCustomerContactNo.Name = "colCustomerContactNo";
            this.colCustomerContactNo.ReadOnly = true;
            this.colCustomerContactNo.Visible = false;
            this.colCustomerContactNo.Width = 125;
            // 
            // colPurchaseOrderNo
            // 
            this.colPurchaseOrderNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colPurchaseOrderNo.DataPropertyName = "PurchaseOrderNo";
            this.colPurchaseOrderNo.HeaderText = "Purchase Order No";
            this.colPurchaseOrderNo.MinimumWidth = 8;
            this.colPurchaseOrderNo.Name = "colPurchaseOrderNo";
            this.colPurchaseOrderNo.ReadOnly = true;
            this.colPurchaseOrderNo.Width = 125;
            // 
            // colDeliveryOrderNo
            // 
            this.colDeliveryOrderNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDeliveryOrderNo.DataPropertyName = "DeliveryOrderNo";
            this.colDeliveryOrderNo.HeaderText = "Delivery Order No";
            this.colDeliveryOrderNo.MinimumWidth = 8;
            this.colDeliveryOrderNo.Name = "colDeliveryOrderNo";
            this.colDeliveryOrderNo.ReadOnly = true;
            this.colDeliveryOrderNo.Width = 125;
            // 
            // colRemarks
            // 
            this.colRemarks.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colRemarks.DataPropertyName = "Remarks";
            this.colRemarks.HeaderText = "Remarks";
            this.colRemarks.MinimumWidth = 8;
            this.colRemarks.Name = "colRemarks";
            this.colRemarks.ReadOnly = true;
            this.colRemarks.Width = 125;
            // 
            // colMaterialCode
            // 
            this.colMaterialCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colMaterialCode.DataPropertyName = "MaterialCode";
            this.colMaterialCode.HeaderText = "Material Code";
            this.colMaterialCode.MinimumWidth = 8;
            this.colMaterialCode.Name = "colMaterialCode";
            this.colMaterialCode.ReadOnly = true;
            this.colMaterialCode.Width = 125;
            // 
            // colMaterialName
            // 
            this.colMaterialName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colMaterialName.DataPropertyName = "MaterialName";
            this.colMaterialName.HeaderText = "Material Name";
            this.colMaterialName.MinimumWidth = 8;
            this.colMaterialName.Name = "colMaterialName";
            this.colMaterialName.ReadOnly = true;
            this.colMaterialName.Width = 125;
            // 
            // colDestinationCode
            // 
            this.colDestinationCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDestinationCode.DataPropertyName = "DestinationCode";
            this.colDestinationCode.HeaderText = "Destination Code";
            this.colDestinationCode.MinimumWidth = 8;
            this.colDestinationCode.Name = "colDestinationCode";
            this.colDestinationCode.ReadOnly = true;
            this.colDestinationCode.Width = 125;
            // 
            // colDestinationName
            // 
            this.colDestinationName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDestinationName.DataPropertyName = "DestinationName";
            this.colDestinationName.HeaderText = "Destination Name";
            this.colDestinationName.MinimumWidth = 8;
            this.colDestinationName.Name = "colDestinationName";
            this.colDestinationName.ReadOnly = true;
            this.colDestinationName.Width = 125;
            // 
            // colINWeight
            // 
            this.colINWeight.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colINWeight.DataPropertyName = "InWeight";
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colINWeight.DefaultCellStyle = dataGridViewCellStyle5;
            this.colINWeight.HeaderText = "IN Weight (KG)";
            this.colINWeight.MinimumWidth = 8;
            this.colINWeight.Name = "colINWeight";
            this.colINWeight.ReadOnly = true;
            this.colINWeight.Width = 125;
            // 
            // colINTime
            // 
            this.colINTime.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colINTime.DataPropertyName = "InTime";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.Format = "HH:mm";
            dataGridViewCellStyle6.NullValue = null;
            this.colINTime.DefaultCellStyle = dataGridViewCellStyle6;
            this.colINTime.HeaderText = "IN Time";
            this.colINTime.MinimumWidth = 8;
            this.colINTime.Name = "colINTime";
            this.colINTime.ReadOnly = true;
            this.colINTime.Width = 125;
            // 
            // colINWeighedBy
            // 
            this.colINWeighedBy.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colINWeighedBy.DataPropertyName = "InWeighedBy";
            this.colINWeighedBy.HeaderText = "IN Weighed By";
            this.colINWeighedBy.MinimumWidth = 8;
            this.colINWeighedBy.Name = "colINWeighedBy";
            this.colINWeighedBy.ReadOnly = true;
            this.colINWeighedBy.Visible = false;
            this.colINWeighedBy.Width = 125;
            // 
            // colOUTWeight
            // 
            this.colOUTWeight.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colOUTWeight.DataPropertyName = "OutWeight";
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colOUTWeight.DefaultCellStyle = dataGridViewCellStyle7;
            this.colOUTWeight.HeaderText = "OUT Weight (KG)";
            this.colOUTWeight.MinimumWidth = 8;
            this.colOUTWeight.Name = "colOUTWeight";
            this.colOUTWeight.ReadOnly = true;
            this.colOUTWeight.Width = 125;
            // 
            // colOUTTime
            // 
            this.colOUTTime.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colOUTTime.DataPropertyName = "OutTime";
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle8.Format = "HH:mm";
            dataGridViewCellStyle8.NullValue = null;
            this.colOUTTime.DefaultCellStyle = dataGridViewCellStyle8;
            this.colOUTTime.HeaderText = "OUT Time";
            this.colOUTTime.MinimumWidth = 8;
            this.colOUTTime.Name = "colOUTTime";
            this.colOUTTime.ReadOnly = true;
            this.colOUTTime.Width = 125;
            // 
            // colOUTWeighedBy
            // 
            this.colOUTWeighedBy.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colOUTWeighedBy.DataPropertyName = "OutWeighedBy";
            this.colOUTWeighedBy.HeaderText = "OUT Weighed By";
            this.colOUTWeighedBy.MinimumWidth = 8;
            this.colOUTWeighedBy.Name = "colOUTWeighedBy";
            this.colOUTWeighedBy.Visible = false;
            this.colOUTWeighedBy.Width = 125;
            // 
            // colIsOUTWeighed
            // 
            this.colIsOUTWeighed.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colIsOUTWeighed.DataPropertyName = "IsOutWeighed";
            this.colIsOUTWeighed.HeaderText = "Is OUT Weighed";
            this.colIsOUTWeighed.MinimumWidth = 8;
            this.colIsOUTWeighed.Name = "colIsOUTWeighed";
            this.colIsOUTWeighed.ReadOnly = true;
            this.colIsOUTWeighed.Visible = false;
            this.colIsOUTWeighed.Width = 125;
            // 
            // colNETWeight
            // 
            this.colNETWeight.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colNETWeight.DataPropertyName = "NetWeight";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colNETWeight.DefaultCellStyle = dataGridViewCellStyle9;
            this.colNETWeight.HeaderText = "Net Weight (KG)";
            this.colNETWeight.MinimumWidth = 8;
            this.colNETWeight.Name = "colNETWeight";
            this.colNETWeight.ReadOnly = true;
            this.colNETWeight.Width = 125;
            // 
            // colIsINWeighed
            // 
            this.colIsINWeighed.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colIsINWeighed.DataPropertyName = "IsInWeighed";
            this.colIsINWeighed.HeaderText = "Is IN Weighed";
            this.colIsINWeighed.MinimumWidth = 8;
            this.colIsINWeighed.Name = "colIsINWeighed";
            this.colIsINWeighed.ReadOnly = true;
            this.colIsINWeighed.Visible = false;
            this.colIsINWeighed.Width = 125;
            // 
            // colIsCompleted
            // 
            this.colIsCompleted.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colIsCompleted.DataPropertyName = "IsCompleted";
            this.colIsCompleted.HeaderText = "Is Completed";
            this.colIsCompleted.MinimumWidth = 8;
            this.colIsCompleted.Name = "colIsCompleted";
            this.colIsCompleted.ReadOnly = true;
            this.colIsCompleted.Visible = false;
            this.colIsCompleted.Width = 125;
            // 
            // colIsCancelled
            // 
            this.colIsCancelled.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colIsCancelled.DataPropertyName = "IsCancelled";
            this.colIsCancelled.HeaderText = "Is Cancelled";
            this.colIsCancelled.MinimumWidth = 8;
            this.colIsCancelled.Name = "colIsCancelled";
            this.colIsCancelled.ReadOnly = true;
            this.colIsCancelled.Visible = false;
            this.colIsCancelled.Width = 125;
            // 
            // colCancellationReason
            // 
            this.colCancellationReason.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colCancellationReason.DataPropertyName = "CancellationReason";
            this.colCancellationReason.HeaderText = "Cancellation Reason";
            this.colCancellationReason.MinimumWidth = 8;
            this.colCancellationReason.Name = "colCancellationReason";
            this.colCancellationReason.ReadOnly = true;
            this.colCancellationReason.Visible = false;
            this.colCancellationReason.Width = 125;
            // 
            // pnlCriterion
            // 
            this.pnlCriterion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCriterion.Controls.Add(this.tlpCriterion);
            this.pnlCriterion.Location = new System.Drawing.Point(132, 60);
            this.pnlCriterion.Name = "pnlCriterion";
            this.pnlCriterion.Size = new System.Drawing.Size(1317, 100);
            this.pnlCriterion.TabIndex = 10;
            // 
            // tlpCriterion
            // 
            this.tlpCriterion.ColumnCount = 9;
            this.tlpCriterion.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.tlpCriterion.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 174F));
            this.tlpCriterion.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 88F));
            this.tlpCriterion.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 174F));
            this.tlpCriterion.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            this.tlpCriterion.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 174F));
            this.tlpCriterion.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCriterion.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 195F));
            this.tlpCriterion.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 159F));
            this.tlpCriterion.Controls.Add(this.lblCriterionCaption01, 0, 0);
            this.tlpCriterion.Controls.Add(this.pnlYearValue, 1, 0);
            this.tlpCriterion.Controls.Add(this.lblCriterionCaption02, 2, 0);
            this.tlpCriterion.Controls.Add(this.pnlMonthValue, 3, 0);
            this.tlpCriterion.Controls.Add(this.lblCriterionCaption03, 4, 0);
            this.tlpCriterion.Controls.Add(this.pnlStatusValue, 5, 0);
            this.tlpCriterion.Controls.Add(this.btnNext, 8, 0);
            this.tlpCriterion.Controls.Add(this.btnSelect, 7, 0);
            this.tlpCriterion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCriterion.Location = new System.Drawing.Point(0, 0);
            this.tlpCriterion.Name = "tlpCriterion";
            this.tlpCriterion.Padding = new System.Windows.Forms.Padding(10, 12, 10, 12);
            this.tlpCriterion.RowCount = 1;
            this.tlpCriterion.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCriterion.Size = new System.Drawing.Size(1315, 98);
            this.tlpCriterion.TabIndex = 0;
            // 
            // lblCriterionCaption01
            // 
            this.lblCriterionCaption01.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCriterionCaption01.ForeColor = System.Drawing.Color.White;
            this.lblCriterionCaption01.Location = new System.Drawing.Point(10, 12);
            this.lblCriterionCaption01.Margin = new System.Windows.Forms.Padding(0);
            this.lblCriterionCaption01.Name = "lblCriterionCaption01";
            this.lblCriterionCaption01.Size = new System.Drawing.Size(78, 74);
            this.lblCriterionCaption01.TabIndex = 0;
            this.lblCriterionCaption01.Text = "Year :";
            this.lblCriterionCaption01.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblCriterionCaption01.Click += new System.EventHandler(this.lblCriterionCaption01_Click);
            // 
            // pnlYearValue
            // 
            this.pnlYearValue.BackColor = System.Drawing.Color.Black;
            this.pnlYearValue.Controls.Add(this.cbxYear);
            this.pnlYearValue.Controls.Add(this.txtYear);
            this.pnlYearValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlYearValue.Location = new System.Drawing.Point(88, 12);
            this.pnlYearValue.Margin = new System.Windows.Forms.Padding(0);
            this.pnlYearValue.Name = "pnlYearValue";
            this.pnlYearValue.Size = new System.Drawing.Size(174, 74);
            this.pnlYearValue.TabIndex = 1;
            // 
            // cbxYear
            // 
            this.cbxYear.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cbxYear.BackColor = System.Drawing.Color.White;
            this.cbxYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxYear.ForeColor = System.Drawing.Color.Black;
            this.cbxYear.FormattingEnabled = true;
            this.cbxYear.Location = new System.Drawing.Point(12, 22);
            this.cbxYear.Margin = new System.Windows.Forms.Padding(0);
            this.cbxYear.Name = "cbxYear";
            this.cbxYear.Size = new System.Drawing.Size(162, 28);
            this.cbxYear.TabIndex = 0;
            this.cbxYear.SelectedIndexChanged += new System.EventHandler(this.cbxYear_SelectedIndexChanged);
            // 
            // txtYear
            // 
            this.txtYear.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtYear.BackColor = System.Drawing.SystemColors.Info;
            this.txtYear.ForeColor = System.Drawing.Color.Black;
            this.txtYear.Location = new System.Drawing.Point(12, 24);
            this.txtYear.Margin = new System.Windows.Forms.Padding(2);
            this.txtYear.Name = "txtYear";
            this.txtYear.ReadOnly = true;
            this.txtYear.Size = new System.Drawing.Size(162, 26);
            this.txtYear.TabIndex = 56;
            this.txtYear.TabStop = false;
            // 
            // lblCriterionCaption02
            // 
            this.lblCriterionCaption02.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCriterionCaption02.ForeColor = System.Drawing.Color.White;
            this.lblCriterionCaption02.Location = new System.Drawing.Point(262, 12);
            this.lblCriterionCaption02.Margin = new System.Windows.Forms.Padding(0);
            this.lblCriterionCaption02.Name = "lblCriterionCaption02";
            this.lblCriterionCaption02.Size = new System.Drawing.Size(88, 74);
            this.lblCriterionCaption02.TabIndex = 6;
            this.lblCriterionCaption02.Text = "Month :";
            this.lblCriterionCaption02.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlMonthValue
            // 
            this.pnlMonthValue.BackColor = System.Drawing.Color.Black;
            this.pnlMonthValue.Controls.Add(this.cbxMonth);
            this.pnlMonthValue.Controls.Add(this.txtMonth);
            this.pnlMonthValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMonthValue.Location = new System.Drawing.Point(350, 12);
            this.pnlMonthValue.Margin = new System.Windows.Forms.Padding(0);
            this.pnlMonthValue.Name = "pnlMonthValue";
            this.pnlMonthValue.Size = new System.Drawing.Size(174, 74);
            this.pnlMonthValue.TabIndex = 7;
            // 
            // cbxMonth
            // 
            this.cbxMonth.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cbxMonth.BackColor = System.Drawing.Color.White;
            this.cbxMonth.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxMonth.ForeColor = System.Drawing.Color.Black;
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
            this.cbxMonth.Location = new System.Drawing.Point(12, 22);
            this.cbxMonth.Margin = new System.Windows.Forms.Padding(0);
            this.cbxMonth.Name = "cbxMonth";
            this.cbxMonth.Size = new System.Drawing.Size(162, 28);
            this.cbxMonth.TabIndex = 1;
            this.cbxMonth.SelectedIndexChanged += new System.EventHandler(this.cbxMonth_SelectedIndexChanged);
            // 
            // txtMonth
            // 
            this.txtMonth.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtMonth.BackColor = System.Drawing.SystemColors.Info;
            this.txtMonth.ForeColor = System.Drawing.Color.Black;
            this.txtMonth.Location = new System.Drawing.Point(12, 24);
            this.txtMonth.Margin = new System.Windows.Forms.Padding(2);
            this.txtMonth.Name = "txtMonth";
            this.txtMonth.ReadOnly = true;
            this.txtMonth.Size = new System.Drawing.Size(162, 26);
            this.txtMonth.TabIndex = 57;
            this.txtMonth.TabStop = false;
            // 
            // lblCriterionCaption03
            // 
            this.lblCriterionCaption03.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCriterionCaption03.ForeColor = System.Drawing.Color.White;
            this.lblCriterionCaption03.Location = new System.Drawing.Point(524, 12);
            this.lblCriterionCaption03.Margin = new System.Windows.Forms.Padding(0);
            this.lblCriterionCaption03.Name = "lblCriterionCaption03";
            this.lblCriterionCaption03.Size = new System.Drawing.Size(78, 74);
            this.lblCriterionCaption03.TabIndex = 59;
            this.lblCriterionCaption03.Text = "Status :";
            this.lblCriterionCaption03.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlStatusValue
            // 
            this.pnlStatusValue.BackColor = System.Drawing.Color.Black;
            this.pnlStatusValue.Controls.Add(this.cbxStatus);
            this.pnlStatusValue.Controls.Add(this.txtStatus);
            this.pnlStatusValue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStatusValue.Location = new System.Drawing.Point(602, 12);
            this.pnlStatusValue.Margin = new System.Windows.Forms.Padding(0);
            this.pnlStatusValue.Name = "pnlStatusValue";
            this.pnlStatusValue.Size = new System.Drawing.Size(174, 74);
            this.pnlStatusValue.TabIndex = 60;
            // 
            // cbxStatus
            // 
            this.cbxStatus.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cbxStatus.BackColor = System.Drawing.Color.White;
            this.cbxStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxStatus.ForeColor = System.Drawing.Color.Black;
            this.cbxStatus.FormattingEnabled = true;
            this.cbxStatus.Items.AddRange(new object[] {
            "All",
            "Open",
            "Completed",
            "Cancelled"});
            this.cbxStatus.Location = new System.Drawing.Point(12, 22);
            this.cbxStatus.Margin = new System.Windows.Forms.Padding(0);
            this.cbxStatus.Name = "cbxStatus";
            this.cbxStatus.Size = new System.Drawing.Size(162, 28);
            this.cbxStatus.TabIndex = 58;
            this.cbxStatus.SelectedIndexChanged += new System.EventHandler(this.cbxStatus_SelectedIndexChanged);
            // 
            // txtStatus
            // 
            this.txtStatus.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtStatus.BackColor = System.Drawing.SystemColors.Info;
            this.txtStatus.ForeColor = System.Drawing.Color.Black;
            this.txtStatus.Location = new System.Drawing.Point(12, 24);
            this.txtStatus.Margin = new System.Windows.Forms.Padding(2);
            this.txtStatus.Name = "txtStatus";
            this.txtStatus.ReadOnly = true;
            this.txtStatus.Size = new System.Drawing.Size(162, 26);
            this.txtStatus.TabIndex = 60;
            this.txtStatus.TabStop = false;
            this.txtStatus.Visible = false;
            // 
            // btnNext
            // 
            this.btnNext.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnNext.BackColor = System.Drawing.Color.Blue;
            this.btnNext.Enabled = false;
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.Location = new System.Drawing.Point(1178, 28);
            this.btnNext.Margin = new System.Windows.Forms.Padding(2);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(95, 42);
            this.btnNext.TabIndex = 3;
            this.btnNext.Text = "Next";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnSelect
            // 
            this.btnSelect.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSelect.BackColor = System.Drawing.Color.Blue;
            this.btnSelect.ForeColor = System.Drawing.Color.White;
            this.btnSelect.Location = new System.Drawing.Point(1001, 28);
            this.btnSelect.Margin = new System.Windows.Forms.Padding(2);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(95, 42);
            this.btnSelect.TabIndex = 2;
            this.btnSelect.Text = "Select";
            this.btnSelect.UseVisualStyleBackColor = false;
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Red;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(1460, 370);
            this.btnClose.Margin = new System.Windows.Forms.Padding(2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(112, 42);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pnlCreate
            // 
            this.pnlCreate.BackColor = System.Drawing.Color.Black;
            this.pnlCreate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCreate.Controls.Add(this.tlpCreatePage);
            this.pnlCreate.Location = new System.Drawing.Point(132, 166);
            this.pnlCreate.Name = "pnlCreate";
            this.pnlCreate.Size = new System.Drawing.Size(1317, 751);
            this.pnlCreate.TabIndex = 12;
            this.pnlCreate.Visible = false;
            // 
            // tlpCreatePage
            // 
            this.tlpCreatePage.ColumnCount = 1;
            this.tlpCreatePage.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCreatePage.Controls.Add(this.lblCreateTitle, 0, 0);
            this.tlpCreatePage.Controls.Add(this.pnlCreateInput, 0, 1);
            this.tlpCreatePage.Controls.Add(this.pnlCreateScheduleHost, 0, 2);
            this.tlpCreatePage.Controls.Add(this.flpCreateButtons, 0, 3);
            this.tlpCreatePage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCreatePage.Location = new System.Drawing.Point(0, 0);
            this.tlpCreatePage.Name = "tlpCreatePage";
            this.tlpCreatePage.Padding = new System.Windows.Forms.Padding(16);
            this.tlpCreatePage.RowCount = 4;
            this.tlpCreatePage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpCreatePage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 96F));
            this.tlpCreatePage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCreatePage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tlpCreatePage.Size = new System.Drawing.Size(1315, 749);
            this.tlpCreatePage.TabIndex = 0;
            // 
            // lblCreateTitle
            // 
            this.lblCreateTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCreateTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblCreateTitle.ForeColor = System.Drawing.Color.White;
            this.lblCreateTitle.Location = new System.Drawing.Point(19, 16);
            this.lblCreateTitle.Name = "lblCreateTitle";
            this.lblCreateTitle.Size = new System.Drawing.Size(1277, 40);
            this.lblCreateTitle.TabIndex = 0;
            this.lblCreateTitle.Text = "ISSUE DELIVERY ORDER";
            // 
            // pnlCreateInput
            // 
            this.pnlCreateInput.Controls.Add(this.txtCreateDONo);
            this.pnlCreateInput.Controls.Add(this.lblCreateDONo);
            this.pnlCreateInput.Controls.Add(this.lblIssueVehicle);
            this.pnlCreateInput.Controls.Add(this.cbxIssueVehicle);
            this.pnlCreateInput.Controls.Add(this.cbxIssueCustomer);
            this.pnlCreateInput.Controls.Add(this.dtpIssueDateFrom);
            this.pnlCreateInput.Controls.Add(this.lblIssueDateFrom);
            this.pnlCreateInput.Controls.Add(this.lblIssueCustomer);
            this.pnlCreateInput.Controls.Add(this.btnIssueFilter);
            this.pnlCreateInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCreateInput.Location = new System.Drawing.Point(19, 59);
            this.pnlCreateInput.Name = "pnlCreateInput";
            this.pnlCreateInput.Size = new System.Drawing.Size(1277, 90);
            this.pnlCreateInput.TabIndex = 2;
            // 
            // txtCreateDONo
            // 
            this.txtCreateDONo.BackColor = System.Drawing.SystemColors.Info;
            this.txtCreateDONo.Location = new System.Drawing.Point(884, 50);
            this.txtCreateDONo.MaxLength = 20;
            this.txtCreateDONo.Name = "txtCreateDONo";
            this.txtCreateDONo.ReadOnly = true;
            this.txtCreateDONo.Size = new System.Drawing.Size(200, 26);
            this.txtCreateDONo.TabIndex = 4;
            this.txtCreateDONo.TabStop = false;
            // 
            // lblCreateDONo
            // 
            this.lblCreateDONo.ForeColor = System.Drawing.Color.White;
            this.lblCreateDONo.Location = new System.Drawing.Point(747, 50);
            this.lblCreateDONo.Name = "lblCreateDONo";
            this.lblCreateDONo.Size = new System.Drawing.Size(157, 32);
            this.lblCreateDONo.TabIndex = 0;
            this.lblCreateDONo.Text = "Next DO No.:";
            this.lblCreateDONo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblIssueVehicle
            // 
            this.lblIssueVehicle.ForeColor = System.Drawing.Color.White;
            this.lblIssueVehicle.Location = new System.Drawing.Point(365, 50);
            this.lblIssueVehicle.Name = "lblIssueVehicle";
            this.lblIssueVehicle.Size = new System.Drawing.Size(106, 32);
            this.lblIssueVehicle.TabIndex = 13;
            this.lblIssueVehicle.Text = "Vehicle:";
            this.lblIssueVehicle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbxIssueVehicle
            // 
            this.cbxIssueVehicle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxIssueVehicle.FormattingEnabled = true;
            this.cbxIssueVehicle.Location = new System.Drawing.Point(477, 50);
            this.cbxIssueVehicle.Name = "cbxIssueVehicle";
            this.cbxIssueVehicle.Size = new System.Drawing.Size(240, 28);
            this.cbxIssueVehicle.TabIndex = 12;
            this.cbxIssueVehicle.SelectedIndexChanged += new System.EventHandler(this.cbxIssueVehicle_SelectedIndexChanged);
            // 
            // cbxIssueCustomer
            // 
            this.cbxIssueCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxIssueCustomer.FormattingEnabled = true;
            this.cbxIssueCustomer.Location = new System.Drawing.Point(105, 50);
            this.cbxIssueCustomer.Name = "cbxIssueCustomer";
            this.cbxIssueCustomer.Size = new System.Drawing.Size(240, 28);
            this.cbxIssueCustomer.TabIndex = 10;
            this.cbxIssueCustomer.SelectedIndexChanged += new System.EventHandler(this.cbxIssueCustomer_SelectedIndexChanged);
            // 
            // dtpIssueDateFrom
            // 
            this.dtpIssueDateFrom.CustomFormat = "dd\'/\'MM\'/\'yyyy";
            this.dtpIssueDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpIssueDateFrom.Location = new System.Drawing.Point(105, 9);
            this.dtpIssueDateFrom.Name = "dtpIssueDateFrom";
            this.dtpIssueDateFrom.Size = new System.Drawing.Size(150, 26);
            this.dtpIssueDateFrom.TabIndex = 6;
            // 
            // lblIssueDateFrom
            // 
            this.lblIssueDateFrom.ForeColor = System.Drawing.Color.White;
            this.lblIssueDateFrom.Location = new System.Drawing.Point(20, 6);
            this.lblIssueDateFrom.Name = "lblIssueDateFrom";
            this.lblIssueDateFrom.Size = new System.Drawing.Size(74, 32);
            this.lblIssueDateFrom.TabIndex = 5;
            this.lblIssueDateFrom.Text = "Date:";
            this.lblIssueDateFrom.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblIssueDateFrom.Click += new System.EventHandler(this.lblIssueDateFrom_Click);
            // 
            // lblIssueCustomer
            // 
            this.lblIssueCustomer.ForeColor = System.Drawing.Color.White;
            this.lblIssueCustomer.Location = new System.Drawing.Point(13, 50);
            this.lblIssueCustomer.Name = "lblIssueCustomer";
            this.lblIssueCustomer.Size = new System.Drawing.Size(115, 32);
            this.lblIssueCustomer.TabIndex = 9;
            this.lblIssueCustomer.Text = "Customer:";
            this.lblIssueCustomer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnIssueFilter
            // 
            this.btnIssueFilter.BackColor = System.Drawing.Color.Blue;
            this.btnIssueFilter.ForeColor = System.Drawing.Color.White;
            this.btnIssueFilter.Location = new System.Drawing.Point(270, 3);
            this.btnIssueFilter.Name = "btnIssueFilter";
            this.btnIssueFilter.Size = new System.Drawing.Size(95, 42);
            this.btnIssueFilter.TabIndex = 11;
            this.btnIssueFilter.Text = "Filter";
            this.btnIssueFilter.UseVisualStyleBackColor = false;
            this.btnIssueFilter.Click += new System.EventHandler(this.btnIssueFilter_Click);
            // 
            // pnlCreateScheduleHost
            // 
            this.pnlCreateScheduleHost.Controls.Add(this.dgvCreateSchedules);
            this.pnlCreateScheduleHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCreateScheduleHost.Location = new System.Drawing.Point(19, 155);
            this.pnlCreateScheduleHost.Name = "pnlCreateScheduleHost";
            this.pnlCreateScheduleHost.Size = new System.Drawing.Size(1277, 529);
            this.pnlCreateScheduleHost.TabIndex = 1;
            // 
            // dgvCreateSchedules
            // 
            this.dgvCreateSchedules.ColumnHeadersHeight = 29;
            this.dgvCreateSchedules.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCreateSchedules.Location = new System.Drawing.Point(0, 0);
            this.dgvCreateSchedules.Name = "dgvCreateSchedules";
            this.dgvCreateSchedules.ReadOnly = true;
            this.dgvCreateSchedules.RowHeadersWidth = 51;
            this.dgvCreateSchedules.Size = new System.Drawing.Size(1277, 529);
            this.dgvCreateSchedules.TabIndex = 0;
            // 
            // flpCreateButtons
            // 
            this.flpCreateButtons.Controls.Add(this.btnCreateBack);
            this.flpCreateButtons.Controls.Add(this.btnCreateSubmit);
            this.flpCreateButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpCreateButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpCreateButtons.Location = new System.Drawing.Point(19, 690);
            this.flpCreateButtons.Name = "flpCreateButtons";
            this.flpCreateButtons.Size = new System.Drawing.Size(1277, 40);
            this.flpCreateButtons.TabIndex = 3;
            this.flpCreateButtons.WrapContents = false;
            // 
            // btnCreateBack
            // 
            this.btnCreateBack.BackColor = System.Drawing.Color.Blue;
            this.btnCreateBack.ForeColor = System.Drawing.Color.White;
            this.btnCreateBack.Location = new System.Drawing.Point(1167, 3);
            this.btnCreateBack.Margin = new System.Windows.Forms.Padding(6, 3, 0, 3);
            this.btnCreateBack.Name = "btnCreateBack";
            this.btnCreateBack.Size = new System.Drawing.Size(110, 40);
            this.btnCreateBack.TabIndex = 0;
            this.btnCreateBack.Text = "Back to List";
            this.btnCreateBack.UseVisualStyleBackColor = false;
            this.btnCreateBack.Click += new System.EventHandler(this.btnCreateBack_Click);
            // 
            // btnCreateSubmit
            // 
            this.btnCreateSubmit.BackColor = System.Drawing.Color.Green;
            this.btnCreateSubmit.ForeColor = System.Drawing.Color.White;
            this.btnCreateSubmit.Location = new System.Drawing.Point(1051, 3);
            this.btnCreateSubmit.Margin = new System.Windows.Forms.Padding(6, 3, 0, 3);
            this.btnCreateSubmit.Name = "btnCreateSubmit";
            this.btnCreateSubmit.Size = new System.Drawing.Size(110, 40);
            this.btnCreateSubmit.TabIndex = 1;
            this.btnCreateSubmit.Text = "Issue";
            this.btnCreateSubmit.UseVisualStyleBackColor = false;
            this.btnCreateSubmit.Click += new System.EventHandler(this.btnCreateSubmit_Click);
            // 
            // pnlOrderDetail
            // 
            this.pnlOrderDetail.BackColor = System.Drawing.Color.Black;
            this.pnlOrderDetail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlOrderDetail.Controls.Add(this.tlpOrderDetailPage);
            this.pnlOrderDetail.Location = new System.Drawing.Point(132, 166);
            this.pnlOrderDetail.Name = "pnlOrderDetail";
            this.pnlOrderDetail.Size = new System.Drawing.Size(1317, 751);
            this.pnlOrderDetail.TabIndex = 13;
            this.pnlOrderDetail.Visible = false;
            // 
            // tlpOrderDetailPage
            // 
            this.tlpOrderDetailPage.ColumnCount = 1;
            this.tlpOrderDetailPage.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpOrderDetailPage.Controls.Add(this.lblOrderDetailTitle, 0, 0);
            this.tlpOrderDetailPage.Controls.Add(this.gbxOrderInfo, 0, 1);
            this.tlpOrderDetailPage.Controls.Add(this.dgvOrderItems, 0, 2);
            this.tlpOrderDetailPage.Controls.Add(this.flpOrderDetailButtons, 0, 3);
            this.tlpOrderDetailPage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpOrderDetailPage.Location = new System.Drawing.Point(0, 0);
            this.tlpOrderDetailPage.Name = "tlpOrderDetailPage";
            this.tlpOrderDetailPage.Padding = new System.Windows.Forms.Padding(16);
            this.tlpOrderDetailPage.RowCount = 4;
            this.tlpOrderDetailPage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpOrderDetailPage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 148F));
            this.tlpOrderDetailPage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpOrderDetailPage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tlpOrderDetailPage.Size = new System.Drawing.Size(1315, 749);
            this.tlpOrderDetailPage.TabIndex = 0;
            // 
            // lblOrderDetailTitle
            // 
            this.lblOrderDetailTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblOrderDetailTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblOrderDetailTitle.ForeColor = System.Drawing.Color.White;
            this.lblOrderDetailTitle.Location = new System.Drawing.Point(19, 16);
            this.lblOrderDetailTitle.Name = "lblOrderDetailTitle";
            this.lblOrderDetailTitle.Size = new System.Drawing.Size(1277, 40);
            this.lblOrderDetailTitle.TabIndex = 0;
            this.lblOrderDetailTitle.Text = "DELIVERY ORDER DETAILS";
            // 
            // gbxOrderInfo
            // 
            this.gbxOrderInfo.BackColor = System.Drawing.Color.Black;
            this.gbxOrderInfo.Controls.Add(this.lblOrderDONo);
            this.gbxOrderInfo.Controls.Add(this.txtOrderDONo);
            this.gbxOrderInfo.Controls.Add(this.lblOrderDate);
            this.gbxOrderInfo.Controls.Add(this.txtOrderDate);
            this.gbxOrderInfo.Controls.Add(this.lblOrderCustomer);
            this.gbxOrderInfo.Controls.Add(this.txtOrderCustomer);
            this.gbxOrderInfo.Controls.Add(this.lblOrderLorryNo);
            this.gbxOrderInfo.Controls.Add(this.txtOrderLorryNo);
            this.gbxOrderInfo.Controls.Add(this.lblOrderDriver);
            this.gbxOrderInfo.Controls.Add(this.txtOrderDriver);
            this.gbxOrderInfo.Controls.Add(this.lblOrderICNo);
            this.gbxOrderInfo.Controls.Add(this.txtOrderICNo);
            this.gbxOrderInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbxOrderInfo.ForeColor = System.Drawing.Color.White;
            this.gbxOrderInfo.Location = new System.Drawing.Point(19, 59);
            this.gbxOrderInfo.Name = "gbxOrderInfo";
            this.gbxOrderInfo.Size = new System.Drawing.Size(1277, 142);
            this.gbxOrderInfo.TabIndex = 1;
            this.gbxOrderInfo.TabStop = false;
            this.gbxOrderInfo.Text = "Delivery Order Information";
            // 
            // lblOrderDONo
            // 
            this.lblOrderDONo.AutoSize = true;
            this.lblOrderDONo.ForeColor = System.Drawing.Color.White;
            this.lblOrderDONo.Location = new System.Drawing.Point(18, 37);
            this.lblOrderDONo.Name = "lblOrderDONo";
            this.lblOrderDONo.Size = new System.Drawing.Size(158, 20);
            this.lblOrderDONo.TabIndex = 0;
            this.lblOrderDONo.Text = "Delivery Order No. :";
            // 
            // txtOrderDONo
            // 
            this.txtOrderDONo.BackColor = System.Drawing.SystemColors.Info;
            this.txtOrderDONo.Location = new System.Drawing.Point(183, 34);
            this.txtOrderDONo.Name = "txtOrderDONo";
            this.txtOrderDONo.ReadOnly = true;
            this.txtOrderDONo.Size = new System.Drawing.Size(245, 26);
            this.txtOrderDONo.TabIndex = 1;
            this.txtOrderDONo.TabStop = false;
            // 
            // lblOrderDate
            // 
            this.lblOrderDate.AutoSize = true;
            this.lblOrderDate.ForeColor = System.Drawing.Color.White;
            this.lblOrderDate.Location = new System.Drawing.Point(434, 37);
            this.lblOrderDate.Name = "lblOrderDate";
            this.lblOrderDate.Size = new System.Drawing.Size(121, 20);
            this.lblOrderDate.TabIndex = 2;
            this.lblOrderDate.Text = "Delivery Date :";
            // 
            // txtOrderDate
            // 
            this.txtOrderDate.BackColor = System.Drawing.SystemColors.Info;
            this.txtOrderDate.Location = new System.Drawing.Point(561, 34);
            this.txtOrderDate.Name = "txtOrderDate";
            this.txtOrderDate.ReadOnly = true;
            this.txtOrderDate.Size = new System.Drawing.Size(180, 26);
            this.txtOrderDate.TabIndex = 3;
            this.txtOrderDate.TabStop = false;
            // 
            // lblOrderCustomer
            // 
            this.lblOrderCustomer.AutoSize = true;
            this.lblOrderCustomer.ForeColor = System.Drawing.Color.White;
            this.lblOrderCustomer.Location = new System.Drawing.Point(772, 38);
            this.lblOrderCustomer.Name = "lblOrderCustomer";
            this.lblOrderCustomer.Size = new System.Drawing.Size(92, 20);
            this.lblOrderCustomer.TabIndex = 4;
            this.lblOrderCustomer.Text = "Customer :";
            // 
            // txtOrderCustomer
            // 
            this.txtOrderCustomer.BackColor = System.Drawing.SystemColors.Info;
            this.txtOrderCustomer.Location = new System.Drawing.Point(870, 34);
            this.txtOrderCustomer.Name = "txtOrderCustomer";
            this.txtOrderCustomer.ReadOnly = true;
            this.txtOrderCustomer.Size = new System.Drawing.Size(363, 26);
            this.txtOrderCustomer.TabIndex = 5;
            this.txtOrderCustomer.TabStop = false;
            // 
            // lblOrderLorryNo
            // 
            this.lblOrderLorryNo.AutoSize = true;
            this.lblOrderLorryNo.ForeColor = System.Drawing.Color.White;
            this.lblOrderLorryNo.Location = new System.Drawing.Point(18, 87);
            this.lblOrderLorryNo.Name = "lblOrderLorryNo";
            this.lblOrderLorryNo.Size = new System.Drawing.Size(88, 20);
            this.lblOrderLorryNo.TabIndex = 6;
            this.lblOrderLorryNo.Text = "Lorry No. :";
            // 
            // txtOrderLorryNo
            // 
            this.txtOrderLorryNo.BackColor = System.Drawing.SystemColors.Info;
            this.txtOrderLorryNo.Location = new System.Drawing.Point(183, 83);
            this.txtOrderLorryNo.Name = "txtOrderLorryNo";
            this.txtOrderLorryNo.ReadOnly = true;
            this.txtOrderLorryNo.Size = new System.Drawing.Size(245, 26);
            this.txtOrderLorryNo.TabIndex = 7;
            this.txtOrderLorryNo.TabStop = false;
            // 
            // lblOrderDriver
            // 
            this.lblOrderDriver.AutoSize = true;
            this.lblOrderDriver.ForeColor = System.Drawing.Color.White;
            this.lblOrderDriver.Location = new System.Drawing.Point(488, 86);
            this.lblOrderDriver.Name = "lblOrderDriver";
            this.lblOrderDriver.Size = new System.Drawing.Size(65, 20);
            this.lblOrderDriver.TabIndex = 8;
            this.lblOrderDriver.Text = "Driver :";
            // 
            // txtOrderDriver
            // 
            this.txtOrderDriver.BackColor = System.Drawing.SystemColors.Info;
            this.txtOrderDriver.Location = new System.Drawing.Point(559, 83);
            this.txtOrderDriver.Name = "txtOrderDriver";
            this.txtOrderDriver.ReadOnly = true;
            this.txtOrderDriver.Size = new System.Drawing.Size(280, 26);
            this.txtOrderDriver.TabIndex = 9;
            this.txtOrderDriver.TabStop = false;
            // 
            // lblOrderICNo
            // 
            this.lblOrderICNo.AutoSize = true;
            this.lblOrderICNo.ForeColor = System.Drawing.Color.White;
            this.lblOrderICNo.Location = new System.Drawing.Point(866, 87);
            this.lblOrderICNo.Name = "lblOrderICNo";
            this.lblOrderICNo.Size = new System.Drawing.Size(70, 20);
            this.lblOrderICNo.TabIndex = 10;
            this.lblOrderICNo.Text = "I/C No. :";
            // 
            // txtOrderICNo
            // 
            this.txtOrderICNo.BackColor = System.Drawing.SystemColors.Info;
            this.txtOrderICNo.Location = new System.Drawing.Point(955, 84);
            this.txtOrderICNo.Name = "txtOrderICNo";
            this.txtOrderICNo.ReadOnly = true;
            this.txtOrderICNo.Size = new System.Drawing.Size(276, 26);
            this.txtOrderICNo.TabIndex = 11;
            this.txtOrderICNo.TabStop = false;
            // 
            // dgvOrderItems
            // 
            this.dgvOrderItems.ColumnHeadersHeight = 29;
            this.dgvOrderItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvOrderItems.Location = new System.Drawing.Point(19, 207);
            this.dgvOrderItems.Name = "dgvOrderItems";
            this.dgvOrderItems.ReadOnly = true;
            this.dgvOrderItems.RowHeadersWidth = 51;
            this.dgvOrderItems.Size = new System.Drawing.Size(1277, 477);
            this.dgvOrderItems.TabIndex = 2;
            // 
            // flpOrderDetailButtons
            // 
            this.flpOrderDetailButtons.Controls.Add(this.btnOrderDetailBack);
            this.flpOrderDetailButtons.Controls.Add(this.btnOrderItemAdd);
            this.flpOrderDetailButtons.Controls.Add(this.btnOrderItemEdit);
            this.flpOrderDetailButtons.Controls.Add(this.btnOrderItemDelete);
            this.flpOrderDetailButtons.Controls.Add(this.btnOrderPreview);
            this.flpOrderDetailButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpOrderDetailButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpOrderDetailButtons.Location = new System.Drawing.Point(19, 690);
            this.flpOrderDetailButtons.Name = "flpOrderDetailButtons";
            this.flpOrderDetailButtons.Size = new System.Drawing.Size(1277, 40);
            this.flpOrderDetailButtons.TabIndex = 3;
            this.flpOrderDetailButtons.WrapContents = false;
            // 
            // btnOrderDetailBack
            // 
            this.btnOrderDetailBack.BackColor = System.Drawing.Color.Blue;
            this.btnOrderDetailBack.ForeColor = System.Drawing.Color.White;
            this.btnOrderDetailBack.Location = new System.Drawing.Point(1167, 3);
            this.btnOrderDetailBack.Margin = new System.Windows.Forms.Padding(6, 3, 0, 3);
            this.btnOrderDetailBack.Name = "btnOrderDetailBack";
            this.btnOrderDetailBack.Size = new System.Drawing.Size(110, 40);
            this.btnOrderDetailBack.TabIndex = 0;
            this.btnOrderDetailBack.Text = "Back to List";
            this.btnOrderDetailBack.UseVisualStyleBackColor = false;
            this.btnOrderDetailBack.Click += new System.EventHandler(this.btnOrderDetailBack_Click);
            // 
            // btnOrderItemAdd
            // 
            this.btnOrderItemAdd.BackColor = System.Drawing.Color.Green;
            this.btnOrderItemAdd.ForeColor = System.Drawing.Color.White;
            this.btnOrderItemAdd.Location = new System.Drawing.Point(1061, 3);
            this.btnOrderItemAdd.Margin = new System.Windows.Forms.Padding(6, 3, 0, 3);
            this.btnOrderItemAdd.Name = "btnOrderItemAdd";
            this.btnOrderItemAdd.Size = new System.Drawing.Size(100, 40);
            this.btnOrderItemAdd.TabIndex = 1;
            this.btnOrderItemAdd.Text = "Add Item";
            this.btnOrderItemAdd.UseVisualStyleBackColor = false;
            this.btnOrderItemAdd.Click += new System.EventHandler(this.btnOrderItemAdd_Click);
            // 
            // btnOrderItemEdit
            // 
            this.btnOrderItemEdit.BackColor = System.Drawing.Color.Blue;
            this.btnOrderItemEdit.ForeColor = System.Drawing.Color.White;
            this.btnOrderItemEdit.Location = new System.Drawing.Point(955, 3);
            this.btnOrderItemEdit.Margin = new System.Windows.Forms.Padding(6, 3, 0, 3);
            this.btnOrderItemEdit.Name = "btnOrderItemEdit";
            this.btnOrderItemEdit.Size = new System.Drawing.Size(100, 40);
            this.btnOrderItemEdit.TabIndex = 2;
            this.btnOrderItemEdit.Text = "Edit Item";
            this.btnOrderItemEdit.UseVisualStyleBackColor = false;
            this.btnOrderItemEdit.Click += new System.EventHandler(this.btnOrderItemEdit_Click);
            // 
            // btnOrderItemDelete
            // 
            this.btnOrderItemDelete.BackColor = System.Drawing.Color.Red;
            this.btnOrderItemDelete.ForeColor = System.Drawing.Color.White;
            this.btnOrderItemDelete.Location = new System.Drawing.Point(849, 3);
            this.btnOrderItemDelete.Margin = new System.Windows.Forms.Padding(6, 3, 0, 3);
            this.btnOrderItemDelete.Name = "btnOrderItemDelete";
            this.btnOrderItemDelete.Size = new System.Drawing.Size(100, 40);
            this.btnOrderItemDelete.TabIndex = 3;
            this.btnOrderItemDelete.Text = "Delete";
            this.btnOrderItemDelete.UseVisualStyleBackColor = false;
            this.btnOrderItemDelete.Click += new System.EventHandler(this.btnOrderItemDelete_Click);
            // 
            // btnOrderPreview
            // 
            this.btnOrderPreview.BackColor = System.Drawing.Color.Blue;
            this.btnOrderPreview.ForeColor = System.Drawing.Color.White;
            this.btnOrderPreview.Location = new System.Drawing.Point(743, 3);
            this.btnOrderPreview.Margin = new System.Windows.Forms.Padding(6, 3, 0, 3);
            this.btnOrderPreview.Name = "btnOrderPreview";
            this.btnOrderPreview.Size = new System.Drawing.Size(100, 40);
            this.btnOrderPreview.TabIndex = 4;
            this.btnOrderPreview.Text = "Preview";
            this.btnOrderPreview.UseVisualStyleBackColor = false;
            this.btnOrderPreview.Click += new System.EventHandler(this.btnOrderPreview_Click);
            // 
            // pnlItemEditor
            // 
            this.pnlItemEditor.BackColor = System.Drawing.Color.Black;
            this.pnlItemEditor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlItemEditor.Controls.Add(this.tlpItemPage);
            this.pnlItemEditor.Location = new System.Drawing.Point(132, 166);
            this.pnlItemEditor.Name = "pnlItemEditor";
            this.pnlItemEditor.Size = new System.Drawing.Size(1317, 751);
            this.pnlItemEditor.TabIndex = 14;
            this.pnlItemEditor.Visible = false;
            // 
            // tlpItemPage
            // 
            this.tlpItemPage.ColumnCount = 1;
            this.tlpItemPage.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpItemPage.Controls.Add(this.flpItemButtons, 0, 3);
            this.tlpItemPage.Controls.Add(this.pnlItemContent, 0, 1);
            this.tlpItemPage.Controls.Add(this.pnlItemInput, 0, 2);
            this.tlpItemPage.Controls.Add(this.lblItemEditorTitle, 0, 0);
            this.tlpItemPage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpItemPage.Location = new System.Drawing.Point(0, 0);
            this.tlpItemPage.Name = "tlpItemPage";
            this.tlpItemPage.Padding = new System.Windows.Forms.Padding(16);
            this.tlpItemPage.RowCount = 4;
            this.tlpItemPage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tlpItemPage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpItemPage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.tlpItemPage.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 46F));
            this.tlpItemPage.Size = new System.Drawing.Size(1315, 749);
            this.tlpItemPage.TabIndex = 0;
            // 
            // flpItemButtons
            // 
            this.flpItemButtons.Controls.Add(this.btnItemBack);
            this.flpItemButtons.Controls.Add(this.btnItemSave);
            this.flpItemButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpItemButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.flpItemButtons.Location = new System.Drawing.Point(19, 690);
            this.flpItemButtons.Name = "flpItemButtons";
            this.flpItemButtons.Size = new System.Drawing.Size(1277, 40);
            this.flpItemButtons.TabIndex = 3;
            this.flpItemButtons.WrapContents = false;
            // 
            // btnItemBack
            // 
            this.btnItemBack.BackColor = System.Drawing.Color.Blue;
            this.btnItemBack.ForeColor = System.Drawing.Color.White;
            this.btnItemBack.Location = new System.Drawing.Point(1167, 3);
            this.btnItemBack.Margin = new System.Windows.Forms.Padding(6, 3, 0, 3);
            this.btnItemBack.Name = "btnItemBack";
            this.btnItemBack.Size = new System.Drawing.Size(110, 40);
            this.btnItemBack.TabIndex = 0;
            this.btnItemBack.Text = "Cancel";
            this.btnItemBack.UseVisualStyleBackColor = false;
            this.btnItemBack.Click += new System.EventHandler(this.btnItemBack_Click);
            // 
            // btnItemSave
            // 
            this.btnItemSave.BackColor = System.Drawing.Color.Green;
            this.btnItemSave.ForeColor = System.Drawing.Color.White;
            this.btnItemSave.Location = new System.Drawing.Point(1051, 3);
            this.btnItemSave.Margin = new System.Windows.Forms.Padding(6, 3, 0, 3);
            this.btnItemSave.Name = "btnItemSave";
            this.btnItemSave.Size = new System.Drawing.Size(110, 40);
            this.btnItemSave.TabIndex = 1;
            this.btnItemSave.Text = "Add Item";
            this.btnItemSave.UseVisualStyleBackColor = false;
            this.btnItemSave.Click += new System.EventHandler(this.btnItemSave_Click);
            // 
            // pnlItemContent
            // 
            this.pnlItemContent.Controls.Add(this.gbxExistingItemInfo);
            this.pnlItemContent.Controls.Add(this.dgvAvailableItems);
            this.pnlItemContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlItemContent.Location = new System.Drawing.Point(19, 59);
            this.pnlItemContent.Name = "pnlItemContent";
            this.pnlItemContent.Size = new System.Drawing.Size(1277, 571);
            this.pnlItemContent.TabIndex = 1;
            // 
            // gbxExistingItemInfo
            // 
            this.gbxExistingItemInfo.BackColor = System.Drawing.Color.Black;
            this.gbxExistingItemInfo.Controls.Add(this.lblExistingDONo);
            this.gbxExistingItemInfo.Controls.Add(this.txtExistingDONo);
            this.gbxExistingItemInfo.Controls.Add(this.lblExistingDeliveryDate);
            this.gbxExistingItemInfo.Controls.Add(this.txtExistingDeliveryDate);
            this.gbxExistingItemInfo.Controls.Add(this.lblExistingCustomer);
            this.gbxExistingItemInfo.Controls.Add(this.txtExistingCustomer);
            this.gbxExistingItemInfo.Controls.Add(this.lblExistingScheduleNo);
            this.gbxExistingItemInfo.Controls.Add(this.txtExistingScheduleNo);
            this.gbxExistingItemInfo.Controls.Add(this.lblExistingItemCode);
            this.gbxExistingItemInfo.Controls.Add(this.txtExistingItemCode);
            this.gbxExistingItemInfo.Controls.Add(this.lblExistingDescription);
            this.gbxExistingItemInfo.Controls.Add(this.txtExistingDescription);
            this.gbxExistingItemInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbxExistingItemInfo.ForeColor = System.Drawing.Color.White;
            this.gbxExistingItemInfo.Location = new System.Drawing.Point(0, 0);
            this.gbxExistingItemInfo.Name = "gbxExistingItemInfo";
            this.gbxExistingItemInfo.Size = new System.Drawing.Size(1277, 571);
            this.gbxExistingItemInfo.TabIndex = 1;
            this.gbxExistingItemInfo.TabStop = false;
            this.gbxExistingItemInfo.Text = "Selected Delivery Order Item";
            this.gbxExistingItemInfo.Visible = false;
            // 
            // lblExistingDONo
            // 
            this.lblExistingDONo.AutoSize = true;
            this.lblExistingDONo.ForeColor = System.Drawing.Color.White;
            this.lblExistingDONo.Location = new System.Drawing.Point(20, 50);
            this.lblExistingDONo.Name = "lblExistingDONo";
            this.lblExistingDONo.Size = new System.Drawing.Size(158, 20);
            this.lblExistingDONo.TabIndex = 0;
            this.lblExistingDONo.Text = "Delivery Order No. :";
            // 
            // txtExistingDONo
            // 
            this.txtExistingDONo.BackColor = System.Drawing.SystemColors.Info;
            this.txtExistingDONo.Location = new System.Drawing.Point(194, 47);
            this.txtExistingDONo.Name = "txtExistingDONo";
            this.txtExistingDONo.ReadOnly = true;
            this.txtExistingDONo.Size = new System.Drawing.Size(245, 26);
            this.txtExistingDONo.TabIndex = 1;
            this.txtExistingDONo.TabStop = false;
            // 
            // lblExistingDeliveryDate
            // 
            this.lblExistingDeliveryDate.AutoSize = true;
            this.lblExistingDeliveryDate.ForeColor = System.Drawing.Color.White;
            this.lblExistingDeliveryDate.Location = new System.Drawing.Point(20, 145);
            this.lblExistingDeliveryDate.Name = "lblExistingDeliveryDate";
            this.lblExistingDeliveryDate.Size = new System.Drawing.Size(121, 20);
            this.lblExistingDeliveryDate.TabIndex = 2;
            this.lblExistingDeliveryDate.Text = "Delivery Date :";
            // 
            // txtExistingDeliveryDate
            // 
            this.txtExistingDeliveryDate.BackColor = System.Drawing.SystemColors.Info;
            this.txtExistingDeliveryDate.Location = new System.Drawing.Point(194, 142);
            this.txtExistingDeliveryDate.Name = "txtExistingDeliveryDate";
            this.txtExistingDeliveryDate.ReadOnly = true;
            this.txtExistingDeliveryDate.Size = new System.Drawing.Size(180, 26);
            this.txtExistingDeliveryDate.TabIndex = 3;
            this.txtExistingDeliveryDate.TabStop = false;
            this.txtExistingDeliveryDate.TextChanged += new System.EventHandler(this.txtExistingDeliveryDate_TextChanged);
            // 
            // lblExistingCustomer
            // 
            this.lblExistingCustomer.AutoSize = true;
            this.lblExistingCustomer.ForeColor = System.Drawing.Color.White;
            this.lblExistingCustomer.Location = new System.Drawing.Point(23, 242);
            this.lblExistingCustomer.Name = "lblExistingCustomer";
            this.lblExistingCustomer.Size = new System.Drawing.Size(92, 20);
            this.lblExistingCustomer.TabIndex = 4;
            this.lblExistingCustomer.Text = "Customer :";
            // 
            // txtExistingCustomer
            // 
            this.txtExistingCustomer.BackColor = System.Drawing.SystemColors.Info;
            this.txtExistingCustomer.Location = new System.Drawing.Point(194, 236);
            this.txtExistingCustomer.Name = "txtExistingCustomer";
            this.txtExistingCustomer.ReadOnly = true;
            this.txtExistingCustomer.Size = new System.Drawing.Size(420, 26);
            this.txtExistingCustomer.TabIndex = 5;
            this.txtExistingCustomer.TabStop = false;
            // 
            // lblExistingScheduleNo
            // 
            this.lblExistingScheduleNo.AutoSize = true;
            this.lblExistingScheduleNo.ForeColor = System.Drawing.Color.White;
            this.lblExistingScheduleNo.Location = new System.Drawing.Point(20, 100);
            this.lblExistingScheduleNo.Name = "lblExistingScheduleNo";
            this.lblExistingScheduleNo.Size = new System.Drawing.Size(118, 20);
            this.lblExistingScheduleNo.TabIndex = 6;
            this.lblExistingScheduleNo.Text = "Schedule No. :";
            // 
            // txtExistingScheduleNo
            // 
            this.txtExistingScheduleNo.BackColor = System.Drawing.SystemColors.Info;
            this.txtExistingScheduleNo.Location = new System.Drawing.Point(194, 95);
            this.txtExistingScheduleNo.Name = "txtExistingScheduleNo";
            this.txtExistingScheduleNo.ReadOnly = true;
            this.txtExistingScheduleNo.Size = new System.Drawing.Size(245, 26);
            this.txtExistingScheduleNo.TabIndex = 7;
            this.txtExistingScheduleNo.TabStop = false;
            // 
            // lblExistingItemCode
            // 
            this.lblExistingItemCode.AutoSize = true;
            this.lblExistingItemCode.ForeColor = System.Drawing.Color.White;
            this.lblExistingItemCode.Location = new System.Drawing.Point(23, 194);
            this.lblExistingItemCode.Name = "lblExistingItemCode";
            this.lblExistingItemCode.Size = new System.Drawing.Size(95, 20);
            this.lblExistingItemCode.TabIndex = 8;
            this.lblExistingItemCode.Text = "Item Code :";
            // 
            // txtExistingItemCode
            // 
            this.txtExistingItemCode.BackColor = System.Drawing.SystemColors.Info;
            this.txtExistingItemCode.Location = new System.Drawing.Point(194, 188);
            this.txtExistingItemCode.Name = "txtExistingItemCode";
            this.txtExistingItemCode.ReadOnly = true;
            this.txtExistingItemCode.Size = new System.Drawing.Size(180, 26);
            this.txtExistingItemCode.TabIndex = 9;
            this.txtExistingItemCode.TabStop = false;
            // 
            // lblExistingDescription
            // 
            this.lblExistingDescription.AutoSize = true;
            this.lblExistingDescription.ForeColor = System.Drawing.Color.White;
            this.lblExistingDescription.Location = new System.Drawing.Point(23, 286);
            this.lblExistingDescription.Name = "lblExistingDescription";
            this.lblExistingDescription.Size = new System.Drawing.Size(105, 20);
            this.lblExistingDescription.TabIndex = 10;
            this.lblExistingDescription.Text = "Description :";
            // 
            // txtExistingDescription
            // 
            this.txtExistingDescription.BackColor = System.Drawing.SystemColors.Info;
            this.txtExistingDescription.Location = new System.Drawing.Point(194, 283);
            this.txtExistingDescription.Name = "txtExistingDescription";
            this.txtExistingDescription.ReadOnly = true;
            this.txtExistingDescription.Size = new System.Drawing.Size(420, 26);
            this.txtExistingDescription.TabIndex = 11;
            this.txtExistingDescription.TabStop = false;
            // 
            // dgvAvailableItems
            // 
            this.dgvAvailableItems.ColumnHeadersHeight = 29;
            this.dgvAvailableItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAvailableItems.Location = new System.Drawing.Point(0, 0);
            this.dgvAvailableItems.Name = "dgvAvailableItems";
            this.dgvAvailableItems.ReadOnly = true;
            this.dgvAvailableItems.RowHeadersWidth = 51;
            this.dgvAvailableItems.Size = new System.Drawing.Size(1277, 571);
            this.dgvAvailableItems.TabIndex = 0;
            // 
            // pnlItemInput
            // 
            this.pnlItemInput.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlItemInput.Controls.Add(this.lblActualQuantity);
            this.pnlItemInput.Controls.Add(this.txtActualQuantity);
            this.pnlItemInput.Controls.Add(this.lblActualUnit);
            this.pnlItemInput.Controls.Add(this.txtActualUnit);
            this.pnlItemInput.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlItemInput.Location = new System.Drawing.Point(19, 636);
            this.pnlItemInput.Name = "pnlItemInput";
            this.pnlItemInput.Size = new System.Drawing.Size(1277, 48);
            this.pnlItemInput.TabIndex = 2;
            // 
            // lblActualQuantity
            // 
            this.lblActualQuantity.ForeColor = System.Drawing.Color.White;
            this.lblActualQuantity.Location = new System.Drawing.Point(9, 8);
            this.lblActualQuantity.Name = "lblActualQuantity";
            this.lblActualQuantity.Size = new System.Drawing.Size(190, 32);
            this.lblActualQuantity.TabIndex = 0;
            this.lblActualQuantity.Text = "Actual shipped quantity:";
            this.lblActualQuantity.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblActualQuantity.Click += new System.EventHandler(this.lblActualQuantity_Click);
            // 
            // txtActualQuantity
            // 
            this.txtActualQuantity.BackColor = System.Drawing.SystemColors.Info;
            this.txtActualQuantity.Location = new System.Drawing.Point(205, 11);
            this.txtActualQuantity.MaxLength = 20;
            this.txtActualQuantity.Name = "txtActualQuantity";
            this.txtActualQuantity.Size = new System.Drawing.Size(220, 26);
            this.txtActualQuantity.TabIndex = 1;
            // 
            // lblActualUnit
            // 
            this.lblActualUnit.ForeColor = System.Drawing.Color.White;
            this.lblActualUnit.Location = new System.Drawing.Point(458, 8);
            this.lblActualUnit.Name = "lblActualUnit";
            this.lblActualUnit.Size = new System.Drawing.Size(70, 32);
            this.lblActualUnit.TabIndex = 2;
            this.lblActualUnit.Text = "Unit:";
            this.lblActualUnit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblActualUnit.Visible = false;
            // 
            // txtActualUnit
            // 
            this.txtActualUnit.BackColor = System.Drawing.SystemColors.Info;
            this.txtActualUnit.Location = new System.Drawing.Point(530, 11);
            this.txtActualUnit.MaxLength = 20;
            this.txtActualUnit.Name = "txtActualUnit";
            this.txtActualUnit.Size = new System.Drawing.Size(220, 26);
            this.txtActualUnit.TabIndex = 3;
            this.txtActualUnit.Visible = false;
            // 
            // lblItemEditorTitle
            // 
            this.lblItemEditorTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblItemEditorTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblItemEditorTitle.ForeColor = System.Drawing.Color.White;
            this.lblItemEditorTitle.Location = new System.Drawing.Point(19, 16);
            this.lblItemEditorTitle.Name = "lblItemEditorTitle";
            this.lblItemEditorTitle.Size = new System.Drawing.Size(1277, 40);
            this.lblItemEditorTitle.TabIndex = 0;
            this.lblItemEditorTitle.Text = "ADD DELIVERY ORDER ITEM";
            // 
            // frmDeliveryOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(1645, 926);
            this.Controls.Add(this.pnlCreate);
            this.Controls.Add(this.pnlCancelDO);
            this.Controls.Add(this.pnlItemEditor);
            this.Controls.Add(this.pnlDetail);
            this.Controls.Add(this.pnlOrderDetail);
            this.Controls.Add(this.pnlCriterion);
            this.Controls.Add(this.lblFunction);
            this.Controls.Add(this.pnlList);
            this.Controls.Add(this.btnAddItem);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnPrintDeliveryOrder);
            this.Controls.Add(this.btnPrintGatePass);
            this.Controls.Add(this.btnCancelDeliveryOrder);
            this.Controls.Add(this.btnClose);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "frmDeliveryOrder";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Delivery Order";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmDeliveryOrder_Load);
            this.pnlList.ResumeLayout(false);
            this.pnlList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgView)).EndInit();
            this.pnlDetail.ResumeLayout(false);
            this.pnlDetail.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgViewDetail)).EndInit();
            this.pnlCancelDO.ResumeLayout(false);
            this.pnlCancelDO.PerformLayout();
            this.gbxCancelDOInfo.ResumeLayout(false);
            this.gbxCancelDOInfo.PerformLayout();
            this.gbxCancelDOItems.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCancelDOItems)).EndInit();
            this.gbxCancelReason.ResumeLayout(false);
            this.gbxCancelReason.PerformLayout();
            this.pnlCriterion.ResumeLayout(false);
            this.tlpCriterion.ResumeLayout(false);
            this.pnlYearValue.ResumeLayout(false);
            this.pnlYearValue.PerformLayout();
            this.pnlMonthValue.ResumeLayout(false);
            this.pnlMonthValue.PerformLayout();
            this.pnlStatusValue.ResumeLayout(false);
            this.pnlStatusValue.PerformLayout();
            this.pnlCreate.ResumeLayout(false);
            this.tlpCreatePage.ResumeLayout(false);
            this.pnlCreateInput.ResumeLayout(false);
            this.pnlCreateInput.PerformLayout();
            this.pnlCreateScheduleHost.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCreateSchedules)).EndInit();
            this.flpCreateButtons.ResumeLayout(false);
            this.pnlOrderDetail.ResumeLayout(false);
            this.tlpOrderDetailPage.ResumeLayout(false);
            this.gbxOrderInfo.ResumeLayout(false);
            this.gbxOrderInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderItems)).EndInit();
            this.flpOrderDetailButtons.ResumeLayout(false);
            this.pnlItemEditor.ResumeLayout(false);
            this.tlpItemPage.ResumeLayout(false);
            this.flpItemButtons.ResumeLayout(false);
            this.pnlItemContent.ResumeLayout(false);
            this.gbxExistingItemInfo.ResumeLayout(false);
            this.gbxExistingItemInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAvailableItems)).EndInit();
            this.pnlItemInput.ResumeLayout(false);
            this.pnlItemInput.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblFunction;
        private System.Windows.Forms.Panel pnlList;
        private System.Windows.Forms.Panel pnlDetail;
        private System.Windows.Forms.Label lblDetailCaption;
        private System.Windows.Forms.Label lblDetailRowCount;
        private System.Windows.Forms.DataGridView dgViewDetail;
        private System.Windows.Forms.Label lblRowCount;
        private System.Windows.Forms.Label lblListCaption01;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.Panel pnlCriterion;
        private System.Windows.Forms.Label lblCriterionCaption01;
        private System.Windows.Forms.Label lblCriterionCaption02;
        private System.Windows.Forms.Button btnSelect;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.ComboBox cbxMonth;
        private System.Windows.Forms.ComboBox cbxYear;
        private System.Windows.Forms.DataGridView dgView;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.TextBox txtMonth;
        private System.Windows.Forms.TextBox txtYear;
        private System.Windows.Forms.Label lblCriterionCaption03;
        private System.Windows.Forms.ComboBox cbxStatus;
        private System.Windows.Forms.TextBox txtStatus;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.Button btnPrintDeliveryOrder;
        private System.Windows.Forms.Button btnPrintGatePass;
        private System.Windows.Forms.Button btnCancelDeliveryOrder;
        private System.Windows.Forms.Panel pnlCreate;
        private System.Windows.Forms.Label lblCreateTitle;
        private System.Windows.Forms.DataGridView dgvCreateSchedules;
        private System.Windows.Forms.Label lblCreateDONo;
        private System.Windows.Forms.TextBox txtCreateDONo;
        private System.Windows.Forms.Label lblIssueDateFrom;
        private System.Windows.Forms.DateTimePicker dtpIssueDateFrom;
        private System.Windows.Forms.Label lblIssueCustomer;
        private System.Windows.Forms.ComboBox cbxIssueCustomer;
        private System.Windows.Forms.Label lblIssueVehicle;
        private System.Windows.Forms.ComboBox cbxIssueVehicle;
        private System.Windows.Forms.Button btnIssueFilter;
        private System.Windows.Forms.Button btnCreateBack;
        private System.Windows.Forms.Button btnCreateSubmit;
        private System.Windows.Forms.Panel pnlOrderDetail;
        private System.Windows.Forms.Label lblOrderDetailTitle;
        private System.Windows.Forms.GroupBox gbxOrderInfo;
        private System.Windows.Forms.Label lblOrderDONo;
        private System.Windows.Forms.TextBox txtOrderDONo;
        private System.Windows.Forms.Label lblOrderDate;
        private System.Windows.Forms.TextBox txtOrderDate;
        private System.Windows.Forms.Label lblOrderCustomer;
        private System.Windows.Forms.TextBox txtOrderCustomer;
        private System.Windows.Forms.Label lblOrderLorryNo;
        private System.Windows.Forms.TextBox txtOrderLorryNo;
        private System.Windows.Forms.Label lblOrderDriver;
        private System.Windows.Forms.TextBox txtOrderDriver;
        private System.Windows.Forms.Label lblOrderICNo;
        private System.Windows.Forms.TextBox txtOrderICNo;
        private System.Windows.Forms.DataGridView dgvOrderItems;
        private System.Windows.Forms.Button btnOrderDetailBack;
        private System.Windows.Forms.Button btnOrderItemAdd;
        private System.Windows.Forms.Button btnOrderItemEdit;
        private System.Windows.Forms.Button btnOrderItemDelete;
        private System.Windows.Forms.Button btnOrderPreview;
        private System.Windows.Forms.Panel pnlItemEditor;
        private System.Windows.Forms.Panel pnlCancelDO;
        private System.Windows.Forms.Label lblCancelDOTitle;
        private System.Windows.Forms.GroupBox gbxCancelDOInfo;
        private System.Windows.Forms.Label lblCancelDONo;
        private System.Windows.Forms.TextBox txtCancelDONo;
        private System.Windows.Forms.Label lblCancelDate;
        private System.Windows.Forms.TextBox txtCancelDate;
        private System.Windows.Forms.Label lblCancelCustomer;
        private System.Windows.Forms.TextBox txtCancelCustomer;
        private System.Windows.Forms.Label lblCancelLorryNo;
        private System.Windows.Forms.TextBox txtCancelLorryNo;
        private System.Windows.Forms.Label lblCancelDriver;
        private System.Windows.Forms.TextBox txtCancelDriver;
        private System.Windows.Forms.Label lblCancelICNo;
        private System.Windows.Forms.TextBox txtCancelICNo;
        private System.Windows.Forms.GroupBox gbxCancelDOItems;
        private System.Windows.Forms.DataGridView dgvCancelDOItems;
        private System.Windows.Forms.GroupBox gbxCancelReason;
        private System.Windows.Forms.TextBox txtCancelReason;
        private System.Windows.Forms.Button btnCancelDOConfirm;
        private System.Windows.Forms.Button btnCancelDOBack;
        private System.Windows.Forms.Label lblItemEditorTitle;
        private System.Windows.Forms.DataGridView dgvAvailableItems;
        private System.Windows.Forms.GroupBox gbxExistingItemInfo;
        private System.Windows.Forms.Label lblExistingDONo;
        private System.Windows.Forms.TextBox txtExistingDONo;
        private System.Windows.Forms.Label lblExistingDeliveryDate;
        private System.Windows.Forms.TextBox txtExistingDeliveryDate;
        private System.Windows.Forms.Label lblExistingCustomer;
        private System.Windows.Forms.TextBox txtExistingCustomer;
        private System.Windows.Forms.Label lblExistingScheduleNo;
        private System.Windows.Forms.TextBox txtExistingScheduleNo;
        private System.Windows.Forms.Label lblExistingItemCode;
        private System.Windows.Forms.TextBox txtExistingItemCode;
        private System.Windows.Forms.Label lblExistingDescription;
        private System.Windows.Forms.TextBox txtExistingDescription;
        private System.Windows.Forms.Label lblActualQuantity;
        private System.Windows.Forms.TextBox txtActualQuantity;
        private System.Windows.Forms.Label lblActualUnit;
        private System.Windows.Forms.TextBox txtActualUnit;
        private System.Windows.Forms.Button btnItemBack;
        private System.Windows.Forms.Button btnItemSave;
        private System.Windows.Forms.TableLayoutPanel tlpCreatePage;
        private System.Windows.Forms.Panel pnlCreateScheduleHost;
        private System.Windows.Forms.Panel pnlCreateInput;
        private System.Windows.Forms.FlowLayoutPanel flpCreateButtons;
        private System.Windows.Forms.TableLayoutPanel tlpItemPage;
        private System.Windows.Forms.Panel pnlItemContent;
        private System.Windows.Forms.Panel pnlItemInput;
        private System.Windows.Forms.FlowLayoutPanel flpItemButtons;
        private System.Windows.Forms.TableLayoutPanel tlpOrderDetailPage;
        private System.Windows.Forms.FlowLayoutPanel flpOrderDetailButtons;
        private System.Windows.Forms.TableLayoutPanel tlpCriterion;
        private System.Windows.Forms.Panel pnlYearValue;
        private System.Windows.Forms.Panel pnlMonthValue;
        private System.Windows.Forms.Panel pnlStatusValue;
        private System.Windows.Forms.DataGridViewButtonColumn colReprint;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTicketNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTicketDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeliveryScheduleMasterID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeliveryScheduleDetailID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeliveryDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeliveryDateRemarks;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeliveryPICContactID1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeliveryPICContactName1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeliveryPICContactNo1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeliveryPICContactID2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeliveryPICContactName2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeliveryPICContactNo2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehicleNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDriverNRIC;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDriverName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDriverContactNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDriverStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTransporterCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTransporterName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustomerCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustomerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustomerContactPerson;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustomerContactNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPurchaseOrderNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDeliveryOrderNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRemarks;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaterialCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaterialName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDestinationCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDestinationName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colINWeight;
        private System.Windows.Forms.DataGridViewTextBoxColumn colINTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colINWeighedBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOUTWeight;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOUTTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOUTWeighedBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIsOUTWeighed;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNETWeight;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIsINWeighed;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIsCompleted;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIsCancelled;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCancellationReason;
        private System.Windows.Forms.DataGridViewButtonColumn colDOViewItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSummaryDONo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSummaryDeliveryDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSummaryCustomerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSummaryItemCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSummaryLorryNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSummaryDriverName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSummaryICNo;
        private System.Windows.Forms.DataGridViewButtonColumn colViewItems;
    }
}
