using RMDWSDesktop.Models;
using RMDWSDesktop.Services;
using System;
using System.Data;
using System.Windows.Forms;

namespace RMDWSDesktop
{
    public partial class frmSaleMaterial : Form
    {
        private enum Mode
        {
            List,
            Add,
            Edit,
            Delete
        }

        private SaleMaterialService saleMaterialService = new SaleMaterialService();

        private DataTable dt = new DataTable();
        //private DataView dv = new DataView();

        public frmSaleMaterial()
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

                        lblFunction.Text = "LIST SALE MATERIAL";

                        dt = saleMaterialService.ListAll(Globals.conn);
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

                        lblFunction.Text = "ADD SALE MATERIAL";

                        txtAddMaterialCode.Clear();
                        txtAddMaterialName.Clear();
                        chkAddIsActive.Checked = true;

                        txtAddMaterialCode.MaxLength = 20;
                        txtAddMaterialName.MaxLength = 50;
                 
                        txtAddMaterialCode.Focus();
                    }
                    break;

                case Mode.Edit:
                    {
                        // Edit
                        btnModeEdit.Enabled = false;

                        pnlEdit.Visible = true;

                        lblFunction.Text = "EDIT SALE MATERIAL";

                        txtEditMaterialCode.Clear();
                        txtEditMaterialName.Clear();
                        chkEditIsActive.Checked = true;

                        txtEditMaterialCode.MaxLength = 20;
                        txtEditMaterialName.MaxLength = 50;
                     
                        if (dgView.CurrentRow != null)
                        {
                            // Access by column index
                            //string valueByIndex = dataGridView1.CurrentRow.Cells[0].Value?.ToString();

                            // Access by column name (recommended for maintainability)

                            txtEditMaterialCode.Text = dgView.CurrentRow.Cells["colMaterialCode"].Value?.ToString();
                            txtEditMaterialName.Text = dgView.CurrentRow.Cells["colMaterialName"].Value?.ToString();
                          
                            chkEditIsActive.Checked = Convert.ToBoolean(dgView.CurrentRow.Cells["colIsActive"].Value?.ToString());

                        }

                    }
                    break;

                case Mode.Delete:
                    {
                        // Delete
                        btnModeDelete.Enabled = false;

                        pnlDelete.Visible = true;

                        lblFunction.Text = "DELETE SALE MATERIAL";

                        if (dgView.CurrentRow != null)
                        {

                            txtDeleteMaterialCode.Text = dgView.CurrentRow.Cells["colMaterialCode"].Value?.ToString();
                            txtDeleteMaterialName.Text = dgView.CurrentRow.Cells["colMaterialName"].Value?.ToString();
                      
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

        private void frmSaleMaterial_Load(object sender, EventArgs e)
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
            string materialCode = "";
            string materialName = "";
           
            bool isActive = false;

            bool isValid = true;
            bool isSucceeded = false;

            SaleMaterialModel saleMaterialModel = new SaleMaterialModel();


            try
            {
                materialCode = txtAddMaterialCode.Text.Trim();
                materialName = txtAddMaterialName.Text.Trim();
             
                isActive = chkAddIsActive.Checked;

                saleMaterialModel.materialCode = materialCode;
                saleMaterialModel.materialName = materialName;
                saleMaterialModel.isActive = isActive;
                saleMaterialModel.createdOn = DateTime.Now;
                saleMaterialModel.createdBy = Globals.currentUserName;

                if (materialCode.Length == 0)
                {
                    errorProvider.SetError(txtAddMaterialCode, "Please input Material Code");

                    isValid = false;
                }
                else
                {
                    if (saleMaterialService.CheckIsExisted(Globals.conn, saleMaterialModel) == true)
                    {
                        errorProvider.SetError(txtAddMaterialCode, "Material Code is duplicated");

                        isValid = false;
                    }

                }

                if (materialName.Length == 0)
                {

                    errorProvider.SetError(txtAddMaterialName, "Please input Name");

                    isValid = false;

                }


                if (isValid == true)
                {

                    isSucceeded = saleMaterialService.Add(Globals.conn, saleMaterialModel);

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

        private void txtAddMaterialCode_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtAddMaterialCode, "");
        }

        private void txtAddMaterialName_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtAddMaterialName, "");
        }

        private void txtEditMaterialName_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtEditMaterialName, "");
        }

        private void btnEditSave_Click(object sender, EventArgs e)
        {

            string materialCode = "";
            string materialName = "";
            bool isActive = false;

            bool isValid = true;
            bool isSucceeded = false;

            SaleMaterialModel saleMaterialModel = new SaleMaterialModel();

            try
            {
                materialCode = txtEditMaterialCode.Text.Trim();
                materialName = txtEditMaterialName.Text.Trim();
             
                isActive = chkEditIsActive.Checked;

                saleMaterialModel.materialCode = materialCode;
                saleMaterialModel.materialName = materialName;
                saleMaterialModel.isActive = isActive;

                if (materialCode.Length == 0)
                {
                    errorProvider.SetError(txtEditMaterialCode, "Please input Material Code");

                    isValid = false;
                }

                if (materialName.Length == 0)
                {

                    errorProvider.SetError(txtEditMaterialName, "Please input Name");

                    isValid = false;

                }



                if (isValid == true)
                {

                    isSucceeded = saleMaterialService.Edit(Globals.conn, saleMaterialModel);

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
            string materialCode = "";
            string materialName = "";

            bool isSucceeded = false;

            UserModel saleMaterialModel = new UserModel();

            try
            {
                materialCode = txtDeleteMaterialCode.Text.Trim();
                materialName = txtDeleteMaterialName.Text.Trim();

                if (MessageBox.Show($"Delete Material Code : {materialCode}", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {

                    isSucceeded = saleMaterialService.Delete(Globals.conn, materialCode);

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
            dv.RowFilter = string.Format("MaterialCode LIKE '%{0}%'" +
                " OR MaterialName LIKE '%{0}%'", txtKeyword.Text);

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

        private void btnDeleteCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"Cancel current process", "Question", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ControlButton(0);
            }
        }
    }
}
