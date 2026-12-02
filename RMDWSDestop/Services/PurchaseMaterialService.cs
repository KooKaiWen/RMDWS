using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RMDWSDesktop.Models;

namespace RMDWSDesktop.Services
{
    internal class PurchaseMaterialService
    {



        public DataTable ListAll(string connStr)
        {
            // PurchaseMaterialModel purchaseMaterialModel;
            //List<PurchaseMaterialModel> purchaseMaterialList = new List<PurchaseMaterialModel>();

            DataTable dt = new DataTable();

            try
            {

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"SELECT * FROM [PurchaseMaterial] ORDER BY MaterialCode";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    SqlDataReader dr = cmd.ExecuteReader();

                    dt.Load(dr);

                    conn.Close();
                }
            }
            catch (SqlException sqlEx)
            {
                switch (sqlEx.Number)
                {
                    case 2627: // Primary Key / Unique Constraint violation
                    case 2601: // Duplicate key row
                        MessageBox.Show("Data is duplicated", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    case 547: // Foreign Key constraint violation
                        MessageBox.Show("Data is referred by another record, it cannot be deleted", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    case -2: // Timeout error
                        MessageBox.Show("Database connection time out.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    default:
                        MessageBox.Show(sqlEx.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return dt;

        }

        public bool CheckIsExisted(string connStr, PurchaseMaterialModel purchaseMaterialModel)
        {
            bool isExisted = false;

            try
            {

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"SELECT COUNT(*) FROM [PurchaseMaterial]";
                    sql += " " + $"WHERE MaterialCode='{purchaseMaterialModel.materialCode}'";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    int count = (int)cmd.ExecuteScalar();

                    if (count > 0)
                    {
                        isExisted = true;
                    }

                    conn.Close();
                }
            }
            catch (SqlException sqlEx)
            {
                switch (sqlEx.Number)
                {
                    case 2627: // Primary Key / Unique Constraint violation
                    case 2601: // Duplicate key row
                        MessageBox.Show("Data is duplicated", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    case 547: // Foreign Key constraint violation
                        MessageBox.Show("Data is referred by another record, it cannot be deleted", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    case -2: // Timeout error
                        MessageBox.Show("Database connection time out.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    default:
                        MessageBox.Show(sqlEx.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return isExisted;

        }

        public bool Add(string connStr, PurchaseMaterialModel purchaseMaterialModel)
        {
            bool isSucceeded = false;

            try
            {

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"INSERT INTO [PurchaseMaterial]";
                    sql += " " + $"(MaterialCode, MaterialName, IsActive, CreatedOn, CreatedBy)";
                    sql += " " + $"VALUES";
                    sql += " " + $"('{purchaseMaterialModel.materialCode}', '{purchaseMaterialModel.materialName}', '{purchaseMaterialModel.isActive}', GetDate(), '{purchaseMaterialModel.createdBy}')";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    int count = cmd.ExecuteNonQuery(); // Returns number of rows inserted

                    if (count > 0)
                    {
                        isSucceeded = true;

                        MessageBox.Show("Data is saved successfully !", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    conn.Close();
                }
            }
            catch (SqlException sqlEx)
            {
                switch (sqlEx.Number)
                {
                    case 2627: // Primary Key / Unique Constraint violation
                    case 2601: // Duplicate key row
                        MessageBox.Show("Data is duplicated", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    case 547: // Foreign Key constraint violation
                        MessageBox.Show("Data is referred by another record, it cannot be deleted", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    case -2: // Timeout error
                        MessageBox.Show("Database connection time out.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    default:
                        MessageBox.Show(sqlEx.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return isSucceeded;

        }


        public bool Edit(string connStr, PurchaseMaterialModel purchaseMaterialModel)
        {
            bool isSucceeded = false;

            try
            {

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"UPDATE [PurchaseMaterial]";
                    sql += " " + $"SET MaterialName='{purchaseMaterialModel.materialName}', ";
                    sql += " " + $"IsActive='{purchaseMaterialModel.isActive}', UpdatedOn=GetDate(), UpdatedBy= '{Globals.currentUserID}'";
                    sql += " " + $"WHERE MaterialCode='{purchaseMaterialModel.materialCode}'";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    int count = cmd.ExecuteNonQuery(); // Returns number of rows inserted

                    if (count > 0)
                    {
                        isSucceeded = true;

                        MessageBox.Show("Data is saved successfully !", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    conn.Close();
                }
            }
            catch (SqlException sqlEx)
            {
                switch (sqlEx.Number)
                {
                    case 2627: // Primary Key / Unique Constraint violation
                    case 2601: // Duplicate key row
                        MessageBox.Show("Data is duplicated", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    case 547: // Foreign Key constraint violation
                        MessageBox.Show("Data is referred by another record, it cannot be deleted", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    case -2: // Timeout error
                        MessageBox.Show("Database connection time out.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    default:
                        MessageBox.Show(sqlEx.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return isSucceeded;

        }

        public bool Delete(string connStr, string materialCode)
        {
            bool isSucceeded = false;

            try
            {

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"DELETE [PurchaseMaterial]";
                    sql += " " + $"WHERE MaterialCode='{materialCode}'";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    int count = cmd.ExecuteNonQuery(); // Returns number of rows inserted

                    if (count > 0)
                    {
                        isSucceeded = true;

                        MessageBox.Show("Data is deleted successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    conn.Close();
                }
            }
            catch (SqlException sqlEx)
            {
                switch (sqlEx.Number)
                {
                    case 2627: // Primary Key / Unique Constraint violation
                    case 2601: // Duplicate key row
                        MessageBox.Show("Data is duplicated", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    case 547: // Foreign Key constraint violation
                        MessageBox.Show("Data is referred by another record, it cannot be deleted", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    case -2: // Timeout error
                        MessageBox.Show("Database connection time out.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                    default:
                        MessageBox.Show(sqlEx.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            return isSucceeded;

        }


    }
}
