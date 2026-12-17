using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Globalization;
using RMDWSDesktop.Models;
using RMDWSDesktop.Services;

namespace RMDWSDesktop
{
    public partial class frmDeliveryOrder : Form
    {
        private readonly DeliveryOrderService deliveryOrderService = new DeliveryOrderService();
        private DataTable deliveryOrders;
        private DataTable issueTickets;
        private string currentDeliveryOrderNo;
        private int currentDeliveryOrderVersion;
        private string pendingReuseDONo;
        private int? pendingReuseFromVersionNo;
        private List<DeliveryOrderReportModel> currentDeliveryOrderRows;
        private bool editingDeliveryOrderItem;
        private bool currentDeliveryOrderCancelled;
        private string editingMasterID;
        private string editingDetailID;

        public frmDeliveryOrder()
        {
            InitializeComponent();
            btnAddItem.Enabled = true;
            ConfigureDeliveryOrderGrid();
            ConfigureDeliveryOrderItemGrid();
            ConfigureWorkflowGrids();
            dgvCreateSchedules.CurrentCellDirtyStateChanged += dgvCreateSchedules_CurrentCellDirtyStateChanged;
            dgvCreateSchedules.CellBeginEdit += dgvCreateSchedules_CellBeginEdit;
            dgView.CellFormatting += dgView_CellFormatting;
            dgView.CellPainting += dgView_CellPainting;
            lblActualUnit.Visible = false;
            txtActualUnit.Visible = false;
            dgViewDetail.ColumnHeadersDefaultCellStyle = dgView.ColumnHeadersDefaultCellStyle;
            dgViewDetail.DefaultCellStyle = dgView.DefaultCellStyle;
            dgViewDetail.AlternatingRowsDefaultCellStyle = dgView.AlternatingRowsDefaultCellStyle;
        }

        private void ConfigureWorkflowGrids()
        {
            ConfigureGridAppearance(dgvCreateSchedules);
            dgvCreateSchedules.AutoGenerateColumns = true;
            ConfigureGridAppearance(dgvAvailableItems);
            dgvAvailableItems.AutoGenerateColumns = true;
            ConfigureGridAppearance(dgvOrderItems);
            dgvOrderItems.AutoGenerateColumns = true;
            SetButtonEnabledState(btnOrderItemEdit, false);
            SetButtonEnabledState(btnOrderItemDelete, false);
            SetButtonEnabledState(btnOrderPreview, false);
            dgvOrderItems.SelectionChanged += dgvOrderItems_SelectionChanged;
            ConfigureGridAppearance(dgvCancelDOItems);
            dgvCancelDOItems.AutoGenerateColumns = true;
        }

        private void ConfigureDeliveryOrderGrid()
        {
            dgView.Columns.Clear();
            dgView.AutoGenerateColumns = false;
            ConfigureGridAppearance(dgView);
            dgView.Columns.Add(CreateSummaryColumn("DONo", "Delivery Order No."));
            var versionColumn = CreateSummaryColumn("VersionNo", "Version");
            versionColumn.Visible = false;
            dgView.Columns.Add(versionColumn);
            dgView.Columns.Add(CreateSummaryColumn("DeliveryDate", "Ticket Date", "dd/MM/yyyy"));
            dgView.Columns["DONo"].Frozen = true;
            dgView.Columns["VersionNo"].Frozen = true;
            dgView.Columns["DeliveryDate"].Frozen = true;
            dgView.Columns.Add(CreateSummaryColumn("WeightTickets", "Weight Ticket"));
            dgView.Columns.Add(CreateSummaryColumn("Status", "Status"));
            dgView.Columns.Add(CreateSummaryColumn("CustomerCode", "Customer Code"));
            dgView.Columns.Add(CreateSummaryColumn("CustomerName", "Customer Name"));
            dgView.Columns.Add(CreateSummaryColumn("TransporterCode", "Transporter Code"));
            dgView.Columns.Add(CreateSummaryColumn("TransporterName", "Transporter Name"));
            dgView.Columns.Add(CreateSummaryColumn("LorryNo", "Vehicle No."));
            dgView.Columns.Add(CreateSummaryColumn("DriverName", "Driver Name"));
            dgView.Columns.Add(CreateSummaryColumn("DriverContactNo", "Driver Contact No."));
            dgView.Columns.Add(CreateSummaryColumn("ICNo", "Driver NRIC"));
            dgView.Columns.Add(CreateSummaryColumn("CreatedOn", "Created On", "dd/MM/yyyy"));
            dgView.Columns.Add(CreateSummaryColumn("CreatedBy", "Created By"));
            dgView.Columns.Add(CreateSummaryColumn("CancelledOn", "Cancelled On", "dd/MM/yyyy HH:mm"));
            var isCancelledColumn = CreateSummaryColumn("IsCancelled", "Is Cancelled");
            isCancelledColumn.Visible = false;
            dgView.Columns.Add(isCancelledColumn);
            var cancellationReasonColumn = CreateSummaryColumn("CancellationReason", "Cancellation Reason");
            cancellationReasonColumn.Visible = false;
            dgView.Columns.Add(cancellationReasonColumn);
            var canReuseColumn = CreateSummaryColumn("CanReuseDO", "Can Reuse");
            canReuseColumn.Visible = false;
            dgView.Columns.Add(canReuseColumn);
            var reuseColumn = new DataGridViewButtonColumn
            {
                Name = "colReuseDO",
                HeaderText = string.Empty,
                Text = "Reuse",
                Frozen = true,
                UseColumnTextForButtonValue = false,
                ReadOnly = true,
                Width = 80,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            };
            reuseColumn.DefaultCellStyle.BackColor = System.Drawing.Color.Blue;
            reuseColumn.DefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgView.Columns.Insert(0, reuseColumn);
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
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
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
            dgViewDetail.Columns.Add(CreateItemColumn("Quantity", "Quantity (KG)", 16F, "0.###"));
        }

