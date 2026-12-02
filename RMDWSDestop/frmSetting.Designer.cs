namespace RMDWSDesktop
{
    partial class frmSetting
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
            this.gbxControl01 = new System.Windows.Forms.GroupBox();
            this.cbxWeigherComPort = new System.Windows.Forms.ComboBox();
            this.cbxBarrierGateComPort = new System.Windows.Forms.ComboBox();
            this.cbxLPRDisplayComPort = new System.Windows.Forms.ComboBox();
            this.lblCaption03 = new System.Windows.Forms.Label();
            this.lblCaption02 = new System.Windows.Forms.Label();
            this.lblCaption01 = new System.Windows.Forms.Label();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.lblFunction = new System.Windows.Forms.Label();
            this.gbxControl02 = new System.Windows.Forms.GroupBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.lblCaption04 = new System.Windows.Forms.Label();
            this.chkAllowManualInputWeight = new System.Windows.Forms.CheckBox();
            this.gbxControl01.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.gbxControl02.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbxControl01
            // 
            this.gbxControl01.Controls.Add(this.cbxWeigherComPort);
            this.gbxControl01.Controls.Add(this.cbxBarrierGateComPort);
            this.gbxControl01.Controls.Add(this.cbxLPRDisplayComPort);
            this.gbxControl01.Controls.Add(this.lblCaption03);
            this.gbxControl01.Controls.Add(this.lblCaption02);
            this.gbxControl01.Controls.Add(this.lblCaption01);
            this.gbxControl01.ForeColor = System.Drawing.Color.White;
            this.gbxControl01.Location = new System.Drawing.Point(36, 72);
            this.gbxControl01.Name = "gbxControl01";
            this.gbxControl01.Size = new System.Drawing.Size(406, 190);
            this.gbxControl01.TabIndex = 9;
            this.gbxControl01.TabStop = false;
            this.gbxControl01.Text = "COM PORT :";
            // 
            // cbxWeigherComPort
            // 
            this.cbxWeigherComPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxWeigherComPort.FormattingEnabled = true;
            this.cbxWeigherComPort.Items.AddRange(new object[] {
            "COM1",
            "COM2",
            "COM3",
            "COM4",
            "COM5",
            "COM6",
            "COM7",
            "COM8",
            "COM9",
            "COM10"});
            this.cbxWeigherComPort.Location = new System.Drawing.Point(166, 133);
            this.cbxWeigherComPort.Name = "cbxWeigherComPort";
            this.cbxWeigherComPort.Size = new System.Drawing.Size(121, 33);
            this.cbxWeigherComPort.TabIndex = 5;
            // 
            // cbxBarrierGateComPort
            // 
            this.cbxBarrierGateComPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxBarrierGateComPort.FormattingEnabled = true;
            this.cbxBarrierGateComPort.Items.AddRange(new object[] {
            "COM1",
            "COM2",
            "COM3",
            "COM4",
            "COM5",
            "COM6",
            "COM7",
            "COM8",
            "COM9",
            "COM10"});
            this.cbxBarrierGateComPort.Location = new System.Drawing.Point(166, 86);
            this.cbxBarrierGateComPort.Name = "cbxBarrierGateComPort";
            this.cbxBarrierGateComPort.Size = new System.Drawing.Size(121, 33);
            this.cbxBarrierGateComPort.TabIndex = 4;
            // 
            // cbxLPRDisplayComPort
            // 
            this.cbxLPRDisplayComPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxLPRDisplayComPort.FormattingEnabled = true;
            this.cbxLPRDisplayComPort.Items.AddRange(new object[] {
            "COM1",
            "COM2",
            "COM3",
            "COM4",
            "COM5",
            "COM6",
            "COM7",
            "COM8",
            "COM9",
            "COM10"});
            this.cbxLPRDisplayComPort.Location = new System.Drawing.Point(166, 38);
            this.cbxLPRDisplayComPort.Name = "cbxLPRDisplayComPort";
            this.cbxLPRDisplayComPort.Size = new System.Drawing.Size(121, 33);
            this.cbxLPRDisplayComPort.TabIndex = 3;
            // 
            // lblCaption03
            // 
            this.lblCaption03.AutoSize = true;
            this.lblCaption03.ForeColor = System.Drawing.Color.White;
            this.lblCaption03.Location = new System.Drawing.Point(20, 137);
            this.lblCaption03.Name = "lblCaption03";
            this.lblCaption03.Size = new System.Drawing.Size(97, 25);
            this.lblCaption03.TabIndex = 2;
            this.lblCaption03.Text = "Weigher :";
            // 
            // lblCaption02
            // 
            this.lblCaption02.AutoSize = true;
            this.lblCaption02.ForeColor = System.Drawing.Color.White;
            this.lblCaption02.Location = new System.Drawing.Point(20, 90);
            this.lblCaption02.Name = "lblCaption02";
            this.lblCaption02.Size = new System.Drawing.Size(127, 25);
            this.lblCaption02.TabIndex = 1;
            this.lblCaption02.Text = "Barrier Gate :";
            // 
            // lblCaption01
            // 
            this.lblCaption01.AutoSize = true;
            this.lblCaption01.ForeColor = System.Drawing.Color.White;
            this.lblCaption01.Location = new System.Drawing.Point(20, 40);
            this.lblCaption01.Name = "lblCaption01";
            this.lblCaption01.Size = new System.Drawing.Size(129, 25);
            this.lblCaption01.TabIndex = 0;
            this.lblCaption01.Text = "LPR Display :";
            // 
            // errorProvider
            // 
            this.errorProvider.ContainerControl = this;
            // 
            // lblFunction
            // 
            this.lblFunction.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFunction.AutoSize = true;
            this.lblFunction.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFunction.ForeColor = System.Drawing.Color.White;
            this.lblFunction.Location = new System.Drawing.Point(36, 30);
            this.lblFunction.Name = "lblFunction";
            this.lblFunction.Size = new System.Drawing.Size(142, 32);
            this.lblFunction.TabIndex = 10;
            this.lblFunction.Text = "SETTING";
            this.lblFunction.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // gbxControl02
            // 
            this.gbxControl02.Controls.Add(this.chkAllowManualInputWeight);
            this.gbxControl02.Controls.Add(this.lblCaption04);
            this.gbxControl02.ForeColor = System.Drawing.Color.White;
            this.gbxControl02.Location = new System.Drawing.Point(36, 290);
            this.gbxControl02.Name = "gbxControl02";
            this.gbxControl02.Size = new System.Drawing.Size(406, 91);
            this.gbxControl02.TabIndex = 11;
            this.gbxControl02.TabStop = false;
            this.gbxControl02.Text = "Others :";
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Red;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(460, 148);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(114, 50);
            this.btnClose.TabIndex = 13;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click_1);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.Blue;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(460, 82);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(114, 50);
            this.btnSave.TabIndex = 12;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lblCaption04
            // 
            this.lblCaption04.AutoSize = true;
            this.lblCaption04.ForeColor = System.Drawing.Color.White;
            this.lblCaption04.Location = new System.Drawing.Point(20, 40);
            this.lblCaption04.Name = "lblCaption04";
            this.lblCaption04.Size = new System.Drawing.Size(255, 25);
            this.lblCaption04.TabIndex = 3;
            this.lblCaption04.Text = "Allow Manual Input Weight :";
            // 
            // chkAllowManualInputWeight
            // 
            this.chkAllowManualInputWeight.AutoSize = true;
            this.chkAllowManualInputWeight.Location = new System.Drawing.Point(295, 42);
            this.chkAllowManualInputWeight.Name = "chkAllowManualInputWeight";
            this.chkAllowManualInputWeight.Size = new System.Drawing.Size(22, 21);
            this.chkAllowManualInputWeight.TabIndex = 4;
            this.chkAllowManualInputWeight.UseVisualStyleBackColor = true;
            // 
            // frmSetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(604, 416);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.gbxControl02);
            this.Controls.Add(this.lblFunction);
            this.Controls.Add(this.gbxControl01);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmSetting";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Setting";
            this.gbxControl01.ResumeLayout(false);
            this.gbxControl01.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.gbxControl02.ResumeLayout(false);
            this.gbxControl02.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbxControl01;
        private System.Windows.Forms.Label lblCaption02;
        private System.Windows.Forms.Label lblCaption01;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.Label lblFunction;
        private System.Windows.Forms.ComboBox cbxLPRDisplayComPort;
        private System.Windows.Forms.Label lblCaption03;
        private System.Windows.Forms.ComboBox cbxWeigherComPort;
        private System.Windows.Forms.ComboBox cbxBarrierGateComPort;
        private System.Windows.Forms.GroupBox gbxControl02;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label lblCaption04;
        private System.Windows.Forms.CheckBox chkAllowManualInputWeight;
    }
}