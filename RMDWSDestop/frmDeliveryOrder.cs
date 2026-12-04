using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using RMDWSDesktop.Services;

namespace RMDWSDesktop
{
    public partial class frmDeliveryOrder : Form
    {
        private readonly DeliveryOrderService deliveryOrderService = new DeliveryOrderService();
        private DataTable deliveryOrders;
        private Panel deliveryOrderDetailHost;
        private frmDeliveryOrderDetail deliveryOrderDetailView;

        public frmDeliveryOrder()
        {
            InitializeComponent();
            ConfigureDeliveryOrderGrid();
            ConfigureDeliveryOrderItemGrid();
            dgViewDetail.ColumnHeadersDefaultCellStyle = dgView.ColumnHeadersDefaultCellStyle;
            dgViewDetail.DefaultCellStyle = dgView.DefaultCellStyle;
            dgViewDetail.AlternatingRowsDefaultCellStyle = dgView.AlternatingRowsDefaultCellStyle;
        }

        private void ConfigureDeliveryOrderGrid()
        {
            dgView.Columns.Clear();
            dgView.AutoGenerateColumns = false;
            ConfigureGridAppearance(dgView);
            dgView.Columns.Add(CreateSummaryColumn("DONo", "Delivery Order No."));
            dgView.Columns.Add(CreateSummaryColumn("DeliveryDate", "Schedule Date", "d"));
            dgView.Columns.Add(CreateSummaryColumn("Status", "Status"));
            dgView.Columns.Add(CreateSummaryColumn("CustomerName", "Customer"));
            dgView.Columns.Add(CreateSummaryColumn("ItemCount", "Item Count"));
            dgView.Columns.Add(CreateSummaryColumn("LorryNo", "Lorry No."));
            dgView.Columns.Add(CreateSummaryColumn("DriverName", "Driver"));
            dgView.Columns.Add(CreateSummaryColumn("ICNo", "I/C No."));
        }

        private static DataGridViewTextBoxColumn CreateSummaryColumn(string name, string headerText, string format = null)
        {
            var column = new DataGridViewTextBoxColumn
            {
                Name = name,
                DataPropertyName = name,
                HeaderText = headerText,
                ReadOnly = true,
                MinimumWidth = 70,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                SortMode = DataGridViewColumnSortMode.Automatic
            };

            if (!string.IsNullOrEmpty(format))
            {
                column.DefaultCellStyle.Format = format;
            }

            return column;
        }

        private void ConfigureDeliveryOrderItemGrid()
        {
            dgViewDetail.AutoGenerateColumns = false;
            ConfigureGridAppearance(dgViewDetail);
            dgViewDetail.Columns.Clear();
            dgViewDetail.Columns.Add(CreateItemColumn("LineNo", "Line No.", 10F));
            dgViewDetail.Columns.Add(CreateItemColumn("ItemCode", "Item Code", 18F));
            dgViewDetail.Columns.Add(CreateItemColumn("Description", "Description", 42F));
            dgViewDetail.Columns.Add(CreateItemColumn("Quantity", "Quantity", 16F, "N3"));
            dgViewDetail.Columns.Add(CreateItemColumn("Unit", "Unit", 14F));
        }

        private static void ConfigureGridAppearance(DataGridView grid)
        {
            var alternateRows = new DataGridViewCellStyle
            {
                BackColor = System.Drawing.Color.FromArgb(192, 255, 255),
                ForeColor = System.Drawing.Color.Black,
                SelectionBackColor = System.Drawing.Color.FromArgb(192, 255, 255),
                SelectionForeColor = System.Drawing.Color.Black
            };
            var regularRows = new DataGridViewCellStyle
            {
                BackColor = System.Drawing.Color.White,
                ForeColor = System.Drawing.Color.Black,
                SelectionBackColor = System.Drawing.SystemColors.Highlight,
                SelectionForeColor = System.Drawing.SystemColors.HighlightText
            };

            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToOrderColumns = true;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            grid.BackgroundColor = System.Drawing.SystemColors.AppWorkspace;
            grid.ColumnHeadersHeight = 34;
            grid.ColumnHeadersVisible = true;
            grid.EnableHeadersVisualStyles = true;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.RowHeadersWidth = 62;
            grid.RowTemplate.Height = 28;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AlternatingRowsDefaultCellStyle = alternateRows;
            grid.DefaultCellStyle = regularRows;
        }

