using RMDWSDesktop.Models;
using RMDWSDesktop.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RMDWSDesktop
{
    public partial class frmChangePassword : Form
    {

        private UserService userService = new UserService();

        public frmChangePassword()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            if (WindowState != FormWindowState.Normal)
            {
                WindowState = FormWindowState.Normal;
            }

            if (MdiParent == null)
            {
                CenterToScreen();
                return;
            }

            MdiClient mdiClient = MdiParent.Controls.OfType<MdiClient>().FirstOrDefault();
            if (mdiClient == null)
            {
                CenterToParent();
                return;
            }

            int x = Math.Max(0, (mdiClient.ClientSize.Width - Width) / 2);
            int y = Math.Max(0, (mdiClient.ClientSize.Height - Height) / 2);
            Location = new Point(x, y);
            BringToFront();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnChange_Click(object sender, EventArgs e)
        {
            string oldPassword;
            string newPassword;
            string retypeNewPassword;

            bool isValid = true;
            bool isSucceeded = false;

            oldPassword = txtOldPassword.Text.Trim();
            newPassword = txtNewPassword.Text.Trim();
            retypeNewPassword = txtRetypeNewPassword.Text.Trim();
                                

            if (oldPassword.Length == 0)
            {
                errorProvider.SetError(txtOldPassword, "Please input Old Password");

                isValid = false;
            }

            if (newPassword.Length == 0)
            {
                errorProvider.SetError(txtNewPassword, "Please input New Password");

                isValid = false;
            }

            if (retypeNewPassword.Length == 0)
            {
                errorProvider.SetError(txtRetypeNewPassword, "Please input Retype New Password");

                isValid = false;
            }

            if (oldPassword != Globals.currentUserPassword)
            {
                errorProvider.SetError(txtOldPassword, "Invalid Old Password");

                isValid = false;
            }

            if (newPassword != retypeNewPassword)
            {
                errorProvider.SetError(txtRetypeNewPassword, "New Password and Retype New Password are not same");

                isValid = false;

            }
                      

            if (isValid == true)
            {
                isSucceeded  = userService.ChangePassword(Globals.conn, Globals.currentUserID, newPassword);

                if (isSucceeded == true)
                {
                    Close();
                }
            }


        }

        private void txtOldPassword_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtOldPassword, "");
        }

        private void txtNewPassword_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtNewPassword, "");
        }

        private void txtRetypeNewPassword_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtRetypeNewPassword, "");
        }
    }
}
