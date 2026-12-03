using RMDWSDesktop.Models;
using System;
using System.Collections.Generic;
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

        public frmDeliveryOrder()
        {
            InitializeComponent();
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
                deliveryOrders = deliveryOrderService.GetDeliveryOrders(Globals.conn, startDate, endDate);

                txtKeyword.Clear();
                dgView.DataSource = deliveryOrders.DefaultView;
                txtKeyword.Enabled = true;
                btnSelect.Enabled = false;
                btnNext.Enabled = true;
                btnPrint.Enabled = deliveryOrders.Rows.Count > 0;

                cbxYear.Visible = false;
                txtYear.Visible = true;
                txtYear.Text = cbxYear.Text;
                cbxMonth.Visible = false;
                txtMonth.Visible = true;
                txtMonth.Text = cbxMonth.Text;

                UpdateRowCount(deliveryOrders.Rows.Count);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load Delivery Orders.\r\n" + ex.Message, "Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtKeyword_TextChanged(object sender, EventArgs e)
        {
            if (deliveryOrders == null)
            {
                return;
            }

            DataView view = deliveryOrders.DefaultView;
            string keyword = txtKeyword.Text.Trim()
                .Replace("'", "''")
                .Replace("[", "[[]")
                .Replace("%", "[%]")
                .Replace("*", "[*]");

            if (string.IsNullOrEmpty(keyword))
            {
                view.RowFilter = string.Empty;
            }
            else
            {
                string[] searchableColumns = { "DONo", "CustomerCode", "CustomerName", "LorryNo", "DriverName", "ICNo" };
                view.RowFilter = string.Join(" OR ", searchableColumns.Select(name => "[" + name + "] LIKE '%" + keyword + "%'"));
            }

            UpdateRowCount(view.Count);
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgView.CurrentRow == null)
            {
                MessageBox.Show("Select a Delivery Order first.", "Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            OpenDeliveryOrderDetails(Convert.ToString(dgView.CurrentRow.Cells["colSummaryDONo"].Value));
        }

        private void dgView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgView.Columns[e.ColumnIndex].Name == "colViewItems")
            {
                OpenDeliveryOrderDetails(Convert.ToString(dgView.Rows[e.RowIndex].Cells["colSummaryDONo"].Value));
            }
        }

        private void dgView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                OpenDeliveryOrderDetails(Convert.ToString(dgView.Rows[e.RowIndex].Cells["colSummaryDONo"].Value));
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
                List<DeliveryOrderReportModel> rows = deliveryOrderService.GetDeliveryOrderReportRows(Globals.conn, doNo);
                if (rows.Count == 0)
                {
                    MessageBox.Show("No rows were found for this Delivery Order.", "Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (var detailForm = new frmDeliveryOrderDetail(doNo, rows))
                {
                    detailForm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not open Delivery Order details.\r\n" + ex.Message, "Delivery Order", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            dgView.DataSource = null;
            deliveryOrders = null;
            txtKeyword.Clear();
            txtKeyword.Enabled = false;
            btnSelect.Enabled = true;
            btnNext.Enabled = false;
            btnPrint.Enabled = false;
            btnClose.Enabled = true;

            cbxYear.Visible = true;
            txtYear.Visible = false;
            txtYear.Clear();
            cbxMonth.Visible = true;
            txtMonth.Visible = false;
            txtMonth.Clear();

            UpdateRowCount(0);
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

        }

        private void lblCriterionCaption01_Click(object sender, EventArgs e)
        {

        }
    }
}
