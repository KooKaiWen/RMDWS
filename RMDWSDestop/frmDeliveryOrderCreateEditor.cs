using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace RMDWSDesktop
{
    internal sealed class frmDeliveryOrderCreateEditor : Form
    {
        private readonly DataGridView schedulesGrid;
        private readonly TextBox deliveryOrderNoTextBox;

        public string DeliveryOrderNo { get; private set; }
        public string DeliveryScheduleMasterID { get; private set; }

        public frmDeliveryOrderCreateEditor(DataTable schedules)
        {
            Text = "Create Delivery Order";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(720, 430);
            Size = new Size(900, 560);
            ShowInTaskbar = false;

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(12)
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

            var instruction = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font(Font, FontStyle.Bold),
                Text = "Select one Sale Delivery Schedule, then enter the Delivery Order No."
            };

            schedulesGrid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoGenerateColumns = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                DataSource = schedules
            };
            HideColumn("CustomerCode");
            SetColumnHeader("DeliveryScheduleMasterID", "Document No.");
            SetColumnHeader("DeliveryDate", "Schedule Date");
            SetColumnHeader("CustomerName", "Customer");
            if (schedulesGrid.Rows.Count > 0)
            {
                schedulesGrid.Rows[0].Selected = true;
            }

            var inputPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Padding = new Padding(0, 10, 0, 0)
            };
            inputPanel.Controls.Add(new Label
            {
                Text = "Delivery Order No.:",
                AutoSize = true,
                Margin = new Padding(0, 7, 8, 0)
            });
            deliveryOrderNoTextBox = new TextBox { Width = 240, MaxLength = 20 };
            inputPanel.Controls.Add(deliveryOrderNoTextBox);

            var buttons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false
            };
            var cancelButton = new Button { Text = "Cancel", Width = 100, Height = 34, DialogResult = DialogResult.Cancel };
            cancelButton.Click += (sender, e) => Close();
            var createButton = new Button { Text = "Create", Width = 100, Height = 34 };
            createButton.Click += CreateButton_Click;
            buttons.Controls.Add(cancelButton);
            buttons.Controls.Add(createButton);

            layout.Controls.Add(instruction, 0, 0);
            layout.Controls.Add(schedulesGrid, 0, 1);
            layout.Controls.Add(inputPanel, 0, 2);
            layout.Controls.Add(buttons, 0, 3);
            Controls.Add(layout);
            AcceptButton = createButton;
            CancelButton = cancelButton;
        }

        private void HideColumn(string name)
        {
            if (schedulesGrid.Columns.Contains(name)) schedulesGrid.Columns[name].Visible = false;
        }

        private void SetColumnHeader(string name, string caption)
        {
            if (schedulesGrid.Columns.Contains(name)) schedulesGrid.Columns[name].HeaderText = caption;
        }

        private void CreateButton_Click(object sender, EventArgs e)
        {
            string doNo = deliveryOrderNoTextBox.Text.Trim();
            DataGridViewRow selectedRow = schedulesGrid.CurrentRow;
            DataRowView selectedSchedule = selectedRow == null ? null : selectedRow.DataBoundItem as DataRowView;

            if (selectedSchedule == null)
            {
                MessageBox.Show("Select a Sale Delivery Schedule first.", "Delivery Order",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (doNo.Length == 0)
            {
                MessageBox.Show("Enter a Delivery Order No.", "Delivery Order",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                deliveryOrderNoTextBox.Focus();
                return;
            }

            DeliveryOrderNo = doNo;
            DeliveryScheduleMasterID = Convert.ToString(selectedSchedule["DeliveryScheduleMasterID"]);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
