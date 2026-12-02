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
    internal class SupplierTransporterVehicleService
    {
        public DataTable ListAll(string connStr)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"SELECT STV.SupplierCode, S.SupplierName, STV.TransporterCode,";
                    sql += " " + $"ST.TransporterName, STV.VehicleNo,";
                    sql += " " + $"STV.IsActive, STV.CreatedOn, STV.CreatedBy, STV.UpdatedOn, STV.UpdatedBy";
                    sql += " " + $"FROM [SupplierTransporterVehicle] STV";
                    sql += " " + $"LEFT JOIN SupplierTransporter ST ON (ST.SupplierCode = STV.SupplierCode";
                    sql += " " + "AND ST.TransporterCode=STV.TransporterCode)";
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

            try { 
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

            try { 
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

        public DataTable ListSupplierTransporterVehicle(string connStr, string supplierCode, string transporterCode)
        {
            DataTable dt = new DataTable();

            try { 
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = $"SELECT VehicleNo, IsActive FROM [SupplierTransporterVehicle]";
                sql += " " + $"WHERE SupplierCode='{supplierCode}'";
                sql += " " + $"AND TransporterCode='{transporterCode}'";
                sql += " " + $"ORDER BY VehicleNo";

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

        public bool CheckIsExisted(string connStr, SupplierTransporterVehicleModel supplierTransporterVehicleModel)
        {
            bool isExisted = false;

            try { 
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = $"SELECT COUNT(*) FROM [SupplierTransporterVehicle]";
                sql += " " + $"WHERE VehicleNo='{supplierTransporterVehicleModel.vehicleNo}'";
                sql += " " + $"AND TransporterCode='{supplierTransporterVehicleModel.transporterCode}'";
                sql += " " + $"AND SupplierCode='{supplierTransporterVehicleModel.supplierCode}'";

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

        public bool Add(string connStr, SupplierTransporterVehicleModel SupplierTransporterVehicleModel)
        {
            bool isSucceeded = false;

            try { 
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = $"INSERT INTO [SupplierTransporterVehicle]";
                sql += " " + $"(SupplierCode, TransporterCode, VehicleNo, IsActive, CreatedOn, CreatedBy)";
                sql += " " + $"VALUES";
                sql += " " + $"('{SupplierTransporterVehicleModel.supplierCode}', '{SupplierTransporterVehicleModel.transporterCode}', '{SupplierTransporterVehicleModel.vehicleNo}', '{SupplierTransporterVehicleModel.isActive}', GetDate(), '{SupplierTransporterVehicleModel.createdBy}')";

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


        public bool Edit(string connStr, SupplierTransporterVehicleModel SupplierTransporterVehicleModel)
        {
            bool isSucceeded = false;

            try
            { 
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sql = $"UPDATE [SupplierTransporterVehicle]";
                sql += " " + $"SET IsActive='{SupplierTransporterVehicleModel.isActive}', UpdatedOn=GetDate(), UpdatedBy= '{Globals.currentUserID}'";
                sql += " " + $"WHERE SupplierCode='{SupplierTransporterVehicleModel.supplierCode}'";
                sql += " " + $"AND TransporterCode='{SupplierTransporterVehicleModel.transporterCode}'";
                sql += " " + $"AND VehicleNo='{SupplierTransporterVehicleModel.vehicleNo}'";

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

        public bool Delete(string connStr, string supplierCode, string transporterCode, string vehicleNo)
        {
            bool isSucceeded = false;

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"DELETE [SupplierTransporterVehicle]";
                    sql += " " + $"WHERE SupplierCode='{supplierCode}'";
                    sql += " " + $"AND TransporterCode='{transporterCode}'";
                    sql += " " + $"AND vehicleNo='{vehicleNo}'";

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
