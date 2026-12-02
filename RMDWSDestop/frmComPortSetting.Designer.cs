namespace RMDWSDesktop
{
    partial class frmComPortSetting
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
            this.gbxControl = new System.Windows.Forms.GroupBox();
            this.lblCaption02 = new System.Windows.Forms.Label();
            this.lblCaption01 = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.errorProvider = new System.Windows.Forms.ErrorProvider(this.components);
            this.lblFunction = new System.Windows.Forms.Label();
            this.lblCaption03 = new System.Windows.Forms.Label();
            this.cbxLPRDisplayComPort = new System.Windows.Forms.ComboBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.gbxControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).BeginInit();
            this.SuspendLayout();
            // 
            // gbxControl
            // 
            this.gbxControl.Controls.Add(this.comboBox2);
            this.gbxControl.Controls.Add(this.comboBox1);
            this.gbxControl.Controls.Add(this.cbxLPRDisplayComPort);
            this.gbxControl.Controls.Add(this.lblCaption03);
            this.gbxControl.Controls.Add(this.lblCaption02);
            this.gbxControl.Controls.Add(this.lblCaption01);
            this.gbxControl.Location = new System.Drawing.Point(36, 72);
            this.gbxControl.Name = "gbxControl";
            this.gbxControl.Size = new System.Drawing.Size(406, 190);
            this.gbxControl.TabIndex = 9;
            this.gbxControl.TabStop = false;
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
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.BackColor = System.Drawing.Color.Red;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(332, 283);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(110, 50);
            this.btnClose.TabIndex = 8;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.BackColor = System.Drawing.Color.Blue;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(184, 283);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 50);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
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
            this.lblFunction.Size = new System.Drawing.Size(308, 32);
            this.lblFunction.TabIndex = 10;
            this.lblFunction.Text = "COM PORT SETTING";
            this.lblFunction.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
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
            this.comboBox1.Location = new System.Drawing.Point(166, 86);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 33);
            this.comboBox1.TabIndex = 4;
            // 
            // comboBox2
            // 
            this.comboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Items.AddRange(new object[] {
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
            this.comboBox2.Location = new System.Drawing.Point(166, 133);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(121, 33);
            this.comboBox2.TabIndex = 5;
            // 
            // frmComPortSetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.ClientSize = new System.Drawing.Size(478, 344);
            this.Controls.Add(this.lblFunction);
            this.Controls.Add(this.gbxControl);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmComPortSetting";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Com Port Setting";
            this.gbxControl.ResumeLayout(false);
            this.gbxControl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbxControl;
        private System.Windows.Forms.Label lblCaption02;
        private System.Windows.Forms.Label lblCaption01;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.ErrorProvider errorProvider;
        private System.Windows.Forms.Label lblFunction;
        private System.Windows.Forms.ComboBox cbxLPRDisplayComPort;
        private System.Windows.Forms.Label lblCaption03;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.ComboBox comboBox1;
    }
}