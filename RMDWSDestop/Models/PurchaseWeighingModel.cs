
using System.ComponentModel;
using System;

namespace RMDWSDesktop.Models
{
    public class PurchaseWeighingModel
    {

        public string ticketNo { get; set; }
        public DateTime ticketDate { get; set; }
        public string deliveryScheduleMasterID { get; set; }
        public string deliveryScheduleDetailID { get; set; }        
        public string remarks { get; set; }

        public int inWeight { get; set; }
        public DateTime inTime { get; set; }        
        public string inWeighedBy { get; set; }
        public bool isInWeighed {  get; set; }

        public int outWeight { get; set; }
        public DateTime outTime { get; set; }
        public string outWeighedBy { get; set; }
        public bool isOutWeighed { get; set; }
        public int netWeight { get; set; }

        public bool isCancelled { get; set; }
        public string cancellationReason { get; set; }
        public DateTime cancelledDate { get; set; }
        public string cancelledBy { get; set; }




    }
}
