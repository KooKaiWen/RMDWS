using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RMDWSDesktop.Models;
using RMDWSDesktop.Services;

namespace RMDWSDesktop
{
    public partial class frmLogin : Form
    {

        public frmLogin()
        {
            InitializeComponent();

            // Built : 1.0.2 -> a) Resolve the weight more than 32000 KG conversion error

        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            // Set background color
            foreach (Control ctl in this.Controls)
            {
                if (ctl is MdiClient)
                {
                    // Change to your desired color
                    ctl.BackColor = Color.Black;
                    break;
                }
            }

        }

        private void btnEnd_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("End program", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string userID;
            string userPassword;

            bool isValid = true;

            LoginModel loginModel = new LoginModel();

            userID = txtUserID.Text.Trim();
            userPassword = txtUserPassword.Text.Trim();

            if (userID.Length == 0)
            {
                errorProvider.SetError(txtUserID, "Please input User ID");

                isValid = false;
            }


            if (userPassword.Length == 0)
            {
                errorProvider.SetError(txtUserPassword, "Please input Password");

                isValid = false;
            }

            if (isValid == true)
            {

                LoginService loginService = new LoginService();

                loginModel = loginService.AuthenticateUser(Globals.conn, userID, userPassword);

                if (loginModel.userName == null)
                {
                    errorProvider.SetError(txtUserID, "User ID is invalid");
                }
                else
                {

                    Globals.currentUserID = loginModel.userID;
                    Globals.currentUserName = loginModel.userName;
                    Globals.currentUserPassword= loginModel.userPassword;
                    Globals.currentUserType = loginModel.userType;

                    Close();
                }
            }

        }

        private void gbxControl_Enter(object sender, EventArgs e)
        {

        }

        private void txtUserID_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtUserID, "");
        }

        private void txtUserPassword_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtUserPassword, "");
        }
    }
}