        private static DataGridViewTextBoxColumn CreateItemColumn(
            string propertyName, string headerText, float fillWeight, string format = null)
        {
            var column = new DataGridViewTextBoxColumn
            {
                Name = propertyName,
                DataPropertyName = propertyName,
                HeaderText = headerText,
                ReadOnly = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = fillWeight,
                SortMode = DataGridViewColumnSortMode.Automatic
            };

            if (!string.IsNullOrEmpty(format))
            {
                column.DefaultCellStyle.Format = format;
            }

            return column;
        }

        private void frmDeliveryOrder_Load(object sender, EventArgs e)
        {
            InitializePeriodSelectors();
            UpdateRowCount(0);
        }

        private void InitializePeriodSelectors()
        {
            cbxYear.Items.Clear();
            int currentYear = DateTime.Today.Year;
            for (int year = 2000; year <= currentYear; year++)
            {
                cbxYear.Items.Add(year.ToString("D4"));
            }

            cbxYear.SelectedItem = currentYear.ToString("D4");
            if (cbxMonth.Items.Count > 0)
            {
                cbxMonth.SelectedItem = DateTime.Today.Month.ToString("D2");
            }

            if (cbxStatus.Items.Count > 0)
            {
                cbxStatus.SelectedIndex = 0;
            }
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            int year;
            int month;
            if (!int.TryParse(cbxYear.Text, out year) || !int.TryParse(cbxMonth.Text, out month) || month < 1 || month > 12)
            {
                MessageBox.Show("Select a valid year and month.", "Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DateTime startDate = new DateTime(year, month, 1);
                DateTime endDate = startDate.AddMonths(1);
                LoadDeliveryOrders(startDate, endDate, true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load Delivery Orders.\r\n" + ex.Message, "Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtKeyword_TextChanged(object sender, EventArgs e)
        {
            ApplyDeliveryOrderFilters();
        }

        private void ApplyDeliveryOrderStatusFilter(DataView view)
        {
            string status = cbxStatus.Visible ? cbxStatus.Text : txtStatus.Text;
            string keyword = txtKeyword.Text.Trim()
                .Replace("'", "''")
                .Replace("[", "[[]")
                .Replace("%", "[%]")
                .Replace("*", "[*]");

            var filters = new System.Collections.Generic.List<string>();
            if (!string.IsNullOrWhiteSpace(status) && !status.Equals("All", StringComparison.OrdinalIgnoreCase))
            {
                filters.Add("[Status] = '" + status.Replace("'", "''").ToUpperInvariant() + "'");
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string[] searchableColumns = { "DONo", "CustomerCode", "CustomerName", "LorryNo", "DriverName", "ICNo" };
                filters.Add("(" + string.Join(" OR ", searchableColumns.Select(name => "[" + name + "] LIKE '%" + keyword + "%'")) + ")");
            }

            view.RowFilter = string.Join(" AND ", filters);
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (deliveryOrders == null)
            {
                MessageBox.Show("Load a year and month first.", "Delivery Order",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                DateTime startDate = new DateTime(int.Parse(txtYear.Text), int.Parse(txtMonth.Text), 1);
                DateTime endDate = startDate.AddMonths(1);
                DataTable availableSchedules = deliveryOrderService.GetAvailableSchedules(
                    Globals.conn, startDate, endDate);

                if (availableSchedules.Rows.Count == 0)
                {
                    MessageBox.Show("There are no Sale Delivery Schedules in this period.",
                        "Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (var editor = new frmDeliveryOrderCreateEditor(availableSchedules))
                {
                    if (editor.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }

                    bool added = deliveryOrderService.CreateDeliveryOrder(Globals.conn,
                        editor.DeliveryOrderNo, editor.DeliveryScheduleMasterID);

                    if (!added)
                    {
                        MessageBox.Show("The Delivery Order was not created.", "Delivery Order",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    OpenDeliveryOrderDetails(editor.DeliveryOrderNo);
                }

                LoadDeliveryOrders(startDate, endDate, true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not create the Delivery Order.\r\n" + ex.Message,
                    "Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDeliveryOrders(DateTime startDate, DateTime endDate, bool clearSearch)
        {
            deliveryOrders = deliveryOrderService.GetDeliveryOrders(Globals.conn, startDate, endDate);
            dgView.DataSource = deliveryOrders.DefaultView;
            dgView.Columns["DONo"].HeaderText = "Delivery Order No.";
            dgView.Columns["DeliveryDate"].HeaderText = "Schedule Date";
            dgView.Columns["Status"].HeaderText = "Status";
            dgView.Columns["CustomerName"].HeaderText = "Customer";
            dgView.Columns["ItemCount"].HeaderText = "Item Count";
            dgView.Columns["LorryNo"].HeaderText = "Lorry No.";
            dgView.Columns["DriverName"].HeaderText = "Driver";
            dgView.Columns["ICNo"].HeaderText = "I/C No.";

            if (clearSearch)
            {
                txtKeyword.Clear();
            }
            else
            {
                txtKeyword_TextChanged(txtKeyword, EventArgs.Empty);
            }

            txtKeyword.Enabled = true;
            btnSelect.Enabled = false;
            btnNext.Enabled = true;
            btnPrint.Enabled = false;
            btnAddItem.Enabled = true;

            cbxYear.Visible = false;
            txtYear.Visible = true;
            txtYear.Text = startDate.Year.ToString("D4");
            cbxMonth.Visible = false;
            txtMonth.Visible = true;
            txtMonth.Text = startDate.Month.ToString("D2");
            txtStatus.Text = cbxStatus.Text;
            cbxStatus.Visible = false;
            txtStatus.Visible = true;
            lblCriterionCaption03.Visible = true;

            ApplyDeliveryOrderFilters();
        }

        private void ApplyDeliveryOrderFilters()
        {
            if (deliveryOrders == null)
            {
                return;
            }

            ApplyDeliveryOrderStatusFilter(deliveryOrders.DefaultView);
            RefreshSelectedDeliveryOrderItems();
            UpdateRowCount(deliveryOrders.DefaultView.Count);
        }

        private void RefreshSelectedDeliveryOrderItems()
        {
            string doNo = dgView.CurrentRow == null
                ? null
                : Convert.ToString(dgView.CurrentRow.Cells["DONo"].Value);

            if (string.IsNullOrWhiteSpace(doNo))
            {
                dgViewDetail.DataSource = null;
                lblDetailCaption.Text = "Delivery Order Items";
                lblDetailRowCount.Text = "Row Count : -";
                btnPrint.Enabled = false;
                return;
            }

            try
            {
                var rows = deliveryOrderService.GetDeliveryOrderReportRows(Globals.conn, doNo);
                dgViewDetail.DataSource = rows;
                lblDetailCaption.Text = "Delivery Order Items : " + doNo;
                lblDetailRowCount.Text = "Row Count : " + rows.Count;
                btnPrint.Enabled = true;
            }
            catch (Exception ex)
            {
                dgViewDetail.DataSource = null;
                lblDetailRowCount.Text = "Row Count : -";
                btnPrint.Enabled = false;
                MessageBox.Show("Could not load Delivery Order items.\r\n" + ex.Message,
                    "Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgView.CurrentRow == null)
            {
                MessageBox.Show("Select a Delivery Order first.", "Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            OpenDeliveryOrderDetails(Convert.ToString(dgView.CurrentRow.Cells["DONo"].Value));
        }

        private void dgView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgView.Columns[e.ColumnIndex].Name == "colViewItems")
            {
                OpenDeliveryOrderDetails(Convert.ToString(dgView.Rows[e.RowIndex].Cells["DONo"].Value));
            }
        }

        private void dgView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                OpenDeliveryOrderDetails(Convert.ToString(dgView.Rows[e.RowIndex].Cells["DONo"].Value));
            }
        }

        private void OpenDeliveryOrderDetails(string doNo)
        {
            if (string.IsNullOrWhiteSpace(doNo))
            {
                MessageBox.Show("The selected row has no DO number.", "Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (deliveryOrderDetailHost != null)
                {
                    return;
                }

                deliveryOrderDetailView = new frmDeliveryOrderDetail(doNo, Globals.conn, deliveryOrderService)
                {
                    TopLevel = false,
                    FormBorderStyle = FormBorderStyle.None,
                    ShowInTaskbar = false,
                    Dock = DockStyle.Fill
                };
                deliveryOrderDetailView.RequestClose += DeliveryOrderDetailView_RequestClose;

                deliveryOrderDetailHost = new Panel
                {
                    Location = pnlCriterion.Location,
                    Size = new System.Drawing.Size(pnlCriterion.Width, pnlDetail.Bottom - pnlCriterion.Top),
                    Anchor = pnlList.Anchor,
                    BackColor = pnlList.BackColor
                };
                deliveryOrderDetailHost.Controls.Add(deliveryOrderDetailView);
                deliveryOrderDetailView.Show();

                pnlCriterion.Visible = false;
                pnlList.Visible = false;
                pnlDetail.Visible = false;
                btnAddItem.Visible = false;
                btnPrint.Visible = false;
                btnClose.Visible = false;
                Controls.Add(deliveryOrderDetailHost);
                deliveryOrderDetailHost.BringToFront();
                lblFunction.BringToFront();
            }
            catch (Exception ex)
            {
                if (deliveryOrderDetailHost != null)
                {
                    deliveryOrderDetailHost.Dispose();
                    deliveryOrderDetailHost = null;
                }
                if (deliveryOrderDetailView != null)
                {
                    deliveryOrderDetailView.Dispose();
                    deliveryOrderDetailView = null;
                }
                MessageBox.Show("Could not open Delivery Order details.\r\n" + ex.Message, "Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeliveryOrderDetailView_RequestClose(object sender, EventArgs e)
        {
            if (deliveryOrderDetailView != null)
            {
                deliveryOrderDetailView.RequestClose -= DeliveryOrderDetailView_RequestClose;
                deliveryOrderDetailView.Dispose();
                deliveryOrderDetailView = null;
            }

            if (deliveryOrderDetailHost != null)
            {
                Controls.Remove(deliveryOrderDetailHost);
                deliveryOrderDetailHost.Dispose();
                deliveryOrderDetailHost = null;
            }

            pnlCriterion.Visible = true;
            pnlList.Visible = true;
            pnlDetail.Visible = true;
            btnAddItem.Visible = true;
            btnPrint.Visible = true;
            btnClose.Visible = true;
            DateTime startDate = new DateTime(int.Parse(txtYear.Text), int.Parse(txtMonth.Text), 1);
            LoadDeliveryOrders(startDate, startDate.AddMonths(1), false);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            dgView.DataSource = null;
            dgViewDetail.DataSource = null;
            deliveryOrders = null;
            txtKeyword.Clear();
            txtKeyword.Enabled = false;
            btnSelect.Enabled = true;
            btnNext.Enabled = false;
            btnPrint.Enabled = false;
            btnAddItem.Enabled = false;
            btnClose.Enabled = true;

            cbxYear.Visible = true;
            txtYear.Visible = false;
            txtYear.Clear();
            cbxMonth.Visible = true;
            txtMonth.Visible = false;
            txtMonth.Clear();
            cbxStatus.Visible = true;
            txtStatus.Visible = false;
            txtStatus.Clear();
            dgViewDetail.DataSource = null;
            lblDetailRowCount.Text = "Row Count : -";

            UpdateRowCount(0);
        }

        private void dgView_SelectionChanged(object sender, EventArgs e)
        {
            RefreshSelectedDeliveryOrderItems();
        }

        private void lblFunction_Click(object sender, EventArgs e)
        {
            // The title label is decorative.
        }

        private void UpdateRowCount(int count)
        {
            lblRowCount.Text = count > 0 ? "Row Count : " + count : "Row Count : -";
        }

        private void cbxYear_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbxMonth_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbxStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyDeliveryOrderFilters();
        }

        private void lblCriterionCaption01_Click(object sender, EventArgs e)
        {

        }

        private void dgViewDetail_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
