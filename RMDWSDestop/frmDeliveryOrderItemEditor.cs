using RMDWSDesktop.Models;
using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace RMDWSDesktop
{
    internal class frmDeliveryOrderItemEditor : Form
    {
        private readonly bool isEdit;
        private readonly string existingMasterID;
        private readonly string existingDetailID;
        private DataGridView scheduleItemsGrid;
        private Label itemDescriptionLabel;
        private TextBox txtQuantity;
        private TextBox txtUnit;

        public string DeliveryScheduleMasterID { get; private set; }
        public string DeliveryScheduleDetailID { get; private set; }
        public decimal Quantity { get; private set; }
        public string Unit { get; private set; }

        public frmDeliveryOrderItemEditor(DataTable availableItems)
        {
            InitializeEditor(availableItems, null);
        }

        public frmDeliveryOrderItemEditor(DeliveryOrderReportModel item)
        {
            if (item == null)
            {
                throw new ArgumentNullException("item");
            }

            isEdit = true;
            existingMasterID = item.DeliveryScheduleMasterID;
            existingDetailID = item.DeliveryScheduleDetailID;
            InitializeEditor(null, item);
        }

        private void InitializeEditor(DataTable availableItems, DeliveryOrderReportModel existingItem)
        {
            Text = isEdit ? "Edit Delivery Order Item" : "Add Delivery Order Item";
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(760, 480);
            Size = new Size(980, 620);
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
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));

            itemDescriptionLabel = new Label
            {
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font(Font, FontStyle.Bold),
                Text = isEdit
                    ? "Update the actual shipped quantity and unit for this item."
                    : "Select an item from this Delivery Order's Sale Delivery Schedule."
            };

            scheduleItemsGrid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoGenerateColumns = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            Control scheduleSelectionControl = scheduleItemsGrid;
            if (isEdit)
            {
                scheduleItemsGrid.Visible = false;
                scheduleSelectionControl = new Label
                {
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(16),
                    Text = "Delivery Order No.: " + existingItem.DONo + Environment.NewLine
                        + "Date: " + existingItem.DeliveryDate.ToString("d") + Environment.NewLine
                        + "Customer: " + existingItem.CustomerName + Environment.NewLine
                        + "Item: " + existingItem.ItemCode + " - " + existingItem.Description
                };
            }
            else
            {
                ConfigureScheduleItemsGrid(availableItems);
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
                Text = "Actual shipped quantity:",
                AutoSize = true,
                Margin = new Padding(0, 7, 8, 0)
            });

            txtQuantity = new TextBox
            {
                Width = 150,
                MaxLength = 20,
                Text = isEdit ? existingItem.Quantity.ToString("0.###", CultureInfo.CurrentCulture) : string.Empty
            };
            inputPanel.Controls.Add(txtQuantity);

            inputPanel.Controls.Add(new Label
            {
                Text = "Unit:",
                AutoSize = true,
                Margin = new Padding(24, 7, 8, 0)
            });

            txtUnit = new TextBox
            {
                Width = 180,
                MaxLength = 20,
                Text = isEdit ? existingItem.Unit : string.Empty
            };
            inputPanel.Controls.Add(txtUnit);

            var buttonPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false
            };

            var cancelButton = new Button
            {
                Text = "Cancel",
                Width = 110,
                Height = 34,
                DialogResult = DialogResult.Cancel
            };
            cancelButton.Click += (sender, e) => Close();

            var saveButton = new Button
            {
                Text = isEdit ? "Save Changes" : "Add Item",
                Width = 130,
                Height = 34
            };
            saveButton.Click += SaveButton_Click;

            buttonPanel.Controls.Add(cancelButton);
            buttonPanel.Controls.Add(saveButton);

            layout.Controls.Add(itemDescriptionLabel, 0, 0);
            layout.Controls.Add(scheduleSelectionControl, 0, 1);
            layout.Controls.Add(inputPanel, 0, 2);
            layout.Controls.Add(buttonPanel, 0, 3);
            Controls.Add(layout);

            AcceptButton = saveButton;
            CancelButton = cancelButton;
        }

        private void ConfigureScheduleItemsGrid(DataTable availableItems)
        {
            scheduleItemsGrid.DataSource = availableItems;

            HideColumn("DeliveryScheduleMasterID");
            HideColumn("DeliveryScheduleDetailID");
            HideColumn("CustomerCode");

            SetColumnHeader("PurchaseOrderNo", "PO No.");
            SetColumnHeader("DeliveryDate", "Delivery Date");
            SetColumnHeader("CustomerName", "Customer");
            SetColumnHeader("ItemCode", "Item Code");
            SetColumnHeader("Description", "Description");

            if (scheduleItemsGrid.Rows.Count > 0)
            {
                scheduleItemsGrid.Rows[0].Selected = true;
            }
        }

        private void HideColumn(string name)
        {
            if (scheduleItemsGrid.Columns.Contains(name))
            {
                scheduleItemsGrid.Columns[name].Visible = false;
            }
        }

        private void SetColumnHeader(string name, string headerText)
        {
            if (scheduleItemsGrid.Columns.Contains(name))
            {
                scheduleItemsGrid.Columns[name].HeaderText = headerText;
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            decimal quantity;
            string unit = txtUnit.Text.Trim();

            if (!decimal.TryParse(txtQuantity.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out quantity)
                || quantity <= 0
                || decimal.Round(quantity, 3) != quantity)
            {
                MessageBox.Show("Enter a quantity greater than zero with no more than 3 decimal places.",
                    "Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantity.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(unit) || unit.Length > 20)
            {
                MessageBox.Show("Enter a unit (up to 20 characters).", "Delivery Order",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUnit.Focus();
                return;
            }

            if (isEdit)
            {
                DeliveryScheduleMasterID = existingMasterID;
                DeliveryScheduleDetailID = existingDetailID;
            }
            else
            {
                DataGridViewRow selectedRow = scheduleItemsGrid.CurrentRow;
                if (selectedRow == null || selectedRow.DataBoundItem == null)
                {
                    MessageBox.Show("Select a schedule item first.", "Delivery Order",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var row = selectedRow.DataBoundItem as DataRowView;
                if (row == null)
                {
                    MessageBox.Show("The selected schedule item could not be read.", "Delivery Order",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DeliveryScheduleMasterID = Convert.ToString(row["DeliveryScheduleMasterID"]);
                DeliveryScheduleDetailID = Convert.ToString(row["DeliveryScheduleDetailID"]);
            }

            Quantity = quantity;
            Unit = unit;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
