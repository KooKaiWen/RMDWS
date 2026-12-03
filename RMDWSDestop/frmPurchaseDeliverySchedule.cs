using RMDWSDesktop.Models;
using RMDWSDesktop.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Configuration;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RMDWSDesktop
{
    public partial class frmPurchaseDeliverySchedule : Form
    {
        private enum Mode
        {
            List,
            Add,
            Edit,
            Delete
        }

        private PurchaseDeliveryScheduleService purchaseDeliveryScheduleService = new PurchaseDeliveryScheduleService();

        private SupplierService supplierService = new SupplierService();
        private SupplierTransporterService supplierTransporterService = new SupplierTransporterService();
        private SupplierTransporterVehicleService supplierTransporterVehicleService = new SupplierTransporterVehicleService();
        private SupplierTransporterDriverService supplierTransporterDriverService = new SupplierTransporterDriverService();
        private PurchaseMaterialService purchaseMaterialService = new PurchaseMaterialService();

        private DestinationService destinationService = new DestinationService();
        private DeliveryPICService deliveryPICService = new DeliveryPICService();

        private DataTable dtMaster = new DataTable();
        private DataTable dtDetail = new DataTable();

        private DataTable dtDetailClone;

        private DataTable dtSupplier = new DataTable();
        private DataTable dtSupplierTransporter = new DataTable();
        private DataTable dtSupplierTransporterVehicle = new DataTable();
        private DataTable dtSupplierTransporterDriver = new DataTable();

        private DataTable dtPurchaseMaterial = new DataTable();
        private DataTable dtDestination = new DataTable();
        private DataTable dtDeliveryPIC = new DataTable();

        DateTime createdOn;
        DateTime deliveryDate;
        string deliveryDateString;

        public frmPurchaseDeliverySchedule()
        {
            InitializeComponent();
        }

        private void ControlButton(Mode mode)
        {

            int startYear;
            int currentYear;
            int currentMonth;

            string deliveryScheduleMasterID = "";
            int index = -1;

            bool isInWeighed = false;
            bool isOutWeighed = false;

            btnModeList.Enabled = false;
            btnModeAdd.Enabled = false;
            btnModeEdit.Enabled = false;
            btnModeDelete.Enabled = false;
            btnClose.Enabled = false;

            pnlAdd.Visible = false;
            pnlEdit.Visible = false;
            pnlDelete.Visible = false;
            pnlCriterion.Visible = false;
            pnlList.Visible = false;

            switch (mode)
            {
                case Mode.List:
                    {
                        // List                       
                        btnModeList.Enabled = false;
                        btnModeAdd.Enabled = true;
                        btnModeEdit.Enabled = false;
                        btnModeDelete.Enabled = false;
                        btnClose.Enabled = true;

                        lblFunction.Text = "PURCHASE DELIVERY SCHEDULE";

                        pnlCriterion.Visible = true;
                        pnlList.Visible = true;

                        cbxYear.Visible = true;
                        cbxYear.Items.Clear();

                        txtYear.Clear();
                        txtYear.Visible = false;

                        cbxMonth.Visible = true;

                        txtMonth.Clear();
                        txtMonth.Visible = false;

                        cbxStatus.Visible = true;
                        txtStatus.Clear();
                        txtStatus.Visible = false;

                        btnSelect.Enabled = true;
                        btnNext.Enabled = false;

                        txtKeyword.Clear();
                        txtKeyword.Enabled = false;
                        lblRowCount.Text = "Row Count : -";
                        lblMaterialRowCount.Text = "Row Count : -";

                        startYear = 2026;
                        currentYear = DateTime.Now.Year;
                        currentMonth = DateTime.Now.Month;

                        cbxYear.Items.Add(startYear.ToString("D4"));

                        for (int year = startYear; year < currentYear; year++)
                        {
                            cbxYear.Items.Add((year + 1).ToString("D4"));
                        }

                        cbxYear.SelectedIndex = cbxYear.FindString(currentYear.ToString());
                        cbxMonth.SelectedIndex = cbxMonth.FindString(currentMonth.ToString("D2"));

                        cbxStatus.SelectedIndex = 0;

                        dtMaster.Rows.Clear();
                        dtDetail.Rows.Clear();

                    }
                    break;

                case Mode.Add:
                    {
                        // Add
                        btnModeAdd.Enabled = false;

                        pnlAdd.Visible = true;

                        pnlAddDeliveryMaterialList.Visible = true;
                        pnlAddDeliveryMaterialAdd.Visible = false;

                        lblFunction.Text = "ADD PURCHASE DELIVERY SCHEDULE";
                        txtAddDeliveryScheduleMasterID.Text = purchaseDeliveryScheduleService.GetNewDeliveryScheduleMasterID(Globals.conn) + "*";
                        txtAddCreatedOn.Text = DateTime.Now.ToString("dd/MM/yyyy");

                        // Supplier
                        dtSupplier = supplierService.ListAll(Globals.conn);

                        // Material
                        dtPurchaseMaterial = purchaseMaterialService.ListAll(Globals.conn);

                        // Destination
                        dtDestination = destinationService.ListAll(Globals.conn);

                        // Delivery PIC
                        dtDeliveryPIC = deliveryPICService.ListAll(Globals.conn);

                        txtAddDeliveryDateRemarks.Clear();

                        cbxAddSupplierCode.Enabled = false;
                        cbxAddSupplierCode.Items.Clear();
                        cbxAddSupplierCode.Text = "";

                        txtAddSupplierName.Clear();

                        cbxAddTransporterCode.Enabled = false;
                        cbxAddTransporterCode.Items.Clear();
                        cbxAddTransporterCode.Text = "";

                        txtAddTransporterName.Clear();

                        cbxAddVehicleNo.Enabled = false;
                        cbxAddVehicleNo.Items.Clear();
                        cbxAddVehicleNo.Text = "";

                        cbxAddDriverNRIC.Enabled = false;
                        cbxAddDriverNRIC.Items.Clear();
                        cbxAddDriverNRIC.Text = "";

                        txtAddDriverName.Clear();
                        txtAddDriverContactNo.Clear();
                        txtAddDriverStatus.Clear();

                        txtAddRemarks.Clear();

                        txtAddDeliveryDateRemarks.MaxLength = 50;
                        txtAddRemarks.MaxLength = 50;

                        // Delivery Material

                        btnAddDeliveryMaterialList.Enabled = false;
                        btnAddDeliveryMaterialAdd.Enabled = true;

                        txtAddPurchaseOrderNo.MaxLength = 20;
                        txtAddDeliveryOrderNo.MaxLength = 20;

                        cbxAddMaterialCode.Enabled = false;
                        cbxAddMaterialCode.Items.Clear();
                        cbxAddMaterialCode.Text = "";

                        txtAddMaterialName.Clear();

                        cbxAddDestinationCode.Enabled = false;
                        cbxAddDestinationCode.Items.Clear();
                        cbxAddDestinationCode.Text = "";

                        txtAddDestinationName.Clear();

                        cbxAddDeliveryPICContactName1.Enabled = false;
                        cbxAddDeliveryPICContactName1.Items.Clear();
                        cbxAddDeliveryPICContactName1.Text = "";

                        cbxAddDeliveryPICContactName2.Enabled = false;
                        cbxAddDeliveryPICContactName2.Items.Clear();
                        cbxAddDeliveryPICContactName2.Text = "";

                        DataView dvSupplier = dtSupplier.DefaultView;
                        dvSupplier.RowFilter = "IsActive = 1";

                        if (dvSupplier.Count > 0)
                        {
                            cbxAddSupplierCode.Enabled = true;
                            cbxAddSupplierCode.LoadingType = MTGCComboBox.CaricamentoCombo.DataTable;
                            cbxAddSupplierCode.SourceDataString = new string[2] { "SupplierCode", "SupplierName" };
                            cbxAddSupplierCode.SourceDataTable = dvSupplier.ToTable();
                            cbxAddSupplierCode.ColumnNum = 2;
                            cbxAddSupplierCode.ColumnWidth = "200; 500";
                            cbxAddSupplierCode.SelectedIndex = 0;
                            cbxAddSupplierCode.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
                            cbxAddSupplierCode.DropDownBackColor = Color.FromArgb(192, 255, 192);
                            cbxAddSupplierCode.GridLineHorizontal = false;
                            cbxAddSupplierCode.GridLineVertical = true;
                            cbxAddSupplierCode.Focus();

                        }

                        DataView dvDeliveryPIC = dtDeliveryPIC.DefaultView;
                        dvDeliveryPIC.RowFilter = "IsActive = 1";

                        if (dvDeliveryPIC.Count > 0)
                        {
                            cbxAddDeliveryPICContactName1.Enabled = true;
                            cbxAddDeliveryPICContactName1.LoadingType = MTGCComboBox.CaricamentoCombo.DataTable;
                            cbxAddDeliveryPICContactName1.SourceDataString = new string[2] { "ContactName", "ContactNo" };
                            cbxAddDeliveryPICContactName1.SourceDataTable = dvDeliveryPIC.ToTable();
                            cbxAddDeliveryPICContactName1.ColumnNum = 2;
                            cbxAddDeliveryPICContactName1.ColumnWidth = "300; 200";
                            cbxAddDeliveryPICContactName1.SelectedIndex = -1;
                            cbxAddDeliveryPICContactName1.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDown;
                            cbxAddDeliveryPICContactName1.DropDownBackColor = Color.FromArgb(192, 255, 192);
                            cbxAddDeliveryPICContactName1.GridLineHorizontal = false;
                            cbxAddDeliveryPICContactName1.GridLineVertical = true;

                            cbxAddDeliveryPICContactName2.Enabled = true;
                            cbxAddDeliveryPICContactName2.LoadingType = MTGCComboBox.CaricamentoCombo.DataTable;
                            cbxAddDeliveryPICContactName2.SourceDataString = new string[2] { "ContactName", "ContactNo" };
                            cbxAddDeliveryPICContactName2.SourceDataTable = dvDeliveryPIC.ToTable();
                            cbxAddDeliveryPICContactName2.ColumnNum = 2;
                            cbxAddDeliveryPICContactName2.ColumnWidth = "300; 200";
                            cbxAddDeliveryPICContactName2.SelectedIndex = -1;
                            cbxAddDeliveryPICContactName2.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDown;
                            cbxAddDeliveryPICContactName2.DropDownBackColor = Color.FromArgb(192, 255, 192);
                            cbxAddDeliveryPICContactName2.GridLineHorizontal = false;
                            cbxAddDeliveryPICContactName2.GridLineVertical = true;

                        }

                        if (dtMaster.Rows.Count == 0)
                        {

                            // To get the datatable structure only
                            dtDetail = new DataTable();
                            dtDetail = purchaseDeliveryScheduleService.ListDeliveryScheduleDetail(Globals.conn, "");

                        }

                        // Clone the datatable sturcture
                        dtDetailClone = new DataTable();
                        dtDetailClone = dtDetail.Clone();

                        dgViewAddDeliveryMaterial.DataSource = dtDetailClone;

                        //DataView dvDetailTemp = dtDetailClone.DefaultView;
                        //dvDetailTemp.Sort = "PurchaseOrderNo, MaterialCode, DestinationCode";

                        //dgViewAddDeliveryMaterial.DataSource = dvDetailTemp;

                    }
                    break;

                case Mode.Edit:
                    {
                        btnModeEdit.Enabled = false;

                        pnlEdit.Visible = true;

                        lblFunction.Text = "EDIT PURCHASE DELIVERY SCHEDULE";

                        if (dgViewMaster.CurrentRow != null)
                        {

                            deliveryScheduleMasterID = dgViewMaster.CurrentRow.Cells["colDeliveryScheduleMasterID"].Value?.ToString();

                            txtEditDeliveryScheduleMasterID.Text = deliveryScheduleMasterID;

                            // Material
                            dtPurchaseMaterial = purchaseMaterialService.ListAll(Globals.conn);

                            // Destination
                            dtDestination = destinationService.ListAll(Globals.conn);
                            dtDeliveryPIC = deliveryPICService.ListAll(Globals.conn);

                            createdOn = Convert.ToDateTime(dgViewMaster.CurrentRow.Cells["colCreatedOn"].Value);
                            txtEditCreatedOn.Text = createdOn.ToString("dd/MM/yyyy");

                            deliveryDateString = dgViewMaster.CurrentRow.Cells["colDeliveryDate"].Value.ToString();

                            deliveryDate = DateTime.ParseExact(deliveryDateString, "d/M/yyyy hh:mm:ss tt", CultureInfo.InvariantCulture, DateTimeStyles.None);

                            if (dtDetail.Rows.Count > 0)
                            {
                                foreach (DataRow dr in dtDetail.Rows)
                                {
                                    if (dr["IsInWeighed"] is DBNull)
                                    {
                                        break;
                                    }
                                    {
                                        if (Convert.ToBoolean(dr["IsInWeighed"]) == true)
                                        {
                                            isInWeighed = true;
                                        }
                                    }

                                    if (dr["IsOutWeighed"] is DBNull)
                                    {
                                        break;
                                    }
                                    {
                                        if (Convert.ToBoolean(dr["IsOutWeighed"]) == true)
                                        {
                                            isOutWeighed = true;

                                        }

                                        break;
                                    }

                                }
                            }


                            if (isInWeighed == false && isOutWeighed == false)
                            {
                                txtEditDeliveryDate.Visible = false;

                                dtpEditDeliveryDate.Visible = true;
                                dtpEditDeliveryDate.Value = deliveryDate;

                            }
                            else
                            {

                                txtEditDeliveryDate.Visible = true;

                                dtpEditDeliveryDate.Visible = false;
                                txtEditDeliveryDate.Text = deliveryDate.ToString("dd/MM/yyyy");

                            }

                            txtEditDeliveryDateRemarks.Text = dgViewMaster.CurrentRow.Cells["colDeliveryDateRemarks"].Value?.ToString();

                            txtEditSupplierCode.Text = dgViewMaster.CurrentRow.Cells["colSupplierCode"].Value?.ToString();
                            txtEditSupplierName.Text = dgViewMaster.CurrentRow.Cells["colSupplierName"].Value?.ToString();

                            if (isInWeighed == false)
                            {
                                txtEditDeliveryPICContactNo1.Clear();
                                txtEditDeliveryPICContactID1.Clear();


                                FilterDeliveryPIC(cbxEditDeliveryPICContactName1);

                                cbxEditDeliveryPICContactName1.Visible = true;
                                txtEditDeliveryPICContactName1.Visible = false;

                                txtEditDeliveryPICContactNo2.Clear();
                                txtEditDeliveryPICContactID2.Clear();

                                FilterDeliveryPIC(cbxEditDeliveryPICContactName2);

                                cbxEditDeliveryPICContactName2.Visible = true;
                                txtEditDeliveryPICContactName2.Visible = false;
                              
                                index = cbxEditDeliveryPICContactName1.FindStringExact(dgViewMaster.CurrentRow.Cells["colDeliveryPICContactName1"].Value?.ToString());
                                cbxEditDeliveryPICContactName1.SelectedIndex = index;

                                index = cbxEditDeliveryPICContactName2.FindStringExact(dgViewMaster.CurrentRow.Cells["colDeliveryPICContactName2"].Value?.ToString());
                                cbxEditDeliveryPICContactName2.SelectedIndex = index;

                                txtEditTransporterCode.Visible = false;
                                txtEditTransporterCode.Clear();
                                cbxEditTransporterCode.Visible = true;

                                txtEditVehicleNo.Visible = false;
                                txtEditVehicleNo.Clear();
                                cbxEditVehicleNo.Visible = true;

                                txtEditDriverNRIC.Visible = false;
                                txtEditDriverNRIC.Clear();
                                cbxEditDriverNRIC.Visible = true;

                                FilterTransporter(dgViewMaster.CurrentRow.Cells["colSupplierCode"].Value?.ToString(), cbxEditTransporterCode);

                                txtDeleteTransporterCode.Visible = false;
                                cbxEditTransporterCode.Visible = true;

                                index = cbxEditTransporterCode.FindStringExact(dgViewMaster.CurrentRow.Cells["colTransporterCode"].Value?.ToString());
                                cbxEditTransporterCode.SelectedIndex = index;

                                index = cbxEditVehicleNo.FindStringExact(dgViewMaster.CurrentRow.Cells["colVehicleNo"].Value?.ToString());
                                cbxEditVehicleNo.SelectedIndex = index;

                                index = cbxEditDriverNRIC.FindStringExact(dgViewMaster.CurrentRow.Cells["colDriverNRIC"].Value?.ToString());
                                cbxEditDriverNRIC.SelectedIndex = index;
                            }
                            else
                            {
                                txtEditDeliveryPICContactName1.Visible = true;
                                txtEditDeliveryPICContactName1.Clear();
                                cbxEditDeliveryPICContactName1.Visible = false;

                                txtEditDeliveryPICContactNo1.Clear();
                                txtEditDeliveryPICContactID1.Clear();

                                txtEditDeliveryPICContactName2.Visible = true;
                                txtEditDeliveryPICContactName2.Clear();
                                cbxEditDeliveryPICContactName2.Visible = false;

                                txtEditDeliveryPICContactNo2.Clear();
                                txtEditDeliveryPICContactID2.Clear();

                                                              
                                txtEditTransporterCode.Visible = true;
                                txtEditTransporterCode.Clear();
                                cbxEditTransporterCode.Visible = false;

                                txtEditVehicleNo.Visible = true;
                                txtEditVehicleNo.Clear();
                                cbxEditVehicleNo.Visible = false;

                                txtEditDriverNRIC.Visible = true;
                                txtEditDriverNRIC.Clear();
                                cbxEditDriverNRIC.Visible = false;

                                txtEditDeliveryPICContactName1.Text = dgViewMaster.CurrentRow.Cells["colDeliveryPICContactName1"].Value?.ToString();
                                txtEditDeliveryPICContactNo1.Text = dgViewMaster.CurrentRow.Cells["colDeliveryPICContactNo1"].Value?.ToString();
                                txtEditDeliveryPICContactID1.Text = dgViewMaster.CurrentRow.Cells["colDeliveryPICContactID1"].Value?.ToString();

                                txtEditDeliveryPICContactName2.Text = dgViewMaster.CurrentRow.Cells["colDeliveryPICContactName2"].Value?.ToString();
                                txtEditDeliveryPICContactNo2.Text = dgViewMaster.CurrentRow.Cells["colDeliveryPICContactNo2"].Value?.ToString();
                                txtEditDeliveryPICContactID2.Text = dgViewMaster.CurrentRow.Cells["colDeliveryPICContactID2"].Value?.ToString();

                                txtEditTransporterCode.Text = dgViewMaster.CurrentRow.Cells["colTransporterCode"].Value?.ToString();
                                txtEditTransporterName.Text = dgViewMaster.CurrentRow.Cells["colTransporterName"].Value?.ToString();

                                txtEditVehicleNo.Text = dgViewMaster.CurrentRow.Cells["colVehicleNo"].Value?.ToString();
                                txtEditVehicleNo.Text = dgViewMaster.CurrentRow.Cells["colVehicleNo"].Value?.ToString();
                                txtEditDriverNRIC.Text = dgViewMaster.CurrentRow.Cells["colDriverNRIC"].Value?.ToString();
                                txtEditDriverNRIC.Text = dgViewMaster.CurrentRow.Cells["colDriverNRIC"].Value?.ToString();
                                txtEditDriverName.Text = dgViewMaster.CurrentRow.Cells["colDriverName"].Value?.ToString();
                                txtEditDriverName.Text = dgViewMaster.CurrentRow.Cells["colDriverName"].Value?.ToString();
                                txtEditDriverContactNo.Text = dgViewMaster.CurrentRow.Cells["colDriverContactNo"].Value?.ToString();
                                txtEditDriverContactNo.Text = dgViewMaster.CurrentRow.Cells["colDriverContactNo"].Value?.ToString();
                                txtEditDriverStatus.Text = dgViewMaster.CurrentRow.Cells["colDriverStatus"].Value?.ToString();
                                txtEditDriverStatus.Text = dgViewMaster.CurrentRow.Cells["colDriverStatus"].Value?.ToString();
                            }

                            txtEditRemarks.Text = dgViewMaster.CurrentRow.Cells["colRemarks"].Value?.ToString();

                            btnEditDeliveryMaterialList.Enabled = false;
                            btnEditDeliveryMaterialAdd.Enabled = true;

                            txtEditPurchaseOrderNo.MaxLength = 20;
                            txtEditDeliveryOrderNo.MaxLength = 20;

                            cbxEditMaterialCode.Enabled = false;
                            cbxEditMaterialCode.Items.Clear();
                            cbxEditMaterialCode.Text = "";

                            txtEditMaterialName.Clear();

                            cbxEditDestinationCode.Enabled = false;
                            cbxEditDestinationCode.Items.Clear();
                            cbxEditDestinationCode.Text = "";

                            txtEditDestinationName.Clear();

                            lblEditMaterialRowCount.Text = "Row Count : -";

                            pnlEditDeliveryMaterialList.Visible = true;
                            pnlEditDeliveryMaterialAdd.Visible = false;

                            // Copy DataTable structure and copy
                            dtDetailClone = new DataTable();
                            dtDetailClone = dtDetail.Copy();

                            DataView dv = dtDetailClone.DefaultView;
                            dv.Sort = "PurchaseOrderNo, DeliveryOrderNo, MaterialCode, DestinationCode";
                            dgViewEditDeliveryMaterial.DataSource = dv;

                            lblEditMaterialRowCount.Text = $"Row Count : {dv.Count}";

                        }


                    }
                    break;

                case Mode.Delete:
                    {
                        // Delete
                        btnModeDelete.Enabled = false;

                        pnlDelete.Visible = true;

                        lblFunction.Text = "DELETE PURCHASE DELIVERY SCHEDULE";

                        if (dgViewMaster.CurrentRow != null)
                        {

                            deliveryScheduleMasterID = dgViewMaster.CurrentRow.Cells["colDeliveryScheduleMasterID"].Value?.ToString();

                            txtDeleteDeliveryScheduleMasterID.Text = deliveryScheduleMasterID;

                            createdOn = Convert.ToDateTime(dgViewMaster.CurrentRow.Cells["colCreatedOn"].Value);
                            txtDeleteCreatedOn.Text = createdOn.ToString("dd/MM/yyyy");

                            deliveryDate = Convert.ToDateTime(dgViewMaster.CurrentRow.Cells["colDeliveryDate"].Value);
                            txtDeleteDeliveryDate.Text = deliveryDate.ToString("dd/MM/yyyy");

                            txtDeleteDeliveryPICContactName1.Text = dgViewMaster.CurrentRow.Cells["colDeliveryPICContactName1"].Value?.ToString();
                            txtDeleteDeliveryPICContactName2.Text = dgViewMaster.CurrentRow.Cells["colDeliveryPICContactName2"].Value?.ToString();

                            txtDeleteDeliveryPICContactNo1.Text = dgViewMaster.CurrentRow.Cells["colDeliveryPICContactNo1"].Value?.ToString();
                            txtDeleteDeliveryPICContactNo2.Text = dgViewMaster.CurrentRow.Cells["colDeliveryPICContactNo2"].Value?.ToString();

                            txtDeleteDeliveryPICContactID1.Text = dgViewMaster.CurrentRow.Cells["colDeliveryPICContactID1"].Value?.ToString();
                            txtDeleteDeliveryPICContactID2.Text = dgViewMaster.CurrentRow.Cells["colDeliveryPICContactID2"].Value?.ToString();

                            txtDeleteDeliveryDateRemarks.Text = dgViewMaster.CurrentRow.Cells["colDeliveryDateRemarks"].Value?.ToString();

                            txtDeleteSupplierCode.Text = dgViewMaster.CurrentRow.Cells["colSupplierCode"].Value?.ToString();
                            txtDeleteSupplierName.Text = dgViewMaster.CurrentRow.Cells["colSupplierName"].Value?.ToString();

                            txtDeleteTransporterCode.Text = dgViewMaster.CurrentRow.Cells["colTransporterCode"].Value?.ToString();
                            txtDeleteTransporterName.Text = dgViewMaster.CurrentRow.Cells["colTransporterName"].Value?.ToString();

                            txtDeleteVehicleNo.Text = dgViewMaster.CurrentRow.Cells["colVehicleNo"].Value?.ToString();

                            txtDeleteDriverNRIC.Text = dgViewMaster.CurrentRow.Cells["colDriverNRIC"].Value?.ToString();
                            txtDeleteDriverName.Text = dgViewMaster.CurrentRow.Cells["colDriverName"].Value?.ToString();
                            txtDeleteDriverContactNo.Text = dgViewMaster.CurrentRow.Cells["colDriverContactNo"].Value?.ToString();
                            txtDeleteDriverStatus.Text = dgViewMaster.CurrentRow.Cells["colDriverStatus"].Value?.ToString();

                            txtDeleteRemarks.Text = dgViewMaster.CurrentRow.Cells["colRemarks"].Value?.ToString();

                            txtDeleteCancellationReason.Clear();

                            //DataView dvDetailTemp = dtDetail.DefaultView;
                            //dvDetailTemp.RowFilter = $"DeliveryScheduleMasterID='{deliveryScheduleMasterID}'";

                            //dtDetailClone = dvDetailTemp.ToTable();

                            lblDeleteMaterialRowCount.Text = "Row Count : -";

                            //dvDetailTemp.Sort = "PurchaseOrderNo, MaterialCode, DestinationCode";
                            //dgViewDeleteDeliveryMaterial.DataSource = dtDetail;

                            dtDetailClone = new DataTable();
                            dtDetailClone = dtDetail.Copy();

                            DataView dv = dtDetailClone.DefaultView;
                            dv.Sort = "PurchaseOrderNo, DeliveryOrderNo, MaterialCode, DestinationCode";
                            dgViewDeleteDeliveryMaterial.DataSource = dv;

                            lblDeleteMaterialRowCount.Text = $"Row Count : {dv.Count}";

                        }
                    }
                    break;

            }

        }

        private void frmPurchaseDeliverySchedule_Load(object sender, EventArgs e)
        {
            ControlButton(Mode.List);

        }

        private void dgView_SelectionChanged(object sender, EventArgs e)
        {
            string deliveryScheduleMasterID = "";
            string status = "";

            if (dgViewMaster.SelectedRows.Count > 0)
            {
                var selectedRow = dgViewMaster.SelectedRows[0];

                deliveryScheduleMasterID = selectedRow.Cells["colDeliveryScheduleMasterID"].Value?.ToString();
                status = selectedRow.Cells["colStatus"].Value?.ToString();
                // Do something with the value

                dtDetail = new DataTable();
                dtDetail = purchaseDeliveryScheduleService.ListDeliveryScheduleDetail(Globals.conn, deliveryScheduleMasterID);

                DataView dv = dtDetail.DefaultView;
                dv.Sort = "PurchaseOrderNo, DeliveryOrderNo, MaterialCode, DestinationCode";

                lblMaterialRowCount.Text = "Row Count : -";
                dgViewDetail.DataSource = dv;
                lblMaterialRowCount.Text = $"Row Count : {dv.Count}";

                if (status.ToUpper().Trim() != "CANCELLED")
                {
                    btnModeEdit.Enabled = true;
                    btnModeDelete.Enabled = true;
                }
                else
                {
                    btnModeEdit.Enabled = false;
                    btnModeDelete.Enabled = false;
                }

            }
        }

        private void gbxAdd_Enter(object sender, EventArgs e)
        {

        }

        private void lblAddCaption03_Click(object sender, EventArgs e)
        {

        }

        private void btnModeList_Click(object sender, EventArgs e)
        {
            ControlButton(Mode.List);
        }

        private void btnModeAdd_Click(object sender, EventArgs e)
        {
            ControlButton(Mode.Add);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }


        private void dgView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnAddDeliveryMaterialAdd_Click(object sender, EventArgs e)
        {

            pnlAddDeliveryMaterialList.Visible = false;
            pnlAddDeliveryMaterialAdd.Visible = true;

            FilterPurchaseMaterial(cbxAddMaterialCode);
            FilterDestination(cbxAddDestinationCode);

            btnAddDeliveryMaterialAdd.Enabled = false;
            btnAddDeliveryMaterialList.Enabled = true;

            lblAddCaption18.Text = "ADD DELIVERY MATERIAL";
            txtAddPurchaseOrderNo.Focus();
        }

        private void FilterPurchaseMaterial(MTGCComboBox cbx)
        {

            cbx.Items.Clear();
            cbx.Text = "";

            // Purchase Material
            DataView dvPurchaseMaterial = dtPurchaseMaterial.DefaultView;
            dvPurchaseMaterial.RowFilter = "IsActive = 1";

            if (dvPurchaseMaterial.Count > 0)
            {
                cbx.Enabled = true;
                cbx.LoadingType = MTGCComboBox.CaricamentoCombo.DataTable;
                cbx.SourceDataString = new string[2] { "MaterialCode", "MaterialName" };
                cbx.SourceDataTable = dvPurchaseMaterial.ToTable();
                cbx.ColumnNum = 2;
                cbx.ColumnWidth = "200; 500";
                cbx.SelectedIndex = 0;
                cbx.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
                cbx.DropDownBackColor = Color.FromArgb(192, 255, 192);
                cbx.GridLineHorizontal = false;
                cbx.GridLineVertical = true;

            }

        }

        private void FilterDestination(MTGCComboBox cbx)
        {
            cbx.Items.Clear();
            cbx.Text = "";

            // Purchase Material
            DataView dvDestination = dtDestination.DefaultView;
            dvDestination.RowFilter = "IsActive = 1";

            if (dvDestination.Count > 0)
            {
                cbx.Enabled = true;
                cbx.LoadingType = MTGCComboBox.CaricamentoCombo.DataTable;
                cbx.SourceDataString = new string[2] { "DestinationCode", "DestinationName" };
                cbx.SourceDataTable = dvDestination.ToTable();
                cbx.ColumnNum = 2;
                cbx.ColumnWidth = "200; 500";
                cbx.SelectedIndex = 0;
                cbx.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
                cbx.DropDownBackColor = Color.FromArgb(192, 255, 192);
                cbx.GridLineHorizontal = false;
                cbx.GridLineVertical = true;
            }

        }

        private void FilterDeliveryPIC(MTGCComboBox cbx)
        {
            cbx.Items.Clear();
            cbx.Text = "";

            // Purchase Material
            DataView dvDeliveryPIC = dtDeliveryPIC.DefaultView;
            dvDeliveryPIC.RowFilter = "IsActive = 1";

            if (dvDeliveryPIC.Count > 0)
            {
                cbx.Enabled = true;
                cbx.LoadingType = MTGCComboBox.CaricamentoCombo.DataTable;
                cbx.SourceDataString = new string[2] { "ContactName", "ContactNo" };
                cbx.SourceDataTable = dvDeliveryPIC.ToTable();
                cbx.ColumnNum = 2;
                cbx.ColumnWidth = "300; 200";
                cbx.SelectedIndex = 0;
                cbx.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
                cbx.DropDownBackColor = Color.FromArgb(192, 255, 192);
                cbx.GridLineHorizontal = false;
                cbx.GridLineVertical = true;
            }

        }

        private void btnAddDeliveryMaterialList_Click(object sender, EventArgs e)
        {
            pnlAddDeliveryMaterialList.Visible = true;
            pnlAddDeliveryMaterialAdd.Visible = false;

            btnAddDeliveryMaterialAdd.Enabled = true;

            lblAddCaption18.Text = "LIST DELIVERY MATERIAL";

            lblAddMaterialRowCount.Text = $"Row Count : {dtDetailClone.Rows.Count}";

        }

        private void cbxAddSupplierCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(cbxAddSupplierCode, "");
        }

        private void cbxAddSupplierCode_SelectedValueChanged(object sender, EventArgs e)
        {

            cbxAddVehicleNo.Enabled = false;
            cbxAddVehicleNo.Items.Clear();
            cbxAddVehicleNo.Text = "";

            cbxAddDriverNRIC.Enabled = false;
            cbxAddDriverNRIC.Items.Clear();
            cbxAddDriverNRIC.Text = "";

            txtAddDriverName.Clear();
            txtAddDriverStatus.Clear();

            MTGCComboBox cbx = (MTGCComboBox)sender;

            String supplierCode = "";
            String supplierName = "";

            MTGCComboBoxItem itm;
            itm = (MTGCComboBoxItem)cbx.SelectedItem;

            DataView dv = dtSupplier.DefaultView;

            if (itm != null)
            {
                supplierCode = itm.Col1.ToString();
                supplierName = itm.Col2.ToString();

                dv.RowFilter = $"SupplierCode='{supplierCode}'";

                foreach (DataRowView rowView in dv)
                {

                    supplierName = rowView["SupplierName"].ToString();

                }

            }

            txtAddSupplierName.Text = supplierName;

            FilterTransporter(supplierCode, cbxAddTransporterCode);

        }


        private void FilterTransporter(string supplierCode, MTGCComboBox cbx)
        {
            cbx.Text = "";
            txtAddTransporterName.Text = "";

            cbx.Enabled = false;
            cbx.Items.Clear();


            if (supplierCode.Length > 0)
            {
                dtSupplierTransporter = supplierTransporterService.ListSupplierTransporter(Globals.conn, supplierCode);
                DataView dvSupplierTransporter = dtSupplierTransporter.DefaultView;

                //dvSupplierTransporter.RowFilter = "IsActive=1";

                if (dvSupplierTransporter.Count > 0)
                {
                    cbx.Enabled = true;
                    cbx.LoadingType = MTGCComboBox.CaricamentoCombo.DataTable;
                    cbx.SourceDataString = new string[2] { "TransporterCode", "TransporterName" };
                    cbx.SourceDataTable = dvSupplierTransporter.ToTable();
                    cbx.ColumnNum = 2;
                    cbx.ColumnWidth = "200; 500";
                    cbx.SelectedIndex = 0;
                    cbx.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
                    cbx.DropDownBackColor = Color.FromArgb(192, 255, 192);
                    cbx.GridLineHorizontal = false;
                    cbx.GridLineVertical = true;
                    cbx.Focus();

                }

            }

        }
        private void cbxAddTransporterCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(cbxAddTransporterCode, "");
        }

        private void cbxAddTransporterCode_SelectedValueChanged(object sender, EventArgs e)
        {
            MTGCComboBox cbx = (MTGCComboBox)sender;

            String supplierCode = "";
            String transporterCode = "";
            String transporterName = "";

            MTGCComboBoxItem itm;

            supplierCode = cbxAddSupplierCode.Text;

            itm = (MTGCComboBoxItem)cbx.SelectedItem;

            DataView dv = dtSupplierTransporter.DefaultView;

            if (itm != null)
            {
                transporterCode = itm.Col1.ToString();
                transporterName = itm.Col2.ToString();

                dv.RowFilter = "TransporterCode='" + transporterCode + "'";

                foreach (DataRowView rowView in dv)
                {

                    transporterName = rowView["TransporterName"].ToString();

                }

            }

            txtAddTransporterName.Text = transporterName;

            FilterVehicleNo(supplierCode, transporterCode, cbxAddVehicleNo);
            FilterDriverNRIC(supplierCode, transporterCode, cbxAddDriverNRIC);

        }

        private void FilterVehicleNo(String supplierCode, String transporterCode, MTGCComboBox cbx)
        {
            cbx.Text = "";

            cbx.Enabled = false;
            cbx.Items.Clear();

            if (supplierCode.Length > 0)
            {
                dtSupplierTransporterVehicle = supplierTransporterVehicleService.ListSupplierTransporterVehicle(Globals.conn, supplierCode, transporterCode);
                DataView dvSupplierTransporterVehicle = dtSupplierTransporterVehicle.DefaultView;

                dvSupplierTransporterVehicle.RowFilter = "IsActive=1";

                if (dvSupplierTransporterVehicle.Count > 0)
                {
                    cbx.Enabled = true;
                    cbx.LoadingType = MTGCComboBox.CaricamentoCombo.DataTable;
                    cbx.SourceDataString = new string[1] { "VehicleNo" };
                    cbx.SourceDataTable = dvSupplierTransporterVehicle.ToTable();
                    cbx.ColumnNum = 1;
                    cbx.ColumnWidth = "200";
                    cbx.SelectedIndex = 0;
                    cbx.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
                    cbx.DropDownBackColor = Color.FromArgb(192, 255, 192);
                    cbx.GridLineHorizontal = false;
                    cbx.GridLineVertical = true;
                    cbx.Focus();

                }

            }

        }



        private void FilterDriverNRIC(String supplierCode, String transporterCode, MTGCComboBox cbx)
        {
            cbx.Text = "";
            txtAddDriverName.Text = "";
            txtAddDriverStatus.Text = "";

            cbx.Enabled = false;
            cbx.Items.Clear();

            if (supplierCode.Length > 0)
            {
                dtSupplierTransporterDriver = supplierTransporterDriverService.ListSupplierTransporterDriver(Globals.conn, supplierCode, transporterCode);
                DataView dvSupplierTransporterDriver = dtSupplierTransporterDriver.DefaultView;

                dvSupplierTransporterDriver.RowFilter = "IsActive=1";

                if (dvSupplierTransporterDriver.Count > 0)
                {
                    cbx.Enabled = true;
                    cbx.LoadingType = MTGCComboBox.CaricamentoCombo.DataTable;
                    cbx.SourceDataString = new string[2] { "DriverNRIC", "DriverName" };
                    cbx.SourceDataTable = dvSupplierTransporterDriver.ToTable();
                    cbx.ColumnNum = 2;
                    cbx.ColumnWidth = "200; 500";
                    cbx.SelectedIndex = 0;
                    cbx.DropDownStyle = MTGCComboBox.CustomDropDownStyle.DropDownList;
                    cbx.DropDownBackColor = Color.FromArgb(192, 255, 192);
                    cbx.GridLineHorizontal = false;
                    cbx.GridLineVertical = true;
                    cbx.Focus();

                }

            }

        }

        private void cbxAddVehicleNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(cbxAddVehicleNo, "");
        }

        private void cbxAddVehicleNo_SelectedValueChanged(object sender, EventArgs e)
        {




        }

        private void cbxAddDriverNRIC_SelectedIndexChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(cbxAddDriverNRIC, "");
        }

        private void cbxAddDriverNRIC_SelectedValueChanged(object sender, EventArgs e)
        {

            MTGCComboBox cbx = (MTGCComboBox)sender;

            String driverNRIC = "";
            String driverName = "";
            string driverContactNo = "";
            String driverStatus = "";

            MTGCComboBoxItem itm;
            itm = (MTGCComboBoxItem)cbx.SelectedItem;

            DataView dv = dtSupplierTransporterDriver.DefaultView;

            if (itm != null)
            {
                driverNRIC = itm.Col1.ToString();
                driverName = itm.Col2.ToString();

                dv.RowFilter = $"DriverNRIC='{driverNRIC}'";

                foreach (DataRowView rowView in dv)
                {

                    driverName = rowView["DriverName"].ToString();
                    driverContactNo = rowView["DriverContactNo"].ToString();
                    driverStatus = rowView["DriverStatus"].ToString();

                }

            }

            txtAddDriverName.Text = driverName;
            txtAddDriverContactNo.Text = driverContactNo;
            txtAddDriverStatus.Text = driverStatus;


        }

        private void btnAddSave_Click(object sender, EventArgs e)
        {
            string deliveryScheduleMasterID = "";
            DateTime deliveryDate;

            int? deliveryPICContactID1 = null;
            int? deliveryPICContactID2 = null;

            string deliveryPICContactName1 = null;
            string deliveryPICContactName2 = null;

            string deliveryPICContactNo1 = null;
            string deliveryPICContactNo2 = null;

            string deliveryDateRemarks = "";

            string supplierCode = "";
            string supplierName = "";
            string transporterCode = "";
            string transporterName = "";

            string vehicleNo = "";

            string driverNRIC = "";
            string driverName = "";
            string driverContactNo = "";
            string driverStatus = "";


            string remarks = "";

            bool isValid = true;
            bool isSucceeded = false;

            PurchaseMaterialModel purchaseMaterialModel = new PurchaseMaterialModel();
            PurchaseDeliveryScheduleMasterModel purchaseDeliveryScheduleMasterModel = new PurchaseDeliveryScheduleMasterModel();

            try
            {

                deliveryScheduleMasterID = purchaseDeliveryScheduleService.GetNewDeliveryScheduleMasterID(Globals.conn);

                deliveryDate = dtpAddDeliveryDate.Value;

                if (cbxAddDeliveryPICContactName1.SelectedIndex >= 0)
                {

                    deliveryPICContactID1 = Convert.ToInt32(txtAddDeliveryPICContactID1.Text.Trim());
                    deliveryPICContactName1 = cbxAddDeliveryPICContactName1.Text.Trim();
                    deliveryPICContactNo1 = txtAddDeliveryPICContactNo1.Text.Trim();
                }

                if (cbxAddDeliveryPICContactName2.SelectedIndex >= 0)
                {
                    deliveryPICContactID2 = Convert.ToInt32(txtAddDeliveryPICContactID2.Text.Trim());
                    deliveryPICContactName2 = cbxAddDeliveryPICContactName2.Text.Trim();
                    deliveryPICContactNo2 = txtAddDeliveryPICContactNo2.Text.Trim();
                }

                deliveryDateRemarks = txtAddDeliveryDateRemarks.Text.Trim();

                supplierCode = cbxAddSupplierCode.Text.Trim();
                supplierName = txtAddSupplierName.Text.Trim();

                transporterCode = cbxAddTransporterCode.Text.Trim();
                transporterName = txtAddTransporterName.Text.Trim();

                vehicleNo = cbxAddVehicleNo.Text.Trim();

                driverNRIC = cbxAddDriverNRIC.Text.Trim();
                driverName = txtAddDriverName.Text.Trim();
                driverContactNo = txtAddDriverContactNo.Text.Trim();
                driverStatus = txtAddDriverStatus.Text.Trim();

                remarks = txtAddRemarks.Text.Trim();

                purchaseDeliveryScheduleMasterModel.deliveryScheduleMasterID = deliveryScheduleMasterID;
                purchaseDeliveryScheduleMasterModel.deliveryDate = deliveryDate;

                purchaseDeliveryScheduleMasterModel.deliveryPICContactID1 = deliveryPICContactID1;
                purchaseDeliveryScheduleMasterModel.deliveryPICContactName1 = deliveryPICContactName1;
                purchaseDeliveryScheduleMasterModel.deliveryPICContactNo1 = deliveryPICContactNo1;

                purchaseDeliveryScheduleMasterModel.deliveryPICContactID2 = deliveryPICContactID2;
                purchaseDeliveryScheduleMasterModel.deliveryPICContactName2 = deliveryPICContactName2;
                purchaseDeliveryScheduleMasterModel.deliveryPICContactNo2 = deliveryPICContactNo2;

                purchaseDeliveryScheduleMasterModel.deliveryDateRemarks = deliveryDateRemarks;

                purchaseDeliveryScheduleMasterModel.supplierCode = supplierCode;
                purchaseDeliveryScheduleMasterModel.supplierName = supplierName;

                purchaseDeliveryScheduleMasterModel.transporterCode = transporterCode;
                purchaseDeliveryScheduleMasterModel.transporterName = transporterName;

                purchaseDeliveryScheduleMasterModel.vehicleNo = vehicleNo;

                purchaseDeliveryScheduleMasterModel.driverNRIC = driverNRIC;
                purchaseDeliveryScheduleMasterModel.driverName = driverName;
                purchaseDeliveryScheduleMasterModel.driverContactNo = driverContactNo;
                purchaseDeliveryScheduleMasterModel.driverStatus = driverStatus;
                purchaseDeliveryScheduleMasterModel.remarks = remarks;
                purchaseDeliveryScheduleMasterModel.statusCode = "O"; // 0 = Open, C = Completed

                purchaseDeliveryScheduleMasterModel.originalDriverNRIC = driverNRIC;

                purchaseDeliveryScheduleMasterModel.createdBy = Globals.currentUserName;

                if (supplierCode.Length == 0)
                {
                    errorProvider.SetError(cbxAddSupplierCode, "Please select Supplier Code");

                    isValid = false;
                }

                if (transporterCode.Length == 0)
                {
                    errorProvider.SetError(cbxAddTransporterCode, "Please select Transporter Code");

                    isValid = false;
                }

                if (vehicleNo.Length == 0)
                {
                    errorProvider.SetError(cbxAddVehicleNo, "Please select Vehicle No");

                    isValid = false;
                }

                if (driverNRIC.Length == 0)
                {
                    errorProvider.SetError(cbxAddDriverNRIC, "Please select Driver NRIC");

                    isValid = false;
                }

                if (isValid == true)
                {
                    isSucceeded = purchaseDeliveryScheduleService.Add(Globals.conn, purchaseDeliveryScheduleMasterModel, dtDetailClone);

                    if (isSucceeded == true)
                    {
                        ControlButton(0);
                    }
                }

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

        }

        private void btnAddDeliveryMaterialSave_Click(object sender, EventArgs e)
        {
            string lastDeliveryScheduleDetailID;
            string deliveryScheduleMasterID;
            string deliveryScheduleDetailID;
            string purchaseOrderNo;
            string deliveryOrderNo;
            string materialCode;
            string materialName;
            string destinationCode;
            string destinationName;

            bool isValid = true;

            purchaseOrderNo = txtAddPurchaseOrderNo.Text.Trim();
            deliveryOrderNo = txtAddDeliveryOrderNo.Text.Trim();

            materialCode = cbxAddMaterialCode.Text.Trim();
            materialName = txtAddMaterialName.Text.Trim();

            destinationCode = cbxAddDestinationCode.Text.Trim();
            destinationName = txtAddDestinationName.Text.Trim();

            if (purchaseOrderNo.Length == 0)
            {
                errorProvider.SetError(txtAddPurchaseOrderNo, "Please input Purchase Order No");

                isValid = false;
            }

            //if (deliveryOrderNo.Length == 0)
            //{
            //    errorProvider.SetError(txtAddDeliveryOrderNo, "Please input Delivery Order No");

            //    isValid = false;
            //}

            if (materialCode.Length == 0)
            {
                errorProvider.SetError(cbxAddMaterialCode, "Please select Material Code");

                isValid = false;
            }

            if (destinationCode.Length == 0)
            {
                errorProvider.SetError(cbxAddDestinationCode, "Please select Destination Code");

                isValid = false;
            }

            if (isValid == true)
            {
                if (dtDetailClone.Rows.Count > 0)
                {
                    // Check duplicate based on Purchase Order No, Material Code,Destination Code
                    DataRow[] foundRows = dtDetailClone.Select($"PurchaseOrderNo = '{purchaseOrderNo}' AND MaterialCode = '{materialCode}' AND DestinationCode = '{destinationCode}'");

                    if (foundRows.Length == 0)
                    {
                        deliveryScheduleMasterID = txtAddDeliveryScheduleMasterID.Text.Trim().Replace("*", "");

                        DataRow lastRow = dtDetailClone.AsEnumerable().Last();

                        if (lastRow != null)
                        {
                            // Example: Accessing a cell value
                            lastDeliveryScheduleDetailID = lastRow.Field<string>("DeliveryScheduleDetailID");

                            deliveryScheduleDetailID = (Convert.ToInt32(lastDeliveryScheduleDetailID) + 1).ToString("D3");
                        }
                        else
                        {
                            deliveryScheduleDetailID = "001";
                        }


                        DataRow dr = dtDetailClone.NewRow();
                        dr["DeliveryScheduleDetailID"] = deliveryScheduleDetailID;
                        dr["DeliveryScheduleMasterID"] = deliveryScheduleMasterID;
                        dr["PurchaseOrderNo"] = purchaseOrderNo;
                        dr["DeliveryOrderNo"] = deliveryOrderNo;
                        dr["MaterialCode"] = materialCode;
                        dr["MaterialName"] = materialName;
                        dr["DestinationCode"] = destinationCode;
                        dr["DestinationName"] = destinationName;
                        dr["IsCompleted"] = false;
                        dr["Status"] = "O";

                        dtDetailClone.Rows.Add(dr);

                        btnAddDeliveryMaterialList_Click(this, e);
                    }
                    else
                    {
                        errorProvider.SetError(cbxAddMaterialCode, $"Material Code is found on Purchase Order No : {purchaseOrderNo} and Destination : {destinationName}");
                    }

                }
                else
                {
                    deliveryScheduleMasterID = txtAddDeliveryScheduleMasterID.Text.Trim().Replace("*", "");
                    deliveryScheduleDetailID = "001";

                    DataRow dr = dtDetailClone.NewRow();
                    dr["DeliveryScheduleMasterID"] = deliveryScheduleMasterID;
                    dr["DeliveryScheduleDetailID"] = deliveryScheduleDetailID;
                    dr["PurchaseOrderNo"] = purchaseOrderNo;
                    dr["DeliveryOrderNo"] = deliveryOrderNo;
                    dr["MaterialCode"] = materialCode;
                    dr["MaterialName"] = materialName;
                    dr["DestinationCode"] = destinationCode;
                    dr["DestinationName"] = destinationName;
                    dr["IsCompleted"] = false;
                    dr["Status"] = "O";

                    dtDetailClone.Rows.Add(dr);

                    btnAddDeliveryMaterialList_Click(this, e);

                }

            }



        }

        private void cbxAddMaterialCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(cbxAddMaterialCode, "");
        }

        private void cbxAddMaterialCode_SelectedValueChanged(object sender, EventArgs e)
        {

            MTGCComboBox cbx = (MTGCComboBox)sender;

            String materialCode = "";
            String materialName = "";

            MTGCComboBoxItem itm;

            materialCode = cbxAddMaterialCode.Text;

            itm = (MTGCComboBoxItem)cbx.SelectedItem;

            DataView dv = dtPurchaseMaterial.DefaultView;

            if (itm != null)
            {
                materialCode = itm.Col1.ToString();
                materialName = itm.Col2.ToString();

                dv.RowFilter = "MaterialCode='" + materialCode + "'";

                foreach (DataRowView rowView in dv)
                {

                    materialName = rowView["MaterialName"].ToString();

                }

            }

            txtAddMaterialName.Text = materialName;

        }

        private void cbxAddDestinationCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(cbxAddDestinationCode, "");
        }

        private void cbxAddDestinationCode_SelectedValueChanged(object sender, EventArgs e)
        {

            MTGCComboBox cbx = (MTGCComboBox)sender;

            String DestinationCode = "";
            String DestinationName = "";

            MTGCComboBoxItem itm;

            DestinationCode = cbxAddDestinationCode.Text;

            itm = (MTGCComboBoxItem)cbx.SelectedItem;

            DataView dv = dtDestination.DefaultView;

            if (itm != null)
            {
                DestinationCode = itm.Col1.ToString();
                DestinationName = itm.Col2.ToString();

                dv.RowFilter = "DestinationCode='" + DestinationCode + "'";

                foreach (DataRowView rowView in dv)
                {

                    DestinationName = rowView["DestinationName"].ToString();

                }

            }

            txtAddDestinationName.Text = DestinationName;

        }

        private void txtAddPurchaseOrderNo_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtAddPurchaseOrderNo, "");
        }

        private void txtAddDeliveryOrderNo_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtAddDeliveryOrderNo, "");
        }

        private void dgViewAddDeliveryMaterial_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var senderGrid = (DataGridView)sender;
            string deliveryScheduleMasterID = "";
            string deliveryScheduleDetailID = "";
            string materialCode = "";
            string destinationCode = "";


            if (senderGrid.Columns[e.ColumnIndex] is DataGridViewButtonColumn && e.RowIndex >= 0)
            {
                DataGridViewRow row = senderGrid.Rows[e.RowIndex];

                // 2. Fetch data from specific columns in that same row
                // You can use the column name string or the column index
                deliveryScheduleMasterID = row.Cells["colAddDeliveryScheduleMasterID"].Value?.ToString();
                deliveryScheduleDetailID = row.Cells["colAddDeliveryScheduleDetailID"].Value?.ToString();
                materialCode = row.Cells["colAddMaterialCode"].Value?.ToString();
                destinationCode = row.Cells["colAddDestinationCode"].Value?.ToString();

                if (MessageBox.Show($"Remove following : \n\nPurchase Order No : {deliveryScheduleDetailID} \nMaterial Code : {materialCode} \nDestination Code : {destinationCode}", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    DataRow[] foundRows = dtDetailClone.Select($"DeliveryScheduleMasterID = '{deliveryScheduleMasterID}' AND DeliveryScheduleDetailID = '{deliveryScheduleDetailID}'");

                    foreach (DataRow dr in foundRows)
                    {
                        dr.Delete(); // Marks row as deleted
                    }

                    dtDetailClone.AcceptChanges(); // Pe
                }

                lblAddMaterialRowCount.Text = $"Row Count : {dtDetailClone.Rows.Count}";

            }
        }

        private void txtKeyword_TextChanged(object sender, EventArgs e)
        {
            DataView dv = dtMaster.DefaultView;
            dv.RowFilter = string.Format("DeliveryScheduleMasterID LIKE '%{0}%'" +
                " OR CONVERT(DeliveryDate, 'System.String') LIKE '%{0}%'" +
                " OR SupplierCode LIKE '%{0}%'" +
                " OR SupplierName LIKE '%{0}%'" +
                " OR TransporterCode LIKE '%{0}%'" +
                " OR TransporterName LIKE '%{0}%'" +
                " OR DriverNRIC LIKE '%{0}%'" +
                " OR DriverName LIKE '%{0}%'" +
                " OR DriverContactNo LIKE '%{0}%'", txtKeyword.Text);

            if (dv.Count > 0)
            {
                lblRowCount.Text = $"Row Count : {dv.Count}";

                btnModeEdit.Enabled = true;
                btnModeDelete.Enabled = true;
            }
            else
            {
                lblRowCount.Text = "Row Count : -";

                btnModeEdit.Enabled = false;
                btnModeDelete.Enabled = false;
            }

        }

        private void btnModeDelete_Click(object sender, EventArgs e)
        {
            ControlButton(Mode.Delete);
        }

        private void dgViewDeleteDeliveryMaterial_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnDeleteConfirm_Click(object sender, EventArgs e)
        {
            Boolean isSucceeded = false;
            string deliveryScheduleMasterID = "";
            string cancellationReason = "";

            deliveryScheduleMasterID = txtDeleteDeliveryScheduleMasterID.Text.Trim();
            cancellationReason = txtDeleteCancellationReason.Text.Trim();

            DataTable dt = new DataTable();

            dt = dtDetailClone.Copy();
            DataView dv = dt.DefaultView;

            dv.RowFilter = $"DeliveryScheduleMasterID='{deliveryScheduleMasterID}' AND TicketNo <> ''";

            if (dv.Count > 0)
            {
                MessageBox.Show("Please kindly cancel all the Weight Ticket for this Delivery Sechedule first", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else
            {
                if (cancellationReason.Length > 0)
                {
                    if (MessageBox.Show($"Cancel Document No : {deliveryScheduleMasterID}", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        isSucceeded = purchaseDeliveryScheduleService.CancelDocument(Globals.conn, deliveryScheduleMasterID, cancellationReason);

                        if (isSucceeded == true)
                        {

                            ControlButton(0);
                        }
                    }
                }
                else
                {
                    if (cancellationReason.Length == 0)
                    {
                        errorProvider.SetError(txtDeleteCancellationReason, "Please input Document Cancellation Reason");

                    }
                }
            }
        }

        private void btnModeEdit_Click(object sender, EventArgs e)
        {
            ControlButton(Mode.Edit);
        }

        private void btnAddDeliveryMaterialDelete_Click(object sender, EventArgs e)
        {

        }

        private void cbxEditTransporterCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(cbxEditTransporterCode, "");

        }

        private void cbxEditTransporterCode_SelectedValueChanged(object sender, EventArgs e)
        {
            MTGCComboBox cbx = (MTGCComboBox)sender;

            String supplierCode = "";
            String transporterCode = "";
            String transporterName = "";

            MTGCComboBoxItem itm;

            supplierCode = txtEditSupplierCode.Text;

            itm = (MTGCComboBoxItem)cbx.SelectedItem;

            DataView dv = dtSupplierTransporter.DefaultView;

            if (itm != null)
            {
                transporterCode = itm.Col1.ToString();
                transporterName = itm.Col2.ToString();

                dv.RowFilter = "TransporterCode='" + transporterCode + "'";

                foreach (DataRowView rowView in dv)
                {

                    transporterName = rowView["TransporterName"].ToString();

                }

            }

            txtEditTransporterName.Text = transporterName;

            FilterVehicleNo(supplierCode, transporterCode, cbxEditVehicleNo);
            FilterDriverNRIC(supplierCode, transporterCode, cbxEditDriverNRIC);

        }

        private void cbxEditVehicleNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(cbxEditVehicleNo, "");
        }

        private void cbxEditVehicleNo_SelectedValueChanged(object sender, EventArgs e)
        {


        }

        private void cbxEditDriverNRIC_SelectedIndexChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(cbxEditDriverNRIC, "");
        }

        private void cbxEditDriverNRIC_SelectedValueChanged(object sender, EventArgs e)
        {

            MTGCComboBox cbx = (MTGCComboBox)sender;

            String driverNRIC = "";
            String driverName = "";
            string driverContactNo = "";
            String driverStatus = "";

            MTGCComboBoxItem itm;
            itm = (MTGCComboBoxItem)cbx.SelectedItem;

            DataView dv = dtSupplierTransporterDriver.DefaultView;

            if (itm != null)
            {
                driverNRIC = itm.Col1.ToString();
                driverName = itm.Col2.ToString();

                dv.RowFilter = $"DriverNRIC='{driverNRIC}'";

                foreach (DataRowView rowView in dv)
                {
                    driverName = rowView["DriverName"].ToString();
                    driverContactNo = rowView["DriverContactNo"].ToString();
                    driverStatus = rowView["DriverStatus"].ToString();

                }

            }

            txtEditDriverName.Text = driverName;
            txtEditDriverContactNo.Text = driverContactNo;
            txtEditDriverStatus.Text = driverStatus;

        }

        private void btnEditSave_Click(object sender, EventArgs e)
        {

            string deliveryScheduleMasterID = "";

            int? deliveryPICContactID1 = null;
            int? deliveryPICContactID2 = null;

            string deliveryPICContactName1 = null;
            string deliveryPICContactName2 = null;

            string deliveryPICContactNo1 = null;
            string deliveryPICContactNo2 = null;

            string deliveryDateRemarks = "";

            string supplierCode = "";
            string supplierName = "";
            string transporterCode = "";
            string transporterName = "";

            string vehicleNo = "";

            string driverNRIC = "";
            string driverName = "";
            string driverContactNo = "";
            string driverStatus = "";

            string remarks = "";

            bool isValid = true;
            bool isSucceeded = false;

            PurchaseMaterialModel purchaseMaterialModel = new PurchaseMaterialModel();
            PurchaseDeliveryScheduleMasterModel purchaseDeliveryScheduleMasterModel = new PurchaseDeliveryScheduleMasterModel();

            try
            {

                deliveryScheduleMasterID = txtEditDeliveryScheduleMasterID.Text.Trim();

                deliveryPICContactName1 = cbxEditDeliveryPICContactName1.Text.Trim();
                deliveryPICContactName2 = cbxEditDeliveryPICContactName2.Text.Trim();

                if (cbxEditDeliveryPICContactName1.SelectedIndex >= 0)
                {
                    deliveryPICContactID1 = Convert.ToInt32(txtEditDeliveryPICContactID1.Text.Trim());
                    deliveryPICContactName1 = cbxEditDeliveryPICContactName1.Text.Trim();
                    deliveryPICContactNo1 = txtEditDeliveryPICContactNo1.Text.Trim();
                }

                if (cbxEditDeliveryPICContactName2.SelectedIndex >= 0)
                {
                    deliveryPICContactID2 = Convert.ToInt32(txtEditDeliveryPICContactID2.Text.Trim());
                    deliveryPICContactName2 = cbxEditDeliveryPICContactName2.Text.Trim();
                    deliveryPICContactNo2 = txtEditDeliveryPICContactNo2.Text.Trim();
                }


                deliveryDateRemarks = txtEditDeliveryDateRemarks.Text.Trim();

                if (cbxEditTransporterCode.Visible == true)
                {
                    transporterCode = cbxEditTransporterCode.Text.Trim();
                    transporterName = txtEditTransporterName.Text.Trim();
                }
                else
                {
                    transporterCode = txtEditTransporterCode.Text.Trim();
                    transporterName = txtEditTransporterName.Text.Trim();
                }

                if (cbxEditVehicleNo.Visible == true)
                {
                    vehicleNo = cbxEditVehicleNo.Text.Trim();
                }
                else
                {
                    vehicleNo = txtEditVehicleNo.Text.Trim();
                }

                if (cbxEditDriverNRIC.Visible == true)
                {
                    driverNRIC = cbxEditDriverNRIC.Text.Trim();
                    driverName = txtEditDriverName.Text.Trim();
                    driverContactNo = txtEditDriverContactNo.Text.Trim();
                    driverStatus = txtEditDriverStatus.Text.Trim();
                }
                else
                {
                    driverNRIC = txtEditDriverNRIC.Text.Trim();
                    driverName = txtEditDriverName.Text.Trim();
                    driverContactNo = txtEditDriverContactNo.Text.Trim();
                    driverStatus = txtEditDriverStatus.Text.Trim();
                }

                remarks = txtEditRemarks.Text.Trim();

                purchaseDeliveryScheduleMasterModel.deliveryScheduleMasterID = deliveryScheduleMasterID;

                if (dtpEditDeliveryDate.Visible == false)
                {
                    purchaseDeliveryScheduleMasterModel.deliveryDate = deliveryDate;
                }
                else
                {
                    purchaseDeliveryScheduleMasterModel.deliveryDate = dtpEditDeliveryDate.Value;
                }


                purchaseDeliveryScheduleMasterModel.deliveryPICContactID1 = deliveryPICContactID1;
                purchaseDeliveryScheduleMasterModel.deliveryPICContactName1 = deliveryPICContactName1;
                purchaseDeliveryScheduleMasterModel.deliveryPICContactNo1 = deliveryPICContactNo1;

                purchaseDeliveryScheduleMasterModel.deliveryPICContactID2 = deliveryPICContactID2;
                purchaseDeliveryScheduleMasterModel.deliveryPICContactName2 = deliveryPICContactName2;
                purchaseDeliveryScheduleMasterModel.deliveryPICContactNo2 = deliveryPICContactNo2;

                purchaseDeliveryScheduleMasterModel.deliveryDateRemarks = deliveryDateRemarks;

                purchaseDeliveryScheduleMasterModel.supplierCode = supplierCode;
                purchaseDeliveryScheduleMasterModel.supplierName = supplierName;

                purchaseDeliveryScheduleMasterModel.transporterCode = transporterCode;
                purchaseDeliveryScheduleMasterModel.transporterName = transporterName;

                purchaseDeliveryScheduleMasterModel.vehicleNo = vehicleNo;

                purchaseDeliveryScheduleMasterModel.driverNRIC = driverNRIC;
                purchaseDeliveryScheduleMasterModel.driverName = driverName;
                purchaseDeliveryScheduleMasterModel.driverContactNo = driverContactNo;
                purchaseDeliveryScheduleMasterModel.driverStatus = driverStatus;
                purchaseDeliveryScheduleMasterModel.remarks = remarks;
                purchaseDeliveryScheduleMasterModel.updatedBy = Globals.currentUserName;

                if (transporterCode.Length == 0)
                {
                    errorProvider.SetError(cbxEditTransporterCode, "Please select Transporter Code");

                    isValid = false;
                }

                if (vehicleNo.Length == 0)
                {
                    errorProvider.SetError(cbxEditVehicleNo, "Please select Vehicle No");

                    isValid = false;
                }

                if (driverNRIC.Length == 0)
                {
                    errorProvider.SetError(cbxEditDriverNRIC, "Please select Driver NRIC");

                    isValid = false;
                }

                if (isValid == true)
                {

                    isSucceeded = purchaseDeliveryScheduleService.Edit(Globals.conn, purchaseDeliveryScheduleMasterModel, dtDetail, dtDetailClone);

                    if (isSucceeded == true)
                    {
                        ControlButton(0);
                    }
                 

                }

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void btnEditDeliveryMaterialList_Click(object sender, EventArgs e)
        {
            pnlEditDeliveryMaterialList.Visible = true;
            pnlEditDeliveryMaterialAdd.Visible = false;

            btnEditDeliveryMaterialAdd.Enabled = true;

            lblEditCaption18.Text = "LIST DELIVERY MATERIAL";

            lblEditMaterialRowCount.Text = $"Row Count : {dtDetailClone.Rows.Count}";

        }

        private void btnEditDeliveryMaterialAdd_Click(object sender, EventArgs e)
        {
            pnlEditDeliveryMaterialList.Visible = false;
            pnlEditDeliveryMaterialAdd.Visible = true;

            FilterPurchaseMaterial(cbxEditMaterialCode);
            FilterDestination(cbxEditDestinationCode);

            FilterDeliveryPIC(cbxEditDeliveryPICContactName1);
            FilterDeliveryPIC(cbxEditDeliveryPICContactName2);

            btnEditDeliveryMaterialAdd.Enabled = false;
            btnEditDeliveryMaterialList.Enabled = true;

            lblEditCaption18.Text = "ADD DELIVERY MATERIAL";
            txtEditPurchaseOrderNo.Focus();
        }

        private void dgViewEditDeliveryMaterial_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var senderGrid = (DataGridView)sender;
            string deliveryScheduleMasterID = "";
            string deliveryScheduleDetailID = "";
            string purchaseOrderNo = "";
            string deliveryOrderNo = "";
            string materialCode = "";
            string destinationCode = "";
            string ticketNo = "";

            if (senderGrid.Columns[e.ColumnIndex] is DataGridViewButtonColumn && e.RowIndex >= 0)
            {
                DataGridViewRow row = senderGrid.Rows[e.RowIndex];

                // 2. Fetch data from specific columns in that same row
                // You can use the column name string or the column index
                deliveryScheduleMasterID = row.Cells["colEditDeliveryScheduleMasterID"].Value?.ToString();
                deliveryScheduleDetailID = row.Cells["colEditDeliveryScheduleDetailID"].Value?.ToString();
                purchaseOrderNo = row.Cells["colEditPurchaseOrderNo"].Value?.ToString();
                deliveryOrderNo = row.Cells["colEditDeliveryOrderNo"].Value?.ToString();
                materialCode = row.Cells["colEditMaterialCode"].Value?.ToString();
                destinationCode = row.Cells["colEditDestinationCode"].Value?.ToString();
                ticketNo = row.Cells["colEditTicketNo"].Value?.ToString();

                if (ticketNo.Trim().Length == 0)
                {
                    if (MessageBox.Show($"Remove following : \n\nPurchase Order No : {purchaseOrderNo} \nMaterial Code : {materialCode} \nDestination Code : {destinationCode}", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        DataRow[] foundRows = dtDetailClone.Select($"DeliveryScheduleMasterID = '{deliveryScheduleMasterID}' AND DeliveryScheduleDetailID = '{deliveryScheduleDetailID}'");

                        foreach (DataRow dr in foundRows)
                        {
                            dr.Delete(); // Marks row as deleted
                        }

                        dtDetailClone.AcceptChanges(); // Pe
                    }

                    lblEditMaterialRowCount.Text = $"Row Count : {dtDetailClone.Rows.Count}";
                }
                else
                {
                    MessageBox.Show("Please kindly cancel the Weight Ticket first", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
        }

        private void cbxEditMaterialCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(cbxEditMaterialCode, "");
        }

        private void cbxEditMaterialCode_SelectedValueChanged(object sender, EventArgs e)
        {
            MTGCComboBox cbx = (MTGCComboBox)sender;

            String materialCode = "";
            String materialName = "";

            MTGCComboBoxItem itm;

            materialCode = cbxEditMaterialCode.Text;

            itm = (MTGCComboBoxItem)cbx.SelectedItem;

            DataView dv = dtPurchaseMaterial.DefaultView;

            if (itm != null)
            {
                materialCode = itm.Col1.ToString();
                materialName = itm.Col2.ToString();

                dv.RowFilter = "MaterialCode='" + materialCode + "'";

                foreach (DataRowView rowView in dv)
                {

                    materialName = rowView["MaterialName"].ToString();

                }

            }

            txtEditMaterialName.Text = materialName;
        }

        private void cbxEditDestinationCode_SelectedIndexChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(cbxEditDestinationCode, "");
        }
        private void cbxEditDestinationCode_SelectedValueChanged(object sender, EventArgs e)
        {

            MTGCComboBox cbx = (MTGCComboBox)sender;

            String DestinationCode = "";
            String DestinationName = "";

            MTGCComboBoxItem itm;

            DestinationCode = cbxEditDestinationCode.Text;

            itm = (MTGCComboBoxItem)cbx.SelectedItem;

            DataView dv = dtDestination.DefaultView;

            if (itm != null)
            {
                DestinationCode = itm.Col1.ToString();
                DestinationName = itm.Col2.ToString();

                dv.RowFilter = "DestinationCode='" + DestinationCode + "'";

                foreach (DataRowView rowView in dv)
                {

                    DestinationName = rowView["DestinationName"].ToString();

                }

            }

            txtEditDestinationName.Text = DestinationName;

        }



        private void txtEditPurchaseOrderNo_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtEditPurchaseOrderNo, "");
        }

        private void txtEditDeliveryOrderNo_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtEditDeliveryOrderNo, "");
        }

        private void btnEditDeliveryMaterialSave_Click(object sender, EventArgs e)
        {
            string lastDeliveryScheduleDetailID;
            string deliveryScheduleMasterID;
            string deliveryScheduleDetailID;
            string purchaseOrderNo;
            string deliveryOrderNo;
            string materialCode;
            string materialName;
            string destinationCode;
            string destinationName;

            bool isValid = true;

            purchaseOrderNo = txtEditPurchaseOrderNo.Text.Trim();
            deliveryOrderNo = txtEditDeliveryOrderNo.Text.Trim();

            materialCode = cbxEditMaterialCode.Text.Trim();
            materialName = txtEditMaterialName.Text.Trim();

            destinationCode = cbxEditDestinationCode.Text.Trim();
            destinationName = txtEditDestinationName.Text.Trim();

            if (purchaseOrderNo.Length == 0)
            {
                errorProvider.SetError(txtEditPurchaseOrderNo, "Please input Purchase Order No");

                isValid = false;
            }

            //if (deliveryOrderNo.Length == 0)
            //{
            //    errorProvider.SetError(txtEditDeliveryOrderNo, "Please input Delivery Order No");

            //    isValid = false;
            //}

            if (materialCode.Length == 0)
            {
                errorProvider.SetError(cbxEditMaterialCode, "Please select Material Code");

                isValid = false;
            }

            if (destinationCode.Length == 0)
            {
                errorProvider.SetError(cbxEditDestinationCode, "Please select Destination Code");

                isValid = false;
            }

            if (isValid == true)
            {

                // Check duplicate based on Purchase Order No, Material Code,Destination Code
                DataRow[] foundRows = dtDetailClone.Select($"PurchaseOrderNo = '{purchaseOrderNo}' AND DeliveryOrderNo = '{deliveryOrderNo}' AND MaterialCode = '{materialCode}' AND DestinationCode = '{destinationCode}'");

                if (foundRows.Length == 0)
                {

                    deliveryScheduleMasterID = txtEditDeliveryScheduleMasterID.Text.Trim().Replace("*", "");

                    if (dtDetailClone.Rows.Count > 0)
                    {
                        DataRow lastRow = dtDetailClone.AsEnumerable().Last();

                        if (lastRow != null)
                        {
                            // Example: Accessing a cell value
                            lastDeliveryScheduleDetailID = lastRow.Field<string>("DeliveryScheduleDetailID");

                            deliveryScheduleDetailID = (Convert.ToInt32(lastDeliveryScheduleDetailID) + 1).ToString("D3");
                        }
                        else
                        {
                            deliveryScheduleDetailID = "001";
                        }
                    }
                    else
                    {
                        deliveryScheduleDetailID = "001";
                    }


                    DataRow dr = dtDetailClone.NewRow();
                    dr["DeliveryScheduleDetailID"] = deliveryScheduleDetailID;
                    dr["DeliveryScheduleMasterID"] = deliveryScheduleMasterID;
                    dr["PurchaseOrderNo"] = purchaseOrderNo;
                    dr["DeliveryOrderNo"] = deliveryOrderNo;
                    dr["MaterialCode"] = materialCode;
                    dr["MaterialName"] = materialName;
                    dr["DestinationCode"] = destinationCode;
                    dr["DestinationName"] = destinationName;
                    dr["IsCompleted"] = 0;
                    dr["Status"] = "O";

                    dtDetailClone.Rows.Add(dr);

                    btnEditDeliveryMaterialList_Click(this, e);
                }
                else
                {
                    errorProvider.SetError(cbxEditMaterialCode, $"Material Code is found on Purchase Order No : {purchaseOrderNo} and Destination : {destinationName}");
                }

            }
        }

        private void btnAddCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"Cancel current process", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ControlButton(0);
            }
        }

        private void btnDeleteCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"Cancel current process", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ControlButton(0);
            }
        }

        private void gbxEdit_Enter(object sender, EventArgs e)
        {


        }

        private void btnEditCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"Cancel current process", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ControlButton(0);
            }
        }

        private void dgViewDetail_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblRowCount_Click(object sender, EventArgs e)
        {

        }

        private void txtEditDeliveryDateRemarks_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAddDeliveryDateRemarks_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtDeleteCancellationReason_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtDeleteCancellationReason, "");
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            String yearMonth = "";
            string status = "";

            txtYear.Text = cbxYear.Text.Trim();
            txtMonth.Text = cbxMonth.Text.Trim();
            txtStatus.Text = cbxStatus.Text.Trim();

            yearMonth = cbxYear.Text + cbxMonth.Text;

            status = cbxStatus.Text;

            dtMaster = purchaseDeliveryScheduleService.ListByStatus(Globals.conn, yearMonth, status);

            DataView dv = dtMaster.DefaultView;

            dgViewMaster.DataSource = dv;

            lblRowCount.Text = string.Format("Row Count : {0}", dv.Count.ToString());

            if (dv.Count == 0)
            {
                lblMaterialRowCount.Text = "Row Count : 0";

                btnModeEdit.Enabled = false;
                btnModeDelete.Enabled = false;
            }

            btnModeList.Enabled = false;
            btnModeAdd.Enabled = true;

            btnClose.Enabled = true;

            btnSelect.Enabled = false;
            btnNext.Enabled = true;

            cbxYear.Visible = false;
            txtYear.Visible = true;

            cbxMonth.Visible = false;
            txtMonth.Visible = true;

            cbxStatus.Visible = false;
            txtStatus.Visible = true;

            txtKeyword.ReadOnly = false;
            txtKeyword.ForeColor = Color.White;

        }

        private void btnNext_Click(object sender, EventArgs e)
        {

            ControlButton(0);

        }

        private void cbxAddDeliveryPICContactName1_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        private void cbxAddDeliveryPICContactName2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbxAddDeliveryPICContactName1_SelectedValueChanged(object sender, EventArgs e)
        {

            MTGCComboBox cbx = (MTGCComboBox)sender;


            String contactName = "";
            String contactNo = "";
            int contactID = 0;

            MTGCComboBoxItem itm;
            itm = (MTGCComboBoxItem)cbx.SelectedItem;

            DataView dv = dtDeliveryPIC.DefaultView;

            if (itm != null)
            {
                contactName = itm.Col1.ToString();
                contactNo = itm.Col2.ToString();

                dv.RowFilter = $"ContactName='{contactName}'";

                foreach (DataRowView rowView in dv)
                {
                    contactNo = rowView["ContactNo"].ToString();
                    contactID = (int)rowView["ContactID"];
                }

            }

            txtAddDeliveryPICContactNo1.Text = contactNo;
            txtAddDeliveryPICContactID1.Text = contactID.ToString();


        }

        private void cbxAddDeliveryPICContactName2_SelectedValueChanged(object sender, EventArgs e)
        {

            MTGCComboBox cbx = (MTGCComboBox)sender;

            String contactName = "";
            String contactNo = "";
            int contactID = 0;

            MTGCComboBoxItem itm;
            itm = (MTGCComboBoxItem)cbx.SelectedItem;

            DataView dv = dtDeliveryPIC.DefaultView;

            if (itm != null)
            {
                contactName = itm.Col1.ToString();
                contactNo = itm.Col2.ToString();

                dv.RowFilter = $"ContactName='{contactName}'";

                foreach (DataRowView rowView in dv)
                {

                    contactNo = rowView["ContactNo"].ToString();
                    contactID = (int)rowView["ContactID"];
                }

            }

            txtAddDeliveryPICContactNo2.Text = contactNo;
            txtAddDeliveryPICContactID2.Text = contactID.ToString();

        }

        private void cbxAddDeliveryPICContactName1_TextChanged(object sender, EventArgs e)
        {
            txtAddDeliveryPICContactNo1.Clear();
            txtAddDeliveryPICContactID1.Clear();
        }

        private void cbxAddDeliveryPICContactName2_TextChanged(object sender, EventArgs e)
        {
            txtAddDeliveryPICContactNo2.Clear();
            txtAddDeliveryPICContactID2.Clear();
        }

        private void cbxEditDeliveryPICContactName1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbxEditDeliveryPICContactName1_TextChanged(object sender, EventArgs e)
        {
            txtEditDeliveryPICContactNo1.Clear();
            txtEditDeliveryPICContactID1.Clear();
        }

        private void cbxEditDeliveryPICContactName2_TextChanged(object sender, EventArgs e)
        {
            txtEditDeliveryPICContactNo2.Clear();
            txtEditDeliveryPICContactID2.Clear();
        }

        private void cbxEditDeliveryPICContactName2_SelectedIndexChanged(object sender, EventArgs e)
        {
            //cbxEditDeliveryPICContactName2_SelectedValueChanged(sender, e);
        }

        private void cbxEditDeliveryPICContactName1_SelectedValueChanged(object sender, EventArgs e)
        {
            MTGCComboBox cbx = (MTGCComboBox)sender;

            String contactName = "";
            String contactNo = "";
            string contactID = "";

            MTGCComboBoxItem itm;
            itm = (MTGCComboBoxItem)cbx.SelectedItem;

            DataView dv = dtDeliveryPIC.DefaultView;

            if (itm != null)
            {
                contactName = itm.Col1.ToString();
                contactNo = itm.Col2.ToString();

                dv.RowFilter = $"ContactName='{contactName}'";

                foreach (DataRowView rowView in dv)
                {
                    contactNo = rowView["ContactNo"].ToString();
                    contactID = rowView["ContactID"].ToString();
                }

            }

            txtEditDeliveryPICContactNo1.Text = contactNo;
            txtEditDeliveryPICContactID1.Text = contactID;
        }

        private void cbxEditDeliveryPICContactName2_SelectedValueChanged(object sender, EventArgs e)
        {
            MTGCComboBox cbx = (MTGCComboBox)sender;

            String contactName = "";
            String contactNo = "";
            string contactID = "";

            MTGCComboBoxItem itm;
            itm = (MTGCComboBoxItem)cbx.SelectedItem;

            DataView dv = dtDeliveryPIC.DefaultView;

            if (itm != null)
            {
                contactName = itm.Col1.ToString();
                contactNo = itm.Col2.ToString();

                dv.RowFilter = $"ContactName='{contactName}'";

                foreach (DataRowView rowView in dv)
                {
                    contactNo = rowView["ContactNo"].ToString();
                    contactID = rowView["ContactID"].ToString();
                }

            }

            txtEditDeliveryPICContactNo2.Text = contactNo;
            txtEditDeliveryPICContactID2.Text = contactID;
        }

        private void cbxEditDeliveryPICContactName1_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            //cbxEditDeliveryPICContactName1_SelectedValueChanged(sender, e);
        }

        private void lblEditCaption25_Click(object sender, EventArgs e)
        {

        }

        private void pnlEdit_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtEditDeliveryScheduleMasterID_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
