using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using RMDWSDesktop.Models;

namespace RMDWSDesktop
{
    public partial class frmCrystalReportViewer : Form
    {


        public frmCrystalReportViewer()
        {
            InitializeComponent();
        }

        public frmCrystalReportViewer(string reportType, List<WeightTicketModel> weightTicketList)
        {
            InitializeComponent();

            LoadTicket(reportType, weightTicketList);
        }

        public frmCrystalReportViewer(List<DeliveryOrderReportModel> deliveryOrderRows)
        {
            InitializeComponent();
            LoadDeliveryOrder(deliveryOrderRows);
        }

        public frmCrystalReportViewer(List<GatePassReportModel> gatePassRows)
        {
            InitializeComponent();
            LoadGatePass(gatePassRows);
        }

        public frmCrystalReportViewer(string reportType, List<WeightTicketModel> weightTicketList, string[] param)
        {
            InitializeComponent();

            LoadReport(reportType, weightTicketList, param);
        }


        private void frmCrystalReportViewer_Load(object sender, EventArgs e)
        {


        }

        private void LoadDeliveryOrder(List<DeliveryOrderReportModel> deliveryOrderRows)
        {
            ReportDocument rpt = new Reports.DeliveryOrder();
            rpt.SetDataSource(CreatePaddedReportDataTable(deliveryOrderRows, 16));

            crViewer.ReportSource = rpt;
            crViewer.Refresh();
        }

        private void LoadGatePass(List<GatePassReportModel> gatePassRows)
        {
            ReportDocument rpt = new Reports.GatePass();
            HideTimeFromDateTimeFields(rpt);
            rpt.SetDataSource(CreatePaddedReportDataTable(gatePassRows, 3));

            crViewer.ReportSource = rpt;
            crViewer.Refresh();
        }

        private static void HideTimeFromDateTimeFields(ReportDocument reportDocument)
        {
            foreach (Section section in reportDocument.ReportDefinition.Sections)
            {
                foreach (ReportObject reportObject in section.ReportObjects)
                {
                    if (reportObject.Kind != ReportObjectKind.FieldObject)
                    {
                        continue;
                    }

                    try
                    {
                        FieldObject field = (FieldObject)reportObject;
                        if (field.DataSource.ValueType != FieldValueType.DateTimeField)
                        {
                            continue;
                        }

                        DateTimeFieldFormat dateTimeFormat = field.FieldFormat.DateTimeFormat;
                        dateTimeFormat.DateTimeSeparator = string.Empty;
                        dateTimeFormat.TimeFormat.HourFormat = HourFormat.NoHour;
                        dateTimeFormat.TimeFormat.MinuteFormat = MinuteFormat.NoMinute;
                        dateTimeFormat.TimeFormat.SecondFormat = SecondFormat.NumericNoSecond;
                    }
                    catch (Exception)
                    {
                        // Ignore fields that are not DateTime fields.
                    }
                }
            }
        }
        private static DataTable CreatePaddedReportDataTable<T>(IList<T> reportRows, int detailRowsPerPage)
        {
            var table = new DataTable(typeof(T).Name);
            var properties = typeof(T).GetProperties();

            foreach (var property in properties)
            {
                Type columnType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;
                table.Columns.Add(property.Name, columnType);
            }

            foreach (T reportRow in reportRows)
            {
                DataRow dataRow = table.NewRow();
                foreach (var property in properties)
                {
                    object value = property.GetValue(reportRow, null);
                    dataRow[property.Name] = value ?? DBNull.Value;
                }
                table.Rows.Add(dataRow);
            }

            int rowsToPad = (detailRowsPerPage - (table.Rows.Count % detailRowsPerPage)) % detailRowsPerPage;
            DataRow firstDataRow = table.Rows.Count > 0 ? table.Rows[0] : null;
            string[] repeatedHeaderFields = { "LorryNo", "DriverName", "ICNo", "CreatedBy", "Date", "ContractorName", "VehicleNumber", "Reason" };

            for (int index = 0; index < rowsToPad; index++)
            {
                DataRow paddingRow = table.NewRow();
                if (firstDataRow != null)
                {
                    foreach (string fieldName in repeatedHeaderFields)
                    {
                        if (table.Columns.Contains(fieldName))
                        {
                            paddingRow[fieldName] = firstDataRow[fieldName];
                        }
                    }
                }

                table.Rows.Add(paddingRow);
            }

            return table;
        }
        private void LoadTicket(string reportType, List<WeightTicketModel> weightTicketList)
        {
            string reportPath = "";
            // Instantiate a new report document object
            ReportDocument rpt = new ReportDocument();

            reportPath = Application.StartupPath + @"\Reports\WeightTicket.rpt";
           
            rpt.Load(reportPath);

            rpt.SetDataSource(weightTicketList);

            switch (reportType.ToUpper())
            {
                // Purchase Weight Ticket
                case "PWT":
                    {
                        rpt.SetParameterValue("TransType", "P");
                    }
                    break;
                // Sale Weight Ticket
                case "SWT":
                    {
                        rpt.SetParameterValue("TransType", "S");
                    }
                    break;
            }           

            // Assign the document to the viewer's source property
            crViewer.ReportSource = rpt;
            crViewer.Refresh();
        }

        private void LoadReport(string reportType, List<WeightTicketModel> weightTicketList, string[] param)
        {
            string reportPath = "";
            // Instantiate a new report document object
            ReportDocument rpt = new ReportDocument();

            switch (reportType.ToUpper())
            {

                // Purchase Weight Ticket List
                case "PWTL":
                    {
                        reportPath = Application.StartupPath + @"\Reports\WeightTicketReport.rpt";
                    }
                    break;
                // Sale Weight Ticket List
                case "SWTL":
                    {
                        reportPath = Application.StartupPath + @"\Reports\WeightTicketReport.rpt";
                    }
                    break;
            }

            rpt.Load(reportPath);

            rpt.SetDataSource(weightTicketList);

            // Assign the document to the viewer's source property
            rpt.SetParameterValue("TransType", param[0]);
            rpt.SetParameterValue("Year", param[1]);
            rpt.SetParameterValue("Month", param[2]);
            rpt.SetParameterValue("Status", param[3]);

            crViewer.ReportSource = rpt;           
            crViewer.Refresh();
        }

    }
}
