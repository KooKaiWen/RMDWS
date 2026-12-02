
using System.ComponentModel;
using System;

namespace RMDWSDesktop.Models
{
    public class UserModel
    {
        public string userID { get; set; }
        public string userPassword { get; set; }

        public string userName { get; set; }

        public string userType { get; set; }

        public bool isActive { get; set; }
        public DateTime createdOn { get; set; }
        public string createdBy { get; set; }
        public DateTime updatedOn { get; set; }
        public string updatedBy { get; set; }



    }
}
