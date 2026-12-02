namespace RMDWSDesktop
{
    partial class frmUserList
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
            this.colUserID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUserName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUserType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUserPassword = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colIsActive = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colCreatedOn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCreatedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUpdatedOn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUpdatedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlAdd = new System.Windows.Forms.Panel();
            this.gbxAdd = new System.Windows.Forms.GroupBox();
            this.btnAddCancel = new System.Windows.Forms.Button();
            this.cbxAddUserType = new System.Windows.Forms.ComboBox();
            this.lblAddCaption06 = new System.Windows.Forms.Label();
            this.btnAddSave = new System.Windows.Forms.Button();
            this.chkAddIsActive = new System.Windows.Forms.CheckBox();
            this.lblAddCaption05 = new System.Windows.Forms.Label();
            this.txtAddRetypeUserPassword = new System.Windows.Forms.TextBox();
            this.txtAddUserPassword = new System.Windows.Forms.TextBox();
            this.txtAddUserName = new System.Windows.Forms.TextBox();
            this.txtAddUserID = new System.Windows.Forms.TextBox();
            this.lblAddCaption04 = new System.Windows.Forms.Label();
            this.lblAddCaption03 = new System.Windows.Forms.Label();
            this.lblAddCaption02 = new System.Windows.Forms.Label();
            this.lblAddCaption01 = new System.Windows.Forms.Label();
            this.lblFunction = new System.Windows.Forms.Label();
            this.pnlDelete = new System.Windows.Forms.Panel();
            this.gbxDelete = new System.Windows.Forms.GroupBox();
            this.btnDeleteCancel = new System.Windows.Forms.Button();
            this.txtDeleteIsActive = new System.Windows.Forms.TextBox();
            this.lblDeleteCaption03 = new System.Windows.Forms.Label();
            this.btnDeleteConfirm = new System.Windows.Forms.Button();
            this.lblDeleteCaption04 = new System.Windows.Forms.Label();
            this.txtDeleteUserName = new System.Windows.Forms.TextBox();
            this.txtDeleteUserID = new System.Windows.Forms.TextBox();
            this.lblDeleteCaption02 = new System.Windows.Forms.Label();
            this.lblDeleteCaption01 = new System.Windows.Forms.Label();
            this.txtDeleteUserType = new System.Windows.Forms.TextBox();
            this.pnlEdit = new System.Windows.Forms.Panel();
            this.gbxEdit = new System.Windows.Forms.GroupBox();
            this.btnEditCancel = new System.Windows.Forms.Button();
            this.cbxEditUserType = new System.Windows.Forms.ComboBox();
            this.lblEditCaption5 = new System.Windows.Forms.Label();
            this.btnEditSave = new System.Windows.Forms.Button();
            this.chkEditIsActive = new System.Windows.Forms.CheckBox();
            this.lblEditCaption6 = new System.Windows.Forms.Label();
            this.txtEditRetypeUserPassword = new System.Windows.Forms.TextBox();
            this.txtEditUserPassword = new System.Windows.Forms.TextBox();
            this.txtEditUserName = new System.Windows.Forms.TextBox();
            this.txtEditUserID = new System.Windows.Forms.TextBox();
            this.lblEditCaption4 = new System.Windows.Forms.Label();
            this.lblEditCaption3 = new System.Windows.Forms.Label();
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
            this.btnModeAdd.Location = new System.Drawing.Point(1779, 132);
            this.btnModeAdd.Name = "btnModeAdd";
            this.btnModeAdd.Size = new System.Drawing.Size(114, 50);
            this.btnModeAdd.TabIndex = 1;
            this.btnModeAdd.Text = "Add";
            this.btnModeAdd.UseVisualStyleBackColor = false;
            this.btnModeAdd.Click += new System.EventHandler(this.btnModeAdd_Click);
            // 
            // btnModeEdit
            // 
            this.btnModeEdit.BackColor = System.Drawing.Color.Blue;
            this.btnModeEdit.ForeColor = System.Drawing.Color.White;
            this.btnModeEdit.Location = new System.Drawing.Point(1779, 192);
            this.btnModeEdit.Name = "btnModeEdit";
            this.btnModeEdit.Size = new System.Drawing.Size(114, 50);
            this.btnModeEdit.TabIndex = 2;
            this.btnModeEdit.Text = "Edit";
            this.btnModeEdit.UseVisualStyleBackColor = false;
            this.btnModeEdit.Click += new System.EventHandler(this.btnModeEdit_Click);
            // 
            // btnModeDelete
            // 
            this.btnModeDelete.BackColor = System.Drawing.Color.Blue;
            this.btnModeDelete.ForeColor = System.Drawing.Color.White;
            this.btnModeDelete.Location = new System.Drawing.Point(1779, 252);
            this.btnModeDelete.Name = "btnModeDelete";
            this.btnModeDelete.Size = new System.Drawing.Size(114, 50);
            this.btnModeDelete.TabIndex = 3;
            this.btnModeDelete.Text = "Delete";
            this.btnModeDelete.UseVisualStyleBackColor = false;
            this.btnModeDelete.Click += new System.EventHandler(this.btnModeDelete_Click);
            // 
            // btnModeList
            // 
            this.btnModeList.BackColor = System.Drawing.Color.Blue;
            this.btnModeList.ForeColor = System.Drawing.Color.White;
            this.btnModeList.Location = new System.Drawing.Point(1779, 72);
            this.btnModeList.Name = "btnModeList";
            this.btnModeList.Size = new System.Drawing.Size(114, 50);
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
            this.pnlList.Location = new System.Drawing.Point(159, 72);
            this.pnlList.Name = "pnlList";
            this.pnlList.Size = new System.Drawing.Size(1600, 880);
            this.pnlList.TabIndex = 5;
            // 
            // lblRowCount
            // 
            this.lblRowCount.AutoSize = true;
            this.lblRowCount.ForeColor = System.Drawing.Color.White;
            this.lblRowCount.Location = new System.Drawing.Point(1436, 40);
            this.lblRowCount.Name = "lblRowCount";
            this.lblRowCount.Size = new System.Drawing.Size(135, 25);
            this.lblRowCount.TabIndex = 3;
            this.lblRowCount.Text = "Row Count : 0";
            this.lblRowCount.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // lblListCaption01
            // 
            this.lblListCaption01.AutoSize = true;
            this.lblListCaption01.ForeColor = System.Drawing.Color.White;
            this.lblListCaption01.Location = new System.Drawing.Point(50, 40);
            this.lblListCaption01.Name = "lblListCaption01";
            this.lblListCaption01.Size = new System.Drawing.Size(100, 25);
            this.lblListCaption01.TabIndex = 2;
            this.lblListCaption01.Text = "Keyword :";
            // 
            // txtKeyword
            // 
            this.txtKeyword.Location = new System.Drawing.Point(164, 38);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Size = new System.Drawing.Size(300, 30);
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
            this.colUserID,
            this.colUserName,
            this.colUserType,
            this.colUserPassword,
            this.colIsActive,
            this.colCreatedOn,
            this.colCreatedBy,
            this.colUpdatedOn,
            this.colUpdatedBy});
            this.dgView.Location = new System.Drawing.Point(50, 100);
            this.dgView.MultiSelect = false;
            this.dgView.Name = "dgView";
            this.dgView.RowHeadersWidth = 62;
            this.dgView.RowTemplate.Height = 28;
            this.dgView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgView.Size = new System.Drawing.Size(1520, 730);
            this.dgView.TabIndex = 0;
            // 
            // colUserID
            // 
            this.colUserID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colUserID.DataPropertyName = "UserID";
            this.colUserID.HeaderText = "User ID";
            this.colUserID.MinimumWidth = 8;
            this.colUserID.Name = "colUserID";
            this.colUserID.ReadOnly = true;
            this.colUserID.Width = 113;
            // 
            // colUserName
            // 
            this.colUserName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colUserName.DataPropertyName = "UserName";
            this.colUserName.HeaderText = "Name";
            this.colUserName.MinimumWidth = 8;
            this.colUserName.Name = "colUserName";
            this.colUserName.ReadOnly = true;
            // 
            // colUserType
            // 
            this.colUserType.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colUserType.DataPropertyName = "UserType";
            this.colUserType.HeaderText = "User Type";
            this.colUserType.MinimumWidth = 8;
            this.colUserType.Name = "colUserType";
            this.colUserType.ReadOnly = true;
            this.colUserType.Width = 139;
            // 
            // colUserPassword
            // 
            this.colUserPassword.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colUserPassword.DataPropertyName = "UserPassword";
            this.colUserPassword.HeaderText = "Password";
            this.colUserPassword.MinimumWidth = 8;
            this.colUserPassword.Name = "colUserPassword";
            this.colUserPassword.ReadOnly = true;
            this.colUserPassword.Visible = false;
            this.colUserPassword.Width = 150;
            // 
            // colIsActive
            // 
            this.colIsActive.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colIsActive.DataPropertyName = "IsActive";
            this.colIsActive.HeaderText = "Is Active";
            this.colIsActive.MinimumWidth = 8;
            this.colIsActive.Name = "colIsActive";
            this.colIsActive.ReadOnly = true;
            this.colIsActive.Width = 92;
            // 
            // colCreatedOn
            // 
            this.colCreatedOn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colCreatedOn.DataPropertyName = "CreatedOn";
            this.colCreatedOn.HeaderText = "Created On";
            this.colCreatedOn.MinimumWidth = 8;
            this.colCreatedOn.Name = "colCreatedOn";
            this.colCreatedOn.ReadOnly = true;
            this.colCreatedOn.Width = 150;
            // 
            // colCreatedBy
            // 
            this.colCreatedBy.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colCreatedBy.DataPropertyName = "CreatedBy";
            this.colCreatedBy.HeaderText = "Created By";
            this.colCreatedBy.MinimumWidth = 8;
            this.colCreatedBy.Name = "colCreatedBy";
            this.colCreatedBy.ReadOnly = true;
            this.colCreatedBy.Width = 146;
            // 
            // colUpdatedOn
            // 
            this.colUpdatedOn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colUpdatedOn.DataPropertyName = "UpdatedOn";
            this.colUpdatedOn.HeaderText = "Updated On";
            this.colUpdatedOn.MinimumWidth = 8;
            this.colUpdatedOn.Name = "colUpdatedOn";
            this.colUpdatedOn.ReadOnly = true;
            this.colUpdatedOn.Width = 154;
            // 
            // colUpdatedBy
            // 
            this.colUpdatedBy.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.colUpdatedBy.DataPropertyName = "UpdatedBy";
            this.colUpdatedBy.HeaderText = "Updated By";
            this.colUpdatedBy.MinimumWidth = 8;
            this.colUpdatedBy.Name = "colUpdatedBy";
            this.colUpdatedBy.ReadOnly = true;
            this.colUpdatedBy.Width = 150;
            // 
            // pnlAdd
            // 
            this.pnlAdd.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pnlAdd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAdd.Controls.Add(this.gbxAdd);
            this.pnlAdd.Location = new System.Drawing.Point(159, 72);
            this.pnlAdd.Name = "pnlAdd";
            this.pnlAdd.Size = new System.Drawing.Size(1600, 880);
            this.pnlAdd.TabIndex = 6;
            // 
            // gbxAdd
            // 
            this.gbxAdd.Controls.Add(this.btnAddCancel);
            this.gbxAdd.Controls.Add(this.cbxAddUserType);
            this.gbxAdd.Controls.Add(this.lblAddCaption06);
            this.gbxAdd.Controls.Add(this.btnAddSave);
            this.gbxAdd.Controls.Add(this.chkAddIsActive);
            this.gbxAdd.Controls.Add(this.lblAddCaption05);
            this.gbxAdd.Controls.Add(this.txtAddRetypeUserPassword);
            this.gbxAdd.Controls.Add(this.txtAddUserPassword);
            this.gbxAdd.Controls.Add(this.txtAddUserName);
            this.gbxAdd.Controls.Add(this.txtAddUserID);
            this.gbxAdd.Controls.Add(this.lblAddCaption04);
            this.gbxAdd.Controls.Add(this.lblAddCaption03);
            this.gbxAdd.Controls.Add(this.lblAddCaption02);
            this.gbxAdd.Controls.Add(this.lblAddCaption01);
            this.gbxAdd.Location = new System.Drawing.Point(50, 50);
            this.gbxAdd.Name = "gbxAdd";
            this.gbxAdd.Size = new System.Drawing.Size(1500, 428);
            this.gbxAdd.TabIndex = 1;
            this.gbxAdd.TabStop = false;
            // 
            // btnAddCancel
            // 
            this.btnAddCancel.BackColor = System.Drawing.Color.Blue;
            this.btnAddCancel.ForeColor = System.Drawing.Color.White;
            this.btnAddCancel.Location = new System.Drawing.Point(388, 352);
            this.btnAddCancel.Name = "btnAddCancel";
            this.btnAddCancel.Size = new System.Drawing.Size(114, 50);
            this.btnAddCancel.TabIndex = 27;
            this.btnAddCancel.Text = "Cancel";
            this.btnAddCancel.UseVisualStyleBackColor = false;
            this.btnAddCancel.Click += new System.EventHandler(this.btnAddCancel_Click);
            // 
            // cbxAddUserType
            // 
            this.cbxAddUserType.FormattingEnabled = true;
            this.cbxAddUserType.Items.AddRange(new object[] {
            "System Admin",
            "Supervisor",
            "Normal"});
            this.cbxAddUserType.Location = new System.Drawing.Point(238, 246);
            this.cbxAddUserType.Name = "cbxAddUserType";
            this.cbxAddUserType.Size = new System.Drawing.Size(220, 33);
            this.cbxAddUserType.TabIndex = 9;
            // 
            // lblAddCaption06
            // 
            this.lblAddCaption06.AutoSize = true;
            this.lblAddCaption06.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption06.Location = new System.Drawing.Point(20, 250);
            this.lblAddCaption06.Name = "lblAddCaption06";
            this.lblAddCaption06.Size = new System.Drawing.Size(114, 25);
            this.lblAddCaption06.TabIndex = 12;
            this.lblAddCaption06.Text = "User Type :";
            // 
            // btnAddSave
            // 
            this.btnAddSave.BackColor = System.Drawing.Color.Blue;
            this.btnAddSave.ForeColor = System.Drawing.Color.White;
            this.btnAddSave.Location = new System.Drawing.Point(238, 352);
            this.btnAddSave.Name = "btnAddSave";
            this.btnAddSave.Size = new System.Drawing.Size(114, 50);
            this.btnAddSave.TabIndex = 11;
            this.btnAddSave.Text = "Save";
            this.btnAddSave.UseVisualStyleBackColor = false;
            this.btnAddSave.Click += new System.EventHandler(this.btnAddSave_Click);
            // 
            // chkAddIsActive
            // 
            this.chkAddIsActive.AutoSize = true;
            this.chkAddIsActive.Location = new System.Drawing.Point(238, 302);
            this.chkAddIsActive.Name = "chkAddIsActive";
            this.chkAddIsActive.Size = new System.Drawing.Size(22, 21);
            this.chkAddIsActive.TabIndex = 10;
            this.chkAddIsActive.UseVisualStyleBackColor = true;
            // 
            // lblAddCaption05
            // 
            this.lblAddCaption05.AutoSize = true;
            this.lblAddCaption05.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption05.Location = new System.Drawing.Point(20, 300);
            this.lblAddCaption05.Name = "lblAddCaption05";
            this.lblAddCaption05.Size = new System.Drawing.Size(77, 25);
            this.lblAddCaption05.TabIndex = 8;
            this.lblAddCaption05.Text = "Active :";
            // 
            // txtAddRetypeUserPassword
            // 
            this.txtAddRetypeUserPassword.Location = new System.Drawing.Point(238, 196);
            this.txtAddRetypeUserPassword.Name = "txtAddRetypeUserPassword";
            this.txtAddRetypeUserPassword.PasswordChar = '*';
            this.txtAddRetypeUserPassword.Size = new System.Drawing.Size(200, 30);
            this.txtAddRetypeUserPassword.TabIndex = 8;
            this.txtAddRetypeUserPassword.TextChanged += new System.EventHandler(this.txtAddRetypeUserPassword_TextChanged);
            // 
            // txtAddUserPassword
            // 
            this.txtAddUserPassword.Location = new System.Drawing.Point(238, 147);
            this.txtAddUserPassword.Name = "txtAddUserPassword";
            this.txtAddUserPassword.PasswordChar = '*';
            this.txtAddUserPassword.Size = new System.Drawing.Size(200, 30);
            this.txtAddUserPassword.TabIndex = 7;
            this.txtAddUserPassword.TextChanged += new System.EventHandler(this.txtAddUserPassword_TextChanged);
            // 
            // txtAddUserName
            // 
            this.txtAddUserName.Location = new System.Drawing.Point(238, 98);
            this.txtAddUserName.Name = "txtAddUserName";
            this.txtAddUserName.Size = new System.Drawing.Size(500, 30);
            this.txtAddUserName.TabIndex = 6;
            this.txtAddUserName.TextChanged += new System.EventHandler(this.txtAddUserName_TextChanged);
            // 
            // txtAddUserID
            // 
            this.txtAddUserID.Location = new System.Drawing.Point(238, 46);
            this.txtAddUserID.Name = "txtAddUserID";
            this.txtAddUserID.Size = new System.Drawing.Size(200, 30);
            this.txtAddUserID.TabIndex = 5;
            this.txtAddUserID.TextChanged += new System.EventHandler(this.txtAddUserID_TextChanged);
            // 
            // lblAddCaption04
            // 
            this.lblAddCaption04.AutoSize = true;
            this.lblAddCaption04.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption04.Location = new System.Drawing.Point(20, 200);
            this.lblAddCaption04.Name = "lblAddCaption04";
            this.lblAddCaption04.Size = new System.Drawing.Size(198, 25);
            this.lblAddCaption04.TabIndex = 3;
            this.lblAddCaption04.Text = "Re-Type Password* :";
            // 
            // lblAddCaption03
            // 
            this.lblAddCaption03.AutoSize = true;
            this.lblAddCaption03.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption03.Location = new System.Drawing.Point(20, 150);
            this.lblAddCaption03.Name = "lblAddCaption03";
            this.lblAddCaption03.Size = new System.Drawing.Size(117, 25);
            this.lblAddCaption03.TabIndex = 2;
            this.lblAddCaption03.Text = "Password* :";
            // 
            // lblAddCaption02
            // 
            this.lblAddCaption02.AutoSize = true;
            this.lblAddCaption02.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption02.Location = new System.Drawing.Point(20, 100);
            this.lblAddCaption02.Name = "lblAddCaption02";
            this.lblAddCaption02.Size = new System.Drawing.Size(83, 25);
            this.lblAddCaption02.TabIndex = 1;
            this.lblAddCaption02.Text = "Name* :";
            // 
            // lblAddCaption01
            // 
            this.lblAddCaption01.AutoSize = true;
            this.lblAddCaption01.ForeColor = System.Drawing.Color.White;
            this.lblAddCaption01.Location = new System.Drawing.Point(20, 50);
            this.lblAddCaption01.Name = "lblAddCaption01";
            this.lblAddCaption01.Size = new System.Drawing.Size(96, 25);
            this.lblAddCaption01.TabIndex = 0;
            this.lblAddCaption01.Text = "User ID* :";
            // 
            // lblFunction
            // 
            this.lblFunction.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFunction.AutoSize = true;
            this.lblFunction.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFunction.ForeColor = System.Drawing.Color.White;
            this.lblFunction.Location = new System.Drawing.Point(159, 30);
            this.lblFunction.Name = "lblFunction";
            this.lblFunction.Size = new System.Drawing.Size(95, 32);
            this.lblFunction.TabIndex = 7;
            this.lblFunction.Text = "LIST -";
            this.lblFunction.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlDelete
            // 
            this.pnlDelete.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.pnlDelete.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDelete.Controls.Add(this.gbxDelete);
            this.pnlDelete.Location = new System.Drawing.Point(159, 72);
            this.pnlDelete.Name = "pnlDelete";
            this.pnlDelete.Size = new System.Drawing.Size(1600, 880);
            this.pnlDelete.TabIndex = 8;
            // 
            // gbxDelete
            // 
            this.gbxDelete.Controls.Add(this.btnDeleteCancel);
            this.gbxDelete.Controls.Add(this.txtDeleteIsActive);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption03);
            this.gbxDelete.Controls.Add(this.btnDeleteConfirm);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption04);
            this.gbxDelete.Controls.Add(this.txtDeleteUserName);
            this.gbxDelete.Controls.Add(this.txtDeleteUserID);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption02);
            this.gbxDelete.Controls.Add(this.lblDeleteCaption01);
            this.gbxDelete.Controls.Add(this.txtDeleteUserType);
            this.gbxDelete.Location = new System.Drawing.Point(50, 50);
            this.gbxDelete.Name = "gbxDelete";
            this.gbxDelete.Size = new System.Drawing.Size(1500, 324);
            this.gbxDelete.TabIndex = 4;
            this.gbxDelete.TabStop = false;
            // 
            // btnDeleteCancel
            // 
            this.btnDeleteCancel.BackColor = System.Drawing.Color.Blue;
            this.btnDeleteCancel.ForeColor = System.Drawing.Color.White;
            this.btnDeleteCancel.Location = new System.Drawing.Point(388, 248);
            this.btnDeleteCancel.Name = "btnDeleteCancel";
            this.btnDeleteCancel.Size = new System.Drawing.Size(114, 50);
            this.btnDeleteCancel.TabIndex = 27;
            this.btnDeleteCancel.Text = "Cancel";
            this.btnDeleteCancel.UseVisualStyleBackColor = false;
            this.btnDeleteCancel.Click += new System.EventHandler(this.btnDeleteCancel_Click);
            // 
            // txtDeleteIsActive
            // 
            this.txtDeleteIsActive.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteIsActive.Location = new System.Drawing.Point(238, 196);
            this.txtDeleteIsActive.Name = "txtDeleteIsActive";
            this.txtDeleteIsActive.ReadOnly = true;
            this.txtDeleteIsActive.Size = new System.Drawing.Size(200, 30);
            this.txtDeleteIsActive.TabIndex = 14;
            this.txtDeleteIsActive.TabStop = false;
            // 
            // lblDeleteCaption03
            // 
            this.lblDeleteCaption03.AutoSize = true;
            this.lblDeleteCaption03.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption03.Location = new System.Drawing.Point(20, 150);
            this.lblDeleteCaption03.Name = "lblDeleteCaption03";
            this.lblDeleteCaption03.Size = new System.Drawing.Size(114, 25);
            this.lblDeleteCaption03.TabIndex = 12;
            this.lblDeleteCaption03.Text = "User Type :";
            // 
            // btnDeleteConfirm
            // 
            this.btnDeleteConfirm.BackColor = System.Drawing.Color.Red;
            this.btnDeleteConfirm.ForeColor = System.Drawing.Color.White;
            this.btnDeleteConfirm.Location = new System.Drawing.Point(238, 248);
            this.btnDeleteConfirm.Name = "btnDeleteConfirm";
            this.btnDeleteConfirm.Size = new System.Drawing.Size(114, 50);
            this.btnDeleteConfirm.TabIndex = 11;
            this.btnDeleteConfirm.Text = "Proceed";
            this.btnDeleteConfirm.UseVisualStyleBackColor = false;
            this.btnDeleteConfirm.Click += new System.EventHandler(this.btnDeleteProceed_Click);
            // 
            // lblDeleteCaption04
            // 
            this.lblDeleteCaption04.AutoSize = true;
            this.lblDeleteCaption04.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption04.Location = new System.Drawing.Point(20, 200);
            this.lblDeleteCaption04.Name = "lblDeleteCaption04";
            this.lblDeleteCaption04.Size = new System.Drawing.Size(77, 25);
            this.lblDeleteCaption04.TabIndex = 8;
            this.lblDeleteCaption04.Text = "Active :";
            // 
            // txtDeleteUserName
            // 
            this.txtDeleteUserName.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteUserName.Location = new System.Drawing.Point(238, 98);
            this.txtDeleteUserName.Name = "txtDeleteUserName";
            this.txtDeleteUserName.ReadOnly = true;
            this.txtDeleteUserName.Size = new System.Drawing.Size(500, 30);
            this.txtDeleteUserName.TabIndex = 6;
            this.txtDeleteUserName.TabStop = false;
            // 
            // txtDeleteUserID
            // 
            this.txtDeleteUserID.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteUserID.Location = new System.Drawing.Point(238, 46);
            this.txtDeleteUserID.Name = "txtDeleteUserID";
            this.txtDeleteUserID.ReadOnly = true;
            this.txtDeleteUserID.Size = new System.Drawing.Size(200, 30);
            this.txtDeleteUserID.TabIndex = 5;
            this.txtDeleteUserID.TabStop = false;
            // 
            // lblDeleteCaption02
            // 
            this.lblDeleteCaption02.AutoSize = true;
            this.lblDeleteCaption02.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption02.Location = new System.Drawing.Point(20, 100);
            this.lblDeleteCaption02.Name = "lblDeleteCaption02";
            this.lblDeleteCaption02.Size = new System.Drawing.Size(75, 25);
            this.lblDeleteCaption02.TabIndex = 1;
            this.lblDeleteCaption02.Text = "Name :";
            // 
            // lblDeleteCaption01
            // 
            this.lblDeleteCaption01.AutoSize = true;
            this.lblDeleteCaption01.ForeColor = System.Drawing.Color.White;
            this.lblDeleteCaption01.Location = new System.Drawing.Point(20, 50);
            this.lblDeleteCaption01.Name = "lblDeleteCaption01";
            this.lblDeleteCaption01.Size = new System.Drawing.Size(88, 25);
            this.lblDeleteCaption01.TabIndex = 0;
            this.lblDeleteCaption01.Text = "User ID :";
            // 
            // txtDeleteUserType
            // 
            this.txtDeleteUserType.BackColor = System.Drawing.SystemColors.Info;
            this.txtDeleteUserType.Location = new System.Drawing.Point(238, 147);
            this.txtDeleteUserType.Name = "txtDeleteUserType";
            this.txtDeleteUserType.ReadOnly = true;
            this.txtDeleteUserType.Size = new System.Drawing.Size(200, 30);
            this.txtDeleteUserType.TabIndex = 13;
            this.txtDeleteUserType.TabStop = false;
            // 
            // pnlEdit
            // 
            this.pnlEdit.BackColor = System.Drawing.Color.Black;
            this.pnlEdit.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEdit.Controls.Add(this.gbxEdit);
            this.pnlEdit.Location = new System.Drawing.Point(159, 72);
            this.pnlEdit.Name = "pnlEdit";
            this.pnlEdit.Size = new System.Drawing.Size(1600, 880);
            this.pnlEdit.TabIndex = 9;
            // 
            // gbxEdit
            // 
            this.gbxEdit.Controls.Add(this.btnEditCancel);
            this.gbxEdit.Controls.Add(this.cbxEditUserType);
            this.gbxEdit.Controls.Add(this.lblEditCaption5);
            this.gbxEdit.Controls.Add(this.btnEditSave);
            this.gbxEdit.Controls.Add(this.chkEditIsActive);
            this.gbxEdit.Controls.Add(this.lblEditCaption6);
            this.gbxEdit.Controls.Add(this.txtEditRetypeUserPassword);
            this.gbxEdit.Controls.Add(this.txtEditUserPassword);
            this.gbxEdit.Controls.Add(this.txtEditUserName);
            this.gbxEdit.Controls.Add(this.txtEditUserID);
            this.gbxEdit.Controls.Add(this.lblEditCaption4);
            this.gbxEdit.Controls.Add(this.lblEditCaption3);
            this.gbxEdit.Controls.Add(this.lblEditCaption2);
            this.gbxEdit.Controls.Add(this.lblEditCaption1);
            this.gbxEdit.Location = new System.Drawing.Point(50, 50);
            this.gbxEdit.Name = "gbxEdit";
            this.gbxEdit.Size = new System.Drawing.Size(1500, 428);
            this.gbxEdit.TabIndex = 3;
            this.gbxEdit.TabStop = false;
            // 
            // btnEditCancel
            // 
            this.btnEditCancel.BackColor = System.Drawing.Color.Blue;
            this.btnEditCancel.ForeColor = System.Drawing.Color.White;
            this.btnEditCancel.Location = new System.Drawing.Point(388, 352);
            this.btnEditCancel.Name = "btnEditCancel";
            this.btnEditCancel.Size = new System.Drawing.Size(114, 50);
            this.btnEditCancel.TabIndex = 27;
            this.btnEditCancel.Text = "Cancel";
            this.btnEditCancel.UseVisualStyleBackColor = false;
            this.btnEditCancel.Click += new System.EventHandler(this.btnEditCancel_Click);
            // 
            // cbxEditUserType
            // 
            this.cbxEditUserType.FormattingEnabled = true;
            this.cbxEditUserType.Items.AddRange(new object[] {
            "SYSTEM ADMIN",
            "SUPERVISOR",
            "NORMAL"});
            this.cbxEditUserType.Location = new System.Drawing.Point(238, 246);
            this.cbxEditUserType.Name = "cbxEditUserType";
            this.cbxEditUserType.Size = new System.Drawing.Size(220, 33);
            this.cbxEditUserType.TabIndex = 9;
            // 
            // lblEditCaption5
            // 
            this.lblEditCaption5.AutoSize = true;
            this.lblEditCaption5.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption5.Location = new System.Drawing.Point(20, 250);
            this.lblEditCaption5.Name = "lblEditCaption5";
            this.lblEditCaption5.Size = new System.Drawing.Size(114, 25);
            this.lblEditCaption5.TabIndex = 12;
            this.lblEditCaption5.Text = "User Type :";
            // 
            // btnEditSave
            // 
            this.btnEditSave.BackColor = System.Drawing.Color.Blue;
            this.btnEditSave.ForeColor = System.Drawing.Color.White;
            this.btnEditSave.Location = new System.Drawing.Point(238, 352);
            this.btnEditSave.Name = "btnEditSave";
            this.btnEditSave.Size = new System.Drawing.Size(114, 50);
            this.btnEditSave.TabIndex = 11;
            this.btnEditSave.Text = "Save";
            this.btnEditSave.UseVisualStyleBackColor = false;
            this.btnEditSave.Click += new System.EventHandler(this.btnEditSave_Click);
            // 
            // chkEditIsActive
            // 
            this.chkEditIsActive.AutoSize = true;
            this.chkEditIsActive.Location = new System.Drawing.Point(238, 302);
            this.chkEditIsActive.Name = "chkEditIsActive";
            this.chkEditIsActive.Size = new System.Drawing.Size(22, 21);
            this.chkEditIsActive.TabIndex = 10;
            this.chkEditIsActive.UseVisualStyleBackColor = true;
            // 
            // lblEditCaption6
            // 
            this.lblEditCaption6.AutoSize = true;
            this.lblEditCaption6.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption6.Location = new System.Drawing.Point(20, 300);
            this.lblEditCaption6.Name = "lblEditCaption6";
            this.lblEditCaption6.Size = new System.Drawing.Size(77, 25);
            this.lblEditCaption6.TabIndex = 8;
            this.lblEditCaption6.Text = "Active :";
            // 
            // txtEditRetypeUserPassword
            // 
            this.txtEditRetypeUserPassword.Location = new System.Drawing.Point(238, 196);
            this.txtEditRetypeUserPassword.Name = "txtEditRetypeUserPassword";
            this.txtEditRetypeUserPassword.PasswordChar = '*';
            this.txtEditRetypeUserPassword.Size = new System.Drawing.Size(200, 30);
            this.txtEditRetypeUserPassword.TabIndex = 8;
            this.txtEditRetypeUserPassword.TextChanged += new System.EventHandler(this.txtEditRetypeUserPassword_TextChanged);
            // 
            // txtEditUserPassword
            // 
            this.txtEditUserPassword.Location = new System.Drawing.Point(238, 147);
            this.txtEditUserPassword.Name = "txtEditUserPassword";
            this.txtEditUserPassword.PasswordChar = '*';
            this.txtEditUserPassword.Size = new System.Drawing.Size(200, 30);
            this.txtEditUserPassword.TabIndex = 7;
            this.txtEditUserPassword.TextChanged += new System.EventHandler(this.txtEditUserPassword_TextChanged);
            // 
            // txtEditUserName
            // 
            this.txtEditUserName.Location = new System.Drawing.Point(238, 98);
            this.txtEditUserName.Name = "txtEditUserName";
            this.txtEditUserName.Size = new System.Drawing.Size(500, 30);
            this.txtEditUserName.TabIndex = 6;
            this.txtEditUserName.TextChanged += new System.EventHandler(this.txtEditUserName_TextChanged);
            // 
            // txtEditUserID
            // 
            this.txtEditUserID.BackColor = System.Drawing.SystemColors.Info;
            this.txtEditUserID.Location = new System.Drawing.Point(238, 46);
            this.txtEditUserID.Name = "txtEditUserID";
            this.txtEditUserID.ReadOnly = true;
            this.txtEditUserID.Size = new System.Drawing.Size(200, 30);
            this.txtEditUserID.TabIndex = 5;
            this.txtEditUserID.TabStop = false;
            // 
            // lblEditCaption4
            // 
            this.lblEditCaption4.AutoSize = true;
            this.lblEditCaption4.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption4.Location = new System.Drawing.Point(20, 200);
            this.lblEditCaption4.Name = "lblEditCaption4";
            this.lblEditCaption4.Size = new System.Drawing.Size(198, 25);
            this.lblEditCaption4.TabIndex = 3;
            this.lblEditCaption4.Text = "Re-Type Password* :";
            // 
            // lblEditCaption3
            // 
            this.lblEditCaption3.AutoSize = true;
            this.lblEditCaption3.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption3.Location = new System.Drawing.Point(20, 150);
            this.lblEditCaption3.Name = "lblEditCaption3";
            this.lblEditCaption3.Size = new System.Drawing.Size(117, 25);
            this.lblEditCaption3.TabIndex = 2;
            this.lblEditCaption3.Text = "Password* :";
            // 
            // lblEditCaption2
            // 
            this.lblEditCaption2.AutoSize = true;
            this.lblEditCaption2.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption2.Location = new System.Drawing.Point(20, 100);
            this.lblEditCaption2.Name = "lblEditCaption2";
            this.lblEditCaption2.Size = new System.Drawing.Size(83, 25);
            this.lblEditCaption2.TabIndex = 1;
            this.lblEditCaption2.Text = "Name* :";
            // 
            // lblEditCaption1
            // 
            this.lblEditCaption1.AutoSize = true;
            this.lblEditCaption1.ForeColor = System.Drawing.Color.White;
            this.lblEditCaption1.Location = new System.Drawing.Point(20, 50);
            this.lblEditCaption1.Name = "lblEditCaption1";
            this.lblEditCaption1.Size = new System.Drawing.Size(88, 25);
            this.lblEditCaption1.TabIndex = 0;
            this.lblEditCaption1.Text = "User ID :";
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Red;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(1779, 312);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(114, 50);
            this.btnClose.TabIndex = 10;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // frmUserList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoSize = true;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(1924, 992);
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
            this.MinimumSize = new System.Drawing.Size(1272, 710);
            this.Name = "frmUserList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "User List";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmUserList_Load);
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
        private System.Windows.Forms.TextBox txtAddRetypeUserPassword;
        private System.Windows.Forms.TextBox txtAddUserPassword;
        private System.Windows.Forms.TextBox txtAddUserName;
        private System.Windows.Forms.TextBox txtAddUserID;
        private System.Windows.Forms.CheckBox chkAddIsActive;
        private System.Windows.Forms.Button btnAddSave;
        private System.Windows.Forms.Label lblAddCaption06;
        private System.Windows.Forms.ComboBox cbxAddUserType;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.DataGridView dgView;
        private System.Windows.Forms.GroupBox gbxEdit;
        private System.Windows.Forms.ComboBox cbxEditUserType;
        private System.Windows.Forms.Label lblEditCaption5;
        private System.Windows.Forms.Button btnEditSave;
        private System.Windows.Forms.CheckBox chkEditIsActive;
        private System.Windows.Forms.Label lblEditCaption6;
        private System.Windows.Forms.TextBox txtEditRetypeUserPassword;
        private System.Windows.Forms.TextBox txtEditUserPassword;
        private System.Windows.Forms.TextBox txtEditUserName;
        private System.Windows.Forms.TextBox txtEditUserID;
        private System.Windows.Forms.Label lblEditCaption4;
        private System.Windows.Forms.Label lblEditCaption3;
        private System.Windows.Forms.Label lblEditCaption2;
        private System.Windows.Forms.Label lblEditCaption1;
        private System.Windows.Forms.GroupBox gbxDelete;
        private System.Windows.Forms.Label lblDeleteCaption03;
        private System.Windows.Forms.Button btnDeleteConfirm;
        private System.Windows.Forms.Label lblDeleteCaption04;
        private System.Windows.Forms.TextBox txtDeleteUserName;
        private System.Windows.Forms.TextBox txtDeleteUserID;
        private System.Windows.Forms.Label lblDeleteCaption02;
        private System.Windows.Forms.Label lblDeleteCaption01;
        private System.Windows.Forms.TextBox txtDeleteIsActive;
        private System.Windows.Forms.TextBox txtDeleteUserType;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.Label lblListCaption01;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUserID;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUserName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUserType;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUserPassword;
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