        private static void ConfigureGridAppearance(DataGridView grid)
        {
            var alternateRows = new DataGridViewCellStyle
            {
                BackColor = System.Drawing.Color.FromArgb(192, 255, 255),
                ForeColor = System.Drawing.Color.Black,
                SelectionBackColor = System.Drawing.SystemColors.Highlight,
                SelectionForeColor = System.Drawing.SystemColors.HighlightText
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
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            grid.BackgroundColor = System.Drawing.SystemColors.AppWorkspace;
            grid.ColumnHeadersHeight = 34;
            grid.ColumnHeadersVisible = true;
            grid.EnableHeadersVisualStyles = true;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.RowHeadersWidth = 62;
            grid.ScrollBars = ScrollBars.Both;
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
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells,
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
            string[] searchableColumns =
            {
                "DONo", "WeightTickets", "CustomerCode", "CustomerName", "TransporterCode", "TransporterName",
                "LorryNo", "DriverName", "DriverContactNo", "ICNo", "CreatedBy"
            };
                filters.Add("(" + string.Join(" OR ", searchableColumns.Select(name => "[" + name + "] LIKE '%" + keyword + "%'")) + ")");
            }

            view.RowFilter = string.Join(" AND ", filters);
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            pendingReuseDONo = null;
            pendingReuseFromVersionNo = null;
            dtpIssueDateFrom.Value = DateTime.Today;
            LoadIssueTickets(dtpIssueDateFrom.Value, null, null);
            RefreshNextDeliveryOrderNoPreview();
            ShowWorkflowPanel(pnlCreate);
        }

        private void btnCreateBack_Click(object sender, EventArgs e)
        {
            ShowBaseList();
        }

        private void btnIssueFilter_Click(object sender, EventArgs e)
        {
            LoadIssueTickets(dtpIssueDateFrom.Value,
                Convert.ToString(cbxIssueCustomer.SelectedValue),
                Convert.ToString(cbxIssueVehicle.SelectedValue));
        }

        private void LoadIssueTickets(DateTime date, string selectedCustomerCode, string selectedVehicleNo)
        {
            try
            {
                issueTickets = deliveryOrderService.GetWeightTicketsForIssue(
                    Globals.conn, date.Date, date.Date);
                issueTickets.Columns.Add("IsSelected", typeof(bool));
                foreach (DataRow row in issueTickets.Rows)
                {
                    row["IsSelected"] = Convert.ToBoolean(row["CanIssue"]);
                }

                issueTickets.DefaultView.RowFilter = "[ActiveDeliveryOrderNo] IS NULL";
                DataTable customerOptions = issueTickets.DefaultView.ToTable(true, "CustomerCode", "CustomerName");
                issueTickets.DefaultView.RowFilter = string.Empty;
                DataRow blankCustomer = customerOptions.NewRow();
                blankCustomer["CustomerCode"] = string.Empty;
                blankCustomer["CustomerName"] = string.Empty;
                customerOptions.Rows.InsertAt(blankCustomer, 0);

                cbxIssueCustomer.SelectedIndexChanged -= cbxIssueCustomer_SelectedIndexChanged;
                cbxIssueCustomer.DataSource = customerOptions;
                cbxIssueCustomer.DisplayMember = "CustomerName";
                cbxIssueCustomer.ValueMember = "CustomerCode";
                if (!string.IsNullOrWhiteSpace(selectedCustomerCode)
                    && customerOptions.Rows.Cast<DataRow>().Any(row =>
                        string.Equals(Convert.ToString(row["CustomerCode"]), selectedCustomerCode, StringComparison.OrdinalIgnoreCase)))
                {
                    cbxIssueCustomer.SelectedValue = selectedCustomerCode;
                }
                else
                {
                    cbxIssueCustomer.SelectedIndex = customerOptions.Rows.Count > 1 ? 1 : 0;
                }
                cbxIssueCustomer.SelectedIndexChanged += cbxIssueCustomer_SelectedIndexChanged;

                LoadIssueVehicleOptions(selectedVehicleNo);

                ConfigureIssueSchedulesGrid();
                ApplyIssueCustomerFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load Weight Tickets for the selected date.\r\n" + ex.Message,
                    "Issue Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureIssueSchedulesGrid()
        {
            dgvCreateSchedules.DataSource = null;
            dgvCreateSchedules.Columns.Clear();
            dgvCreateSchedules.AutoGenerateColumns = false;
            dgvCreateSchedules.ReadOnly = false;

            dgvCreateSchedules.Columns.Add(new DataGridViewCheckBoxColumn
            {
                Name = "colSelectTicket",
                DataPropertyName = "IsSelected",
                HeaderText = "Select",
                Width = 65,
                ReadOnly = false,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });
            dgvCreateSchedules.Columns.Add(CreateSummaryColumn("TicketNo", "Weight Ticket No."));
            dgvCreateSchedules.Columns.Add(CreateSummaryColumn("TicketDate", "Ticket Date", "dd/MM/yyyy"));
            dgvCreateSchedules.Columns.Add(CreateSummaryColumn("PurchaseOrderNo", "PO No."));
            dgvCreateSchedules.Columns.Add(CreateSummaryColumn("VehicleNo", "Vehicle No."));
            dgvCreateSchedules.Columns.Add(CreateSummaryColumn("DriverName", "Driver Name"));
            dgvCreateSchedules.Columns.Add(CreateSummaryColumn("ItemCode", "Item Code"));
            dgvCreateSchedules.Columns.Add(CreateSummaryColumn("Description", "Description"));
            dgvCreateSchedules.Columns.Add(CreateSummaryColumn("NetWeight", "Net Weight (KG)", "N3"));
            HideGridColumn(dgvCreateSchedules, "CanIssue");
            HideGridColumn(dgvCreateSchedules, "DeliveryScheduleDetailID");
            HideGridColumn(dgvCreateSchedules, "DeliveryDate");
            dgvCreateSchedules.DataSource = issueTickets.DefaultView;
            foreach (DataGridViewRow gridRow in dgvCreateSchedules.Rows)
            {
                DataRowView ticket = gridRow.DataBoundItem as DataRowView;
                bool canIssue = ticket != null && Convert.ToBoolean(ticket["CanIssue"]);
                gridRow.Cells["colSelectTicket"].ReadOnly = !canIssue;
            }
        }

        private void ApplyIssueCustomerFilter()
        {
            if (issueTickets == null)
            {
                return;
            }

            string customerCode = Convert.ToString(cbxIssueCustomer.SelectedValue);
            string vehicleNo = Convert.ToString(cbxIssueVehicle.SelectedValue);
            string customerFilter = "[ActiveDeliveryOrderNo] IS NULL";
            if (!string.IsNullOrWhiteSpace(customerCode))
            {
                customerFilter += " AND [CustomerCode] = '" + customerCode.Replace("'", "''") + "'";
            }
            if (!string.IsNullOrWhiteSpace(vehicleNo))
            {
                customerFilter += " AND [VehicleNo] = '" + vehicleNo.Replace("'", "''") + "'";
            }
            issueTickets.DefaultView.RowFilter = customerFilter;
            dgvCreateSchedules.DataSource = issueTickets.DefaultView;
        }

        private void cbxIssueCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadIssueVehicleOptions(null);
            ApplyIssueCustomerFilter();
        }

        private void LoadIssueVehicleOptions(string selectedVehicleNo)
        {
            var vehicles = new DataTable();
            vehicles.Columns.Add("VehicleNo", typeof(string));
            var seenVehicles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string selectedCustomerCode = Convert.ToString(cbxIssueCustomer.SelectedValue);
            foreach (DataRow ticket in issueTickets.Rows)
            {
                if (ticket["ActiveDeliveryOrderNo"] != DBNull.Value
                    && !string.IsNullOrWhiteSpace(Convert.ToString(ticket["ActiveDeliveryOrderNo"])))
                    continue;
                if (!string.IsNullOrWhiteSpace(selectedCustomerCode)
                    && !string.Equals(Convert.ToString(ticket["CustomerCode"]), selectedCustomerCode, StringComparison.OrdinalIgnoreCase))
                    continue;

                string vehicleNo = Convert.ToString(ticket["VehicleNo"]).Trim();
                if (!string.IsNullOrWhiteSpace(vehicleNo) && seenVehicles.Add(vehicleNo))
                    vehicles.Rows.Add(vehicleNo);
            }

            DataRow blankVehicle = vehicles.NewRow();
            blankVehicle["VehicleNo"] = string.Empty;
            vehicles.Rows.InsertAt(blankVehicle, 0);

            cbxIssueVehicle.SelectedIndexChanged -= cbxIssueVehicle_SelectedIndexChanged;
            cbxIssueVehicle.DataSource = vehicles;
            cbxIssueVehicle.DisplayMember = "VehicleNo";
            cbxIssueVehicle.ValueMember = "VehicleNo";
            if (!string.IsNullOrWhiteSpace(selectedVehicleNo)
                && vehicles.Rows.Cast<DataRow>().Any(row =>
                    string.Equals(Convert.ToString(row["VehicleNo"]), selectedVehicleNo, StringComparison.OrdinalIgnoreCase)))
            {
                cbxIssueVehicle.SelectedValue = selectedVehicleNo;
            }
            else
            {
                cbxIssueVehicle.SelectedIndex = vehicles.Rows.Count > 1 ? 1 : 0;
            }
            cbxIssueVehicle.SelectedIndexChanged += cbxIssueVehicle_SelectedIndexChanged;
        }

        private void cbxIssueVehicle_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyIssueCustomerFilter();
        }

