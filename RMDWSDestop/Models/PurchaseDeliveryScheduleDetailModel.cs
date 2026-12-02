
using System.ComponentModel;
using System;

namespace RMDWSDesktop.Models
{
    internal class PurchaseDeliveryScheduleDetailModel
    {
        public string deliveryScheduleDetailID { get; set; }
        public string deliveryScheduleMasterID { get; set; }
        public string purchaseOrderNo { get; set; }
        public string deliveryOrderNo { get; set; }
        public string materialCode { get; set; }
        public string materialName { get; set; }
        public string destinationCode { get; set; }
        public string destinationName { get; set; }

        public Boolean isDeliveried { get; set; }
        public int deliveredWeight { get; set; }

    }
}
