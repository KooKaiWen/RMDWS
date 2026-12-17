using System;

namespace RMDWSDesktop.Models
{
    public class GatePassReportModel
    {
        public DateTime Date { get; set; }
        public string SerialNo { get; set; }
        public string ContractorName { get; set; }
        public string DriverName { get; set; }
        public string VehicleNumber { get; set; }
        public string OutgoingItem { get; set; }
        public string TicketNos { get; set; }
        public decimal Quantity { get; set; }
        public string Reason { get; set; }
    }
}
