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
    internal class SupplierTransporterDriverService
    {
        public DataTable ListAll(string connStr)
        {
            DataTable dt = new DataTable();

            try
            {

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"SELECT STD.SupplierCode, S.SupplierName, STD.TransporterCode,";
                    sql += " " + $"ST.TransporterName, STD.DriverNRIC, STD.DriverName,";
                    sql += " " + $"STD.DriverStatus, STD.ContactNo,";
                    sql += " " + $"STD.IsActive, STD.CreatedOn, STD.CreatedBy, STD.UpdatedOn, STD.UpdatedBy";
                    sql += " " + $"FROM [SupplierTransporterDriver] STD";
                    sql += " " + $"LEFT JOIN SupplierTransporter ST ON (ST.SupplierCode = STD.SupplierCode";
                    sql += " " + "AND ST.TransporterCode=STD.TransporterCode)";
                    sql += " " + $"LEFT JOIN Supplier S ON S.SupplierCode = ST.SupplierCode";
                    sql += " " + "ORDER BY TransporterCode";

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

        public DataTable ListSupplier(string connStr)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"SELECT SupplierCode, SupplierName FROM [Supplier]";
                    sql += " " + $"WHERE ISActive='1'";
                    sql += " " + $"ORDER BY SupplierCode";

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

        public DataTable ListSupplierTransporter(string connStr, string supplierCode)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"SELECT TransporterCode, TransporterName FROM [SupplierTransporter]";
                    sql += " " + $"WHERE ISActive='1'";
                    sql += " " + $"AND SupplierCode='{supplierCode}'";
                    sql += " " + $"ORDER BY TransporterCode";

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

        public DataTable ListSupplierTransporterDriver(string connStr, string supplierCode, string transporterCode)
        {
            DataTable dt = new DataTable();

            try
            {

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"SELECT DriverNRIC, DriverName, ContactNo AS DriverContactNo, DriverStatus, IsActive FROM [SupplierTransporterDriver]";
                    sql += " " + $"WHERE SupplierCode='{supplierCode}'";
                    sql += " " + $"AND TransporterCode='{transporterCode}'";
                    sql += " " + $"ORDER BY DriverNRIC";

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

        public bool CheckIsExisted(string connStr, SupplierTransporterDriverModel supplierTransporterDriverModel)
        {
            bool isExisted = false;

            try
            {

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"SELECT COUNT(*) FROM [SupplierTransporterDriver]";
                    sql += " " + $"WHERE DriverNRIC='{supplierTransporterDriverModel.driverNRIC}'";
                    sql += " " + $"AND TransporterCode='{supplierTransporterDriverModel.transporterCode}'";
                    sql += " " + $"AND SupplierCode='{supplierTransporterDriverModel.supplierCode}'";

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

        public bool Add(string connStr, SupplierTransporterDriverModel SupplierTransporterDriverModel)
        {
            bool isSucceeded = false;

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"INSERT INTO [SupplierTransporterDriver]";
                    sql += " " + $"(SupplierCode, TransporterCode, DriverNRIC, DriverName, DriverStatus, ContactNo, IsActive, CreatedOn, CreatedBy)";
                    sql += " " + $"VALUES";
                    sql += " " + $"('{SupplierTransporterDriverModel.supplierCode}', '{SupplierTransporterDriverModel.transporterCode}', '{SupplierTransporterDriverModel.driverNRIC}', '{SupplierTransporterDriverModel.driverName}','{SupplierTransporterDriverModel.driverStatus}', '{SupplierTransporterDriverModel.contactNo}', '{SupplierTransporterDriverModel.isActive}', GetDate(), '{SupplierTransporterDriverModel.createdBy}')";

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


        public bool Edit(string connStr, SupplierTransporterDriverModel SupplierTransporterDriverModel)
        {
            bool isSucceeded = false;

            try
            {

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"UPDATE [SupplierTransporterDriver]";
                    sql += " " + $"SET DriverName='{SupplierTransporterDriverModel.driverName}', DriverStatus='{SupplierTransporterDriverModel.driverStatus}', ContactNo= '{SupplierTransporterDriverModel.contactNo}',";
                    sql += " " + $"IsActive='{SupplierTransporterDriverModel.isActive}', UpdatedOn=GetDate(), UpdatedBy= '{Globals.currentUserID}'";
                    sql += " " + $"WHERE SupplierCode='{SupplierTransporterDriverModel.supplierCode}'";
                    sql += " " + $"AND TransporterCode='{SupplierTransporterDriverModel.transporterCode}'";
                    sql += " " + $"AND DriverNRIC='{SupplierTransporterDriverModel.driverNRIC}'";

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

        public bool Delete(string connStr, string supplierCode, string transporterCode, string driverNRIC)
        {
            bool isSucceeded = false;

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"DELETE [SupplierTransporterDriver]";
                    sql += " " + $"WHERE SupplierCode='{supplierCode}'";
                    sql += " " + $"AND TransporterCode='{transporterCode}'";
                    sql += " " + $"AND driverNRIC='{driverNRIC}'";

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