        private void dgvCreateSchedules_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvCreateSchedules.IsCurrentCellDirty
                && dgvCreateSchedules.CurrentCell is DataGridViewCheckBoxCell)
            {
                dgvCreateSchedules.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dgvCreateSchedules_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (e.RowIndex < 0 || dgvCreateSchedules.Columns[e.ColumnIndex].Name != "colSelectTicket")
            {
                return;
            }

            DataRowView ticketRow = dgvCreateSchedules.Rows[e.RowIndex].DataBoundItem as DataRowView;
            e.Cancel = ticketRow == null || !Convert.ToBoolean(ticketRow["CanIssue"]);
        }

        private void RefreshNextDeliveryOrderNoPreview()
        {
            if (!string.IsNullOrWhiteSpace(pendingReuseDONo))
            {
                lblCreateDONo.Text = "Reuse DO No.:";
                txtCreateDONo.Text = pendingReuseDONo;
                return;
            }

            lblCreateDONo.Text = "Next DO No.:";
            try
            {
                txtCreateDONo.Text = deliveryOrderService.GetNextDeliveryOrderNo(
                    Globals.conn, ConfigurationManager.AppSettings["DeliveryOrderLastUsedNo"]);
            }
            catch (InvalidOperationException)
            {
                txtCreateDONo.Text = "Config required";
            }
            catch
            {
                txtCreateDONo.Text = "Unavailable";
            }
        }

