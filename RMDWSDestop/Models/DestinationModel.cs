
using System.ComponentModel;
using System;

namespace RMDWSDesktop.Models
{
    public class DestinationModel
    {
        public string destinationCode { get; set; }
       
        public string destinationName { get; set; }

        public bool isActive { get; set; }
        public DateTime createdOn { get; set; }
        public string createdBy { get; set; }
        public DateTime updatedOn { get; set; }
        public string updatedBy { get; set; }



    }
}
