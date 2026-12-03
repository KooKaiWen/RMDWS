namespace RMDWSDesktop
{
    partial class frmSupplierList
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
            this.colSupplierCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSupplierName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colContactPerson = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colContactNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIsActive = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colCreatedOn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCreatedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUpdatedOn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUpdatedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlAdd = new System.Windows.Forms.Panel();
            this.gbxAdd = new System.Windows.Forms.GroupBox();
            this.btnAddCancel = new System.Windows.Forms.Button();
            this.txtAddAddress = new System.Windows.Forms.TextBox();
            this.lblAddCaption06 = new System.Windows.Forms.Label();
            this.btnAddSave = new System.Windows.Forms.Button();
            this.chkAddIsActive = new System.Windows.Forms.CheckBox();
            this.lblAddCaption05 = new System.Windows.Forms.Label();
            this.txtAddContactNo = new System.Windows.Forms.TextBox();
            this.txtAddContactPerson = new System.Windows.Forms.TextBox();
            this.txtAddSupplierName = new System.Windows.Forms.TextBox();
            this.txtAddSupplierCode = new System.Windows.Forms.TextBox();
            this.lblAddCaption04 = new System.Windows.Forms.Label();
            this.lblAddCaption03 = new System.Windows.Forms.Label();
            this.lblAddCaption02 = new System.Windows.Forms.Label();
            this.lblAddCaption01 = new System.Windows.Forms.Label();
            this.lblFunction = new System.Windows.Forms.Label();
            this.pnlDelete = new System.Windows.Forms.Panel();
            this.gbxDelete = new System.Windows.Forms.GroupBox();
            this.btnDeleteCancel = new System.Windows.Forms.Button();
            this.lblDeleteCaption05 = new System.Windows.Forms.Label();
            this.txtDeleteAddress = new System.Windows.Forms.TextBox();
            this.txtDeleteIsActive = new System.Windows.Forms.TextBox();
            this.lblDeleteCaption06 = new System.Windows.Forms.Label();
            this.txtDeleteContactNo = new System.Windows.Forms.TextBox();
            this.lblDeleteCaption03 = new System.Windows.Forms.Label();
            this.btnDeleteConfirm = new System.Windows.Forms.Button();
            this.lblDeleteCaption04 = new System.Windows.Forms.Label();
            this.txtDeleteSupplierName = new System.Windows.Forms.TextBox();
            this.txtDeleteSupplierCode = new System.Windows.Forms.TextBox();
            this.lblDeleteCaption02 = new System.Windows.Forms.Label();
            this.lblDeleteCaption01 = new System.Windows.Forms.Label();
            this.txtDeleteContactPerson = new System.Windows.Forms.TextBox();
            this.pnlEdit = new System.Windows.Forms.Panel();
            this.gbxEdit = new System.Windows.Forms.GroupBox();
            this.btnEditCancel = new System.Windows.Forms.Button();
            this.lblEditCaption5 = new System.Windows.Forms.Label();
            this.btnEditSave = new System.Windows.Forms.Button();
            this.chkEditIsActive = new System.Windows.Forms.CheckBox();
            this.lblEditCaption6 = new System.Windows.Forms.Label();
            this.txtEditContactNo = new System.Windows.Forms.TextBox();
            this.txtEditContactPerson = new System.Windows.Forms.TextBox();
            this.txtEditSupplierName = new System.Windows.Forms.TextBox();
            this.txtEditSupplierCode = new System.Windows.Forms.TextBox();
            this.lblEditCaption4 = new System.Windows.Forms.Label();
            this.lblEditCaption3 = new System.Windows.Forms.Label();
            this.lblEditCaption2 = new System.Windows.Forms.Label();
            this.lblEditCaption1 = new System.Windows.Forms.Label();
            this.txtEditAddress = new System.Windows.Forms.TextBox();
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
            this.btnModeAdd.Location = new System.Drawing.Point(1482, 110);
            this.btnModeAdd.Margin = new System.Windows.Forms.Padding(2);
            this.btnModeAdd.Name = "btnModeAdd";
            this.btnModeAdd.Size = new System.Drawing.Size(95, 41);
            this.btnModeAdd.TabIndex = 1;
            this.btnModeAdd.Text = "Add";
            this.btnModeAdd.UseVisualStyleBackColor = false;
            this.btnModeAdd.Click += new System.EventHandler(this.btnModeAdd_Click);
            // 
            // btnModeEdit
            // 
            this.btnModeEdit.BackColor = System.Drawing.Color.Blue;
            this.btnModeEdit.ForeColor = System.Drawing.Color.White;
            this.btnModeEdit.Location = new System.Drawing.Point(1482, 160);
            this.btnModeEdit.Margin = new System.Windows.Forms.Padding(2);
            this.btnModeEdit.Name = "btnModeEdit";
            this.btnModeEdit.Size = new System.Drawing.Size(95, 41);
            this.btnModeEdit.TabIndex = 2;
            this.btnModeEdit.Text = "Edit";
            this.btnModeEdit.UseVisualStyleBackColor = false;
            this.btnModeEdit.Click += new System.EventHandler(this.btnModeEdit_Click);
            // 
            // btnModeDelete
            // 
            this.btnModeDelete.BackColor = System.Drawing.Color.Blue;
            this.btnModeDelete.ForeColor = System.Drawing.Color.White;
            this.btnModeDelete.Location = new System.Drawing.Point(1482, 210);
            this.btnModeDelete.Margin = new System.Windows.Forms.Padding(2);
            this.btnModeDelete.Name = "btnModeDelete";
            this.btnModeDelete.Size = new System.Drawing.Size(95, 41);
            this.btnModeDelete.TabIndex = 3;
            this.btnModeDelete.Text = "Delete";
            this.btnModeDelete.UseVisualStyleBackColor = false;
            this.btnModeDelete.Click += new System.EventHandler(this.btnModeDelete_Click);
            // 
            // btnModeList
            // 
            this.btnModeList.BackColor = System.Drawing.Color.Blue;
            this.btnModeList.ForeColor = System.Drawing.Color.White;
            this.btnModeList.Location = new System.Drawing.Point(1482, 60);
            this.btnModeList.Margin = new System.Windows.Forms.Padding(2);
            this.btnModeList.Name = "btnModeList";
            this.btnModeList.Size = new System.Drawing.Size(95, 41);
            this.btnModeList.TabIndex = 0;
            this.btnModeList.Text = "List";
            this.btnModeList.UseVisualStyleBackColor = false;
            this.btnModeList.Click += new System.EventHandler(this.btnModeList_Click);
            // 
            // pnlList
            // 
            this.pnlList.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pnlList.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlList.Controls.Add(this.lblRowCount);
            this.pnlList.Controls.Add(this.lblListCaption01);
            this.pnlList.Controls.Add(this.txtKeyword);
            this.pnlList.Controls.Add(this.dgView);
            this.pnlList.Location = new System.Drawing.Point(132, 60);
            this.pnlList.Margin = new System.Windows.Forms.Padding(2);
            this.pnlList.Name = "pnlList";
            this.pnlList.Size = new System.Drawing.Size(1333, 733);
            this.pnlList.TabIndex = 5;
            // 
            // lblRowCount
            // 
            this.lblRowCount.AutoSize = true;
            this.lblRowCount.ForeColor = System.Drawing.Color.White;
            this.lblRowCount.Location = new System.Drawing.Point(1196, 34);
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
            this.lblListCaption01.Location = new System.Drawing.Point(41, 34);
            this.lblListCaption01.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblListCaption01.Name = "lblListCaption01";
            this.lblListCaption01.Size = new System.Drawing.Size(83, 20);
            this.lblListCaption01.TabIndex = 2;
            this.lblListCaption01.Text = "Keyword :";
            // 
            // txtKeyword
            // 
            this.txtKeyword.Location = new System.Drawing.Point(136, 31);
            this.txtKeyword.Margin = new System.Windows.Forms.Padding(2);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Size = new System.Drawing.Size(250, 26);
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
            this.colSupplierCode,
            this.colSupplierName,
            this.colContactPerson,
            this.colContactNo,
            this.colAddress,
            this.colIsActive,
            this.colCreatedOn,
            this.colCreatedBy,
            this.colUpdatedOn,
            this.colUpdatedBy});
            this.dgView.Location = new System.Drawing.Point(41, 84);
            this.dgView.Margin = new System.Windows.Forms.Padding(2);
            this.dgView.MultiSelect = false;
            this.dgView.Name = "dgView";
            this.dgView.RowHeadersWidth = 62;
            this.dgView.RowTemplate.Height = 28;
            this.dgView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgView.Size = new System.Drawing.Size(1266, 609);
            this.dgView.TabIndex = 0;
            this.dgView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgView_CellContentClick);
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
            this.colSupplierName.HeaderText = "Name";
            this.colSupplierName.MinimumWidth = 8;
            this.colSupplierName.Name = "colSupplierName";
            this.colSupplierName.ReadOnly = true;
            this.colSupplierName.Width = 82;
            // 
            // colContactPerson
            // 
            this.colContactPerson.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colContactPerson.DataPropertyName = "ContactPerson";
            this.colContactPerson.HeaderText = "Contact Person";
            this.colContactPerson.MinimumWidth = 8;
            this.colContactPerson.Name = "colContactPerson";
            this.colContactPerson.ReadOnly = true;
            this.colContactPerson.Width = 154;
            // 
            // colContactNo
            // 
            this.colContactNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colContactNo.DataPropertyName = "ContactNo";
            this.colContactNo.HeaderText = "Contact No";
            this.colContactNo.MinimumWidth = 8;
            this.colContactNo.Name = "colContactNo";
            this.colContactNo.ReadOnly = true;
            this.colContactNo.Width = 122;
            // 
            // colAddress
            // 
            this.colAddress.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colAddress.DataPropertyName = "Address";
            this.colAddress.HeaderText = "Address";
            this.colAddress.MinimumWidth = 8;
            this.colAddress.Name = "colAddress";
            this.colAddress.ReadOnly = true;
            // 
            // colIsActive
            // 
            this.colIsActive.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colIsActive.DataPropertyName = "IsActive";
            this.colIsActive.HeaderText = "Is Active";
            this.colIsActive.MinimumWidth = 8;
            this.colIsActive.Name = "colIsActive";
            this.colIsActive.ReadOnly = true;
            this.colIsActive.Width = 79;
            // 
            // colCreatedOn
            // 
            this.colCreatedOn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colCreatedOn.DataPropertyName = "CreatedOn";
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
            // pnlAdd
            // 
            this.pnlAdd.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pnlAdd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAdd.Controls.Add(this.gbxAdd);
            this.pnlAdd.Location = new System.Drawing.Point(132, 60);
            this.pnlAdd.Margin = new System.Windows.Forms.Padding(2);
            this.pnlAdd.Name = "pnlAdd";
            this.pnlAdd.Size = new System.Drawing.Size(1333, 733);
            this.pnlAdd.TabIndex = 6;
            // 
            // gbxAdd
            // 
            this.gbxAdd.Controls.Add(this.btnAddCancel);
            this.gbxAdd.Controls.Add(this.txtAddAddress);
            this.gbxAdd.Controls.Add(this.lblAddCaption06);
            this.gbxAdd.Controls.Add(this.btnAddSave);
            this.gbxAdd.Controls.Add(this.chkAddIsActive);
            this.gbxAdd.Controls.Add(this.lblAddCaption05);
            this.gbxAdd.Controls.Add(this.txtAddContactNo);
            this.gbxAdd.Controls.Add(this.txtAddContactPerson);
            this.gbxAdd.Controls.Add(this.txtAddSupplierName);
            this.gbxAdd.Controls.Add(this.txtAddSupplierCode);
            this.gbxAdd.Controls.Add(this.lblAddCaption04);
            this.gbxAdd.Controls.Add(this.lblAddCaption03);
            this.gbxAdd.Controls.Add(this.lblAddCaption02);
            this.gbxAdd.Controls.Add(this.lblAddCaption01);
            this.gbxAdd.Location = new System.Drawing.Point(41, 41);
            this.gbxAdd.Margin = new System.Windows.Forms.Padding(2);
            this.gbxAdd.Name = "gbxAdd";
            this.gbxAdd.Padding = new System.Windows.Forms.Padding(2);
            this.gbxAdd.Size = new System.Drawing.Size(1250, 415);
            this.gbxAdd.TabIndex = 1;
            this.gbxAdd.TabStop = false;
            // 
            // btnAddCancel
            // 
            this.btnAddCancel.BackColor = System.Drawing.Color.Blue;
            this.btnAddCancel.ForeColor = System.Drawing.Color.White;
            this.btnAddCancel.Location = new System.Drawing.Point(324, 351);
            this.btnAddCancel.Margin = new System.Windows.Forms.Padding(2);
            this.btnAddCancel.Name = "btnAddCancel";
            this.btnAddCancel.Size = new System.Drawing.Size(95, 41);
            this.btnAddCancel.TabIndex = 22;
            this.btnAddCancel.Text = "Cancel";
            this.btnAddCancel.UseVisualStyleBackColor = false;
            this.btnAddCancel.Click += new System.EventHandler(this.btnAddCancel_Click);
            // 
            // txtAddAddress
            // 
            this.txtAddAddress.Location = new System.Drawing.Point(199, 206);
            this.txtAddAddress.Margin = new System.Windows.Forms.Padding(2);
            this.txtAddAddress.Multiline = true;
            this.txtAddAddress.Name = "txtAddAddress";
            this.txtAddAddress.Size = new System.Drawing.Size(418, 84);
            this.txtAddAddress.TabIndex = 9;
            // 
            // lblAddCaption06
            // 
            this.lblAddCaption06.AutoSize = true;
            this.lblAddCaption06.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption06.Location = new System.Drawing.Point(16, 209);
            this.lblAddCaption06.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption06.Name = "lblAddCaption06";
            this.lblAddCaption06.Size = new System.Drawing.Size(81, 20);
            this.lblAddCaption06.TabIndex = 12;
            this.lblAddCaption06.Text = "Address :";
            // 
            // btnAddSave
            // 
            this.btnAddSave.BackColor = System.Drawing.Color.Blue;
            this.btnAddSave.ForeColor = System.Drawing.Color.White;
            this.btnAddSave.Location = new System.Drawing.Point(199, 351);
            this.btnAddSave.Margin = new System.Windows.Forms.Padding(2);
            this.btnAddSave.Name = "btnAddSave";
            this.btnAddSave.Size = new System.Drawing.Size(95, 41);
            this.btnAddSave.TabIndex = 11;
            this.btnAddSave.Text = "Save";
            this.btnAddSave.UseVisualStyleBackColor = false;
            this.btnAddSave.Click += new System.EventHandler(this.btnAddSave_Click);
            // 
            // chkAddIsActive
            // 
            this.chkAddIsActive.AutoSize = true;
            this.chkAddIsActive.Location = new System.Drawing.Point(199, 310);
            this.chkAddIsActive.Margin = new System.Windows.Forms.Padding(2);
            this.chkAddIsActive.Name = "chkAddIsActive";
            this.chkAddIsActive.Size = new System.Drawing.Size(18, 17);
            this.chkAddIsActive.TabIndex = 10;
            this.chkAddIsActive.UseVisualStyleBackColor = true;
            // 
            // lblAddCaption05
            // 
            this.lblAddCaption05.AutoSize = true;
            this.lblAddCaption05.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption05.Location = new System.Drawing.Point(16, 309);
            this.lblAddCaption05.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption05.Name = "lblAddCaption05";
            this.lblAddCaption05.Size = new System.Drawing.Size(65, 20);
            this.lblAddCaption05.TabIndex = 8;
            this.lblAddCaption05.Text = "Active :";
            // 
            // txtAddContactNo
            // 
            this.txtAddContactNo.Location = new System.Drawing.Point(199, 164);
            this.txtAddContactNo.Margin = new System.Windows.Forms.Padding(2);
            this.txtAddContactNo.Name = "txtAddContactNo";
            this.txtAddContactNo.Size = new System.Drawing.Size(168, 26);
            this.txtAddContactNo.TabIndex = 8;
            this.txtAddContactNo.TextChanged += new System.EventHandler(this.txtAddContactNo_TextChanged);
            // 
            // txtAddContactPerson
            // 
            this.txtAddContactPerson.Location = new System.Drawing.Point(199, 122);
            this.txtAddContactPerson.Margin = new System.Windows.Forms.Padding(2);
            this.txtAddContactPerson.Name = "txtAddContactPerson";
            this.txtAddContactPerson.Size = new System.Drawing.Size(418, 26);
            this.txtAddContactPerson.TabIndex = 7;
            this.txtAddContactPerson.TextChanged += new System.EventHandler(this.txtAddContactPerson_TextChanged);
            // 
            // txtAddSupplierName
            // 
            this.txtAddSupplierName.Location = new System.Drawing.Point(199, 81);
            this.txtAddSupplierName.Margin = new System.Windows.Forms.Padding(2);
            this.txtAddSupplierName.Name = "txtAddSupplierName";
            this.txtAddSupplierName.Size = new System.Drawing.Size(418, 26);
            this.txtAddSupplierName.TabIndex = 6;
            this.txtAddSupplierName.TextChanged += new System.EventHandler(this.txtAddSupplierName_TextChanged);
            // 
            // txtAddSupplierCode
            // 
            this.txtAddSupplierCode.Location = new System.Drawing.Point(199, 39);
            this.txtAddSupplierCode.Margin = new System.Windows.Forms.Padding(2);
            this.txtAddSupplierCode.Name = "txtAddSupplierCode";
            this.txtAddSupplierCode.Size = new System.Drawing.Size(168, 26);
            this.txtAddSupplierCode.TabIndex = 5;
            this.txtAddSupplierCode.TextChanged += new System.EventHandler(this.txtAddSupplierCode_TextChanged);
            // 
            // lblAddCaption04
            // 
            this.lblAddCaption04.AutoSize = true;
            this.lblAddCaption04.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption04.Location = new System.Drawing.Point(16, 166);
            this.lblAddCaption04.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption04.Name = "lblAddCaption04";
            this.lblAddCaption04.Size = new System.Drawing.Size(103, 20);
            this.lblAddCaption04.TabIndex = 3;
            this.lblAddCaption04.Text = "Contact No :";
            // 
            // lblAddCaption03
            // 
            this.lblAddCaption03.AutoSize = true;
            this.lblAddCaption03.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption03.Location = new System.Drawing.Point(16, 125);
            this.lblAddCaption03.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption03.Name = "lblAddCaption03";
            this.lblAddCaption03.Size = new System.Drawing.Size(135, 20);
            this.lblAddCaption03.TabIndex = 2;
            this.lblAddCaption03.Text = "Contact Person :";
            // 
            // lblAddCaption02
            // 
            this.lblAddCaption02.AutoSize = true;
            this.lblAddCaption02.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption02.Location = new System.Drawing.Point(16, 84);
            this.lblAddCaption02.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption02.Name = "lblAddCaption02";
            this.lblAddCaption02.Size = new System.Drawing.Size(69, 20);
            this.lblAddCaption02.TabIndex = 1;
            this.lblAddCaption02.Text = "Name* :";
            // 
            // lblAddCaption01
            // 
            this.lblAddCaption01.AutoSize = true;
            this.lblAddCaption01.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption01.Location = new System.Drawing.Point(16, 41);
            this.lblAddCaption01.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption01.Name = "lblAddCaption01";
            this.lblAddCaption01.Size = new System.Drawing.Size(130, 20);
            this.lblAddCaption01.TabIndex = 0;
            this.lblAddCaption01.Text = "Supplier Code* :";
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
            this.lblFunction.Size = new System.Drawing.Size(84, 29);
            this.lblFunction.TabIndex = 7;
            this.lblFunction.Text = "LIST -";
            this.lblFunction.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlDelete
            // 
            this.pnlDelete.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pnlDelete.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDelete.Controls.Add(this.gbxDelete);
            this.pnlDelete.Location = new System.Drawing.Point(132, 60);
            this.pnlDelete.Margin = new System.Windows.Forms.Padding(2);
            this.pnlDelete.Name = "pnlDelete";
            this.pnlDelete.Size = new System.Drawing.Size(1333, 733);
            this.pnlDelete.TabIndex = 8;
            // 
            // gbxDelete
            // 
            this.gbxDelete.Controls.Add(this.btnDeleteCancel);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption05);
            this.gbxDelete.Controls.Add(this.txtDeleteAddress);
            this.gbxDelete.Controls.Add(this.txtDeleteIsActive);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption06);
            this.gbxDelete.Controls.Add(this.txtDeleteContactNo);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption03);
            this.gbxDelete.Controls.Add(this.btnDeleteConfirm);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption04);
            this.gbxDelete.Controls.Add(this.txtDeleteSupplierName);
            this.gbxDelete.Controls.Add(this.txtDeleteSupplierCode);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption02);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption01);
            this.gbxDelete.Controls.Add(this.txtDeleteContactPerson);
            this.gbxDelete.Location = new System.Drawing.Point(41, 41);
            this.gbxDelete.Margin = new System.Windows.Forms.Padding(2);
            this.gbxDelete.Name = "gbxDelete";
            this.gbxDelete.Padding = new System.Windows.Forms.Padding(2);
            this.gbxDelete.Size = new System.Drawing.Size(1250, 415);
            this.gbxDelete.TabIndex = 4;
            this.gbxDelete.TabStop = false;
            // 
            // btnDeleteCancel
            // 
            this.btnDeleteCancel.BackColor = System.Drawing.Color.Blue;
            this.btnDeleteCancel.ForeColor = System.Drawing.Color.White;
            this.btnDeleteCancel.Location = new System.Drawing.Point(324, 351);
            this.btnDeleteCancel.Margin = new System.Windows.Forms.Padding(2);
            this.btnDeleteCancel.Name = "btnDeleteCancel";
            this.btnDeleteCancel.Size = new System.Drawing.Size(95, 41);
            this.btnDeleteCancel.TabIndex = 22;
            this.btnDeleteCancel.Text = "Cancel";
            this.btnDeleteCancel.UseVisualStyleBackColor = false;
            this.btnDeleteCancel.Click += new System.EventHandler(this.btnDeleteCancel_Click);
            // 
            // lblDeleteCaption05
            // 
            this.lblDeleteCaption05.AutoSize = true;
            this.lblDeleteCaption05.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption05.Location = new System.Drawing.Point(16, 209);
            this.lblDeleteCaption05.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption05.Name = "lblDeleteCaption05";
            this.lblDeleteCaption05.Size = new System.Drawing.Size(81, 20);
            this.lblDeleteCaption05.TabIndex = 17;
            this.lblDeleteCaption05.Text = "Address :";
            // 
            // txtDeleteAddress
            // 
            this.txtDeleteAddress.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteAddress.Location = new System.Drawing.Point(199, 206);
            this.txtDeleteAddress.Margin = new System.Windows.Forms.Padding(2);
            this.txtDeleteAddress.Multiline = true;
            this.txtDeleteAddress.Name = "txtDeleteAddress";
            this.txtDeleteAddress.ReadOnly = true;
            this.txtDeleteAddress.Size = new System.Drawing.Size(418, 84);
            this.txtDeleteAddress.TabIndex = 18;
            this.txtDeleteAddress.TabStop = false;
            // 
            // txtDeleteIsActive
            // 
            this.txtDeleteIsActive.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteIsActive.Location = new System.Drawing.Point(201, 310);
            this.txtDeleteIsActive.Margin = new System.Windows.Forms.Padding(2);
            this.txtDeleteIsActive.Name = "txtDeleteIsActive";
            this.txtDeleteIsActive.ReadOnly = true;
            this.txtDeleteIsActive.Size = new System.Drawing.Size(168, 26);
            this.txtDeleteIsActive.TabIndex = 16;
            this.txtDeleteIsActive.TabStop = false;
            // 
            // lblDeleteCaption06
            // 
            this.lblDeleteCaption06.AutoSize = true;
            this.lblDeleteCaption06.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption06.Location = new System.Drawing.Point(16, 312);
            this.lblDeleteCaption06.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption06.Name = "lblDeleteCaption06";
            this.lblDeleteCaption06.Size = new System.Drawing.Size(65, 20);
            this.lblDeleteCaption06.TabIndex = 15;
            this.lblDeleteCaption06.Text = "Active :";
            // 
            // txtDeleteContactNo
            // 
            this.txtDeleteContactNo.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteContactNo.Location = new System.Drawing.Point(199, 164);
            this.txtDeleteContactNo.Margin = new System.Windows.Forms.Padding(2);
            this.txtDeleteContactNo.Name = "txtDeleteContactNo";
            this.txtDeleteContactNo.ReadOnly = true;
            this.txtDeleteContactNo.Size = new System.Drawing.Size(168, 26);
            this.txtDeleteContactNo.TabIndex = 14;
            this.txtDeleteContactNo.TabStop = false;
            // 
            // lblDeleteCaption03
            // 
            this.lblDeleteCaption03.AutoSize = true;
            this.lblDeleteCaption03.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption03.Location = new System.Drawing.Point(16, 125);
            this.lblDeleteCaption03.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption03.Name = "lblDeleteCaption03";
            this.lblDeleteCaption03.Size = new System.Drawing.Size(135, 20);
            this.lblDeleteCaption03.TabIndex = 12;
            this.lblDeleteCaption03.Text = "Contact Person :";
            // 
            // btnDeleteConfirm
            // 
            this.btnDeleteConfirm.BackColor = System.Drawing.Color.Red;
            this.btnDeleteConfirm.ForeColor = System.Drawing.Color.White;
            this.btnDeleteConfirm.Location = new System.Drawing.Point(199, 351);
            this.btnDeleteConfirm.Margin = new System.Windows.Forms.Padding(2);
            this.btnDeleteConfirm.Name = "btnDeleteConfirm";
            this.btnDeleteConfirm.Size = new System.Drawing.Size(95, 41);
            this.btnDeleteConfirm.TabIndex = 11;
            this.btnDeleteConfirm.Text = "Proceed";
            this.btnDeleteConfirm.UseVisualStyleBackColor = false;
            this.btnDeleteConfirm.Click += new System.EventHandler(this.btnDeleteProceed_Click);
            // 
            // lblDeleteCaption04
            // 
            this.lblDeleteCaption04.AutoSize = true;
            this.lblDeleteCaption04.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption04.Location = new System.Drawing.Point(16, 166);
            this.lblDeleteCaption04.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption04.Name = "lblDeleteCaption04";
            this.lblDeleteCaption04.Size = new System.Drawing.Size(103, 20);
            this.lblDeleteCaption04.TabIndex = 8;
            this.lblDeleteCaption04.Text = "Contact No :";
            // 
            // txtDeleteSupplierName
            // 
            this.txtDeleteSupplierName.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteSupplierName.Location = new System.Drawing.Point(199, 81);
            this.txtDeleteSupplierName.Margin = new System.Windows.Forms.Padding(2);
            this.txtDeleteSupplierName.Name = "txtDeleteSupplierName";
            this.txtDeleteSupplierName.ReadOnly = true;
            this.txtDeleteSupplierName.Size = new System.Drawing.Size(418, 26);
            this.txtDeleteSupplierName.TabIndex = 6;
            this.txtDeleteSupplierName.TabStop = false;
            // 
            // txtDeleteSupplierCode
            // 
            this.txtDeleteSupplierCode.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteSupplierCode.Location = new System.Drawing.Point(199, 39);
            this.txtDeleteSupplierCode.Margin = new System.Windows.Forms.Padding(2);
            this.txtDeleteSupplierCode.Name = "txtDeleteSupplierCode";
            this.txtDeleteSupplierCode.ReadOnly = true;
            this.txtDeleteSupplierCode.Size = new System.Drawing.Size(168, 26);
            this.txtDeleteSupplierCode.TabIndex = 5;
            this.txtDeleteSupplierCode.TabStop = false;
            // 
            // lblDeleteCaption02
            // 
            this.lblDeleteCaption02.AutoSize = true;
            this.lblDeleteCaption02.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption02.Location = new System.Drawing.Point(16, 84);
            this.lblDeleteCaption02.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption02.Name = "lblDeleteCaption02";
            this.lblDeleteCaption02.Size = new System.Drawing.Size(63, 20);
            this.lblDeleteCaption02.TabIndex = 1;
            this.lblDeleteCaption02.Text = "Name :";
            // 
            // lblDeleteCaption01
            // 
            this.lblDeleteCaption01.AutoSize = true;
            this.lblDeleteCaption01.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption01.Location = new System.Drawing.Point(16, 41);
            this.lblDeleteCaption01.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption01.Name = "lblDeleteCaption01";
            this.lblDeleteCaption01.Size = new System.Drawing.Size(124, 20);
            this.lblDeleteCaption01.TabIndex = 0;
            this.lblDeleteCaption01.Text = "Supplier Code :";
            // 
            // txtDeleteContactPerson
            // 
            this.txtDeleteContactPerson.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteContactPerson.Location = new System.Drawing.Point(199, 122);
            this.txtDeleteContactPerson.Margin = new System.Windows.Forms.Padding(2);
            this.txtDeleteContactPerson.Name = "txtDeleteContactPerson";
            this.txtDeleteContactPerson.ReadOnly = true;
            this.txtDeleteContactPerson.Size = new System.Drawing.Size(418, 26);
            this.txtDeleteContactPerson.TabIndex = 13;
            this.txtDeleteContactPerson.TabStop = false;
            // 
            // pnlEdit
            // 
            this.pnlEdit.BackColor = System.Drawing.Color.Black;
            this.pnlEdit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEdit.Controls.Add(this.gbxEdit);
            this.pnlEdit.Location = new System.Drawing.Point(132, 60);
            this.pnlEdit.Margin = new System.Windows.Forms.Padding(2);
            this.pnlEdit.Name = "pnlEdit";
            this.pnlEdit.Size = new System.Drawing.Size(1333, 733);
            this.pnlEdit.TabIndex = 9;
            // 
            // gbxEdit
            // 
            this.gbxEdit.Controls.Add(this.btnEditCancel);
            this.gbxEdit.Controls.Add(this.lblEditCaption5);
            this.gbxEdit.Controls.Add(this.btnEditSave);
            this.gbxEdit.Controls.Add(this.chkEditIsActive);
            this.gbxEdit.Controls.Add(this.lblEditCaption6);
            this.gbxEdit.Controls.Add(this.txtEditContactNo);
            this.gbxEdit.Controls.Add(this.txtEditContactPerson);
            this.gbxEdit.Controls.Add(this.txtEditSupplierName);
            this.gbxEdit.Controls.Add(this.txtEditSupplierCode);
            this.gbxEdit.Controls.Add(this.lblEditCaption4);
            this.gbxEdit.Controls.Add(this.lblEditCaption3);
            this.gbxEdit.Controls.Add(this.lblEditCaption2);
            this.gbxEdit.Controls.Add(this.lblEditCaption1);
            this.gbxEdit.Controls.Add(this.txtEditAddress);
            this.gbxEdit.Location = new System.Drawing.Point(41, 41);
            this.gbxEdit.Margin = new System.Windows.Forms.Padding(2);
            this.gbxEdit.Name = "gbxEdit";
            this.gbxEdit.Padding = new System.Windows.Forms.Padding(2);
            this.gbxEdit.Size = new System.Drawing.Size(1250, 415);
            this.gbxEdit.TabIndex = 3;
            this.gbxEdit.TabStop = false;
            // 
            // btnEditCancel
            // 
            this.btnEditCancel.BackColor = System.Drawing.Color.Blue;
            this.btnEditCancel.ForeColor = System.Drawing.Color.White;
            this.btnEditCancel.Location = new System.Drawing.Point(324, 351);
            this.btnEditCancel.Margin = new System.Windows.Forms.Padding(2);
            this.btnEditCancel.Name = "btnEditCancel";
            this.btnEditCancel.Size = new System.Drawing.Size(95, 41);
            this.btnEditCancel.TabIndex = 22;
            this.btnEditCancel.Text = "Cancel";
            this.btnEditCancel.UseVisualStyleBackColor = false;
            this.btnEditCancel.Click += new System.EventHandler(this.btnEditCancel_Click);
            // 
            // lblEditCaption5
            // 
            this.lblEditCaption5.AutoSize = true;
            this.lblEditCaption5.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption5.Location = new System.Drawing.Point(16, 209);
            this.lblEditCaption5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption5.Name = "lblEditCaption5";
            this.lblEditCaption5.Size = new System.Drawing.Size(81, 20);
            this.lblEditCaption5.TabIndex = 12;
            this.lblEditCaption5.Text = "Address :";
            // 
            // btnEditSave
            // 
            this.btnEditSave.BackColor = System.Drawing.Color.Blue;
            this.btnEditSave.ForeColor = System.Drawing.Color.White;
            this.btnEditSave.Location = new System.Drawing.Point(199, 351);
            this.btnEditSave.Margin = new System.Windows.Forms.Padding(2);
            this.btnEditSave.Name = "btnEditSave";
            this.btnEditSave.Size = new System.Drawing.Size(95, 41);
            this.btnEditSave.TabIndex = 11;
            this.btnEditSave.Text = "Save";
            this.btnEditSave.UseVisualStyleBackColor = false;
            this.btnEditSave.Click += new System.EventHandler(this.btnEditSave_Click);
            // 
            // chkEditIsActive
            // 
            this.chkEditIsActive.AutoSize = true;
            this.chkEditIsActive.Location = new System.Drawing.Point(199, 310);
            this.chkEditIsActive.Margin = new System.Windows.Forms.Padding(2);
            this.chkEditIsActive.Name = "chkEditIsActive";
            this.chkEditIsActive.Size = new System.Drawing.Size(18, 17);
            this.chkEditIsActive.TabIndex = 10;
            this.chkEditIsActive.UseVisualStyleBackColor = true;
            // 
            // lblEditCaption6
            // 
            this.lblEditCaption6.AutoSize = true;
            this.lblEditCaption6.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption6.Location = new System.Drawing.Point(16, 309);
            this.lblEditCaption6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption6.Name = "lblEditCaption6";
            this.lblEditCaption6.Size = new System.Drawing.Size(65, 20);
            this.lblEditCaption6.TabIndex = 8;
            this.lblEditCaption6.Text = "Active :";
            // 
            // txtEditContactNo
            // 
            this.txtEditContactNo.Location = new System.Drawing.Point(199, 164);
            this.txtEditContactNo.Margin = new System.Windows.Forms.Padding(2);
            this.txtEditContactNo.Name = "txtEditContactNo";
            this.txtEditContactNo.Size = new System.Drawing.Size(168, 26);
            this.txtEditContactNo.TabIndex = 8;
            this.txtEditContactNo.TextChanged += new System.EventHandler(this.txtEditRetypeUserPassword_TextChanged);
            // 
            // txtEditContactPerson
            // 
            this.txtEditContactPerson.Location = new System.Drawing.Point(199, 122);
            this.txtEditContactPerson.Margin = new System.Windows.Forms.Padding(2);
            this.txtEditContactPerson.Name = "txtEditContactPerson";
            this.txtEditContactPerson.Size = new System.Drawing.Size(418, 26);
            this.txtEditContactPerson.TabIndex = 7;
            this.txtEditContactPerson.TextChanged += new System.EventHandler(this.txtEditUserPassword_TextChanged);
            // 
            // txtEditSupplierName
            // 
            this.txtEditSupplierName.Location = new System.Drawing.Point(199, 81);
            this.txtEditSupplierName.Margin = new System.Windows.Forms.Padding(2);
            this.txtEditSupplierName.Name = "txtEditSupplierName";
            this.txtEditSupplierName.Size = new System.Drawing.Size(418, 26);
            this.txtEditSupplierName.TabIndex = 6;
            this.txtEditSupplierName.TextChanged += new System.EventHandler(this.txtEditSupplierName_TextChanged);
            // 
            // txtEditSupplierCode
            // 
            this.txtEditSupplierCode.BackColor = System.Drawing.SystemColors.Info;
            this.txtEditSupplierCode.Location = new System.Drawing.Point(199, 39);
            this.txtEditSupplierCode.Margin = new System.Windows.Forms.Padding(2);
            this.txtEditSupplierCode.Name = "txtEditSupplierCode";
            this.txtEditSupplierCode.ReadOnly = true;
            this.txtEditSupplierCode.Size = new System.Drawing.Size(168, 26);
            this.txtEditSupplierCode.TabIndex = 5;
            this.txtEditSupplierCode.TabStop = false;
            // 
            // lblEditCaption4
            // 
            this.lblEditCaption4.AutoSize = true;
            this.lblEditCaption4.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption4.Location = new System.Drawing.Point(16, 166);
            this.lblEditCaption4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption4.Name = "lblEditCaption4";
            this.lblEditCaption4.Size = new System.Drawing.Size(103, 20);
            this.lblEditCaption4.TabIndex = 3;
            this.lblEditCaption4.Text = "Contact No :";
            // 
            // lblEditCaption3
            // 
            this.lblEditCaption3.AutoSize = true;
            this.lblEditCaption3.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption3.Location = new System.Drawing.Point(16, 125);
            this.lblEditCaption3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption3.Name = "lblEditCaption3";
            this.lblEditCaption3.Size = new System.Drawing.Size(135, 20);
            this.lblEditCaption3.TabIndex = 2;
            this.lblEditCaption3.Text = "Contact Person :";
            // 
            // lblEditCaption2
            // 
            this.lblEditCaption2.AutoSize = true;
            this.lblEditCaption2.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption2.Location = new System.Drawing.Point(16, 84);
            this.lblEditCaption2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption2.Name = "lblEditCaption2";
            this.lblEditCaption2.Size = new System.Drawing.Size(69, 20);
            this.lblEditCaption2.TabIndex = 1;
            this.lblEditCaption2.Text = "Name* :";
            // 
            // lblEditCaption1
            // 
            this.lblEditCaption1.AutoSize = true;
            this.lblEditCaption1.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption1.Location = new System.Drawing.Point(16, 41);
            this.lblEditCaption1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption1.Name = "lblEditCaption1";
            this.lblEditCaption1.Size = new System.Drawing.Size(124, 20);
            this.lblEditCaption1.TabIndex = 0;
            this.lblEditCaption1.Text = "Supplier Code :";
            // 
            // txtEditAddress
            // 
            this.txtEditAddress.Location = new System.Drawing.Point(199, 206);
            this.txtEditAddress.Margin = new System.Windows.Forms.Padding(2);
            this.txtEditAddress.Multiline = true;
            this.txtEditAddress.Name = "txtEditAddress";
            this.txtEditAddress.Size = new System.Drawing.Size(418, 84);
            this.txtEditAddress.TabIndex = 13;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Red;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(1482, 260);
            this.btnClose.Margin = new System.Windows.Forms.Padding(2);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(95, 41);
            this.btnClose.TabIndex = 10;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // frmSupplierList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(1605, 864);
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
            this.MinimumSize = new System.Drawing.Size(1064, 603);
            this.Name = "frmSupplierList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Supplier List";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmSupplierList_Load);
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
        private System.Windows.Forms.Label lblAddCaption04;
        private System.Windows.Forms.Label lblAddCaption03;
        private System.Windows.Forms.Label lblAddCaption02;
        private System.Windows.Forms.Label lblAddCaption01;
        private System.Windows.Forms.Label lblAddCaption05;
        private System.Windows.Forms.TextBox txtAddContactNo;
        private System.Windows.Forms.TextBox txtAddContactPerson;
        private System.Windows.Forms.TextBox txtAddSupplierName;
        private System.Windows.Forms.TextBox txtAddSupplierCode;
        private System.Windows.Forms.CheckBox chkAddIsActive;
        private System.Windows.Forms.Button btnAddSave;
        private System.Windows.Forms.Label lblAddCaption06;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.DataGridView dgView;
        private System.Windows.Forms.GroupBox gbxEdit;
        private System.Windows.Forms.Label lblEditCaption5;
        private System.Windows.Forms.Button btnEditSave;
        private System.Windows.Forms.CheckBox chkEditIsActive;
        private System.Windows.Forms.Label lblEditCaption6;
        private System.Windows.Forms.TextBox txtEditContactNo;
        private System.Windows.Forms.TextBox txtEditContactPerson;
        private System.Windows.Forms.TextBox txtEditSupplierName;
        private System.Windows.Forms.TextBox txtEditSupplierCode;
        private System.Windows.Forms.Label lblEditCaption4;
        private System.Windows.Forms.Label lblEditCaption3;
        private System.Windows.Forms.Label lblEditCaption2;
        private System.Windows.Forms.Label lblEditCaption1;
        private System.Windows.Forms.GroupBox gbxDelete;
        private System.Windows.Forms.Label lblDeleteCaption03;
        private System.Windows.Forms.Button btnDeleteConfirm;
        private System.Windows.Forms.Label lblDeleteCaption04;
        private System.Windows.Forms.TextBox txtDeleteSupplierName;
        private System.Windows.Forms.TextBox txtDeleteSupplierCode;
        private System.Windows.Forms.Label lblDeleteCaption02;
        private System.Windows.Forms.Label lblDeleteCaption01;
        private System.Windows.Forms.TextBox txtDeleteContactNo;
        private System.Windows.Forms.TextBox txtDeleteContactPerson;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.Label lblListCaption01;
        private System.Windows.Forms.TextBox txtAddAddress;
        private System.Windows.Forms.TextBox txtEditAddress;
        private System.Windows.Forms.TextBox txtDeleteIsActive;
        private System.Windows.Forms.Label lblDeleteCaption06;
        private System.Windows.Forms.Label lblDeleteCaption05;
        private System.Windows.Forms.TextBox txtDeleteAddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSupplierCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSupplierName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colContactPerson;
        private System.Windows.Forms.DataGridViewTextBoxColumn colContactNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAddress;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colIsActive;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCreatedOn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCreatedBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUpdatedOn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUpdatedBy;
        private System.Windows.Forms.Label lblRowCount;
        private System.Windows.Forms.Button btnAddCancel;
        private System.Windows.Forms.Button btnDeleteCancel;
        private System.Windows.Forms.Button btnEditCancel;
    }
}