        private void btnCreateSubmit_Click(object sender, EventArgs e)
        {
            if (issueTickets == null)
            {
                MessageBox.Show("Load the Weight Tickets for a date first.", "Issue Delivery Order",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            dgvCreateSchedules.EndEdit();
            var selectedGroups = new List<DeliveryOrderIssueGroup>();
            var groupsByCustomerVehicle = new Dictionary<string, DeliveryOrderIssueGroup>(StringComparer.OrdinalIgnoreCase);
            int selectedTicketCount = 0;
            foreach (DataGridViewRow gridRow in dgvCreateSchedules.Rows)
            {
                DataRowView ticketView = gridRow.DataBoundItem as DataRowView;
                if (ticketView == null) continue;
                DataRow ticket = ticketView.Row;
                if (ticket["IsSelected"] == DBNull.Value || !Convert.ToBoolean(ticket["IsSelected"]))
                {
                    continue;
                }

                string customerCode = Convert.ToString(ticket["CustomerCode"]).Trim();
                string vehicleNo = Convert.ToString(ticket["VehicleNo"]).Trim();
                string ticketNo = Convert.ToString(ticket["TicketNo"]);
                if (string.IsNullOrWhiteSpace(customerCode) || string.IsNullOrWhiteSpace(vehicleNo))
                {
                    MessageBox.Show("A selected Weight Ticket has no customer or vehicle and cannot be grouped into a Delivery Order.",
                        "Issue Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string groupKey = customerCode + "\u001f" + vehicleNo;
                DeliveryOrderIssueGroup group;
                if (!groupsByCustomerVehicle.TryGetValue(groupKey, out group))
                {
                    group = new DeliveryOrderIssueGroup { CustomerCode = customerCode, VehicleNo = vehicleNo };
                    groupsByCustomerVehicle.Add(groupKey, group);
                    selectedGroups.Add(group);
                }

                group.TicketNos.Add(ticketNo);
                selectedTicketCount++;
            }

            if (selectedTicketCount == 0)
            {
                MessageBox.Show("Select at least one eligible Weight Ticket to issue.", "Issue Delivery Order",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!string.IsNullOrWhiteSpace(pendingReuseDONo) && selectedGroups.Count != 1)
            {
                MessageBox.Show("A reused DO number can only be issued to one customer and one vehicle at a time.",
                    "Issue Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show("Issue " + selectedGroups.Count + " Delivery Order(s) for " + selectedTicketCount
                    + " selected Weight Ticket(s)? Tickets for the same customer and vehicle will share one DO number. Their Net Weight will be added to the DO in KG.",
                "Confirm Issue", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                List<DeliveryOrderIssueGroup> issuedOrders = deliveryOrderService.IssueDeliveryOrders(
                    Globals.conn, ConfigurationManager.AppSettings["DeliveryOrderLastUsedNo"],
                    Globals.currentUserName, selectedGroups, pendingReuseDONo, pendingReuseFromVersionNo);

                MessageBox.Show("Issued Delivery Order No(s):\r\n" + string.Join(", ", issuedOrders.Select(order =>
                    order.DeliveryOrderNo)),
                    "Issue Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Information);
                OpenIssuedDeliveryOrderReports(issuedOrders);
                pendingReuseDONo = null;
                pendingReuseFromVersionNo = null;

                DateTime listStart = new DateTime(dtpIssueDateFrom.Value.Year, dtpIssueDateFrom.Value.Month, 1);
                DateTime listEnd = listStart.AddMonths(1);
                txtYear.Text = dtpIssueDateFrom.Value.Year.ToString("D4", CultureInfo.InvariantCulture);
                txtMonth.Text = dtpIssueDateFrom.Value.Month.ToString("D2", CultureInfo.InvariantCulture);
                ShowBaseList();
                LoadDeliveryOrders(listStart, listEnd, false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not issue the selected Delivery Orders.\r\n" + ex.Message,
                    "Issue Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OpenIssuedDeliveryOrderReports(IEnumerable<DeliveryOrderIssueGroup> issuedOrders)
        {
            foreach (DeliveryOrderIssueGroup issuedOrder in issuedOrders)
            {
                string deliveryOrderNo = issuedOrder.DeliveryOrderNo;
                try
                {
                    List<DeliveryOrderReportModel> deliveryOrderRows = deliveryOrderService
                        .GetDeliveryOrderReportRows(Globals.conn, deliveryOrderNo, issuedOrder.VersionNo);
                    if (deliveryOrderRows.Count > 0)
                    {
                        using (var reportViewer = new frmCrystalReportViewer(deliveryOrderRows))
                        {
                            reportViewer.ShowDialog(this);
                        }
                    }
                    else
                    {
                        MessageBox.Show("No Delivery Order report rows were found for " + deliveryOrderNo + ".",
                            "Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not open the Delivery Order report for " + deliveryOrderNo + ".\r\n" + ex.Message,
                        "Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                try
                {
                    List<GatePassReportModel> gatePassRows = deliveryOrderService
                        .GetGatePassReportRows(Globals.conn, deliveryOrderNo, issuedOrder.VersionNo);
                    if (gatePassRows.Count > 0)
                    {
                        using (var reportViewer = new frmCrystalReportViewer(gatePassRows))
                        {
                            reportViewer.ShowDialog(this);
                        }
                    }
                    else
                    {
                        MessageBox.Show("No Gate Pass report rows were found for " + deliveryOrderNo + ".",
                            "Gate Pass", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not open the Gate Pass report for " + deliveryOrderNo + ".\r\n" + ex.Message,
                        "Gate Pass", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void LoadDeliveryOrders(DateTime startDate, DateTime endDate, bool clearSearch)
        {
            deliveryOrders = deliveryOrderService.GetDeliveryOrders(Globals.conn, startDate, endDate);
            dgView.DataSource = deliveryOrders.DefaultView;
            dgView.Columns["DONo"].HeaderText = "Delivery Order No.";
            dgView.Columns["DeliveryDate"].HeaderText = "Ticket Date";
            dgView.Columns["WeightTickets"].HeaderText = "Weight Ticket";
            dgView.Columns["Status"].HeaderText = "Status";
            dgView.Columns["CustomerCode"].HeaderText = "Customer Code";
            dgView.Columns["CustomerName"].HeaderText = "Customer Name";
            dgView.Columns["TransporterCode"].HeaderText = "Transporter Code";
            dgView.Columns["TransporterName"].HeaderText = "Transporter Name";
            dgView.Columns["LorryNo"].HeaderText = "Vehicle No.";
            dgView.Columns["DriverName"].HeaderText = "Driver Name";
            dgView.Columns["DriverContactNo"].HeaderText = "Driver Contact No.";
            dgView.Columns["ICNo"].HeaderText = "Driver NRIC";
            dgView.Columns["CreatedOn"].HeaderText = "Created On";
            dgView.Columns["CreatedBy"].HeaderText = "Created By";
            dgView.Columns["CancelledOn"].HeaderText = "Cancelled On";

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
            int versionNo = dgView.CurrentRow == null
                ? 0
                : Convert.ToInt32(dgView.CurrentRow.Cells["VersionNo"].Value);

            if (string.IsNullOrWhiteSpace(doNo))
            {
                currentDeliveryOrderNo = null;
                currentDeliveryOrderVersion = 0;
                currentDeliveryOrderRows = null;
                currentDeliveryOrderCancelled = false;
                SetButtonEnabledState(btnCancelDeliveryOrder, false);
                dgViewDetail.DataSource = null;
                lblDetailCaption.Text = "Delivery Order Items";
                lblDetailRowCount.Text = "Row Count : -";
                btnPrint.Enabled = false;
                SetButtonEnabledState(btnPrintDeliveryOrder, false);
                SetButtonEnabledState(btnPrintGatePass, false);
                return;
            }

            try
            {
                var rows = deliveryOrderService.GetDeliveryOrderReportRows(Globals.conn, doNo, versionNo);
                currentDeliveryOrderNo = doNo;
                currentDeliveryOrderVersion = versionNo;
                currentDeliveryOrderCancelled = Convert.ToBoolean(dgView.CurrentRow.Cells["IsCancelled"].Value);
                SetButtonEnabledState(btnCancelDeliveryOrder, !currentDeliveryOrderCancelled);
                currentDeliveryOrderRows = rows;
                dgViewDetail.DataSource = rows;
                lblDetailCaption.Text = "Delivery Order Items : " + doNo;
                lblDetailRowCount.Text = "Row Count : " + rows.Count;
                btnPrint.Enabled = !currentDeliveryOrderCancelled;
                SetButtonEnabledState(btnPrintDeliveryOrder, rows.Count > 0 && !currentDeliveryOrderCancelled);
                SetButtonEnabledState(btnPrintGatePass, rows.Count > 0 && !currentDeliveryOrderCancelled);
            }
            catch (Exception ex)
            {
                currentDeliveryOrderNo = doNo;
                currentDeliveryOrderVersion = versionNo;
                currentDeliveryOrderRows = null;
                currentDeliveryOrderCancelled = false;
                SetButtonEnabledState(btnCancelDeliveryOrder, false);
                dgViewDetail.DataSource = null;
                lblDetailRowCount.Text = "Row Count : -";
                btnPrint.Enabled = false;
                SetButtonEnabledState(btnPrintDeliveryOrder, false);
                SetButtonEnabledState(btnPrintGatePass, false);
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

            OpenDeliveryOrderDetails(Convert.ToString(dgView.CurrentRow.Cells["DONo"].Value),
                Convert.ToInt32(dgView.CurrentRow.Cells["VersionNo"].Value));
        }

        private void btnPrintDeliveryOrder_Click(object sender, EventArgs e)
        {
            ShowSelectedDeliveryOrderReport("DO");
        }

        private void btnPrintGatePass_Click(object sender, EventArgs e)
        {
            ShowSelectedDeliveryOrderReport("GP");
        }

        private void btnCancelDeliveryOrder_Click(object sender, EventArgs e)
        {
            if (dgView.CurrentRow == null || string.IsNullOrWhiteSpace(currentDeliveryOrderNo))
            {
                MessageBox.Show("Select a Delivery Order first.", "Cancel Delivery Order",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (currentDeliveryOrderCancelled)
            {
                MessageBox.Show("This Delivery Order is already cancelled.", "Cancel Delivery Order",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataGridViewRow selectedRow = dgView.CurrentRow;
            txtCancelDONo.Text = currentDeliveryOrderNo;
            object deliveryDate = selectedRow.Cells["DeliveryDate"].Value;
            txtCancelDate.Text = deliveryDate == null || deliveryDate == DBNull.Value
                ? string.Empty
                : Convert.ToDateTime(deliveryDate).ToString("dd/MM/yyyy");
            txtCancelCustomer.Text = Convert.ToString(selectedRow.Cells["CustomerName"].Value);
            txtCancelLorryNo.Text = Convert.ToString(selectedRow.Cells["LorryNo"].Value);
            txtCancelDriver.Text = Convert.ToString(selectedRow.Cells["DriverName"].Value);
            txtCancelICNo.Text = Convert.ToString(selectedRow.Cells["ICNo"].Value);
            txtCancelReason.Clear();

            dgvCancelDOItems.DataSource = null;
            dgvCancelDOItems.DataSource = currentDeliveryOrderRows ?? new List<DeliveryOrderReportModel>();
            ConfigureCancelDOItemsGridColumns();
            ShowWorkflowPanel(pnlCancelDO);
        }

        private void ConfigureCancelDOItemsGridColumns()
        {
            string[] hiddenColumns =
            {
                "DeliveryScheduleMasterID", "DeliveryScheduleDetailID", "DONo", "DeliveryDate",
                "CustomerCode", "CustomerName", "LorryNo", "DriverName", "ICNo"
            };
            foreach (string name in hiddenColumns) HideGridColumn(dgvCancelDOItems, name);
            SetGridHeader(dgvCancelDOItems, "LineNo", "Line No.");
            SetGridHeader(dgvCancelDOItems, "ItemCode", "Item Code");
            SetGridHeader(dgvCancelDOItems, "Description", "Description");
            SetGridHeader(dgvCancelDOItems, "Quantity", "Quantity (KG)");
            HideGridColumn(dgvCancelDOItems, "Unit");
        }

        private void btnCancelDOConfirm_Click(object sender, EventArgs e)
        {
            string cancellationReason = txtCancelReason.Text.Trim();
            if (string.IsNullOrWhiteSpace(cancellationReason))
            {
                MessageBox.Show("Enter a cancellation reason.", "Cancel Delivery Order",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCancelReason.Focus();
                return;
            }

            if (MessageBox.Show(
                "Cancel Delivery Order " + currentDeliveryOrderNo + "?" + Environment.NewLine
                    + "Its linked schedules can be issued again when no other active DO uses them.",
                "Confirm Cancellation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                bool cancelled = deliveryOrderService.CancelDeliveryOrder(
                    Globals.conn, currentDeliveryOrderNo, currentDeliveryOrderVersion, cancellationReason, Globals.currentUserName);

                if (!cancelled)
                {
                    MessageBox.Show("The Delivery Order could not be cancelled. It may already be cancelled.",
                        "Cancel Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show("Delivery Order " + currentDeliveryOrderNo + " was cancelled.",
                    "Cancel Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Information);

                DateTime monthStart = new DateTime(int.Parse(txtYear.Text), int.Parse(txtMonth.Text), 1);
                ShowBaseList();
                LoadDeliveryOrders(monthStart, monthStart.AddMonths(1), false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not cancel Delivery Order " + currentDeliveryOrderNo
                    + "." + Environment.NewLine + ex.Message,
                    "Cancel Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelDOBack_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Cancel the current process?", "Question",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            ShowBaseList();
        }

        private void ShowSelectedDeliveryOrderReport(string reportType)
        {
            if (dgView.CurrentRow == null || currentDeliveryOrderRows == null || currentDeliveryOrderRows.Count == 0)
            {
                MessageBox.Show("Select a Delivery Order that has items first.", "Delivery Order",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Form reportViewer;
                if (reportType == "GP")
                {
                    List<GatePassReportModel> gatePassRows = deliveryOrderService.GetGatePassReportRows(
                        Globals.conn, currentDeliveryOrderNo, currentDeliveryOrderVersion);
                    reportViewer = new frmCrystalReportViewer(gatePassRows);
                }
                else
                {
                    reportViewer = new frmCrystalReportViewer(currentDeliveryOrderRows);
                }

                using (reportViewer)
                    reportViewer.ShowDialog(this);
            }
            catch (Exception ex)
            {
                string reportName = reportType == "GP" ? "Gate Pass" : "Delivery Order";
                MessageBox.Show("Could not open the " + reportName + " report.\r\n" + ex.Message,
                    "Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            DataGridViewRow row = dgView.Rows[e.RowIndex];
            if (dgView.Columns[e.ColumnIndex].Name == "colReuseDO")
            {
                if (row.Cells["CanReuseDO"].Value != DBNull.Value && Convert.ToBoolean(row.Cells["CanReuseDO"].Value))
                {
                    BeginIssueWithReuse(Convert.ToString(row.Cells["DONo"].Value),
                        Convert.ToInt32(row.Cells["VersionNo"].Value));
                }
                return;
            }

            if (dgView.Columns[e.ColumnIndex].Name == "colViewItems")
                OpenDeliveryOrderDetails(Convert.ToString(row.Cells["DONo"].Value), Convert.ToInt32(row.Cells["VersionNo"].Value));
        }

        private void dgView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                OpenDeliveryOrderDetails(Convert.ToString(dgView.Rows[e.RowIndex].Cells["DONo"].Value),
                    Convert.ToInt32(dgView.Rows[e.RowIndex].Cells["VersionNo"].Value));
            }
        }

        private void dgView_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgView.Columns[e.ColumnIndex].Name != "colReuseDO") return;
            DataGridViewRow row = dgView.Rows[e.RowIndex];
            bool canReuse = row.Cells["CanReuseDO"].Value != null
                && row.Cells["CanReuseDO"].Value != DBNull.Value
                && Convert.ToBoolean(row.Cells["CanReuseDO"].Value);
            e.Value = canReuse ? "Reuse" : string.Empty;
            e.FormattingApplied = true;
        }

        private void dgView_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgView.Columns[e.ColumnIndex].Name != "colReuseDO") return;

            DataGridViewRow row = dgView.Rows[e.RowIndex];
            bool canReuse = row.Cells["CanReuseDO"].Value != null
                && row.Cells["CanReuseDO"].Value != DBNull.Value
                && Convert.ToBoolean(row.Cells["CanReuseDO"].Value);
            if (canReuse) return;

            e.PaintBackground(e.CellBounds, true);
            e.Paint(e.CellBounds, DataGridViewPaintParts.Border);
            e.Handled = true;
        }

        private void BeginIssueWithReuse(string doNo, int versionNo)
        {
            pendingReuseDONo = doNo;
            pendingReuseFromVersionNo = versionNo;
            dtpIssueDateFrom.Value = DateTime.Today;
            LoadIssueTickets(dtpIssueDateFrom.Value, null, null);
            RefreshNextDeliveryOrderNoPreview();
            ShowWorkflowPanel(pnlCreate);
        }

        private void OpenDeliveryOrderDetails(string doNo, int versionNo)
        {
            if (string.IsNullOrWhiteSpace(doNo))
            {
                MessageBox.Show("The selected row has no DO number.", "Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                currentDeliveryOrderNo = doNo;
                currentDeliveryOrderVersion = versionNo;
                currentDeliveryOrderCancelled = IsDeliveryOrderCancelled(doNo, versionNo);
                currentDeliveryOrderRows = deliveryOrderService.GetDeliveryOrderReportRows(Globals.conn, doNo, versionNo);
                DeliveryOrderReportModel header = deliveryOrderService.GetDeliveryOrderHeader(Globals.conn, doNo, versionNo);
                if (header == null && currentDeliveryOrderRows.Count > 0)
                    header = currentDeliveryOrderRows[0];

                txtOrderDONo.Text = header == null ? doNo : header.DONo;
                txtOrderDate.Text = header == null
                    ? string.Empty
                    : header.DeliveryDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                txtOrderCustomer.Text = header == null ? string.Empty : header.CustomerName;
                txtOrderLorryNo.Text = header == null ? string.Empty : header.LorryNo;
                txtOrderDriver.Text = header == null ? string.Empty : header.DriverName;
                txtOrderICNo.Text = header == null ? string.Empty : header.ICNo;

                dgvOrderItems.DataSource = null;
                dgvOrderItems.DataSource = currentDeliveryOrderRows;
                ConfigureOrderItemsGridColumns();
                UpdateOrderItemButtons();
                ShowWorkflowPanel(pnlOrderDetail);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open Delivery Order details.\r\n" + ex.Message, "Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureOrderItemsGridColumns()
        {
            string[] hiddenColumns =
            {
                "DeliveryScheduleMasterID", "DeliveryScheduleDetailID", "DONo", "DeliveryDate",
                "CustomerCode", "CustomerName", "LorryNo", "DriverName", "ICNo"
            };
            foreach (string name in hiddenColumns) HideGridColumn(dgvOrderItems, name);
            HideGridColumn(dgvOrderItems, "Unit");
            SetGridHeader(dgvOrderItems, "LineNo", "Line No.");
            SetGridHeader(dgvOrderItems, "ItemCode", "Item Code");
            SetGridHeader(dgvOrderItems, "Description", "Description");
            SetGridHeader(dgvOrderItems, "Quantity", "Quantity (KG)");
        }

        private static void HideGridColumn(DataGridView grid, string name)
        {
            if (grid.Columns.Contains(name)) grid.Columns[name].Visible = false;
        }

        private static void SetGridHeader(DataGridView grid, string name, string caption)
        {
            if (grid.Columns.Contains(name)) grid.Columns[name].HeaderText = caption;
        }

        private void ShowBaseList()
        {
            pnlCreate.Visible = false;
            pnlOrderDetail.Visible = false;
            pnlItemEditor.Visible = false;
            pnlCancelDO.Visible = false;
            pnlCriterion.Visible = true;
            pnlList.Visible = true;
            pnlDetail.Visible = true;
            lblFunction.Visible = true;
            btnAddItem.Visible = true;
            btnPrint.Visible = true;
            btnPrintDeliveryOrder.Visible = true;
            btnPrintGatePass.Visible = true;
            btnCancelDeliveryOrder.Visible = true;
            btnClose.Visible = true;
            pnlCriterion.BringToFront();
            lblFunction.BringToFront();
        }

        private void ShowWorkflowPanel(Panel activePanel)
        {
            pnlCriterion.Visible = false;
            pnlList.Visible = false;
            pnlDetail.Visible = false;
            lblFunction.Visible = false;
            btnAddItem.Visible = false;
            btnPrint.Visible = false;
            btnPrintDeliveryOrder.Visible = false;
            btnPrintGatePass.Visible = false;
            btnCancelDeliveryOrder.Visible = false;
            btnClose.Visible = false;
            pnlCreate.Visible = activePanel == pnlCreate;
            pnlOrderDetail.Visible = activePanel == pnlOrderDetail;
            pnlItemEditor.Visible = activePanel == pnlItemEditor;
            pnlCancelDO.Visible = activePanel == pnlCancelDO;
            activePanel.BringToFront();
        }

        private bool IsDeliveryOrderCancelled(string deliveryOrderNo, int versionNo)
        {
            if (deliveryOrders == null)
            {
                return false;
            }

            foreach (DataRow row in deliveryOrders.Rows)
            {
                if (string.Equals(Convert.ToString(row["DONo"]), deliveryOrderNo, StringComparison.OrdinalIgnoreCase)
                    && Convert.ToInt32(row["VersionNo"]) == versionNo)
                {
                    return row["IsCancelled"] != DBNull.Value && Convert.ToBoolean(row["IsCancelled"]);
                }
            }

            return false;
        }
        private DeliveryOrderReportModel GetSelectedOrderItem()
        {
            return dgvOrderItems.CurrentRow == null
                ? null
                : dgvOrderItems.CurrentRow.DataBoundItem as DeliveryOrderReportModel;
        }

        private void UpdateOrderItemButtons()
        {
            bool hasSelection = GetSelectedOrderItem() != null && !currentDeliveryOrderCancelled;
            SetButtonEnabledState(btnOrderItemAdd, !currentDeliveryOrderCancelled);
            SetButtonEnabledState(btnOrderItemEdit, hasSelection);
            SetButtonEnabledState(btnOrderItemDelete, hasSelection);
            SetButtonEnabledState(btnOrderPreview, currentDeliveryOrderRows != null && currentDeliveryOrderRows.Count > 0 && !currentDeliveryOrderCancelled);
        }

        private static void SetButtonEnabledState(Button button, bool enabled)
        {
            button.Enabled = enabled;
            button.ForeColor = enabled ? System.Drawing.Color.White : System.Drawing.Color.Black;
        }

        private void dgvOrderItems_SelectionChanged(object sender, EventArgs e)
        {
            UpdateOrderItemButtons();
        }

        private void btnOrderDetailBack_Click(object sender, EventArgs e)
        {
            DateTime startDate = new DateTime(int.Parse(txtYear.Text), int.Parse(txtMonth.Text), 1);
            LoadDeliveryOrders(startDate, startDate.AddMonths(1), false);
            ShowBaseList();
        }

        private void btnOrderItemAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(currentDeliveryOrderNo))
                {
                    MessageBox.Show("Select a Delivery Order first.", "Delivery Order",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DataTable availableItems = deliveryOrderService.GetAvailableScheduleItems(
                    Globals.conn, currentDeliveryOrderNo, currentDeliveryOrderVersion);
                if (availableItems.Rows.Count == 0)
                {
                    MessageBox.Show("There are no unadded schedule items for this Delivery Order.", "Delivery Order",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                dgvAvailableItems.DataSource = availableItems;
                HideGridColumn(dgvAvailableItems, "DeliveryScheduleMasterID");
                HideGridColumn(dgvAvailableItems, "DeliveryScheduleDetailID");
                HideGridColumn(dgvAvailableItems, "CustomerCode");
                SetGridHeader(dgvAvailableItems, "PurchaseOrderNo", "PO No.");
                SetGridHeader(dgvAvailableItems, "DeliveryDate", "Delivery Date");
                SetGridHeader(dgvAvailableItems, "CustomerName", "Customer");
                SetGridHeader(dgvAvailableItems, "ItemCode", "Item Code");
                SetGridHeader(dgvAvailableItems, "Description", "Description");
                editingDeliveryOrderItem = false;
                dgvAvailableItems.Visible = true;
                gbxExistingItemInfo.Visible = false;
                lblItemEditorTitle.Text = "ADD DELIVERY ORDER ITEM";
                btnItemSave.Text = "Add Item";
                btnItemSave.BackColor = System.Drawing.Color.Green;
                txtActualQuantity.Clear();
                txtActualUnit.Text = "KG";
                ShowWorkflowPanel(pnlItemEditor);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not add the Delivery Order item.\r\n" + ex.Message, "Delivery Order",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOrderItemEdit_Click(object sender, EventArgs e)
        {
            DeliveryOrderReportModel item = GetSelectedOrderItem();
            if (item == null) return;
            editingDeliveryOrderItem = true;
            editingMasterID = item.DeliveryScheduleMasterID;
            editingDetailID = item.DeliveryScheduleDetailID;
            dgvAvailableItems.Visible = false;
            gbxExistingItemInfo.Visible = true;
            txtExistingDONo.Text = item.DONo;
            txtExistingDeliveryDate.Text = item.DeliveryDate.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
            txtExistingCustomer.Text = item.CustomerName;
            txtExistingScheduleNo.Text = item.DeliveryScheduleMasterID;
            txtExistingItemCode.Text = item.ItemCode;
            txtExistingDescription.Text = item.Description;
            lblItemEditorTitle.Text = "EDIT DELIVERY ORDER ITEM";
            txtActualQuantity.Text = item.Quantity.ToString("0.###", CultureInfo.CurrentCulture);
            txtActualUnit.Text = "KG";
            btnItemSave.Text = "Save Changes";
            btnItemSave.BackColor = System.Drawing.Color.Blue;
            ShowWorkflowPanel(pnlItemEditor);
        }

        private void btnItemBack_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Cancel the current process?", "Question",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            OpenDeliveryOrderDetails(currentDeliveryOrderNo, currentDeliveryOrderVersion);
        }

        private void btnItemSave_Click(object sender, EventArgs e)
        {
            decimal quantity;
            const string unit = "KG";
            if (!decimal.TryParse(txtActualQuantity.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out quantity)
                || quantity <= 0 || decimal.Round(quantity, 3) != quantity)
            {
                MessageBox.Show("Enter a quantity greater than zero with no more than 3 decimal places.", "Delivery Order",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtActualQuantity.Focus();
                return;
            }
            string masterID = editingMasterID;
            string detailID = editingDetailID;
            if (!editingDeliveryOrderItem)
            {
                DataRowView row = dgvAvailableItems.CurrentRow == null ? null : dgvAvailableItems.CurrentRow.DataBoundItem as DataRowView;
                if (row == null)
                {
                    MessageBox.Show("Select a schedule item first.", "Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                masterID = Convert.ToString(row["DeliveryScheduleMasterID"]);
                detailID = Convert.ToString(row["DeliveryScheduleDetailID"]);
            }
            try
            {
                bool saved = editingDeliveryOrderItem
                    ? deliveryOrderService.UpdateDeliveryOrderItem(Globals.conn, currentDeliveryOrderNo, currentDeliveryOrderVersion, masterID, detailID, quantity, unit)
                    : deliveryOrderService.AddDeliveryOrderItem(Globals.conn, currentDeliveryOrderNo, currentDeliveryOrderVersion, masterID, detailID, quantity, unit);
                if (!saved)
                {
                    MessageBox.Show(editingDeliveryOrderItem ? "The Delivery Order item was not updated." : "The Delivery Order item was not added.",
                        "Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                OpenDeliveryOrderDetails(currentDeliveryOrderNo, currentDeliveryOrderVersion);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the Delivery Order item.\r\n" + ex.Message, "Delivery Order",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOrderItemDelete_Click(object sender, EventArgs e)
        {
            DeliveryOrderReportModel item = GetSelectedOrderItem();
            if (item == null) return;
            if (MessageBox.Show("Delete item " + item.ItemCode + " from Delivery Order " + currentDeliveryOrderNo + "?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                bool deleted = deliveryOrderService.DeleteDeliveryOrderItem(Globals.conn, currentDeliveryOrderNo,
                    currentDeliveryOrderVersion, item.DeliveryScheduleMasterID, item.DeliveryScheduleDetailID);
                if (!deleted)
                {
                    MessageBox.Show("The Delivery Order item was not deleted.", "Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                OpenDeliveryOrderDetails(currentDeliveryOrderNo, currentDeliveryOrderVersion);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete the Delivery Order item.\r\n" + ex.Message, "Delivery Order",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnOrderPreview_Click(object sender, EventArgs e)
        {
            try
            {
                using (var reportViewer = new frmCrystalReportViewer(currentDeliveryOrderRows))
                    reportViewer.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open the Delivery Order report.\r\n" + ex.Message, "Delivery Order",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
            currentDeliveryOrderNo = null;
            currentDeliveryOrderVersion = 0;
            currentDeliveryOrderRows = null;
            txtKeyword.Clear();
            txtKeyword.Enabled = false;
            btnSelect.Enabled = true;
            btnNext.Enabled = false;
            btnPrint.Enabled = false;
            SetButtonEnabledState(btnPrintDeliveryOrder, false);
            SetButtonEnabledState(btnPrintGatePass, false);
            SetButtonEnabledState(btnCancelDeliveryOrder, false);
            btnAddItem.Enabled = true;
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

        private void txtExistingDeliveryDate_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblActualQuantity_Click(object sender, EventArgs e)
        {

        }

        private void lblIssueDateFrom_Click(object sender, EventArgs e)
        {

        }

        private void dtpIssueDateTo_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
