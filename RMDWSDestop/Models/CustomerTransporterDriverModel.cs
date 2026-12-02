
using System.ComponentModel;
using System;

namespace RMDWSDesktop.Models
{
    public class CustomerTransporterDriverModel
    {

        public string customerCode { get; set; }
        public string customerName { get; set; }

        public string transporterCode { get; set; }
        public string transporterName { get; set; }
        public string driverNRIC { get; set; }
        public string driverName { get; set; }
        public string driverStatus { get; set; }
        public string contactNo { get; set; }

        public bool isActive { get; set; }
        public DateTime createdOn { get; set; }
        public string createdBy { get; set; }
        public DateTime updatedOn { get; set; }
        public string updatedBy { get; set; }



    }
}
