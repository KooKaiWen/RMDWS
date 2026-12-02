using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMDWSDesktop.Models
{
    internal class TicketAmendModel
    {
        public string deliveryScheduleMasterID { get; set; }
        public string deliveryScheduleDetailID { get; set; }

        public string driverNRIC { get; set; }
        public string remarks { get; set; }

        public string deliveryOrder { get; set; }
        public string destinationCode { get; set; }

    }
}
