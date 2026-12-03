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
            rpt.SetDataSource(deliveryOrderRows);

            crViewer.ReportSource = rpt;
            crViewer.Refresh();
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
