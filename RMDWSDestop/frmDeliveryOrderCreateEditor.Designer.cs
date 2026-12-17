namespace RMDWSDesktop
{
    internal sealed partial class frmDeliveryOrderCreateEditor
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel mainLayout;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblInstruction;
        private System.Windows.Forms.DataGridView schedulesGrid;
        private System.Windows.Forms.Panel inputPanel;
        private System.Windows.Forms.Label lblDeliveryOrderNo;
        private System.Windows.Forms.TextBox deliveryOrderNoTextBox;
        private System.Windows.Forms.FlowLayoutPanel buttonPanel;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnCreate;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.mainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblInstruction = new System.Windows.Forms.Label();
            this.schedulesGrid = new System.Windows.Forms.DataGridView();
            this.inputPanel = new System.Windows.Forms.Panel();
            this.lblDeliveryOrderNo = new System.Windows.Forms.Label();
            this.deliveryOrderNoTextBox = new System.Windows.Forms.TextBox();
            this.buttonPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnCreate = new System.Windows.Forms.Button();
            this.mainLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.schedulesGrid)).BeginInit();
            this.inputPanel.SuspendLayout();
            this.buttonPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainLayout
            // 
            this.mainLayout.ColumnCount = 1;
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.Controls.Add(this.lblTitle, 0, 0);
            this.mainLayout.Controls.Add(this.lblInstruction, 0, 1);
            this.mainLayout.Controls.Add(this.schedulesGrid, 0, 2);
            this.mainLayout.Controls.Add(this.inputPanel, 0, 3);
            this.mainLayout.Controls.Add(this.buttonPanel, 0, 4);
            this.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainLayout.Location = new System.Drawing.Point(0, 0);
            this.mainLayout.Name = "mainLayout";
            this.mainLayout.Padding = new System.Windows.Forms.Padding(12);
            this.mainLayout.RowCount = 5;
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54F));
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.mainLayout.Size = new System.Drawing.Size(900, 560);
            this.mainLayout.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(15, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(870, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "CREATE DELIVERY ORDER";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblInstruction
            // 
            this.lblInstruction.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblInstruction.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F);
            this.lblInstruction.ForeColor = System.Drawing.Color.White;
            this.lblInstruction.Location = new System.Drawing.Point(15, 52);
            this.lblInstruction.Name = "lblInstruction";
            this.lblInstruction.Size = new System.Drawing.Size(870, 38);
            this.lblInstruction.TabIndex = 1;
            this.lblInstruction.Text = "Select a Sale Delivery Schedule, then enter the Delivery Order No.";
            this.lblInstruction.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // schedulesGrid
            // 
            this.schedulesGrid.AllowUserToAddRows = false;
            this.schedulesGrid.AllowUserToDeleteRows = false;
            this.schedulesGrid.AllowUserToOrderColumns = true;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            this.schedulesGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.schedulesGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.schedulesGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.schedulesGrid.ColumnHeadersHeight = 34;
            this.schedulesGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.schedulesGrid.EnableHeadersVisualStyles = false;
            this.schedulesGrid.Location = new System.Drawing.Point(15, 93);
            this.schedulesGrid.MultiSelect = false;
            this.schedulesGrid.Name = "schedulesGrid";
            this.schedulesGrid.ReadOnly = true;
            this.schedulesGrid.RowHeadersVisible = false;
            this.schedulesGrid.RowHeadersWidth = 51;
            this.schedulesGrid.RowTemplate.Height = 28;
            this.schedulesGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.schedulesGrid.Size = new System.Drawing.Size(870, 350);
            this.schedulesGrid.TabIndex = 1;
            // 
            // inputPanel
            // 
            this.inputPanel.BackColor = System.Drawing.Color.Black;
            this.inputPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.inputPanel.Controls.Add(this.lblDeliveryOrderNo);
            this.inputPanel.Controls.Add(this.deliveryOrderNoTextBox);
            this.inputPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.inputPanel.Location = new System.Drawing.Point(15, 449);
            this.inputPanel.Name = "inputPanel";
            this.inputPanel.Size = new System.Drawing.Size(870, 48);
            this.inputPanel.TabIndex = 2;
            // 
            // lblDeliveryOrderNo
            // 
            this.lblDeliveryOrderNo.ForeColor = System.Drawing.Color.White;
            this.lblDeliveryOrderNo.Location = new System.Drawing.Point(12, 12);
            this.lblDeliveryOrderNo.Name = "lblDeliveryOrderNo";
            this.lblDeliveryOrderNo.Size = new System.Drawing.Size(160, 26);
            this.lblDeliveryOrderNo.TabIndex = 0;
            this.lblDeliveryOrderNo.Text = "Delivery Order No.:";
            this.lblDeliveryOrderNo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // deliveryOrderNoTextBox
            // 
            this.deliveryOrderNoTextBox.BackColor = System.Drawing.SystemColors.Info;
            this.deliveryOrderNoTextBox.Location = new System.Drawing.Point(180, 12);
            this.deliveryOrderNoTextBox.MaxLength = 20;
            this.deliveryOrderNoTextBox.Name = "deliveryOrderNoTextBox";
            this.deliveryOrderNoTextBox.Size = new System.Drawing.Size(260, 26);
            this.deliveryOrderNoTextBox.TabIndex = 1;
            // 
            // buttonPanel
            // 
            this.buttonPanel.Controls.Add(this.btnCancel);
            this.buttonPanel.Controls.Add(this.btnCreate);
            this.buttonPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.buttonPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.buttonPanel.Location = new System.Drawing.Point(15, 503);
            this.buttonPanel.Name = "buttonPanel";
            this.buttonPanel.Size = new System.Drawing.Size(870, 42);
            this.buttonPanel.TabIndex = 3;
            this.buttonPanel.WrapContents = false;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Blue;
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(770, 4);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(6, 4, 0, 4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 36);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Back";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnCreate
            // 
            this.btnCreate.BackColor = System.Drawing.Color.Green;
            this.btnCreate.ForeColor = System.Drawing.Color.White;
            this.btnCreate.Location = new System.Drawing.Point(664, 4);
            this.btnCreate.Margin = new System.Windows.Forms.Padding(6, 4, 0, 4);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(100, 36);
            this.btnCreate.TabIndex = 0;
            this.btnCreate.Text = "Create";
            this.btnCreate.UseVisualStyleBackColor = false;
            this.btnCreate.Click += new System.EventHandler(this.CreateButton_Click);
            // 
            // frmDeliveryOrderCreateEditor
            // 
            this.AcceptButton = this.btnCreate;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Black;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(900, 560);
            this.Controls.Add(this.mainLayout);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "frmDeliveryOrderCreateEditor";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Create Delivery Order";
            this.mainLayout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.schedulesGrid)).EndInit();
            this.inputPanel.ResumeLayout(false);
            this.inputPanel.PerformLayout();
            this.buttonPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}
