using System.Collections.Generic;

namespace RMDWSDesktop.Models
{
    public class DeliveryOrderIssueGroup
    {
        public DeliveryOrderIssueGroup()
        {
            TicketNos = new List<string>();
        }

        public string CustomerCode { get; set; }
        public string VehicleNo { get; set; }
        public string DeliveryOrderNo { get; set; }
        public int VersionNo { get; set; }
        public int? ReusedFromVersionNo { get; set; }
        public List<string> TicketNos { get; private set; }
    }
}
