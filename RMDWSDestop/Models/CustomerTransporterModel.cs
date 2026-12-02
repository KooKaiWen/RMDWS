
using System.ComponentModel;
using System;

namespace RMDWSDesktop.Models
{
    public class CustomerTransporterModel
    {
        public string customerCode { get; set; }
        public string customerName { get; set; }

        public string transporterCode { get; set; }
        public string transporterName { get; set; }

        public string contactPerson { get; set; }

        public string contactNo { get; set; }

        public string address { get; set; }

        public bool isActive { get; set; }
        public DateTime createdOn { get; set; }
        public string createdBy { get; set; }
        public DateTime updatedOn { get; set; }
        public string updatedBy { get; set; }

    }
}
