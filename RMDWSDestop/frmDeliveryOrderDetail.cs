using RMDWSDesktop.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace RMDWSDesktop
{
    public class frmDeliveryOrderDetail : Form
    {
        private readonly List<DeliveryOrderReportModel> deliveryOrderRows;

        public frmDeliveryOrderDetail(string doNo, List<DeliveryOrderReportModel> rows)
        {
            deliveryOrderRows = rows ?? new List<DeliveryOrderReportModel>();

            Text = "Delivery Order Details";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(900, 550);
            Size = new Size(1200, 700);

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(12)
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 105));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));

            DeliveryOrderReportModel header = deliveryOrderRows.Count > 0 ? deliveryOrderRows[0] : null;
            var headerLabel = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font(Font, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Text = header == null
                    ? "Delivery Order No.: " + doNo
                    : "Delivery Order No.: " + header.DONo + Environment.NewLine
                      + "Date: " + header.DeliveryDate.ToString("d")
                      + "     Customer: " + header.CustomerName + Environment.NewLine
                      + "Lorry No.: " + header.LorryNo
                      + "     Driver: " + header.DriverName
                      + "     I/C No.: " + header.ICNo
            };

            var itemsGrid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            AddColumn(itemsGrid, "LineNo", "Line", "LineNo", 55);
            AddColumn(itemsGrid, "ItemCode", "Item", "ItemCode", 100);
            AddColumn(itemsGrid, "Description", "Description", "Description", 300);
            AddColumn(itemsGrid, "Quantity", "Quantity", "Quantity", 100, "0.###");
            AddColumn(itemsGrid, "Unit", "Unit", "Unit", 70);
            itemsGrid.DataSource = deliveryOrderRows;

            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false
            };
            var closeButton = new Button
            {
                Text = "Close",
                Width = 110,
                Height = 34,
                DialogResult = DialogResult.Cancel
            };
            closeButton.Click += (sender, e) => Close();

            var printButton = new Button
            {
                Text = "Preview / Print Delivery Order",
                Width = 230,
                Height = 34
            };
            printButton.Click += PrintButton_Click;

            buttonPanel.Controls.Add(closeButton);
            buttonPanel.Controls.Add(printButton);

            layout.Controls.Add(headerLabel, 0, 0);
            layout.Controls.Add(itemsGrid, 0, 1);
            layout.Controls.Add(buttonPanel, 0, 2);
            Controls.Add(layout);

            AcceptButton = printButton;
            CancelButton = closeButton;
        }

        private static void AddColumn(DataGridView grid, string name, string headerText, string propertyName, int minimumWidth, string format = null)
        {
            var column = new DataGridViewTextBoxColumn
            {
                Name = name,
                DataPropertyName = propertyName,
                HeaderText = headerText,
                MinimumWidth = minimumWidth,
                ReadOnly = true,
                FillWeight = minimumWidth
            };

            if (!string.IsNullOrEmpty(format))
            {
                column.DefaultCellStyle.Format = format;
            }

            grid.Columns.Add(column);
        }

        private void PrintButton_Click(object sender, EventArgs e)
        {
            try
            {
                using (var reportViewer = new frmCrystalReportViewer(deliveryOrderRows))
                {
                    reportViewer.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open the Delivery Order report.\r\n" + ex.Message, "Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // frmDeliveryOrderDetail
            // 
            this.ClientSize = new System.Drawing.Size(840, 373);
            this.Name = "frmDeliveryOrderDetail";
            this.ResumeLayout(false);

        }
    }
}
