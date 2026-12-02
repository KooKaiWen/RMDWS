namespace RMDWSDesktop
{
    partial class frmCustomerTransporterVehicle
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
            this.btnModeAdd = new System.Windows.Forms.Button();
            this.btnModeEdit = new System.Windows.Forms.Button();
            this.btnModeDelete = new System.Windows.Forms.Button();
            this.btnModeList = new System.Windows.Forms.Button();
            this.pnlList = new System.Windows.Forms.Panel();
            this.lblRowCount = new System.Windows.Forms.Label();
            this.lblListCaption01 = new System.Windows.Forms.Label();
            this.txtKeyword = new System.Windows.Forms.TextBox();
            this.dgView = new System.Windows.Forms.DataGridView();
            this.colCustomerCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustomerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTransporterCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTransporterName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colVehicleNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIsActive = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colCreatedOn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCreatedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUpdatedOn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUpdatedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlAdd = new System.Windows.Forms.Panel();
            this.gbxAdd = new System.Windows.Forms.GroupBox();
            this.btnAddCancel = new System.Windows.Forms.Button();
            this.cbxAddTransporterCode = new MTGCComboBox();
            this.txtAddTransporterName = new System.Windows.Forms.TextBox();
            this.lblAddCaption09 = new System.Windows.Forms.Label();
            this.cbxAddCustomerCode = new MTGCComboBox();
            this.txtAddCustomerName = new System.Windows.Forms.TextBox();
            this.lblAddCaption08 = new System.Windows.Forms.Label();
            this.lblAddCaption07 = new System.Windows.Forms.Label();
            this.btnAddSave = new System.Windows.Forms.Button();
            this.chkAddIsActive = new System.Windows.Forms.CheckBox();
            this.lblAddCaption05 = new System.Windows.Forms.Label();
            this.txtAddVehicleNo = new System.Windows.Forms.TextBox();
            this.lblAddCaption01 = new System.Windows.Forms.Label();
            this.lblAddCaption03 = new System.Windows.Forms.Label();
            this.lblFunction = new System.Windows.Forms.Label();
            this.pnlDelete = new System.Windows.Forms.Panel();
            this.gbxDelete = new System.Windows.Forms.GroupBox();
            this.btnDeleteCancel = new System.Windows.Forms.Button();
            this.txtDeleteTransporterName = new System.Windows.Forms.TextBox();
            this.lblDeleteCaption09 = new System.Windows.Forms.Label();
            this.txtDeleteCustomerCode = new System.Windows.Forms.TextBox();
            this.txtDeleteCustomerName = new System.Windows.Forms.TextBox();
            this.lblDeleteCaption08 = new System.Windows.Forms.Label();
            this.lblDeleteCaption07 = new System.Windows.Forms.Label();
            this.txtDeleteIsActive = new System.Windows.Forms.TextBox();
            this.lblDeleteCaption06 = new System.Windows.Forms.Label();
            this.btnDeleteConfirm = new System.Windows.Forms.Button();
            this.txtDeleteVehicleNo = new System.Windows.Forms.TextBox();
            this.txtDeleteTransporterCode = new System.Windows.Forms.TextBox();
            this.lblDeleteCaption02 = new System.Windows.Forms.Label();
            this.lblDeleteCaption01 = new System.Windows.Forms.Label();
            this.pnlEdit = new System.Windows.Forms.Panel();
            this.gbxEdit = new System.Windows.Forms.GroupBox();
            this.btnEditCancel = new System.Windows.Forms.Button();
            this.txtEditTransporterName = new System.Windows.Forms.TextBox();
            this.lblEditCaption9 = new System.Windows.Forms.Label();
            this.txtEditCustomerCode = new System.Windows.Forms.TextBox();
            this.txtEditCustomerName = new System.Windows.Forms.TextBox();
            this.lblEditCaption8 = new System.Windows.Forms.Label();
            this.lblEditCaption7 = new System.Windows.Forms.Label();
            this.btnEditSave = new System.Windows.Forms.Button();
            this.chkEditIsActive = new System.Windows.Forms.CheckBox();
            this.lblEditCaption6 = new System.Windows.Forms.Label();
            this.txtEditVehicleNo = new System.Windows.Forms.TextBox();
            this.txtEditTransporterCode = new System.Windows.Forms.TextBox();
            this.lblEditCaption2 = new System.Windows.Forms.Label();
            this.lblEditCaption1 = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgView)).BeginInit();
            this.pnlAdd.SuspendLayout();
            this.gbxAdd.SuspendLayout();
            this.pnlDelete.SuspendLayout();
            this.gbxDelete.SuspendLayout();
            this.pnlEdit.SuspendLayout();
            this.gbxEdit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // btnModeAdd
            // 
            this.btnModeAdd.BackColor = System.Drawing.Color.Blue;
            this.btnModeAdd.ForeColor = System.Drawing.Color.White;
            this.btnModeAdd.Location = new System.Drawing.Point(1186, 88);
            this.btnModeAdd.Margin = new System.Windows.Forms.Padding(2);
            this.btnModeAdd.Name = "btnModeAdd";
            this.btnModeAdd.Size = new System.Drawing.Size(76, 33);
            this.btnModeAdd.TabIndex = 1;
            this.btnModeAdd.Text = "Add";
            this.btnModeAdd.UseVisualStyleBackColor = false;
            this.btnModeAdd.Click += new System.EventHandler(this.btnModeAdd_Click);
            // 
            // btnModeEdit
            // 
            this.btnModeEdit.BackColor = System.Drawing.Color.Blue;
            this.btnModeEdit.ForeColor = System.Drawing.Color.White;
            this.btnModeEdit.Location = new System.Drawing.Point(1186, 128);
            this.btnModeEdit.Margin = new System.Windows.Forms.Padding(2);
            this.btnModeEdit.Name = "btnModeEdit";
            this.btnModeEdit.Size = new System.Drawing.Size(76, 33);
            this.btnModeEdit.TabIndex = 2;
            this.btnModeEdit.Text = "Edit";
            this.btnModeEdit.UseVisualStyleBackColor = false;
            this.btnModeEdit.Click += new System.EventHandler(this.btnModeEdit_Click);
            // 
            // btnModeDelete
            // 
            this.btnModeDelete.BackColor = System.Drawing.Color.Blue;
            this.btnModeDelete.ForeColor = System.Drawing.Color.White;
            this.btnModeDelete.Location = new System.Drawing.Point(1186, 168);
            this.btnModeDelete.Margin = new System.Windows.Forms.Padding(2);
            this.btnModeDelete.Name = "btnModeDelete";
            this.btnModeDelete.Size = new System.Drawing.Size(76, 33);
            this.btnModeDelete.TabIndex = 3;
            this.btnModeDelete.Text = "Delete";
            this.btnModeDelete.UseVisualStyleBackColor = false;
            this.btnModeDelete.Click += new System.EventHandler(this.btnModeDelete_Click);
            // 
            // btnModeList
            // 
            this.btnModeList.BackColor = System.Drawing.Color.Blue;
            this.btnModeList.ForeColor = System.Drawing.Color.White;
            this.btnModeList.Location = new System.Drawing.Point(1186, 48);
            this.btnModeList.Margin = new System.Windows.Forms.Padding(2);
            this.btnModeList.Name = "btnModeList";
            this.btnModeList.Size = new System.Drawing.Size(76, 33);
            this.btnModeList.TabIndex = 0;
            this.btnModeList.Text = "List";
            this.btnModeList.UseVisualStyleBackColor = false;
            this.btnModeList.Click += new System.EventHandler(this.btnModeList_Click);
            // 
            // pnlList
            // 
            this.pnlList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(24)))), ((int)(((byte)(24)))));
            this.pnlList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlList.Controls.Add(this.lblRowCount);
            this.pnlList.Controls.Add(this.lblListCaption01);
            this.pnlList.Controls.Add(this.txtKeyword);
            this.pnlList.Controls.Add(this.dgView);
            this.pnlList.Location = new System.Drawing.Point(106, 48);
            this.pnlList.Margin = new System.Windows.Forms.Padding(2);
            this.pnlList.Name = "pnlList";
            this.pnlList.Size = new System.Drawing.Size(1067, 587);
            this.pnlList.TabIndex = 5;
            // 
            // lblRowCount
            // 
            this.lblRowCount.AutoSize = true;
            this.lblRowCount.ForeColor = System.Drawing.Color.White;
            this.lblRowCount.Location = new System.Drawing.Point(957, 27);
            this.lblRowCount.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRowCount.Name = "lblRowCount";
            this.lblRowCount.Size = new System.Drawing.Size(87, 16);
            this.lblRowCount.TabIndex = 4;
            this.lblRowCount.Text = "Row Count : 0";
            this.lblRowCount.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblListCaption01
            // 
            this.lblListCaption01.AutoSize = true;
            this.lblListCaption01.ForeColor = System.Drawing.Color.White;
            this.lblListCaption01.Location = new System.Drawing.Point(33, 27);
            this.lblListCaption01.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblListCaption01.Name = "lblListCaption01";
            this.lblListCaption01.Size = new System.Drawing.Size(65, 16);
            this.lblListCaption01.TabIndex = 2;
            this.lblListCaption01.Text = "Keyword :";
            // 
            // txtKeyword
            // 
            this.txtKeyword.Location = new System.Drawing.Point(109, 25);
            this.txtKeyword.Margin = new System.Windows.Forms.Padding(2);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Size = new System.Drawing.Size(201, 22);
            this.txtKeyword.TabIndex = 1;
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
            this.dgView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgView.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgView.ColumnHeadersHeight = 34;
            this.dgView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCustomerCode,
            this.colCustomerName,
            this.colTransporterCode,
            this.colTransporterName,
            this.colVehicleNo,
            this.colIsActive,
            this.colCreatedOn,
            this.colCreatedBy,
            this.colUpdatedOn,
            this.colUpdatedBy});
            this.dgView.Location = new System.Drawing.Point(33, 67);
            this.dgView.Margin = new System.Windows.Forms.Padding(2);
            this.dgView.MultiSelect = false;
            this.dgView.Name = "dgView";
            this.dgView.RowHeadersWidth = 62;
            this.dgView.RowTemplate.Height = 28;
            this.dgView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgView.Size = new System.Drawing.Size(1013, 487);
            this.dgView.TabIndex = 0;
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
            this.colCustomerName.Width = 129;
            // 
            // colTransporterCode
            // 
            this.colTransporterCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colTransporterCode.DataPropertyName = "TransporterCode";
            this.colTransporterCode.HeaderText = "Transporter Code";
            this.colTransporterCode.MinimumWidth = 8;
            this.colTransporterCode.Name = "colTransporterCode";
            this.colTransporterCode.ReadOnly = true;
            this.colTransporterCode.Width = 138;
            // 
            // colTransporterName
            // 
            this.colTransporterName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colTransporterName.DataPropertyName = "TransporterName";
            this.colTransporterName.HeaderText = "Transporter Name";
            this.colTransporterName.MinimumWidth = 8;
            this.colTransporterName.Name = "colTransporterName";
            this.colTransporterName.ReadOnly = true;
            this.colTransporterName.Width = 142;
            // 
            // colVehicleNo
            // 
            this.colVehicleNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colVehicleNo.DataPropertyName = "VehicleNo";
            this.colVehicleNo.HeaderText = "Vehicle No";
            this.colVehicleNo.MinimumWidth = 8;
            this.colVehicleNo.Name = "colVehicleNo";
            this.colVehicleNo.ReadOnly = true;
            this.colVehicleNo.Width = 98;
            // 
            // colIsActive
            // 
            this.colIsActive.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colIsActive.DataPropertyName = "IsActive";
            this.colIsActive.HeaderText = "Is Active";
            this.colIsActive.MinimumWidth = 8;
            this.colIsActive.Name = "colIsActive";
            this.colIsActive.ReadOnly = true;
            this.colIsActive.Width = 63;
            // 
            // colCreatedOn
            // 
            this.colCreatedOn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colCreatedOn.DataPropertyName = "CreatedOn";
            this.colCreatedOn.HeaderText = "Created On";
            this.colCreatedOn.MinimumWidth = 8;
            this.colCreatedOn.Name = "colCreatedOn";
            this.colCreatedOn.ReadOnly = true;
            // 
            // colCreatedBy
            // 
            this.colCreatedBy.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colCreatedBy.DataPropertyName = "CreatedBy";
            this.colCreatedBy.HeaderText = "Created By";
            this.colCreatedBy.MinimumWidth = 8;
            this.colCreatedBy.Name = "colCreatedBy";
            this.colCreatedBy.ReadOnly = true;
            this.colCreatedBy.Width = 99;
            // 
            // colUpdatedOn
            // 
            this.colUpdatedOn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colUpdatedOn.DataPropertyName = "UpdatedOn";
            this.colUpdatedOn.HeaderText = "Updated On";
            this.colUpdatedOn.MinimumWidth = 8;
            this.colUpdatedOn.Name = "colUpdatedOn";
            this.colUpdatedOn.ReadOnly = true;
            this.colUpdatedOn.Width = 105;
            // 
            // colUpdatedBy
            // 
            this.colUpdatedBy.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colUpdatedBy.DataPropertyName = "UpdatedBy";
            this.colUpdatedBy.HeaderText = "Updated By";
            this.colUpdatedBy.MinimumWidth = 8;
            this.colUpdatedBy.Name = "colUpdatedBy";
            this.colUpdatedBy.ReadOnly = true;
            this.colUpdatedBy.Width = 104;
            // 
            // pnlAdd
            // 
            this.pnlAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(24)))), ((int)(((byte)(24)))));
            this.pnlAdd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAdd.Controls.Add(this.gbxAdd);
            this.pnlAdd.Location = new System.Drawing.Point(106, 48);
            this.pnlAdd.Margin = new System.Windows.Forms.Padding(2);
            this.pnlAdd.Name = "pnlAdd";
            this.pnlAdd.Size = new System.Drawing.Size(1067, 587);
            this.pnlAdd.TabIndex = 6;
            // 
            // gbxAdd
            // 
            this.gbxAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(24)))), ((int)(((byte)(24)))));
            this.gbxAdd.Controls.Add(this.btnAddCancel);
            this.gbxAdd.Controls.Add(this.cbxAddTransporterCode);
            this.gbxAdd.Controls.Add(this.txtAddTransporterName);
            this.gbxAdd.Controls.Add(this.lblAddCaption09);
            this.gbxAdd.Controls.Add(this.cbxAddCustomerCode);
            this.gbxAdd.Controls.Add(this.txtAddCustomerName);
            this.gbxAdd.Controls.Add(this.lblAddCaption08);
            this.gbxAdd.Controls.Add(this.lblAddCaption07);
            this.gbxAdd.Controls.Add(this.btnAddSave);
            this.gbxAdd.Controls.Add(this.chkAddIsActive);
            this.gbxAdd.Controls.Add(this.lblAddCaption05);
            this.gbxAdd.Controls.Add(this.txtAddVehicleNo);
            this.gbxAdd.Controls.Add(this.lblAddCaption01);
            this.gbxAdd.Controls.Add(this.lblAddCaption03);
            this.gbxAdd.Location = new System.Drawing.Point(33, 33);
            this.gbxAdd.Margin = new System.Windows.Forms.Padding(2);
            this.gbxAdd.Name = "gbxAdd";
            this.gbxAdd.Padding = new System.Windows.Forms.Padding(2);
            this.gbxAdd.Size = new System.Drawing.Size(1000, 212);
            this.gbxAdd.TabIndex = 1;
            this.gbxAdd.TabStop = false;
            // 
            // btnAddCancel
            // 
            this.btnAddCancel.BackColor = System.Drawing.Color.Blue;
            this.btnAddCancel.ForeColor = System.Drawing.Color.White;
            this.btnAddCancel.Location = new System.Drawing.Point(259, 164);
            this.btnAddCancel.Margin = new System.Windows.Forms.Padding(2);
            this.btnAddCancel.Name = "btnAddCancel";
            this.btnAddCancel.Size = new System.Drawing.Size(76, 33);
            this.btnAddCancel.TabIndex = 19;
            this.btnAddCancel.Text = "Cancel";
            this.btnAddCancel.UseVisualStyleBackColor = false;
            this.btnAddCancel.Click += new System.EventHandler(this.btnAddCancel_Click);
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
            this.cbxAddTransporterCode.Location = new System.Drawing.Point(159, 65);
            this.cbxAddTransporterCode.ManagingFastMouseMoving = true;
            this.cbxAddTransporterCode.ManagingFastMouseMovingInterval = 30;
            this.cbxAddTransporterCode.Name = "cbxAddTransporterCode";
            this.cbxAddTransporterCode.Size = new System.Drawing.Size(140, 23);
            this.cbxAddTransporterCode.TabIndex = 5;
            this.cbxAddTransporterCode.SelectedIndexChanged += new System.EventHandler(this.cbxAddTransporterCode_SelectedIndexChanged);
            // 
            // txtAddTransporterName
            // 
            this.txtAddTransporterName.BackColor = System.Drawing.SystemColors.Info;
            this.txtAddTransporterName.Location = new System.Drawing.Point(540, 65);
            this.txtAddTransporterName.Margin = new System.Windows.Forms.Padding(2);
            this.txtAddTransporterName.Name = "txtAddTransporterName";
            this.txtAddTransporterName.ReadOnly = true;
            this.txtAddTransporterName.Size = new System.Drawing.Size(335, 22);
            this.txtAddTransporterName.TabIndex = 16;
            this.txtAddTransporterName.TabStop = false;
            // 
            // lblAddCaption09
            // 
            this.lblAddCaption09.AutoSize = true;
            this.lblAddCaption09.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption09.Location = new System.Drawing.Point(395, 67);
            this.lblAddCaption09.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption09.Name = "lblAddCaption09";
            this.lblAddCaption09.Size = new System.Drawing.Size(123, 16);
            this.lblAddCaption09.TabIndex = 17;
            this.lblAddCaption09.Text = "Transporter Name :";
            // 
            // cbxAddCustomerCode
            // 
            this.cbxAddCustomerCode.BorderStyle = MTGCComboBox.TipiBordi.Fixed3D;
            this.cbxAddCustomerCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.cbxAddCustomerCode.ColumnNum = 1;
            this.cbxAddCustomerCode.ColumnWidth = "120";
            this.cbxAddCustomerCode.DisplayMember = "Text";
            this.cbxAddCustomerCode.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbxAddCustomerCode.DropDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.cbxAddCustomerCode.DropDownForeColor = System.Drawing.Color.Black;
            this.cbxAddCustomerCode.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
            this.cbxAddCustomerCode.DropDownWidth = 150;
            this.cbxAddCustomerCode.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbxAddCustomerCode.GridLineColor = System.Drawing.Color.LightGray;
            this.cbxAddCustomerCode.GridLineHorizontal = false;
            this.cbxAddCustomerCode.GridLineVertical = true;
            this.cbxAddCustomerCode.LoadingType = MTGCComboBox.CaricamentoCombo.ComboBoxItem;
            this.cbxAddCustomerCode.Location = new System.Drawing.Point(159, 31);
            this.cbxAddCustomerCode.ManagingFastMouseMoving = true;
            this.cbxAddCustomerCode.ManagingFastMouseMovingInterval = 30;
            this.cbxAddCustomerCode.Name = "cbxAddCustomerCode";
            this.cbxAddCustomerCode.Size = new System.Drawing.Size(140, 23);
            this.cbxAddCustomerCode.TabIndex = 4;
            this.cbxAddCustomerCode.SelectedIndexChanged += new System.EventHandler(this.cbxAddCustomerCode_SelectedIndexChanged);
            // 
            // txtAddCustomerName
            // 
            this.txtAddCustomerName.BackColor = System.Drawing.SystemColors.Info;
            this.txtAddCustomerName.Location = new System.Drawing.Point(540, 31);
            this.txtAddCustomerName.Margin = new System.Windows.Forms.Padding(2);
            this.txtAddCustomerName.Name = "txtAddCustomerName";
            this.txtAddCustomerName.ReadOnly = true;
            this.txtAddCustomerName.Size = new System.Drawing.Size(335, 22);
            this.txtAddCustomerName.TabIndex = 5;
            this.txtAddCustomerName.TabStop = false;
            // 
            // lblAddCaption08
            // 
            this.lblAddCaption08.AutoSize = true;
            this.lblAddCaption08.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption08.Location = new System.Drawing.Point(395, 33);
            this.lblAddCaption08.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption08.Name = "lblAddCaption08";
            this.lblAddCaption08.Size = new System.Drawing.Size(110, 16);
            this.lblAddCaption08.TabIndex = 13;
            this.lblAddCaption08.Text = "Customer Name :";
            // 
            // lblAddCaption07
            // 
            this.lblAddCaption07.AutoSize = true;
            this.lblAddCaption07.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption07.Location = new System.Drawing.Point(13, 33);
            this.lblAddCaption07.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption07.Name = "lblAddCaption07";
            this.lblAddCaption07.Size = new System.Drawing.Size(111, 16);
            this.lblAddCaption07.TabIndex = 6;
            this.lblAddCaption07.Text = "Customer Code* :";
            // 
            // btnAddSave
            // 
            this.btnAddSave.BackColor = System.Drawing.Color.Blue;
            this.btnAddSave.ForeColor = System.Drawing.Color.White;
            this.btnAddSave.Location = new System.Drawing.Point(159, 164);
            this.btnAddSave.Margin = new System.Windows.Forms.Padding(2);
            this.btnAddSave.Name = "btnAddSave";
            this.btnAddSave.Size = new System.Drawing.Size(76, 33);
            this.btnAddSave.TabIndex = 11;
            this.btnAddSave.Text = "Save";
            this.btnAddSave.UseVisualStyleBackColor = false;
            this.btnAddSave.Click += new System.EventHandler(this.btnAddSave_Click);
            // 
            // chkAddIsActive
            // 
            this.chkAddIsActive.AutoSize = true;
            this.chkAddIsActive.Location = new System.Drawing.Point(159, 135);
            this.chkAddIsActive.Margin = new System.Windows.Forms.Padding(2);
            this.chkAddIsActive.Name = "chkAddIsActive";
            this.chkAddIsActive.Size = new System.Drawing.Size(15, 14);
            this.chkAddIsActive.TabIndex = 10;
            this.chkAddIsActive.UseVisualStyleBackColor = true;
            // 
            // lblAddCaption05
            // 
            this.lblAddCaption05.AutoSize = true;
            this.lblAddCaption05.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption05.Location = new System.Drawing.Point(13, 134);
            this.lblAddCaption05.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption05.Name = "lblAddCaption05";
            this.lblAddCaption05.Size = new System.Drawing.Size(50, 16);
            this.lblAddCaption05.TabIndex = 8;
            this.lblAddCaption05.Text = "Active :";
            // 
            // txtAddVehicleNo
            // 
            this.txtAddVehicleNo.Location = new System.Drawing.Point(159, 98);
            this.txtAddVehicleNo.Margin = new System.Windows.Forms.Padding(2);
            this.txtAddVehicleNo.Name = "txtAddVehicleNo";
            this.txtAddVehicleNo.Size = new System.Drawing.Size(135, 22);
            this.txtAddVehicleNo.TabIndex = 6;
            this.txtAddVehicleNo.TextChanged += new System.EventHandler(this.txtAddVehicleNo_TextChanged);
            // 
            // lblAddCaption01
            // 
            this.lblAddCaption01.AutoSize = true;
            this.lblAddCaption01.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption01.Location = new System.Drawing.Point(13, 67);
            this.lblAddCaption01.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption01.Name = "lblAddCaption01";
            this.lblAddCaption01.Size = new System.Drawing.Size(124, 16);
            this.lblAddCaption01.TabIndex = 0;
            this.lblAddCaption01.Text = "Transporter Code* :";
            // 
            // lblAddCaption03
            // 
            this.lblAddCaption03.AutoSize = true;
            this.lblAddCaption03.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption03.Location = new System.Drawing.Point(13, 100);
            this.lblAddCaption03.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption03.Name = "lblAddCaption03";
            this.lblAddCaption03.Size = new System.Drawing.Size(84, 16);
            this.lblAddCaption03.TabIndex = 2;
            this.lblAddCaption03.Text = "Vehicle No* :";
            // 
            // lblFunction
            // 
            this.lblFunction.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFunction.AutoSize = true;
            this.lblFunction.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFunction.ForeColor = System.Drawing.Color.White;
            this.lblFunction.Location = new System.Drawing.Point(106, 20);
            this.lblFunction.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFunction.Name = "lblFunction";
            this.lblFunction.Size = new System.Drawing.Size(65, 24);
            this.lblFunction.TabIndex = 7;
            this.lblFunction.Text = "LIST -";
            this.lblFunction.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlDelete
            // 
            this.pnlDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(24)))), ((int)(((byte)(24)))));
            this.pnlDelete.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDelete.Controls.Add(this.gbxDelete);
            this.pnlDelete.Location = new System.Drawing.Point(106, 48);
            this.pnlDelete.Margin = new System.Windows.Forms.Padding(2);
            this.pnlDelete.Name = "pnlDelete";
            this.pnlDelete.Size = new System.Drawing.Size(1067, 587);
            this.pnlDelete.TabIndex = 8;
            // 
            // gbxDelete
            // 
            this.gbxDelete.Controls.Add(this.btnDeleteCancel);
            this.gbxDelete.Controls.Add(this.txtDeleteTransporterName);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption09);
            this.gbxDelete.Controls.Add(this.txtDeleteCustomerCode);
            this.gbxDelete.Controls.Add(this.txtDeleteCustomerName);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption08);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption07);
            this.gbxDelete.Controls.Add(this.txtDeleteIsActive);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption06);
            this.gbxDelete.Controls.Add(this.btnDeleteConfirm);
            this.gbxDelete.Controls.Add(this.txtDeleteVehicleNo);
            this.gbxDelete.Controls.Add(this.txtDeleteTransporterCode);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption02);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption01);
            this.gbxDelete.Location = new System.Drawing.Point(33, 33);
            this.gbxDelete.Margin = new System.Windows.Forms.Padding(2);
            this.gbxDelete.Name = "gbxDelete";
            this.gbxDelete.Padding = new System.Windows.Forms.Padding(2);
            this.gbxDelete.Size = new System.Drawing.Size(1000, 212);
            this.gbxDelete.TabIndex = 472;
            this.gbxDelete.TabStop = false;
            // 
            // btnDeleteCancel
            // 
            this.btnDeleteCancel.BackColor = System.Drawing.Color.Blue;
            this.btnDeleteCancel.ForeColor = System.Drawing.Color.White;
            this.btnDeleteCancel.Location = new System.Drawing.Point(259, 164);
            this.btnDeleteCancel.Margin = new System.Windows.Forms.Padding(2);
            this.btnDeleteCancel.Name = "btnDeleteCancel";
            this.btnDeleteCancel.Size = new System.Drawing.Size(76, 33);
            this.btnDeleteCancel.TabIndex = 25;
            this.btnDeleteCancel.Text = "Cancel";
            this.btnDeleteCancel.UseVisualStyleBackColor = false;
            this.btnDeleteCancel.Click += new System.EventHandler(this.btnDeleteCancel_Click);
            // 
            // txtDeleteTransporterName
            // 
            this.txtDeleteTransporterName.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteTransporterName.Location = new System.Drawing.Point(540, 65);
            this.txtDeleteTransporterName.Margin = new System.Windows.Forms.Padding(2);
            this.txtDeleteTransporterName.Name = "txtDeleteTransporterName";
            this.txtDeleteTransporterName.ReadOnly = true;
            this.txtDeleteTransporterName.Size = new System.Drawing.Size(335, 22);
            this.txtDeleteTransporterName.TabIndex = 23;
            this.txtDeleteTransporterName.TabStop = false;
            // 
            // lblDeleteCaption09
            // 
            this.lblDeleteCaption09.AutoSize = true;
            this.lblDeleteCaption09.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption09.Location = new System.Drawing.Point(395, 67);
            this.lblDeleteCaption09.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption09.Name = "lblDeleteCaption09";
            this.lblDeleteCaption09.Size = new System.Drawing.Size(123, 16);
            this.lblDeleteCaption09.TabIndex = 24;
            this.lblDeleteCaption09.Text = "Transporter Name :";
            // 
            // txtDeleteCustomerCode
            // 
            this.txtDeleteCustomerCode.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteCustomerCode.Location = new System.Drawing.Point(159, 31);
            this.txtDeleteCustomerCode.Margin = new System.Windows.Forms.Padding(2);
            this.txtDeleteCustomerCode.Name = "txtDeleteCustomerCode";
            this.txtDeleteCustomerCode.ReadOnly = true;
            this.txtDeleteCustomerCode.Size = new System.Drawing.Size(135, 22);
            this.txtDeleteCustomerCode.TabIndex = 22;
            this.txtDeleteCustomerCode.TabStop = false;
            // 
            // txtDeleteCustomerName
            // 
            this.txtDeleteCustomerName.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteCustomerName.Location = new System.Drawing.Point(540, 31);
            this.txtDeleteCustomerName.Margin = new System.Windows.Forms.Padding(2);
            this.txtDeleteCustomerName.Name = "txtDeleteCustomerName";
            this.txtDeleteCustomerName.ReadOnly = true;
            this.txtDeleteCustomerName.Size = new System.Drawing.Size(335, 22);
            this.txtDeleteCustomerName.TabIndex = 19;
            this.txtDeleteCustomerName.TabStop = false;
            // 
            // lblDeleteCaption08
            // 
            this.lblDeleteCaption08.AutoSize = true;
            this.lblDeleteCaption08.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption08.Location = new System.Drawing.Point(395, 33);
            this.lblDeleteCaption08.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption08.Name = "lblDeleteCaption08";
            this.lblDeleteCaption08.Size = new System.Drawing.Size(110, 16);
            this.lblDeleteCaption08.TabIndex = 21;
            this.lblDeleteCaption08.Text = "Customer Name :";
            // 
            // lblDeleteCaption07
            // 
            this.lblDeleteCaption07.AutoSize = true;
            this.lblDeleteCaption07.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption07.Location = new System.Drawing.Point(13, 33);
            this.lblDeleteCaption07.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption07.Name = "lblDeleteCaption07";
            this.lblDeleteCaption07.Size = new System.Drawing.Size(106, 16);
            this.lblDeleteCaption07.TabIndex = 20;
            this.lblDeleteCaption07.Text = "Customer Code :";
            // 
            // txtDeleteIsActive
            // 
            this.txtDeleteIsActive.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteIsActive.Location = new System.Drawing.Point(159, 131);
            this.txtDeleteIsActive.Margin = new System.Windows.Forms.Padding(2);
            this.txtDeleteIsActive.Name = "txtDeleteIsActive";
            this.txtDeleteIsActive.ReadOnly = true;
            this.txtDeleteIsActive.Size = new System.Drawing.Size(135, 22);
            this.txtDeleteIsActive.TabIndex = 16;
            this.txtDeleteIsActive.TabStop = false;
            // 
            // lblDeleteCaption06
            // 
            this.lblDeleteCaption06.AutoSize = true;
            this.lblDeleteCaption06.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption06.Location = new System.Drawing.Point(13, 134);
            this.lblDeleteCaption06.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption06.Name = "lblDeleteCaption06";
            this.lblDeleteCaption06.Size = new System.Drawing.Size(50, 16);
            this.lblDeleteCaption06.TabIndex = 15;
            this.lblDeleteCaption06.Text = "Active :";
            // 
            // btnDeleteConfirm
            // 
            this.btnDeleteConfirm.BackColor = System.Drawing.Color.Red;
            this.btnDeleteConfirm.ForeColor = System.Drawing.Color.White;
            this.btnDeleteConfirm.Location = new System.Drawing.Point(159, 164);
            this.btnDeleteConfirm.Margin = new System.Windows.Forms.Padding(2);
            this.btnDeleteConfirm.Name = "btnDeleteConfirm";
            this.btnDeleteConfirm.Size = new System.Drawing.Size(76, 33);
            this.btnDeleteConfirm.TabIndex = 11;
            this.btnDeleteConfirm.Text = "Proceed";
            this.btnDeleteConfirm.UseVisualStyleBackColor = false;
            this.btnDeleteConfirm.Click += new System.EventHandler(this.btnDeleteProceed_Click);
            // 
            // txtDeleteVehicleNo
            // 
            this.txtDeleteVehicleNo.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteVehicleNo.Location = new System.Drawing.Point(159, 98);
            this.txtDeleteVehicleNo.Margin = new System.Windows.Forms.Padding(2);
            this.txtDeleteVehicleNo.Name = "txtDeleteVehicleNo";
            this.txtDeleteVehicleNo.ReadOnly = true;
            this.txtDeleteVehicleNo.Size = new System.Drawing.Size(135, 22);
            this.txtDeleteVehicleNo.TabIndex = 6;
            this.txtDeleteVehicleNo.TabStop = false;
            // 
            // txtDeleteTransporterCode
            // 
            this.txtDeleteTransporterCode.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteTransporterCode.Location = new System.Drawing.Point(159, 65);
            this.txtDeleteTransporterCode.Margin = new System.Windows.Forms.Padding(2);
            this.txtDeleteTransporterCode.Name = "txtDeleteTransporterCode";
            this.txtDeleteTransporterCode.ReadOnly = true;
            this.txtDeleteTransporterCode.Size = new System.Drawing.Size(135, 22);
            this.txtDeleteTransporterCode.TabIndex = 5;
            this.txtDeleteTransporterCode.TabStop = false;
            // 
            // lblDeleteCaption02
            // 
            this.lblDeleteCaption02.AutoSize = true;
            this.lblDeleteCaption02.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption02.Location = new System.Drawing.Point(13, 100);
            this.lblDeleteCaption02.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption02.Name = "lblDeleteCaption02";
            this.lblDeleteCaption02.Size = new System.Drawing.Size(79, 16);
            this.lblDeleteCaption02.TabIndex = 1;
            this.lblDeleteCaption02.Text = "Vehicle No :";
            // 
            // lblDeleteCaption01
            // 
            this.lblDeleteCaption01.AutoSize = true;
            this.lblDeleteCaption01.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption01.Location = new System.Drawing.Point(13, 67);
            this.lblDeleteCaption01.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption01.Name = "lblDeleteCaption01";
            this.lblDeleteCaption01.Size = new System.Drawing.Size(119, 16);
            this.lblDeleteCaption01.TabIndex = 0;
            this.lblDeleteCaption01.Text = "Transporter Code :";
            // 
            // pnlEdit
            // 
            this.pnlEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(24)))), ((int)(((byte)(24)))));
            this.pnlEdit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEdit.Controls.Add(this.gbxEdit);
            this.pnlEdit.Location = new System.Drawing.Point(106, 48);
            this.pnlEdit.Margin = new System.Windows.Forms.Padding(2);
            this.pnlEdit.Name = "pnlEdit";
            this.pnlEdit.Size = new System.Drawing.Size(1067, 587);
            this.pnlEdit.TabIndex = 9;
            // 
            // gbxEdit
            // 
            this.gbxEdit.Controls.Add(this.btnEditCancel);
            this.gbxEdit.Controls.Add(this.txtEditTransporterName);
            this.gbxEdit.Controls.Add(this.lblEditCaption9);
            this.gbxEdit.Controls.Add(this.txtEditCustomerCode);
            this.gbxEdit.Controls.Add(this.txtEditCustomerName);
            this.gbxEdit.Controls.Add(this.lblEditCaption8);
            this.gbxEdit.Controls.Add(this.lblEditCaption7);
            this.gbxEdit.Controls.Add(this.btnEditSave);
            this.gbxEdit.Controls.Add(this.chkEditIsActive);
            this.gbxEdit.Controls.Add(this.lblEditCaption6);
            this.gbxEdit.Controls.Add(this.txtEditVehicleNo);
            this.gbxEdit.Controls.Add(this.txtEditTransporterCode);
            this.gbxEdit.Controls.Add(this.lblEditCaption2);
            this.gbxEdit.Controls.Add(this.lblEditCaption1);
            this.gbxEdit.Location = new System.Drawing.Point(33, 33);
            this.gbxEdit.Margin = new System.Windows.Forms.Padding(2);
            this.gbxEdit.Name = "gbxEdit";
            this.gbxEdit.Padding = new System.Windows.Forms.Padding(2);
            this.gbxEdit.Size = new System.Drawing.Size(1000, 212);
            this.gbxEdit.TabIndex = 3;
            this.gbxEdit.TabStop = false;
            // 
            // btnEditCancel
            // 
            this.btnEditCancel.BackColor = System.Drawing.Color.Blue;
            this.btnEditCancel.ForeColor = System.Drawing.Color.White;
            this.btnEditCancel.Location = new System.Drawing.Point(259, 164);
            this.btnEditCancel.Margin = new System.Windows.Forms.Padding(2);
            this.btnEditCancel.Name = "btnEditCancel";
            this.btnEditCancel.Size = new System.Drawing.Size(76, 33);
            this.btnEditCancel.TabIndex = 23;
            this.btnEditCancel.Text = "Cancel";
            this.btnEditCancel.UseVisualStyleBackColor = false;
            this.btnEditCancel.Click += new System.EventHandler(this.btnEditCancel_Click);
            // 
            // txtEditTransporterName
            // 
            this.txtEditTransporterName.BackColor = System.Drawing.SystemColors.Info;
            this.txtEditTransporterName.Location = new System.Drawing.Point(540, 65);
            this.txtEditTransporterName.Margin = new System.Windows.Forms.Padding(2);
            this.txtEditTransporterName.Name = "txtEditTransporterName";
            this.txtEditTransporterName.ReadOnly = true;
            this.txtEditTransporterName.Size = new System.Drawing.Size(335, 22);
            this.txtEditTransporterName.TabIndex = 21;
            this.txtEditTransporterName.TabStop = false;
            // 
            // lblEditCaption9
            // 
            this.lblEditCaption9.AutoSize = true;
            this.lblEditCaption9.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption9.Location = new System.Drawing.Point(395, 67);
            this.lblEditCaption9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption9.Name = "lblEditCaption9";
            this.lblEditCaption9.Size = new System.Drawing.Size(123, 16);
            this.lblEditCaption9.TabIndex = 22;
            this.lblEditCaption9.Text = "Transporter Name :";
            // 
            // txtEditCustomerCode
            // 
            this.txtEditCustomerCode.BackColor = System.Drawing.SystemColors.Info;
            this.txtEditCustomerCode.Location = new System.Drawing.Point(159, 31);
            this.txtEditCustomerCode.Margin = new System.Windows.Forms.Padding(2);
            this.txtEditCustomerCode.Name = "txtEditCustomerCode";
            this.txtEditCustomerCode.ReadOnly = true;
            this.txtEditCustomerCode.Size = new System.Drawing.Size(135, 22);
            this.txtEditCustomerCode.TabIndex = 18;
            this.txtEditCustomerCode.TabStop = false;
            // 
            // txtEditCustomerName
            // 
            this.txtEditCustomerName.BackColor = System.Drawing.SystemColors.Info;
            this.txtEditCustomerName.Location = new System.Drawing.Point(540, 31);
            this.txtEditCustomerName.Margin = new System.Windows.Forms.Padding(2);
            this.txtEditCustomerName.Name = "txtEditCustomerName";
            this.txtEditCustomerName.ReadOnly = true;
            this.txtEditCustomerName.Size = new System.Drawing.Size(335, 22);
            this.txtEditCustomerName.TabIndex = 15;
            this.txtEditCustomerName.TabStop = false;
            // 
            // lblEditCaption8
            // 
            this.lblEditCaption8.AutoSize = true;
            this.lblEditCaption8.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption8.Location = new System.Drawing.Point(395, 33);
            this.lblEditCaption8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption8.Name = "lblEditCaption8";
            this.lblEditCaption8.Size = new System.Drawing.Size(110, 16);
            this.lblEditCaption8.TabIndex = 17;
            this.lblEditCaption8.Text = "Customer Name :";
            // 
            // lblEditCaption7
            // 
            this.lblEditCaption7.AutoSize = true;
            this.lblEditCaption7.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption7.Location = new System.Drawing.Point(13, 33);
            this.lblEditCaption7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption7.Name = "lblEditCaption7";
            this.lblEditCaption7.Size = new System.Drawing.Size(106, 16);
            this.lblEditCaption7.TabIndex = 16;
            this.lblEditCaption7.Text = "Customer Code :";
            // 
            // btnEditSave
            // 
            this.btnEditSave.BackColor = System.Drawing.Color.Blue;
            this.btnEditSave.ForeColor = System.Drawing.Color.White;
            this.btnEditSave.Location = new System.Drawing.Point(159, 164);
            this.btnEditSave.Margin = new System.Windows.Forms.Padding(2);
            this.btnEditSave.Name = "btnEditSave";
            this.btnEditSave.Size = new System.Drawing.Size(76, 33);
            this.btnEditSave.TabIndex = 11;
            this.btnEditSave.Text = "Save";
            this.btnEditSave.UseVisualStyleBackColor = false;
            this.btnEditSave.Click += new System.EventHandler(this.btnEditSave_Click);
            // 
            // chkEditIsActive
            // 
            this.chkEditIsActive.AutoSize = true;
            this.chkEditIsActive.Location = new System.Drawing.Point(159, 135);
            this.chkEditIsActive.Margin = new System.Windows.Forms.Padding(2);
            this.chkEditIsActive.Name = "chkEditIsActive";
            this.chkEditIsActive.Size = new System.Drawing.Size(15, 14);
            this.chkEditIsActive.TabIndex = 10;
            this.chkEditIsActive.UseVisualStyleBackColor = true;
            // 
            // lblEditCaption6
            // 
            this.lblEditCaption6.AutoSize = true;
            this.lblEditCaption6.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption6.Location = new System.Drawing.Point(13, 134);
            this.lblEditCaption6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption6.Name = "lblEditCaption6";
            this.lblEditCaption6.Size = new System.Drawing.Size(50, 16);
            this.lblEditCaption6.TabIndex = 8;
            this.lblEditCaption6.Text = "Active :";
            // 
            // txtEditVehicleNo
            // 
            this.txtEditVehicleNo.BackColor = System.Drawing.SystemColors.Info;
            this.txtEditVehicleNo.Location = new System.Drawing.Point(159, 98);
            this.txtEditVehicleNo.Margin = new System.Windows.Forms.Padding(2);
            this.txtEditVehicleNo.Name = "txtEditVehicleNo";
            this.txtEditVehicleNo.ReadOnly = true;
            this.txtEditVehicleNo.Size = new System.Drawing.Size(135, 22);
            this.txtEditVehicleNo.TabIndex = 6;
            this.txtEditVehicleNo.TabStop = false;
            this.txtEditVehicleNo.TextChanged += new System.EventHandler(this.txtEditVehicleNo_TextChanged);
            // 
            // txtEditTransporterCode
            // 
            this.txtEditTransporterCode.BackColor = System.Drawing.SystemColors.Info;
            this.txtEditTransporterCode.Location = new System.Drawing.Point(159, 65);
            this.txtEditTransporterCode.Margin = new System.Windows.Forms.Padding(2);
            this.txtEditTransporterCode.Name = "txtEditTransporterCode";
            this.txtEditTransporterCode.ReadOnly = true;
            this.txtEditTransporterCode.Size = new System.Drawing.Size(135, 22);
            this.txtEditTransporterCode.TabIndex = 5;
            this.txtEditTransporterCode.TabStop = false;
            // 
            // lblEditCaption2
            // 
            this.lblEditCaption2.AutoSize = true;
            this.lblEditCaption2.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption2.Location = new System.Drawing.Point(13, 100);
            this.lblEditCaption2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption2.Name = "lblEditCaption2";
            this.lblEditCaption2.Size = new System.Drawing.Size(79, 16);
            this.lblEditCaption2.TabIndex = 1;
            this.lblEditCaption2.Text = "Vehicle No :";
            // 
            // lblEditCaption1
            // 
            this.lblEditCaption1.AutoSize = true;
            this.lblEditCaption1.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption1.Location = new System.Drawing.Point(13, 67);
            this.lblEditCaption1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption1.Name = "lblEditCaption1";
            this.lblEditCaption1.Size = new System.Drawing.Size(119, 16);
            this.lblEditCaption1.TabIndex = 0;
            this.lblEditCaption1.Text = "Transporter Code :";
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Red;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(1186, 208);
            this.btnClose.Margin = new System.Windows.Forms.Padding(2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(76, 33);
            this.btnClose.TabIndex = 10;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // frmCustomerTransporterVehicle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(24)))), ((int)(((byte)(24)))));
            this.ClientSize = new System.Drawing.Size(1284, 691);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblFunction);
            this.Controls.Add(this.btnModeList);
            this.Controls.Add(this.btnModeDelete);
            this.Controls.Add(this.btnModeEdit);
            this.Controls.Add(this.btnModeAdd);
            this.Controls.Add(this.pnlList);
            this.Controls.Add(this.pnlAdd);
            this.Controls.Add(this.pnlEdit);
            this.Controls.Add(this.pnlDelete);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MinimumSize = new System.Drawing.Size(857, 492);
            this.Name = "frmCustomerTransporterVehicle";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Transporter Vehicle";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmCustomerTransporterVehicle_Load);
            this.pnlList.ResumeLayout(false);
            this.pnlList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgView)).EndInit();
            this.pnlAdd.ResumeLayout(false);
            this.gbxAdd.ResumeLayout(false);
            this.gbxAdd.PerformLayout();
            this.pnlDelete.ResumeLayout(false);
            this.gbxDelete.ResumeLayout(false);
            this.gbxDelete.PerformLayout();
            this.pnlEdit.ResumeLayout(false);
            this.gbxEdit.ResumeLayout(false);
            this.gbxEdit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnModeAdd;
        private System.Windows.Forms.Button btnModeEdit;
        private System.Windows.Forms.Button btnModeDelete;
        private System.Windows.Forms.Button btnModeList;
        private System.Windows.Forms.Panel pnlList;
        private System.Windows.Forms.Panel pnlAdd;
        private System.Windows.Forms.Label lblFunction;
        private System.Windows.Forms.Panel pnlDelete;
        private System.Windows.Forms.Panel pnlEdit;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.GroupBox gbxAdd;
        private System.Windows.Forms.Label lblAddCaption03;
        private System.Windows.Forms.Label lblAddCaption01;
        private System.Windows.Forms.Label lblAddCaption05;
        private System.Windows.Forms.TextBox txtAddVehicleNo;
        private System.Windows.Forms.CheckBox chkAddIsActive;
        private System.Windows.Forms.Button btnAddSave;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.DataGridView dgView;
        private System.Windows.Forms.GroupBox gbxEdit;
        private System.Windows.Forms.Button btnEditSave;
        private System.Windows.Forms.CheckBox chkEditIsActive;
        private System.Windows.Forms.Label lblEditCaption6;
        private System.Windows.Forms.TextBox txtEditVehicleNo;
        private System.Windows.Forms.TextBox txtEditTransporterCode;
        private System.Windows.Forms.Label lblEditCaption2;
        private System.Windows.Forms.Label lblEditCaption1;
        private System.Windows.Forms.GroupBox gbxDelete;
        private System.Windows.Forms.Button btnDeleteConfirm;
        private System.Windows.Forms.TextBox txtDeleteVehicleNo;
        private System.Windows.Forms.TextBox txtDeleteTransporterCode;
        private System.Windows.Forms.Label lblDeleteCaption02;
        private System.Windows.Forms.Label lblDeleteCaption01;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.Label lblListCaption01;
        private System.Windows.Forms.TextBox txtDeleteIsActive;
        private System.Windows.Forms.Label lblDeleteCaption06;
        private System.Windows.Forms.Label lblRowCount;
        private System.Windows.Forms.Label lblAddCaption07;
        private System.Windows.Forms.TextBox txtAddCustomerName;
        private System.Windows.Forms.Label lblAddCaption08;
        private System.Windows.Forms.TextBox txtEditCustomerCode;
        private System.Windows.Forms.TextBox txtEditCustomerName;
        private System.Windows.Forms.Label lblEditCaption8;
        private System.Windows.Forms.Label lblEditCaption7;
        private System.Windows.Forms.TextBox txtDeleteCustomerCode;
        private System.Windows.Forms.TextBox txtDeleteCustomerName;
        private System.Windows.Forms.Label lblDeleteCaption08;
        private System.Windows.Forms.Label lblDeleteCaption07;
        internal MTGCComboBox cbxAddCustomerCode;
        internal MTGCComboBox cbxAddTransporterCode;
        private System.Windows.Forms.TextBox txtAddTransporterName;
        private System.Windows.Forms.Label lblAddCaption09;
        private System.Windows.Forms.TextBox txtEditTransporterName;
        private System.Windows.Forms.Label lblEditCaption9;
        private System.Windows.Forms.TextBox txtDeleteTransporterName;
        private System.Windows.Forms.Label lblDeleteCaption09;
        private System.Windows.Forms.Button btnAddCancel;
        private System.Windows.Forms.Button btnEditCancel;
        private System.Windows.Forms.Button btnDeleteCancel;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustomerCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCustomerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTransporterCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTransporterName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colVehicleNo;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colIsActive;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCreatedOn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCreatedBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUpdatedOn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUpdatedBy;
    }
}