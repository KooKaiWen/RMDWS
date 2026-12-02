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
    internal class SupplierTransporterService
    {
        public DataTable ListAll(string connStr)
        {
            // SupplierModel supplierTransporterModel;
            //List<SupplierModel> userList = new List<SupplierModel>();

            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = $"SELECT ST.SupplierCode, S.SupplierName, ST.TransporterCode,";
                sql += " " + $"ST.TransporterName, ST.Address, ST.ContactPerson, ST.ContactNo,";
                sql += " " + $"ST.IsActive, ST.CreatedOn, ST.CreatedBy, ST.UpdatedOn, ST.UpdatedBy";
                sql += " " + $"FROM [SupplierTransporter] ST";
                sql += " " + $"LEFT JOIN Supplier S ON S.SupplierCode = ST.SupplierCode";
                sql += " " + "ORDER BY TransporterCode";

                SqlCommand cmd = new SqlCommand(sql, conn);

                SqlDataReader dr = cmd.ExecuteReader();

                dt.Load(dr);

                conn.Close();
            }

            return dt;

        }

        public DataTable ListSupplier(string connStr)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = $"SELECT SupplierCode, SupplierName FROM [Supplier]";
                sql += " " + $"WHERE ISActive='1' ORDER BY SupplierCode";

                SqlCommand cmd = new SqlCommand(sql, conn);

                SqlDataReader dr = cmd.ExecuteReader();

                dt.Load(dr);

                conn.Close();
            }

            return dt;

        }

        public DataTable ListSupplierTransporter(string connStr, string supplierCode)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = $"SELECT TransporterCode, TransporterName FROM [SupplierTransporter]";
                sql += " " + $"WHERE IsActive='1'";
                sql += " " + $"AND SupplierCode='{supplierCode}'";
                sql += " " + $"ORDER BY TransporterCode";

                SqlCommand cmd = new SqlCommand(sql, conn);

                SqlDataReader dr = cmd.ExecuteReader();

                dt.Load(dr);

                conn.Close();
            }

            return dt;

        }

        public bool CheckIsExisted(string connStr, SupplierTransporterModel supplierTransporterModel)
        {
            bool isExisted = false;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = $"SELECT COUNT(*) FROM [SupplierTransporter]";
                sql += " " + $"WHERE TransporterCode='{supplierTransporterModel.transporterCode}'";
                sql += " " + $"AND SupplierCode='{supplierTransporterModel.supplierCode}'";

                SqlCommand cmd = new SqlCommand(sql, conn);

                int count = (int)cmd.ExecuteScalar();

                if (count > 0)
                {
                    isExisted = true;
                }

                conn.Close();
            }

            return isExisted;

        }

        public bool Add(string connStr, SupplierTransporterModel supplierTransporterModel)
        {
            bool isSucceeded = false;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = $"INSERT INTO [SupplierTransporter]";
                sql += " " + $"(SupplierCode, TransporterCode, TransporterName, ContactPerson, ContactNo, Address, IsActive, CreatedOn, CreatedBy)";
                sql += " " + $"VALUES";
                sql += " " + $"('{supplierTransporterModel.supplierCode}', '{supplierTransporterModel.transporterCode}', '{supplierTransporterModel.transporterName}','{supplierTransporterModel.contactPerson}', '{supplierTransporterModel.contactNo}' , '{supplierTransporterModel.address}', '{supplierTransporterModel.isActive}', GetDate(), '{supplierTransporterModel.createdBy}')";

                SqlCommand cmd = new SqlCommand(sql, conn);

                int count = cmd.ExecuteNonQuery(); // Returns number of rows inserted

                if (count > 0)
                {
                    isSucceeded = true;

                    MessageBox.Show("Data is saved successfully !", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                conn.Close();
            }

            return isSucceeded;

        }


        public bool Edit(string connStr, SupplierTransporterModel supplierTransporterModel)
        {
            bool isSucceeded = false;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = $"UPDATE [SupplierTransporter]";
                sql += " " + $"SET TransporterName='{supplierTransporterModel.transporterName}', ContactPerson='{supplierTransporterModel.contactPerson}', ContactNo= '{supplierTransporterModel.contactNo}',";
                sql += " " + $"Address='{supplierTransporterModel.address}', IsActive='{supplierTransporterModel.isActive}', UpdatedOn=GetDate(), UpdatedBy= '{Globals.currentUserID}'";
                sql += " " + $"WHERE SupplierCode='{supplierTransporterModel.supplierCode}'";
                sql += " " + $"AND TransporterCode='{supplierTransporterModel.transporterCode}'";

                SqlCommand cmd = new SqlCommand(sql, conn);

                int count = cmd.ExecuteNonQuery(); // Returns number of rows inserted

                if (count > 0)
                {
                    isSucceeded = true;

                    MessageBox.Show("Data is saved successfully !", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                conn.Close();
            }

            return isSucceeded;

        }

        public bool Delete(string connStr, string supplierCode, string transporterCode)
        {
            bool isSucceeded = false;

            try
            {

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"DELETE [SupplierTransporter]";
                    sql += " " + $"WHERE SupplierCode='{supplierCode}'";
                    sql += " " + $"AND TransporterCode='{transporterCode}'";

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
            catch (SqlException ex)
            {
                switch (ex.Number)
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
                        MessageBox.Show(ex.Message.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }
            }

            return isSucceeded;

        }


    }
}
