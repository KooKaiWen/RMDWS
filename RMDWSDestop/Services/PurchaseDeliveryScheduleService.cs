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
    internal class PurchaseDeliveryScheduleService
    {
        public DataTable ListAll(string connStr)
        {
            DataTable dt = new DataTable();

            try
            {

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"SELECT DSM.DeliveryScheduleMasterID, DSM.DeliveryDate,";
                    sql += " " + $"DSM.DeliveryDateRemarks, DSM.DeliveryPICContactNo1, DSM.DeliveryPICContactNo2, DSM.SupplierCode,";
                    sql += " " + $"S.SupplierName, S.ContactPerson AS SupplierContactPerson,";
                    sql += " " + $"S.ContactNo AS SupplierContactNo,";
                    sql += " " + $"DSM.TransporterCode, ST.TransporterName,";
                    sql += " " + $"DSM.VehicleNo, ";
                    sql += " " + $"DSM.DriverNRIC, STD.DriverName, STD.ContactNo AS DriverContactNo, STD.DriverStatus,";
                    sql += " " + $"DSM.OriginalDriverNRIC, DSM.Remarks, DSM.StatusCode,";
                    sql += " " + $"DSM.CreatedOn, DSM.CreatedBy, DSM.UpdatedOn, DSM.UpdatedBy,";
                    sql += " " + $"DSM.IsCancelled, DSM.CancelledOn, DSM.CancelledBy";

                    sql += " " + $"FROM [PurchaseDeliveryScheduleMaster] DSM";
                    sql += " " + $"LEFT JOIN [Supplier] S ON S.SupplierCode = DSM.SupplierCode";

                    sql += " " + $"LEFT JOIN [SupplierTransporter] ST ON (ST.TransporterCode = DSM.TransporterCode";
                    sql += " " + $"AND ST.SupplierCode = DSM.SupplierCode)";

                    sql += " " + $"LEFT JOIN [SupplierTransporterDriver] STD ON (STD.DriverNRIC = DSM.DriverNRIC";
                    sql += " " + $"AND STD.TransporterCode = DSM.TransporterCode";
                    sql += " " + $"AND STD.SupplierCode = DSM.SupplierCode)";

                    sql += " " + $"LEFT JOIN [SupplierTransporterVehicle] STV ON (STV.VehicleNo = DSM.VehicleNo";
                    sql += " " + $"AND STV.TransporterCode = DSM.TransporterCode";
                    sql += " " + $"AND STV.SupplierCode = DSM.SupplierCode)";

                    sql += " " + $"ORDER BY DeliveryScheduleMasterID";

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

        public DataTable ListByStatus(string connStr, string yearMonth, string status)
        {
            DataTable dt = new DataTable();

            try
            {

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"SELECT DSM.DeliveryScheduleMasterID, DSM.DeliveryDate, DSM.DeliveryDateRemarks,";
                    sql += " " + $"DSM.DeliveryPICContactID1, DP1.ContactName AS DeliveryPICContactName1, DP1.ContactNo AS DeliveryPICContactNo1,";
                    sql += " " + $"DSM.DeliveryPICContactID2, DP2.ContactName AS DeliveryPICContactName2, DP2.ContactNo AS DeliveryPICContactNo2,";
                    sql += " " + $"DSM.SupplierCode,";
                    sql += " " + $"S.SupplierName, S.ContactPerson AS SupplierContactPerson,";
                    sql += " " + $"S.ContactNo AS SupplierContactNo,";
                    sql += " " + $"DSM.TransporterCode, ST.TransporterName,";
                    sql += " " + $"DSM.VehicleNo,";
                    sql += " " + $"DSM.DriverNRIC, STD.DriverName, STD.ContactNo AS DriverContactNo, STD.DriverStatus,";
                    sql += " " + $"DSM.OriginalDriverNRIC, DSM.Remarks, IIF(DSM.IsCancelled=0, IIF(DSM.StatusCode='O', 'OPEN', 'COMPLETED') ,'CANCELLED') AS Status,";
                    sql += " " + $"DSM.CreatedOn, DSM.CreatedBy, DSM.UpdatedOn, DSM.UpdatedBy,";
                    sql += " " + $"DSM.IsCancelled, DSM.CancelledOn, DSM.CancelledBy";

                    sql += " " + $"FROM [PurchaseDeliveryScheduleMaster] DSM";
                    sql += " " + $"LEFT JOIN [Supplier] S ON S.SupplierCode = DSM.SupplierCode";

                    sql += " " + $"LEFT JOIN [SupplierTransporter] ST ON (ST.TransporterCode = DSM.TransporterCode";
                    sql += " " + $"AND ST.SupplierCode = DSM.SupplierCode)";

                    sql += " " + $"LEFT JOIN [SupplierTransporterDriver] STD ON (STD.DriverNRIC = DSM.DriverNRIC";
                    sql += " " + $"AND STD.TransporterCode = DSM.TransporterCode";
                    sql += " " + $"AND STD.SupplierCode = DSM.SupplierCode)";

                    sql += " " + $"LEFT JOIN [SupplierTransporterVehicle] STV ON (STV.VehicleNo = DSM.VehicleNo";
                    sql += " " + $"AND STV.TransporterCode = DSM.TransporterCode";
                    sql += " " + $"AND STV.SupplierCode = DSM.SupplierCode)";

                    sql += " " + $"LEFT JOIN [DeliveryPIC] DP1 ON (DP1.ContactID = DSM.DeliveryPICContactID1)";
                    sql += " " + $"LEFT JOIN [DeliveryPIC] DP2 ON (DP2.ContactID = DSM.DeliveryPICContactID2)";

                    switch (status.ToUpper())
                    {
                        case "ALL":
                            {
                                sql += " " + $"WHERE FORMAT(DSM.CreatedOn,'yyyyMM')='{yearMonth}'";
                            }
                            break;
                        case "OPEN":
                            {
                                sql += " " + $"WHERE DSM.IsCancelled=0";
                                sql += " " + $"AND DSM.StatusCode='O'";
                                sql += " " + $"AND FORMAT(DSM.CreatedOn,'yyyyMM')='{yearMonth}'";
                            }
                            break;
                        case "COMPLETED":
                            {
                                sql += " " + $"WHERE DSM.IsCancelled=0";
                                sql += " " + $"AND DSM.StatusCode='C'";
                                sql += " " + $"AND FORMAT(DSM.CreatedOn,'yyyyMM')='{yearMonth}'";
                            }
                            break;
                        case "CANCELLED":
                            {
                                sql += " " + $"WHERE DSM.IsCancelled=1";
                                sql += " " + $"AND FORMAT(DSM.CreatedOn,'yyyyMM')='{yearMonth}'";
                            }
                            break;
                    }


                    sql += " " + $"ORDER BY DeliveryScheduleMasterID";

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


        public DataTable ListAllDeliveryScheduleDetail(string connStr)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"SELECT DSD.DeliveryScheduleDetailID, DSD.DeliveryScheduleMasterID, ";
                    sql += " " + $"DSD.PurchaseOrderNo, DSD.DeliveryOrderNo,";
                    sql += " " + $"DSD.MaterialCode, PM.MaterialName,";
                    sql += " " + $"DSD.DestinationCode, D.DestinationName, PWT.TicketNo, IIF(PWT.IsInWeighed=1 AND PWT.IsOutWeighed=1, 1,0) IsCompleted";
                    sql += " " + $"FROM [PurchaseDeliveryScheduleDetail] DSD";
                    sql += " " + $"LEFT JOIN [PurchaseMaterial] PM ON PM.MaterialCode = DSD.MaterialCode";
                    sql += " " + $"LEFT JOIN [Destination] D ON D.DestinationCode = DSD.DestinationCode";
                    sql += " " + $"LEFT JOIN [PurchaseWeightTicket] PWT ON (PWT.DeliveryScheduleDetailID=DSD.DeliveryScheduleDetailID";
                    sql += " " + $"AND PWT.DeliveryScheduleMasterID=DSD.DeliveryScheduleMasterID";
                    sql += " " + $"AND PWT.IsCancelled=0)";
                    sql += " " + $"ORDER BY DSD.PurchaseOrderNo, DSD.MaterialCode, DSD.DestinationCode";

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

        public DataTable ListDeliveryScheduleDetail(string connStr, string deliveryScheduleMasterID)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"SELECT DSD.DeliveryScheduleDetailID, DSD.DeliveryScheduleMasterID, ";
                    sql += " " + $"DSD.PurchaseOrderNo, DSD.DeliveryOrderNo,";
                    sql += " " + $"DSD.MaterialCode, PM.MaterialName,";
                    sql += " " + $"DSD.DestinationCode, D.DestinationName, PWT.TicketNo,";
                    sql += " " + $"IIF(PWT.IsInWeighed=1 AND PWT.IsOutWeighed=1, 'COMPLETED', 'OPEN') AS Status,";
                    sql += " " + $"IIF(PWT.IsInWeighed=1 AND PWT.IsOutWeighed=1, 1,0) AS IsCompleted, IsInWeighed, IsOutWeighed";
                    sql += " " + $"FROM [PurchaseDeliveryScheduleDetail] DSD";
                    sql += " " + $"LEFT JOIN [PurchaseMaterial] PM ON PM.MaterialCode = DSD.MaterialCode";
                    sql += " " + $"LEFT JOIN [Destination] D ON D.DestinationCode = DSD.DestinationCode";
                    sql += " " + $"LEFT JOIN [PurchaseWeightTicket] PWT ON (PWT.DeliveryScheduleDetailID=DSD.DeliveryScheduleDetailID";
                    sql += " " + $"AND PWT.DeliveryScheduleMasterID=DSD.DeliveryScheduleMasterID";
                    sql += " " + $"AND PWT.IsCancelled=0)";
                    sql += " " + $"WHERE DSD.DeliveryScheduleMasterID='{deliveryScheduleMasterID}'";
                    sql += " " + $"ORDER BY DSD.PurchaseOrderNo, DSD.MaterialCode, DSD.DestinationCode";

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

        public string GetNewDeliveryScheduleMasterID(string connStr)
        {
            string lastDeliveryScheduleMasterID = "";
            string newDeliveryScheduleMasterID = "";
            string prefix = "PDS";

            try
            {
                SqlConnection conn = new SqlConnection(connStr);

                conn.Open();

                string sql = $"SELECT TOP (1) DeliveryScheduleMasterID";
                sql += " " + $"FROM PurchaseDeliveryScheduleMaster";
                sql += " " + $"WHERE FORMAT(CreatedOn, 'yyyyMMdd')=FORMAT(GETDATE(), 'yyyyMMdd')";
                sql += " " + $"ORDER BY DeliveryScheduleMasterID DESC";

                SqlCommand cmd = new SqlCommand(sql, conn);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        lastDeliveryScheduleMasterID = dr["DeliveryScheduleMasterID"].ToString();
                    }

                    newDeliveryScheduleMasterID = prefix + "-" + DateTime.Now.ToString("yyMMdd") + "-" + (Convert.ToInt32(lastDeliveryScheduleMasterID.Substring(lastDeliveryScheduleMasterID.Length - 2)) + 1).ToString("D3");
                }
                else
                {
                    newDeliveryScheduleMasterID = prefix + "-" + DateTime.Now.ToString("yyMMdd") + "-" + "001";
                }

                conn.Close();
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

            return newDeliveryScheduleMasterID;

        }

        public bool CheckPurchaseWeightTicketTransactionExistsByID(string connStr, string deliveryScheduleMasterID)
        {
            bool isExists = false;

            try
            {
                SqlConnection conn = new SqlConnection(connStr);

                conn.Open();

                string sql = $"SELECT *";
                sql += " " + $"FROM PurchaseWeightTicket";
                sql += " " + $"WHERE WHERE DeliveryScheduleMasterID='{deliveryScheduleMasterID}'";
                sql += " " + $"IsCancelled=0";


                SqlCommand cmd = new SqlCommand(sql, conn);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.HasRows)
                {
                    isExists = true;
                }


                conn.Close();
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

            return isExists;

        }

        public string GetNewDeliveryScheduleDetailID(string connStr, string deliveryScheduleMasterID)
        {
            string lastDeliveryScheduleDetailID = "";
            string newDeliveryScheduleDetailID = "";

            try
            {
                SqlConnection conn = new SqlConnection(connStr);

                conn.Open();

                string sql = $"SELECT TOP (1) DeliveryScheduleDetailID";
                sql += " " + $"FROM PurchaseDeliveryScheduleDetail";
                sql += " " + $"WHERE DeliveryScheduleMasterID='{deliveryScheduleMasterID}'";
                sql += " " + $"ORDER BY DeliveryScheduleDetailID DESC";

                SqlCommand cmd = new SqlCommand(sql, conn);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        lastDeliveryScheduleDetailID = dr["DeliveryScheduleDetailID"].ToString();
                    }

                    newDeliveryScheduleDetailID = (Convert.ToInt32(lastDeliveryScheduleDetailID) + 1).ToString("D3");
                }
                else
                {
                    newDeliveryScheduleDetailID = "001";
                }

                conn.Close();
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

            return newDeliveryScheduleDetailID;

        }

        public bool UpdateDeliveryScheduleMasterDriver(string connStr, string deliveryScheduleMasterID, string driverNRIC)
        {

            bool isSucceeded = false;

            try
            {

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"UPDATE [PurchaseDeliveryScheduleMaster]";
                    sql += " " + $"SET DriverNRIC='{driverNRIC}'";
                    sql += " " + $"WHERE DeliveryScheduleMasterID ='{deliveryScheduleMasterID}'";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    int count = cmd.ExecuteNonQuery(); // Returns number of rows inserted

                    if (count > 0)
                    {
                        isSucceeded = true;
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

        public bool UpdateDeliveryScheduleDetailDeliveryOrderNo(string connStr, string deliveryScheduleMasterID, string deliveryScheduleDetailID, string deliveryOrderNo)
        {

            bool isSucceeded = false;

            try
            {

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"UPDATE [PurchaseDeliveryScheduleDetail]";
                    sql += " " + $"SET DeliveryOrderNo='{deliveryOrderNo}'";
                    sql += " " + $"WHERE DeliveryScheduleMasterID ='{deliveryScheduleMasterID}'";
                    sql += " " + $"AND DeliveryScheduleDetailID ='{deliveryScheduleDetailID}'";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    int count = cmd.ExecuteNonQuery(); // Returns number of rows inserted

                    if (count > 0)
                    {
                        isSucceeded = true;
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

        public bool Add(string connStr, PurchaseDeliveryScheduleMasterModel purchaseDeliveryScheduleMasterModel, DataTable dtDetailTemp)
        {
            bool isMasterSucceeded = false;
            bool isDetailSucceeded = false;

            try
            {

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"INSERT INTO [PurchaseDeliveryScheduleMaster]";
                    sql += " " + $"(DeliveryScheduleMasterID, DeliveryDate, DeliveryDateRemarks, DeliveryPICContactID1, DeliveryPICContactID2,";
                    sql += " " + $"SupplierCode, TransporterCode, DriverNRIC, OriginalDriverNRIC, VehicleNo,";
                    sql += " " + $"Remarks, CreatedOn, CreatedBy, IsCancelled, StatusCode)";
                    sql += " " + $"VALUES";
                    sql += " " + $"('{purchaseDeliveryScheduleMasterModel.deliveryScheduleMasterID}', '{purchaseDeliveryScheduleMasterModel.deliveryDate.ToString("yyyyMMdd")}', '{purchaseDeliveryScheduleMasterModel.deliveryDateRemarks}',";

                    if (purchaseDeliveryScheduleMasterModel.deliveryPICContactID1 != null)
                    {
                        sql += " " + $"'{purchaseDeliveryScheduleMasterModel.deliveryPICContactID1}',";
                    }
                    else
                    {
                        sql += " " + $"NULL,";
                    }

                    if (purchaseDeliveryScheduleMasterModel.deliveryPICContactID2 != null)
                    {
                        sql += " " + $"'{purchaseDeliveryScheduleMasterModel.deliveryPICContactID2}',";
                    }
                    else
                    {
                        sql += " " + $"NULL,";
                    }

                    sql += " " + $"'{purchaseDeliveryScheduleMasterModel.supplierCode}', '{purchaseDeliveryScheduleMasterModel.transporterCode}', '{purchaseDeliveryScheduleMasterModel.driverNRIC}', '{purchaseDeliveryScheduleMasterModel.driverNRIC}', '{purchaseDeliveryScheduleMasterModel.vehicleNo}',";
                    sql += " " + $"'{purchaseDeliveryScheduleMasterModel.remarks}', GetDate(), '{purchaseDeliveryScheduleMasterModel.createdBy}', '{purchaseDeliveryScheduleMasterModel.isCancelled}' , '{purchaseDeliveryScheduleMasterModel.statusCode}')";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    int count = cmd.ExecuteNonQuery(); // Returns number of rows inserted

                    if (count > 0)
                    {
                        isMasterSucceeded = true;
                    }

                    conn.Close();

                }

                if (isMasterSucceeded == true)
                {
                    // Insert Detail

                    if (dtDetailTemp.Rows.Count > 0)
                    {

                        using (SqlConnection conn = new SqlConnection(connStr))
                        {
                            conn.Open();

                            foreach (DataRow dr in dtDetailTemp.Rows)
                            {
                                string sql = $"INSERT INTO [PurchaseDeliveryScheduleDetail]";
                                sql += " " + $"(DeliveryScheduleDetailID, DeliveryScheduleMasterID, PurchaseOrderNo,";
                                sql += " " + $"DeliveryOrderNo, MaterialCode, DestinationCode)";
                                sql += " " + $"VALUES";
                                sql += " " + $"('{dr["DeliveryScheduleDetailID"]}', '{purchaseDeliveryScheduleMasterModel.deliveryScheduleMasterID}', '{dr["PurchaseOrderNo"]}',";
                                sql += " " + $"'{dr["DeliveryOrderNo"]}', '{dr["MaterialCode"]}', '{dr["DestinationCode"]}')";
                                SqlCommand cmd = new SqlCommand(sql, conn);

                                int count = cmd.ExecuteNonQuery(); // Returns number of rows inserted

                                if (count > 0)
                                {
                                    isDetailSucceeded = true;
                                }

                            }

                            conn.Close();

                        }

                    }


                }

                if (isMasterSucceeded == true && isDetailSucceeded == true)
                {
                    MessageBox.Show("Data is saved successfully !", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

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

            return isMasterSucceeded;

        }

        public bool Edit(string connStr, PurchaseDeliveryScheduleMasterModel purchaseDeliveryScheduleMasterModel, DataTable dtDetail, DataTable dtDetailClone)
        {
            string deliveryScheduleMasterID = "";
            string deliveryScheduleDetailID = "";

            bool isMasterSucceeded = false;
            bool isDetailSucceeded = false;


            string purchaseOrderNo = "";
            string deliveryOrderNo = "";
            string materialCode = "";
            string destinationCode = "";

            string rowFilter = "";

            try
            {

                deliveryScheduleMasterID = purchaseDeliveryScheduleMasterModel.deliveryScheduleMasterID;

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"UPDATE [PurchaseDeliveryScheduleMaster]";
                    sql += " " + $"SET DeliveryDate='{purchaseDeliveryScheduleMasterModel.deliveryDate.ToString("yyyyMMdd")}',";
                    sql += " " + $"DeliveryDateRemarks='{purchaseDeliveryScheduleMasterModel.deliveryDateRemarks}',";

                    if (purchaseDeliveryScheduleMasterModel.deliveryPICContactID1 != null)
                    {
                        sql += " " + $"DeliveryPICContactID1='{purchaseDeliveryScheduleMasterModel.deliveryPICContactID1}',";

                    }
                    else
                    {
                        sql += " " + $"DeliveryPICContactID1=NULL,";
                    }

                    if (purchaseDeliveryScheduleMasterModel.deliveryPICContactID2 != null)
                    {
                        sql += " " + $"DeliveryPICContactID2='{purchaseDeliveryScheduleMasterModel.deliveryPICContactID2}',";

                    }
                    else
                    {
                        sql += " " + $"DeliveryPICContactID2=NULL,";
                    }

                    sql += " " + $"TransporterCode='{purchaseDeliveryScheduleMasterModel.transporterCode}',";
                    sql += " " + $"VehicleNo='{purchaseDeliveryScheduleMasterModel.vehicleNo}',";
                    sql += " " + $"DriverNRIC='{purchaseDeliveryScheduleMasterModel.driverNRIC}',";
                    sql += " " + $"Remarks='{purchaseDeliveryScheduleMasterModel.remarks}',";
                    sql += " " + $"UpdatedBy='{purchaseDeliveryScheduleMasterModel.updatedBy}',";
                    sql += " " + $"UpdatedOn=GetDate()";
                    sql += " " + $"WHERE DeliveryScheduleMasterID ='{deliveryScheduleMasterID}'";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    int count = cmd.ExecuteNonQuery(); // Returns number of rows inserted

                    if (count > 0)
                    {
                        isMasterSucceeded = true;
                    }

                    conn.Close();

                }

                if (isMasterSucceeded == true)
                {

                    //Delete data -> compare clone and original table

                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        conn.Open();

                        DataView dvClone = dtDetailClone.DefaultView;

                        foreach (DataRow dr in dtDetail.Rows)
                        {
                            deliveryScheduleDetailID = "";

                            purchaseOrderNo = "";
                            deliveryOrderNo = "";
                            materialCode = "";
                            destinationCode = "";

                            if (!dr.IsNull("DeliveryScheduleDetailID"))
                            {
                                deliveryScheduleDetailID = dr["DeliveryScheduleDetailID"].ToString();
                            }

                            if (!dr.IsNull("PurchaseOrderNo"))
                            {
                                purchaseOrderNo = dr["PurchaseOrderNo"].ToString();
                            }

                            if (!dr.IsNull("DeliveryOrderNo"))
                            {
                                deliveryOrderNo = dr["DeliveryOrderNo"].ToString();
                            }

                            if (!dr.IsNull("MaterialCode"))
                            {
                                materialCode = dr["MaterialCode"].ToString();
                            }

                            if (!dr.IsNull("DestinationCode"))
                            {
                                destinationCode = dr["DestinationCode"].ToString();
                            }

                            rowFilter = $"PurchaseOrderNo='{purchaseOrderNo}' AND DeliveryOrderNo='{deliveryOrderNo}'";
                            rowFilter += " " + $"AND MaterialCode='{materialCode}' AND DestinationCode='{destinationCode}'";

                            dvClone.RowFilter = rowFilter;

                            if (dvClone.Count == 0)
                            {
                                // Delete the data from PurchaseDeliveryScheduleDetail

                                string sql = $"DELETE [PurchaseDeliveryScheduleDetail]";
                                sql += " " + $"WHERE DeliveryScheduleMasterID='{deliveryScheduleMasterID}'";
                                sql += " " + $"AND DeliveryScheduleDetailID='{deliveryScheduleDetailID}'";

                                SqlCommand cmd = new SqlCommand(sql, conn);

                                cmd.ExecuteNonQuery();

                            }
                        }

                        conn.Close();
                    }

                    //Add data -> compare clone and original table

                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        conn.Open();

                        DataView dv = dtDetail.DefaultView;

                        foreach (DataRow dr in dtDetailClone.Rows)
                        {
                            deliveryScheduleDetailID = "";

                            purchaseOrderNo = "";
                            deliveryOrderNo = "";
                            materialCode = "";
                            destinationCode = "";

                            if (!dr.IsNull("DeliveryScheduleDetailID"))
                            {
                                deliveryScheduleDetailID = dr["DeliveryScheduleDetailID"].ToString();
                            }

                            if (!dr.IsNull("PurchaseOrderNo"))
                            {
                                purchaseOrderNo = dr["PurchaseOrderNo"].ToString();
                            }

                            if (!dr.IsNull("DeliveryOrderNo"))
                            {
                                deliveryOrderNo = dr["DeliveryOrderNo"].ToString();
                            }

                            if (!dr.IsNull("MaterialCode"))
                            {
                                materialCode = dr["MaterialCode"].ToString();
                            }

                            if (!dr.IsNull("DestinationCode"))
                            {
                                destinationCode = dr["DestinationCode"].ToString();
                            }

                            rowFilter = $"PurchaseOrderNo='{purchaseOrderNo}' AND DeliveryOrderNo='{deliveryOrderNo}'";
                            rowFilter += " " + $"AND MaterialCode='{materialCode}' AND DestinationCode='{destinationCode}'";

                            dv.RowFilter = rowFilter;

                            if (dv.Count == 0)
                            {
                                string sql = $"INSERT INTO [PurchaseDeliveryScheduleDetail]";
                                sql += " " + $"(DeliveryScheduleDetailID, DeliveryScheduleMasterID, PurchaseOrderNo,";
                                sql += " " + $"DeliveryOrderNo, MaterialCode, DestinationCode)";
                                sql += " " + $"VALUES";
                                sql += " " + $"('{deliveryScheduleDetailID}', '{deliveryScheduleMasterID}', '{purchaseOrderNo}',";
                                sql += " " + $"'{deliveryOrderNo}', '{materialCode}', '{destinationCode}')";
                                SqlCommand cmd = new SqlCommand(sql, conn);

                                cmd.ExecuteNonQuery(); // Returns number of rows inserted

                            }

                        }

                        conn.Close();

                    }


                    isDetailSucceeded = true;

                }


                if (isMasterSucceeded == true && isDetailSucceeded == true)
                {
                    CheckAndUpdateStatus(connStr, deliveryScheduleMasterID);

                    MessageBox.Show("Data is saved successfully !", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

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

            return isMasterSucceeded;

        }

        public bool CheckAndUpdateStatus(string connStr, string deliveryScheduleMasterID)
        {
            string statusCode = "";
            bool isSucceeded = false;

            try
            {

                // Check
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"SELECT COUNT(*)";
                    sql += " " + $"FROM [PurchaseDeliveryScheduleDetail] DSD";
                    sql += " " + $"LEFT JOIN [PurchaseWeightTicket] PWT ON (PWT.DeliveryScheduleDetailID=DSD.DeliveryScheduleDetailID";
                    sql += " " + $"AND PWT.DeliveryScheduleMasterID=DSD.DeliveryScheduleMasterID";
                    sql += " " + $"AND PWT.IsCancelled=0)";
                    sql += " " + $"WHERE DSD.DeliveryScheduleMasterID='{deliveryScheduleMasterID}'";
                    sql += " " + $"AND PWT.IsOutWeighed=0 OR PWT.TicketNo IS NULL";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    object openCount = cmd.ExecuteScalar();

                    if (Convert.ToInt32(openCount) > 0)
                    {
                        statusCode = "O";
                    }
                    else
                    {
                        statusCode = "C";
                    }

                    conn.Close();
                }

                // Update Status
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"UPDATE [PurchaseDeliveryScheduleMaster]";
                    sql += " " + $"SET StatusCode='{statusCode}'"; // Set to OPEN
                    sql += " " + $"WHERE DeliveryScheduleMasterID ='{deliveryScheduleMasterID}'";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    int count = cmd.ExecuteNonQuery(); // Returns number of rows inserted

                    if (count > 0)
                    {
                        isSucceeded = true;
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

        public bool Delete(string connStr, string deliveryScheduleMasterID)
        {
            bool isMasterSucceeded = false;
            bool isDetailSucceeded = false;

            try
            {

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"DELETE [PurchaseDeliveryScheduleDetail]";
                    sql += " " + $"WHERE DeliveryScheduleMasterID='{deliveryScheduleMasterID}'";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    int count = cmd.ExecuteNonQuery(); // Returns number of rows inserted

                    //if (count > 0)
                    //{
                    //    isDetailSucceed = true;
                    //}

                    isDetailSucceeded = true;

                    conn.Close();
                }

                if (isDetailSucceeded == true)
                {

                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        conn.Open();

                        string sql = $"DELETE [PurchaseDeliveryScheduleMaster]";
                        sql += " " + $"WHERE DeliveryScheduleMasterID='{deliveryScheduleMasterID}'";

                        SqlCommand cmd = new SqlCommand(sql, conn);

                        int count = cmd.ExecuteNonQuery(); // Returns number of rows inserted

                        if (count > 0)
                        {
                            isMasterSucceeded = true;

                            MessageBox.Show("Data is deleted successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }

                        conn.Close();
                    }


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

            return isMasterSucceeded;

        }

        public bool CancelDocument(string connStr, String documentNo, String cancellationReason)
        {
            bool isSucceeded = false;

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"UPDATE [PurchaseDeliveryScheduleMaster]";
                    sql += " " + $"SET IsCancelled=1,";
                    sql += " " + $"CancelledBy='{Globals.currentUserName}',";
                    sql += " " + $"CancelledOn=GetDate()";
                    sql += " " + $"WHERE DeliveryScheduleMasterID='{documentNo}'";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    int count = cmd.ExecuteNonQuery(); // Returns number of rows inserted

                    if (count > 0)
                    {
                        isSucceeded = true;

                        MessageBox.Show("Document is cancelled successfully !", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
