using System.ComponentModel;
using System;


namespace RMDWSDesktop.Models
{
    public class WeightTicketModel
    {
        public string ticketNo { get; set; }
        public DateTime ticketDate { get; set; }

        public string supplierCustomerCode { get; set; }
        public string supplierCustomerName { get; set; }

        public string transporterCode { get; set; }
        public string transporterName { get; set; }

        public string vehicleNo { get; set; }

        public string driverNRIC { get; set; }
        public string driverName { get; set; }

        public string materialCode { get; set; }
        public string materialName { get; set; }

        public string destinationCode { get; set; }
        public string destinationName { get; set; }

        public string purchaseOrderNo { get; set; }
        public string deliveryOrderNo { get; set; }

        public string  remarks { get; set; }

        public int inWeight { get; set; }
        public string inTime { get; set; }

        public int outWeight { get; set; }
        public string outTime { get; set; }

        public string outWeighedBy { get; set; }

        public int netWeight { get; set; }

        public string status { get; set; }
      

        public bool isCancelled { get; set; }

        public string cancellationReason { get; set; }


    }
}
