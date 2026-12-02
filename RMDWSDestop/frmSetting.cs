using Microsoft.IdentityModel.Protocols;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RMDWSDesktop
{
    public partial class frmSetting : Form
    {
        public frmSetting()
        {
            InitializeComponent();

            string[] param;

            int idx = -1;


            if (Globals.lprDisplayCOMSetting.ToString().Trim() != "")
            {

                param = Globals.lprDisplayCOMSetting.Split(',');

                idx = cbxLPRDisplayComPort.FindStringExact(param[0]);
                cbxLPRDisplayComPort.SelectedIndex = idx;
            }

            if (Globals.barrierGateCOMSetting.ToString().Trim() != "")
            {

                param = Globals.barrierGateCOMSetting.Split(',');

                idx = cbxBarrierGateComPort.FindStringExact(param[0]);
                cbxBarrierGateComPort.SelectedIndex = idx;
            }

            if (Globals.weigherCOMSetting.ToString().Trim() != "")
            {
                param = Globals.weigherCOMSetting.Split(',');

                idx = cbxWeigherComPort.FindStringExact(param[0]);
                cbxWeigherComPort.SelectedIndex = idx;
            }

            if (Globals.isAllowedManualWeightInput.ToString().Trim() == "1")
            {
                chkAllowManualInputWeight.Checked = true;
            }
            else
            {
                chkAllowManualInputWeight.Checked = false;
            }

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnClose_Click_1(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //Configuration config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

            //config.AppSettings.Settings["LPRDisplayCOMSetting"].Value = cbxLPRDisplayComPort.Text + ", 9600";
            //config.AppSettings.Settings["BarrierGateCOMSetting"].Value = cbxBarrierGateComPort.Text.Trim() + ", 9600";
            //config.AppSettings.Settings["WeigherCOMSetting"].Value = cbxWeigherComPort.Text.Trim() + ", 2400";

            Properties.Settings.Default["LPRDisplayCOMSetting"] = cbxLPRDisplayComPort.Text + ", 9600";
            Properties.Settings.Default["BarrierGateCOMSetting"] = cbxBarrierGateComPort.Text.Trim() + ", 9600";
            Properties.Settings.Default["WeigherCOMSetting"] = cbxWeigherComPort.Text.Trim() + ", 2400";

            if (chkAllowManualInputWeight.Checked)
            {
                Properties.Settings.Default["IsAllowedManualInputWeight"] = "1";

                //config.AppSettings.Settings["IsAllowedManualInputWeight"].Value = "1";
            }
            else
            {
                Properties.Settings.Default["IsAllowedManualInputWeight"] = "0";

                //config.AppSettings.Settings["IsAllowedManualInputWeight"].Value = "0";

            }

            Properties.Settings.Default.Save();

            MessageBox.Show("Setting is saved successfully and will take effect in your next login", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
    }
}
