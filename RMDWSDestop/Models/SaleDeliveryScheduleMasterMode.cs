
using System.ComponentModel;
using System;

namespace RMDWSDesktop.Models
{
    internal class SaleDeliveryScheduleMasterModel
    {
        public string deliveryScheduleMasterID { get; set; }
        public DateTime deliveryDate { get; set; }

        public string deliveryDateRemarks { get; set; }
        public int? deliveryPICContactID1 { get; set; }
        public int? deliveryPICContactID2 { get; set; }
        public string deliveryPICContactNo1 { get; set; }
        public string deliveryPICContactNo2 { get; set; }
        public string deliveryPICContactName1 { get; set; }
        public string deliveryPICContactName2 { get; set; }

        public string customerCode { get; set; }
        public string customerName { get; set; }
        public string customerContactPerson { get; set; }
        public string customerContactNo { get; set; }
        public string transporterCode { get; set; }
        public string transporterName { get; set; }
        public string vehicleNo { get; set; }
        public string driverNRIC { get; set; }
        public string driverName { get; set; }
        public string driverStatus { get; set; }
        public string driverContactNo { get; set; }
        public string originalDriverNRIC { get; set; }
        public string remarks { get; set; }
        public DateTime createdOn { get; set; }
        public string createdBy { get; set; }
        public DateTime updatedOn { get; set; }
        public string updatedBy { get; set; }
        public bool isCancelled { get; set; }
        public DateTime cancelledOn { get; set; }
        public string cancelledBy { get; set; }
        public string statusCode { get; set; }
      
    }
}
