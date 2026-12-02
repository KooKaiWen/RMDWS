namespace RMDWSDesktop
{
    partial class frmDestinationList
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
            this.colDestinationCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDestinationName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIsActive = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colCreatedOn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCreatedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUpdatedOn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUpdatedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlAdd = new System.Windows.Forms.Panel();
            this.gbxAdd = new System.Windows.Forms.GroupBox();
            this.btnAddCancel = new System.Windows.Forms.Button();
            this.btnAddSave = new System.Windows.Forms.Button();
            this.chkAddIsActive = new System.Windows.Forms.CheckBox();
            this.lblAddCaption05 = new System.Windows.Forms.Label();
            this.txtAddDestinationName = new System.Windows.Forms.TextBox();
            this.txtAddDestinationCode = new System.Windows.Forms.TextBox();
            this.lblAddCaption02 = new System.Windows.Forms.Label();
            this.lblAddCaption01 = new System.Windows.Forms.Label();
            this.lblFunction = new System.Windows.Forms.Label();
            this.pnlDelete = new System.Windows.Forms.Panel();
            this.gbxDelete = new System.Windows.Forms.GroupBox();
            this.btnDeleteCancel = new System.Windows.Forms.Button();
            this.txtDeleteIsActive = new System.Windows.Forms.TextBox();
            this.lblDeleteCaption06 = new System.Windows.Forms.Label();
            this.btnDeleteConfirm = new System.Windows.Forms.Button();
            this.txtDeleteDestinationName = new System.Windows.Forms.TextBox();
            this.txtDeleteDestinationCode = new System.Windows.Forms.TextBox();
            this.lblDeleteCaption02 = new System.Windows.Forms.Label();
            this.lblDeleteCaption01 = new System.Windows.Forms.Label();
            this.pnlEdit = new System.Windows.Forms.Panel();
            this.gbxEdit = new System.Windows.Forms.GroupBox();
            this.btnEditCancel = new System.Windows.Forms.Button();
            this.btnEditSave = new System.Windows.Forms.Button();
            this.chkEditIsActive = new System.Windows.Forms.CheckBox();
            this.lblEditCaption6 = new System.Windows.Forms.Label();
            this.txtEditDestinationName = new System.Windows.Forms.TextBox();
            this.txtEditDestinationCode = new System.Windows.Forms.TextBox();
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
            this.pnlList.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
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
            this.colDestinationCode,
            this.colDestinationName,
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
            // colDestinationCode
            // 
            this.colDestinationCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDestinationCode.DataPropertyName = "DestinationCode";
            this.colDestinationCode.HeaderText = "Destination Code";
            this.colDestinationCode.MinimumWidth = 8;
            this.colDestinationCode.Name = "colDestinationCode";
            this.colDestinationCode.ReadOnly = true;
            this.colDestinationCode.Width = 135;
            // 
            // colDestinationName
            // 
            this.colDestinationName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colDestinationName.DataPropertyName = "DestinationName";
            this.colDestinationName.HeaderText = "Name";
            this.colDestinationName.MinimumWidth = 8;
            this.colDestinationName.Name = "colDestinationName";
            this.colDestinationName.ReadOnly = true;
            this.colDestinationName.Width = 69;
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
            this.pnlAdd.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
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
            this.gbxAdd.Controls.Add(this.btnAddCancel);
            this.gbxAdd.Controls.Add(this.btnAddSave);
            this.gbxAdd.Controls.Add(this.chkAddIsActive);
            this.gbxAdd.Controls.Add(this.lblAddCaption05);
            this.gbxAdd.Controls.Add(this.txtAddDestinationName);
            this.gbxAdd.Controls.Add(this.txtAddDestinationCode);
            this.gbxAdd.Controls.Add(this.lblAddCaption02);
            this.gbxAdd.Controls.Add(this.lblAddCaption01);
            this.gbxAdd.Location = new System.Drawing.Point(33, 33);
            this.gbxAdd.Margin = new System.Windows.Forms.Padding(2);
            this.gbxAdd.Name = "gbxAdd";
            this.gbxAdd.Padding = new System.Windows.Forms.Padding(2);
            this.gbxAdd.Size = new System.Drawing.Size(1000, 189);
            this.gbxAdd.TabIndex = 1;
            this.gbxAdd.TabStop = false;
            // 
            // btnAddCancel
            // 
            this.btnAddCancel.BackColor = System.Drawing.Color.Blue;
            this.btnAddCancel.ForeColor = System.Drawing.Color.White;
            this.btnAddCancel.Location = new System.Drawing.Point(259, 135);
            this.btnAddCancel.Margin = new System.Windows.Forms.Padding(2);
            this.btnAddCancel.Name = "btnAddCancel";
            this.btnAddCancel.Size = new System.Drawing.Size(76, 33);
            this.btnAddCancel.TabIndex = 20;
            this.btnAddCancel.Text = "Cancel";
            this.btnAddCancel.UseVisualStyleBackColor = false;
            this.btnAddCancel.Click += new System.EventHandler(this.btnAddCancel_Click);
            // 
            // btnAddSave
            // 
            this.btnAddSave.BackColor = System.Drawing.Color.Blue;
            this.btnAddSave.ForeColor = System.Drawing.Color.White;
            this.btnAddSave.Location = new System.Drawing.Point(159, 135);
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
            this.chkAddIsActive.Location = new System.Drawing.Point(159, 101);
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
            this.lblAddCaption05.Location = new System.Drawing.Point(13, 100);
            this.lblAddCaption05.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption05.Name = "lblAddCaption05";
            this.lblAddCaption05.Size = new System.Drawing.Size(50, 16);
            this.lblAddCaption05.TabIndex = 8;
            this.lblAddCaption05.Text = "Active :";
            // 
            // txtAddDestinationName
            // 
            this.txtAddDestinationName.Location = new System.Drawing.Point(159, 65);
            this.txtAddDestinationName.Margin = new System.Windows.Forms.Padding(2);
            this.txtAddDestinationName.Name = "txtAddDestinationName";
            this.txtAddDestinationName.Size = new System.Drawing.Size(335, 22);
            this.txtAddDestinationName.TabIndex = 6;
            this.txtAddDestinationName.TextChanged += new System.EventHandler(this.txtAddDestinationName_TextChanged);
            // 
            // txtAddDestinationCode
            // 
            this.txtAddDestinationCode.Location = new System.Drawing.Point(159, 31);
            this.txtAddDestinationCode.Margin = new System.Windows.Forms.Padding(2);
            this.txtAddDestinationCode.Name = "txtAddDestinationCode";
            this.txtAddDestinationCode.Size = new System.Drawing.Size(135, 22);
            this.txtAddDestinationCode.TabIndex = 5;
            this.txtAddDestinationCode.TextChanged += new System.EventHandler(this.txtAddDestinationCode_TextChanged);
            // 
            // lblAddCaption02
            // 
            this.lblAddCaption02.AutoSize = true;
            this.lblAddCaption02.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption02.Location = new System.Drawing.Point(13, 67);
            this.lblAddCaption02.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption02.Name = "lblAddCaption02";
            this.lblAddCaption02.Size = new System.Drawing.Size(55, 16);
            this.lblAddCaption02.TabIndex = 1;
            this.lblAddCaption02.Text = "Name* :";
            // 
            // lblAddCaption01
            // 
            this.lblAddCaption01.AutoSize = true;
            this.lblAddCaption01.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption01.Location = new System.Drawing.Point(13, 33);
            this.lblAddCaption01.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddCaption01.Name = "lblAddCaption01";
            this.lblAddCaption01.Size = new System.Drawing.Size(121, 16);
            this.lblAddCaption01.TabIndex = 0;
            this.lblAddCaption01.Text = "Destination Code* :";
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
            this.pnlDelete.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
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
            this.gbxDelete.Controls.Add(this.txtDeleteIsActive);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption06);
            this.gbxDelete.Controls.Add(this.btnDeleteConfirm);
            this.gbxDelete.Controls.Add(this.txtDeleteDestinationName);
            this.gbxDelete.Controls.Add(this.txtDeleteDestinationCode);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption02);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption01);
            this.gbxDelete.Location = new System.Drawing.Point(33, 33);
            this.gbxDelete.Margin = new System.Windows.Forms.Padding(2);
            this.gbxDelete.Name = "gbxDelete";
            this.gbxDelete.Padding = new System.Windows.Forms.Padding(2);
            this.gbxDelete.Size = new System.Drawing.Size(1000, 189);
            this.gbxDelete.TabIndex = 4;
            this.gbxDelete.TabStop = false;
            // 
            // btnDeleteCancel
            // 
            this.btnDeleteCancel.BackColor = System.Drawing.Color.Blue;
            this.btnDeleteCancel.ForeColor = System.Drawing.Color.White;
            this.btnDeleteCancel.Location = new System.Drawing.Point(259, 135);
            this.btnDeleteCancel.Margin = new System.Windows.Forms.Padding(2);
            this.btnDeleteCancel.Name = "btnDeleteCancel";
            this.btnDeleteCancel.Size = new System.Drawing.Size(76, 33);
            this.btnDeleteCancel.TabIndex = 20;
            this.btnDeleteCancel.Text = "Cancel";
            this.btnDeleteCancel.UseVisualStyleBackColor = false;
            this.btnDeleteCancel.Click += new System.EventHandler(this.btnDeleteCancel_Click);
            // 
            // txtDeleteIsActive
            // 
            this.txtDeleteIsActive.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteIsActive.Location = new System.Drawing.Point(159, 98);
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
            this.lblDeleteCaption06.Location = new System.Drawing.Point(13, 100);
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
            this.btnDeleteConfirm.Location = new System.Drawing.Point(159, 135);
            this.btnDeleteConfirm.Margin = new System.Windows.Forms.Padding(2);
            this.btnDeleteConfirm.Name = "btnDeleteConfirm";
            this.btnDeleteConfirm.Size = new System.Drawing.Size(76, 33);
            this.btnDeleteConfirm.TabIndex = 11;
            this.btnDeleteConfirm.Text = "Proceed";
            this.btnDeleteConfirm.UseVisualStyleBackColor = false;
            this.btnDeleteConfirm.Click += new System.EventHandler(this.btnDeleteProceed_Click);
            // 
            // txtDeleteDestinationName
            // 
            this.txtDeleteDestinationName.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteDestinationName.Location = new System.Drawing.Point(159, 65);
            this.txtDeleteDestinationName.Margin = new System.Windows.Forms.Padding(2);
            this.txtDeleteDestinationName.Name = "txtDeleteDestinationName";
            this.txtDeleteDestinationName.ReadOnly = true;
            this.txtDeleteDestinationName.Size = new System.Drawing.Size(335, 22);
            this.txtDeleteDestinationName.TabIndex = 6;
            this.txtDeleteDestinationName.TabStop = false;
            // 
            // txtDeleteDestinationCode
            // 
            this.txtDeleteDestinationCode.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteDestinationCode.Location = new System.Drawing.Point(159, 31);
            this.txtDeleteDestinationCode.Margin = new System.Windows.Forms.Padding(2);
            this.txtDeleteDestinationCode.Name = "txtDeleteDestinationCode";
            this.txtDeleteDestinationCode.ReadOnly = true;
            this.txtDeleteDestinationCode.Size = new System.Drawing.Size(135, 22);
            this.txtDeleteDestinationCode.TabIndex = 5;
            this.txtDeleteDestinationCode.TabStop = false;
            // 
            // lblDeleteCaption02
            // 
            this.lblDeleteCaption02.AutoSize = true;
            this.lblDeleteCaption02.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption02.Location = new System.Drawing.Point(13, 67);
            this.lblDeleteCaption02.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption02.Name = "lblDeleteCaption02";
            this.lblDeleteCaption02.Size = new System.Drawing.Size(50, 16);
            this.lblDeleteCaption02.TabIndex = 1;
            this.lblDeleteCaption02.Text = "Name :";
            // 
            // lblDeleteCaption01
            // 
            this.lblDeleteCaption01.AutoSize = true;
            this.lblDeleteCaption01.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption01.Location = new System.Drawing.Point(13, 33);
            this.lblDeleteCaption01.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDeleteCaption01.Name = "lblDeleteCaption01";
            this.lblDeleteCaption01.Size = new System.Drawing.Size(116, 16);
            this.lblDeleteCaption01.TabIndex = 0;
            this.lblDeleteCaption01.Text = "Destination Code :";
            // 
            // pnlEdit
            // 
            this.pnlEdit.BackColor = System.Drawing.Color.Black;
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
            this.gbxEdit.Controls.Add(this.btnEditSave);
            this.gbxEdit.Controls.Add(this.chkEditIsActive);
            this.gbxEdit.Controls.Add(this.lblEditCaption6);
            this.gbxEdit.Controls.Add(this.txtEditDestinationName);
            this.gbxEdit.Controls.Add(this.txtEditDestinationCode);
            this.gbxEdit.Controls.Add(this.lblEditCaption2);
            this.gbxEdit.Controls.Add(this.lblEditCaption1);
            this.gbxEdit.Location = new System.Drawing.Point(33, 33);
            this.gbxEdit.Margin = new System.Windows.Forms.Padding(2);
            this.gbxEdit.Name = "gbxEdit";
            this.gbxEdit.Padding = new System.Windows.Forms.Padding(2);
            this.gbxEdit.Size = new System.Drawing.Size(1000, 189);
            this.gbxEdit.TabIndex = 3;
            this.gbxEdit.TabStop = false;
            // 
            // btnEditCancel
            // 
            this.btnEditCancel.BackColor = System.Drawing.Color.Blue;
            this.btnEditCancel.ForeColor = System.Drawing.Color.White;
            this.btnEditCancel.Location = new System.Drawing.Point(259, 135);
            this.btnEditCancel.Margin = new System.Windows.Forms.Padding(2);
            this.btnEditCancel.Name = "btnEditCancel";
            this.btnEditCancel.Size = new System.Drawing.Size(76, 33);
            this.btnEditCancel.TabIndex = 20;
            this.btnEditCancel.Text = "Cancel";
            this.btnEditCancel.UseVisualStyleBackColor = false;
            this.btnEditCancel.Click += new System.EventHandler(this.btnEditCancel_Click);
            // 
            // btnEditSave
            // 
            this.btnEditSave.BackColor = System.Drawing.Color.Blue;
            this.btnEditSave.ForeColor = System.Drawing.Color.White;
            this.btnEditSave.Location = new System.Drawing.Point(159, 135);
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
            this.chkEditIsActive.Location = new System.Drawing.Point(159, 101);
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
            this.lblEditCaption6.Location = new System.Drawing.Point(13, 100);
            this.lblEditCaption6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption6.Name = "lblEditCaption6";
            this.lblEditCaption6.Size = new System.Drawing.Size(50, 16);
            this.lblEditCaption6.TabIndex = 8;
            this.lblEditCaption6.Text = "Active :";
            // 
            // txtEditDestinationName
            // 
            this.txtEditDestinationName.Location = new System.Drawing.Point(159, 65);
            this.txtEditDestinationName.Margin = new System.Windows.Forms.Padding(2);
            this.txtEditDestinationName.Name = "txtEditDestinationName";
            this.txtEditDestinationName.Size = new System.Drawing.Size(335, 22);
            this.txtEditDestinationName.TabIndex = 6;
            this.txtEditDestinationName.TextChanged += new System.EventHandler(this.txtEditDestinationName_TextChanged);
            // 
            // txtEditDestinationCode
            // 
            this.txtEditDestinationCode.BackColor = System.Drawing.SystemColors.Info;
            this.txtEditDestinationCode.Location = new System.Drawing.Point(159, 31);
            this.txtEditDestinationCode.Margin = new System.Windows.Forms.Padding(2);
            this.txtEditDestinationCode.Name = "txtEditDestinationCode";
            this.txtEditDestinationCode.ReadOnly = true;
            this.txtEditDestinationCode.Size = new System.Drawing.Size(135, 22);
            this.txtEditDestinationCode.TabIndex = 5;
            this.txtEditDestinationCode.TabStop = false;
            // 
            // lblEditCaption2
            // 
            this.lblEditCaption2.AutoSize = true;
            this.lblEditCaption2.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption2.Location = new System.Drawing.Point(13, 67);
            this.lblEditCaption2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption2.Name = "lblEditCaption2";
            this.lblEditCaption2.Size = new System.Drawing.Size(55, 16);
            this.lblEditCaption2.TabIndex = 1;
            this.lblEditCaption2.Text = "Name* :";
            // 
            // lblEditCaption1
            // 
            this.lblEditCaption1.AutoSize = true;
            this.lblEditCaption1.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption1.Location = new System.Drawing.Point(13, 33);
            this.lblEditCaption1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEditCaption1.Name = "lblEditCaption1";
            this.lblEditCaption1.Size = new System.Drawing.Size(116, 16);
            this.lblEditCaption1.TabIndex = 0;
            this.lblEditCaption1.Text = "Destination Code :";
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
            // frmDestinationList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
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
            this.MinimumSize = new System.Drawing.Size(855, 492);
            this.Name = "frmDestinationList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Destination List";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmDestinationList_Load);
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
        private System.Windows.Forms.Label lblAddCaption02;
        private System.Windows.Forms.Label lblAddCaption01;
        private System.Windows.Forms.Label lblAddCaption05;
        private System.Windows.Forms.TextBox txtAddDestinationName;
        private System.Windows.Forms.TextBox txtAddDestinationCode;
        private System.Windows.Forms.CheckBox chkAddIsActive;
        private System.Windows.Forms.Button btnAddSave;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.DataGridView dgView;
        private System.Windows.Forms.GroupBox gbxEdit;
        private System.Windows.Forms.Button btnEditSave;
        private System.Windows.Forms.CheckBox chkEditIsActive;
        private System.Windows.Forms.Label lblEditCaption6;
        private System.Windows.Forms.TextBox txtEditDestinationName;
        private System.Windows.Forms.TextBox txtEditDestinationCode;
        private System.Windows.Forms.Label lblEditCaption2;
        private System.Windows.Forms.Label lblEditCaption1;
        private System.Windows.Forms.GroupBox gbxDelete;
        private System.Windows.Forms.Button btnDeleteConfirm;
        private System.Windows.Forms.TextBox txtDeleteDestinationName;
        private System.Windows.Forms.TextBox txtDeleteDestinationCode;
        private System.Windows.Forms.Label lblDeleteCaption02;
        private System.Windows.Forms.Label lblDeleteCaption01;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.Label lblListCaption01;
        private System.Windows.Forms.TextBox txtDeleteIsActive;
        private System.Windows.Forms.Label lblDeleteCaption06;
        private System.Windows.Forms.Label lblRowCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDestinationCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDestinationName;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colIsActive;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCreatedOn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCreatedBy;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUpdatedOn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUpdatedBy;
        private System.Windows.Forms.Button btnAddCancel;
        private System.Windows.Forms.Button btnEditCancel;
        private System.Windows.Forms.Button btnDeleteCancel;
    }
}