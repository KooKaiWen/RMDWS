using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMDWSDesktop
{
    public static class Globals
    {  
        public static string currentUserID { get; set; } = "";
        public static string currentUserName { get; set; } = "";
        public static string currentUserPassword { get; set; } = "";
        public static string currentUserType { get; set; } = "";

        // Database connection string
        public static string conn { get; set; } = "";

        // LPR API to receive json data from LPR Camera
        public static string lprAPIServerIP { get; set; } = "";

        // COM 1 : Weighing Bridge
        public static string weigherCOMSetting { get; set; } = "";

        // COM 2 : LPR Display
        public static string lprDisplayCOMSetting { get; set; } = "";

        // COM 3 : Barrier Gate
        public static string barrierGateCOMSetting { get; set; } = "";
        public static string barrierGateRelay { get; set; } = "";

        // COM 4 : Traffic Light
        public static string trafficeLightCOMSetting { get; set; } = "";

        // Manual Input Weight Allowed
        public static string isAllowedManualWeightInput { get; set; } = "";

    }
}
