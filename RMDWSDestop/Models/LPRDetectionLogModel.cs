using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMDWSDesktop.Models
{
    internal class LPRDetectionLogModel
    {

        public string processType { get; set; }

        public string vehicleNo { get; set; }

        public string result { get; set; }

        public bool isManual { get; set; }

        public string deliveryScheduleMasterID { get; set; }

    }
}
