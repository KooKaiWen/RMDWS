using RMDWSDesktop.Models;
using RMDWSDesktop.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace RMDWSDesktop
{
    public partial class frmDeliveryPICList : Form
    {
        private enum Mode
        {
            List,
            Add,
            Edit,
            Delete
        }

        private DeliveryPICService deliveryPICService = new DeliveryPICService();

        private DataTable dt = new DataTable();
        //private DataView dv = new DataView();

        public frmDeliveryPICList()
        {
            InitializeComponent();
        }

        private void btnModeList_Click(object sender, EventArgs e)
        {
            ControlButton(0);
        }

        private void ControlButton(Mode mode)
        {

            btnModeList.Enabled = false;
            btnModeAdd.Enabled = false;
            btnModeEdit.Enabled = false;
            btnModeDelete.Enabled = false;
            btnClose.Enabled = false;

            pnlAdd.Visible = false;
            pnlEdit.Visible = false;
            pnlDelete.Visible = false;
            pnlList.Visible = false;

            switch (mode)
            {
                case Mode.List:
                    {
                        // List
                        if (dt.Rows.Count > 0)
                        {
                            btnModeList.Enabled = true;
                            btnModeAdd.Enabled = true;
                            btnModeEdit.Enabled = true;
                            btnModeDelete.Enabled = true;
                            btnClose.Enabled = true;
                        }
                        else
                        {
                            btnModeList.Enabled = true;
                            btnModeAdd.Enabled = true;
                            btnModeEdit.Enabled = false;
                            btnModeDelete.Enabled = false;
                            btnClose.Enabled = true;
                        }

                        pnlList.Visible = true;

                        lblFunction.Text = "LIST DELIVERY PIC";

                        dt = deliveryPICService.ListAll(Globals.conn);
                        DataView dv = dt.DefaultView;

                        txtKeyword.Clear();
                        lblRowCount.Text = "Row Count : -";

                        dgView.DataSource = dv;

                        if (dv.Count == 0)
                        {
                            btnModeEdit.Enabled = false;
                            btnModeDelete.Enabled = false;

                        }
                        else
                        {
                            btnModeEdit.Enabled = true;
                            btnModeDelete.Enabled = true;
                        }

                        lblRowCount.Text = string.Format("Row Count : {0}", dv.Count.ToString());

                    }
                    break;
                case Mode.Add:
                    {
                        // Add
                        btnModeAdd.Enabled = false;

                        pnlAdd.Visible = true;

                        lblFunction.Text = "ADD DELIVERY PIC";

                       
                        txtAddContactNo.Clear();
                        txtAddContactName.Clear();
                        chkAddIsActive.Checked = true;

                        txtAddContactNo.MaxLength = 20;
                        txtAddContactName.MaxLength = 50;

                        txtAddContactName.Focus();
                    }
                    break;

                case Mode.Edit:
                    {
                        // Edit
                        btnModeEdit.Enabled = false;

                        pnlEdit.Visible = true;

                        lblFunction.Text = "EDIT DELIVERY PIC";

                        txtEditContactID.Clear();
                        txtEditContactNo.Clear();
                        txtEditContactName.Clear();
                        chkEditIsActive.Checked = true;

                        txtEditContactNo.MaxLength = 20;
                        txtEditContactName.MaxLength = 50;

                        if (dgView.CurrentRow != null)
                        {
                            // Access by column index
                            //string valueByIndex = dataGridView1.CurrentRow.Cells[0].Value?.ToString();

                            // Access by column name (recommended for maintainability)

                            txtEditContactID.Text = dgView.CurrentRow.Cells["colContactID"].Value?.ToString();
                            txtEditContactNo.Text = dgView.CurrentRow.Cells["colContactNo"].Value?.ToString();
                            txtEditContactName.Text = dgView.CurrentRow.Cells["colContactName"].Value?.ToString();

                            chkEditIsActive.Checked = Convert.ToBoolean(dgView.CurrentRow.Cells["colIsActive"].Value?.ToString());

                        }

                    }
                    break;

                case Mode.Delete:
                    {
                        // Delete
                        btnModeDelete.Enabled = false;

                        pnlDelete.Visible = true;

                        lblFunction.Text = "DELETE DELIVERY PIC";

                        if (dgView.CurrentRow != null)
                        {

                            txtDeleteContactID.Text = dgView.CurrentRow.Cells["colContactID"].Value?.ToString();
                            txtDeleteContactNo.Text = dgView.CurrentRow.Cells["colContactNo"].Value?.ToString();
                            txtDeleteContactName.Text = dgView.CurrentRow.Cells["colContactName"].Value?.ToString();

                            if (Convert.ToBoolean(dgView.CurrentRow.Cells["colIsActive"].Value?.ToString()) == true)
                            {
                                txtDeleteIsActive.Text = "Y";
                            }
                            else
                            {
                                txtDeleteIsActive.Text = "N";
                            }

                        }
                    }
                    break;

            }

        }

        private void frmDeliveryPICList_Load(object sender, EventArgs e)
        {
            ControlButton(Mode.List);
        }

        private void btnModeAdd_Click(object sender, EventArgs e)
        {
            ControlButton(Mode.Add);
        }

        private void btnModeEdit_Click(object sender, EventArgs e)
        {
            ControlButton(Mode.Edit);
        }

        private void btnModeDelete_Click(object sender, EventArgs e)
        {
            ControlButton(Mode.Delete);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAddSave_Click(object sender, EventArgs e)
        {
            string contactNo = "";
            string contactName = "";

            bool isActive = false;

            bool isValid = true;
            bool isSucceeded = false;

            DeliveryPICModel deliveryPICModel = new DeliveryPICModel();

            try
            {
                contactNo = txtAddContactNo.Text.Trim();
                contactName = txtAddContactName.Text.Trim();

                isActive = chkAddIsActive.Checked;

                deliveryPICModel.contactNo = contactNo;
                deliveryPICModel.contactName = contactName;
                deliveryPICModel.isActive = isActive;
                deliveryPICModel.createdOn = DateTime.Now;
                deliveryPICModel.createdBy = Globals.currentUserName;

                if (contactNo.Length == 0)
                {
                    errorProvider.SetError(txtAddContactNo, "Please input Contact No");

                    isValid = false;
                }
                else
                {
                    if (deliveryPICService.CheckIsExisted(Globals.conn, deliveryPICModel) == true)
                    {
                        errorProvider.SetError(txtAddContactNo, "Contact No is duplicated");

                        isValid = false;
                    }

                }

                if (contactName.Length == 0)
                {

                    errorProvider.SetError(txtAddContactName, "Please input Contact Name");

                    isValid = false;

                }


                if (isValid == true)
                {

                    isSucceeded = deliveryPICService.Add(Globals.conn, deliveryPICModel);

                    if (isSucceeded == true)
                    {

                        ControlButton(0);
                    }
                }


            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

        }

        private void txtAddContactNo_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtAddContactNo, "");
        }

        private void txtAddContactName_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtAddContactName, "");
        }

        private void txtEditContactName_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtEditContactName, "");
        }

        private void btnEditSave_Click(object sender, EventArgs e)
        {

            int contactID;
            string contactNo = "";
            string contactName = "";
            bool isActive = false;

            bool isValid = true;
            bool isSucceeded = false;

            DeliveryPICModel deliveryPICModel = new DeliveryPICModel();

            try
            {
                contactID = int.Parse(txtEditContactID.Text);
                contactNo = txtEditContactNo.Text.Trim();
                contactName = txtEditContactName.Text.Trim();

                isActive = chkEditIsActive.Checked;

                deliveryPICModel.contactID = contactID;
                deliveryPICModel.contactNo = contactNo;
                deliveryPICModel.contactName = contactName;
                deliveryPICModel.isActive = isActive;

                if (contactNo.Length == 0)
                {
                    errorProvider.SetError(txtEditContactNo, "Please input Contact No");

                    isValid = false;
                }

                if (contactName.Length == 0)
                {

                    errorProvider.SetError(txtEditContactName, "Please input Contact Name");

                    isValid = false;

                }



                if (isValid == true)
                {

                    isSucceeded = deliveryPICService.Edit(Globals.conn, deliveryPICModel);

                    if (isSucceeded == true)
                    {
                        ControlButton(0);
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void btnDeleteProceed_Click(object sender, EventArgs e)
        {
            int contactID;
            string contactNo = "";
            string contactName = "";

            bool isSucceeded = false;

            UserModel deliveryPICModel = new UserModel();

            try
            {
                contactID = int.Parse(txtDeleteContactID.Text);
                contactNo = txtDeleteContactNo.Text.Trim();
                contactName = txtDeleteContactName.Text.Trim();

                if (MessageBox.Show($"Delete\nContact Name : {contactName}\nContact No : {contactNo}", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    isSucceeded = deliveryPICService.Delete(Globals.conn, contactID);

                    if (isSucceeded == true)
                    {
                        ControlButton(0);
                    }
                }

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {



        }

        private void txtKeyword_TextChanged(object sender, EventArgs e)
        {
            DataView dv = dt.DefaultView;
            dv.RowFilter = string.Format("ContactNo LIKE '%{0}%'" +
                " OR ContactName LIKE '%{0}%'", txtKeyword.Text);

            if (dv.Count > 0)
            {
                lblRowCount.Text = $"Row Count : {dv.Count}";

                btnModeEdit.Enabled = true;
                btnModeDelete.Enabled = true;
            }
            else
            {
                lblRowCount.Text = "Row Count : -";

                btnModeEdit.Enabled = false;
                btnModeDelete.Enabled = false;
            }
        }

        private void btnDeleteCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"Cancel current process", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ControlButton(0);
            }
        }

        private void btnAddCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"Cancel current process", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ControlButton(0);
            }
        }

        private void btnEditCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"Cancel current process", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ControlButton(0);
            }
        }
    }
}
