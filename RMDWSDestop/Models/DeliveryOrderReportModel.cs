using System;

namespace RMDWSDesktop.Models
{
    /// <summary>
    /// One item row supplied to the Delivery Order Crystal Report.
    /// Header values are repeated on each row so Crystal can use one list data source.
    /// </summary>
    public class DeliveryOrderReportModel
    {
        public string DeliveryScheduleMasterID { get; set; }
        public string DeliveryScheduleDetailID { get; set; }
        public string DONo { get; set; }
        public string CreatedBy { get; set; }
        public int LineNo { get; set; }
        public DateTime DeliveryDate { get; set; }

        public string CustomerCode { get; set; }
        public string CustomerName { get; set; }

        public string ItemCode { get; set; }
        public string Description { get; set; }
        public string TicketNos { get; set; }
        public decimal Quantity { get; set; }
        public string Unit { get; set; }

        public string LorryNo { get; set; }
        public string DriverName { get; set; }
        public string ICNo { get; set; }
    }
}
