using RMDWSDesktop.Models;
using RMDWSDesktop.Services;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace RMDWSDesktop
{
    public partial class frmDeliveryOrderDetail : Form
    {
        private readonly string deliveryOrderNo;
        private readonly string connectionString;
        private readonly DeliveryOrderService deliveryOrderService;
        private List<DeliveryOrderReportModel> deliveryOrderRows;

        internal event EventHandler RequestClose;

        internal frmDeliveryOrderDetail(string doNo, string connStr, DeliveryOrderService service)
        {
            deliveryOrderNo = doNo;
            connectionString = connStr;
            deliveryOrderService = service ?? throw new ArgumentNullException("service");

            InitializeComponent();

            btnBackToList.Click += (sender, e) => RequestClose?.Invoke(this, EventArgs.Empty);
            btnPreviewPrint.Click += PrintButton_Click;
            btnDeleteItem.Click += DeleteButton_Click;
            btnEditItem.Click += EditButton_Click;
            btnAddItem.Click += AddButton_Click;
            dataGridView1.SelectionChanged += ItemsGrid_SelectionChanged;

            SetButtonEnabledState(btnEditItem, false);
            SetButtonEnabledState(btnDeleteItem, false);
            SetButtonEnabledState(btnPreviewPrint, false);
            LoadDeliveryOrderItems();
        }

        private static void SetButtonEnabledState(Button button, bool enabled)
        {
            button.Enabled = enabled;
            button.ForeColor = enabled ? System.Drawing.Color.White : System.Drawing.Color.Black;
        }

        private void LoadDeliveryOrderItems()
        {
            deliveryOrderRows = deliveryOrderService.GetDeliveryOrderReportRows(connectionString, deliveryOrderNo);
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = deliveryOrderRows;
            ConfigureItemsGridColumns();

            DeliveryOrderReportModel header = deliveryOrderService.GetDeliveryOrderHeader(connectionString, deliveryOrderNo);
            if (header == null && deliveryOrderRows.Count > 0)
            {
                header = deliveryOrderRows[0];
            }

            textBox1.Text = header == null ? deliveryOrderNo : header.DONo;
            textBox4.Text = header == null ? string.Empty : header.DeliveryDate.ToString("d");
            textBox2.Text = header == null ? string.Empty : header.CustomerName;
            textBox5.Text = header == null ? string.Empty : header.LorryNo;
            textBox3.Text = header == null ? string.Empty : header.DriverName;
            textBox6.Text = header == null ? string.Empty : header.ICNo;

            bool hasItems = deliveryOrderRows.Count > 0;
            SetButtonEnabledState(btnEditItem, hasItems);
            SetButtonEnabledState(btnDeleteItem, hasItems);
            SetButtonEnabledState(btnPreviewPrint, hasItems);
        }


        private void ConfigureItemsGridColumns()
        {
            string[] hiddenColumns =
            {
                "DeliveryScheduleMasterID", "DeliveryScheduleDetailID", "DONo",
                "DeliveryDate", "CustomerCode", "CustomerName", "LorryNo", "DriverName", "ICNo"
            };

            foreach (string columnName in hiddenColumns)
            {
                if (dataGridView1.Columns.Contains(columnName))
                {
                    dataGridView1.Columns[columnName].Visible = false;
                }
            }

            if (dataGridView1.Columns.Contains("LineNo"))
            {
                dataGridView1.Columns["LineNo"].HeaderText = "Line No.";
                dataGridView1.Columns["LineNo"].DisplayIndex = 0;
            }
            if (dataGridView1.Columns.Contains("ItemCode"))
                dataGridView1.Columns["ItemCode"].HeaderText = "Item Code";
            if (dataGridView1.Columns.Contains("Description"))
                dataGridView1.Columns["Description"].HeaderText = "Description";
            if (dataGridView1.Columns.Contains("Quantity"))
                dataGridView1.Columns["Quantity"].HeaderText = "Quantity";
            if (dataGridView1.Columns.Contains("Unit"))
                dataGridView1.Columns["Unit"].HeaderText = "Unit";
        }
        private DeliveryOrderReportModel GetSelectedItem()
        {
            return dataGridView1.CurrentRow == null
                ? null
                : dataGridView1.CurrentRow.DataBoundItem as DeliveryOrderReportModel;
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            try
            {
                string scheduleMasterID = deliveryOrderService.GetDeliveryOrderScheduleMasterID(
                    connectionString, deliveryOrderNo);
                if (string.IsNullOrWhiteSpace(scheduleMasterID))
                {
                    MessageBox.Show("The Delivery Order is not linked to a Sale Delivery Schedule.",
                        "Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataTable availableItems = deliveryOrderService.GetAvailableScheduleItems(
                    connectionString, scheduleMasterID, deliveryOrderNo);
                if (availableItems.Rows.Count == 0)
                {
                    MessageBox.Show("There are no unadded schedule items for this Delivery Order.",
                        "Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (var editor = new frmDeliveryOrderItemEditor(availableItems))
                {
                    if (editor.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }

                    bool added = deliveryOrderService.AddDeliveryOrderItem(connectionString,
                        deliveryOrderNo, editor.DeliveryScheduleMasterID, editor.DeliveryScheduleDetailID,
                        editor.Quantity, editor.Unit);
                    if (!added)
                    {
                        MessageBox.Show("The Delivery Order item was not added.", "Delivery Order",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                LoadDeliveryOrderItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not add the Delivery Order item.\r\n" + ex.Message,
                    "Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            DeliveryOrderReportModel selectedItem = GetSelectedItem();
            if (selectedItem == null)
            {
                MessageBox.Show("Select an item first.", "Delivery Order",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var editor = new frmDeliveryOrderItemEditor(selectedItem))
            {
                if (editor.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    bool updated = deliveryOrderService.UpdateDeliveryOrderItem(connectionString,
                        deliveryOrderNo, editor.DeliveryScheduleMasterID, editor.DeliveryScheduleDetailID,
                        editor.Quantity, editor.Unit);
                    if (!updated)
                    {
                        MessageBox.Show("The Delivery Order item was not updated.", "Delivery Order",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    LoadDeliveryOrderItems();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not update the Delivery Order item.\r\n" + ex.Message,
                        "Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            DeliveryOrderReportModel selectedItem = GetSelectedItem();
            if (selectedItem == null)
            {
                MessageBox.Show("Select an item first.", "Delivery Order",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Delete item " + selectedItem.ItemCode + " from Delivery Order " + deliveryOrderNo + "?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                bool deleted = deliveryOrderService.DeleteDeliveryOrderItem(connectionString,
                    deliveryOrderNo, selectedItem.DeliveryScheduleMasterID, selectedItem.DeliveryScheduleDetailID);
                if (!deleted)
                {
                    MessageBox.Show("The Delivery Order item was not deleted.", "Delivery Order",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                LoadDeliveryOrderItems();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete the Delivery Order item.\r\n" + ex.Message,
                    "Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ItemsGrid_SelectionChanged(object sender, EventArgs e)
        {
            bool hasSelection = GetSelectedItem() != null;
            SetButtonEnabledState(btnEditItem, hasSelection);
            SetButtonEnabledState(btnDeleteItem, hasSelection);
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
                MessageBox.Show("Could not open the Delivery Order report.\r\n" + ex.Message,
                    "Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
