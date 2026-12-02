
using System.ComponentModel;
using System;

namespace RMDWSDesktop.Models
{
    public class DeliveryPICModel
    {

        public int contactID { get; set; }
        public string contactNo { get; set; }       
        public string contactName { get; set; }
        public bool isActive { get; set; }
        public DateTime createdOn { get; set; }
        public string createdBy { get; set; }
        public DateTime updatedOn { get; set; }
        public string updatedBy { get; set; }

    }
}
