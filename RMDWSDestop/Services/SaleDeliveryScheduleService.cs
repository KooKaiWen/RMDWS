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
    internal class SaleDeliveryScheduleService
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
                    sql += " " + $"DSM.DeliveryDateRemarks, DSM.DeliveryPICContactNo, DSM.CustomerCode,";
                    sql += " " + $"C.CustomerName, C.ContactPerson AS CustomerContactPerson,";
                    sql += " " + $"C.ContactNo AS CustomerContactNo,";
                    sql += " " + $"DSM.TransporterCode, CT.TransporterName,";
                    sql += " " + $"DSM.VehicleNo, ";
                    sql += " " + $"DSM.DriverNRIC, CTD.DriverName, CTD.ContactNo AS DriverContactNo, CTD.DriverStatus,";
                    sql += " " + $"DSM.OriginalDriverNRIC, DSM.Remarks, DSM.StatusCode,";
                    sql += " " + $"DSM.CreatedOn, DSM.CreatedBy, DSM.UpdatedOn, DSM.UpdatedBy,";
                    sql += " " + $"DSM.IsCancelled, DSM.CancelledOn, DSM.CancelledBy";

                    sql += " " + $"FROM [SaleDeliveryScheduleMaster] DSM";
                    sql += " " + $"LEFT JOIN [Customer] C ON C.CustomerCode = DSM.CustomerCode";

                    sql += " " + $"LEFT JOIN [CustomerTransporter] CT ON (CT.TransporterCode = DSM.TransporterCode";
                    sql += " " + $"AND CT.CustomerCode = DSM.CustomerCode)";

                    sql += " " + $"LEFT JOIN [CustomerTransporterDriver] CTD ON (CTD.DriverNRIC = DSM.DriverNRIC";
                    sql += " " + $"AND CTD.TransporterCode = DSM.TransporterCode";
                    sql += " " + $"AND CTD.CustomerCode = DSM.CustomerCode)";

                    sql += " " + $"LEFT JOIN [CustomerTransporterVehicle] CTV ON (CTV.VehicleNo = DSM.VehicleNo";
                    sql += " " + $"AND CTV.TransporterCode = DSM.TransporterCode";
                    sql += " " + $"AND CTV.CustomerCode = DSM.CustomerCode)";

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
                    sql += " " + $"DSM.CustomerCode,";
                    sql += " " + $"C.CustomerName, C.ContactPerson AS CustomerContactPerson,";
                    sql += " " + $"C.ContactNo AS CustomerContactNo,";
                    sql += " " + $"DSM.TransporterCode, CT.TransporterName,";
                    sql += " " + $"DSM.VehicleNo,";
                    sql += " " + $"DSM.DriverNRIC, CTD.DriverName, CTD.ContactNo AS DriverContactNo, CTD.DriverStatus,";
                    sql += " " + $"DSM.OriginalDriverNRIC, DSM.Remarks, IIF(DSM.IsCancelled=0, IIF(DSM.StatusCode='O', 'OPEN', 'COMPLETED') ,'CANCELLED') AS Status,";
                    sql += " " + $"DSM.CreatedOn, DSM.CreatedBy, DSM.UpdatedOn, DSM.UpdatedBy,";
                    sql += " " + $"DSM.IsCancelled, DSM.CancelledOn, DSM.CancelledBy";

                    sql += " " + $"FROM [SaleDeliveryScheduleMaster] DSM";
                    sql += " " + $"LEFT JOIN [Customer] C ON C.CustomerCode = DSM.CustomerCode";

                    sql += " " + $"LEFT JOIN [CustomerTransporter] CT ON (CT.TransporterCode = DSM.TransporterCode";
                    sql += " " + $"AND CT.CustomerCode = DSM.CustomerCode)";

                    sql += " " + $"LEFT JOIN [CustomerTransporterDriver] CTD ON (CTD.DriverNRIC = DSM.DriverNRIC";
                    sql += " " + $"AND CTD.TransporterCode = DSM.TransporterCode";
                    sql += " " + $"AND CTD.CustomerCode = DSM.CustomerCode)";

                    sql += " " + $"LEFT JOIN [CustomerTransporterVehicle] CTV ON (CTV.VehicleNo = DSM.VehicleNo";
                    sql += " " + $"AND CTV.TransporterCode = DSM.TransporterCode";
                    sql += " " + $"AND CTV.CustomerCode = DSM.CustomerCode)";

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
                    sql += " " + $"DSD.PurchaseOrderNo, DOList.DeliveryOrderNo,";
                    sql += " " + $"DSD.MaterialCode, SM.MaterialName,";
                    sql += " " + $"DSD.DestinationCode, D.DestinationName, SWT.TicketNo, IIF(SWT.IsInWeighed=1 AND SWT.IsOutWeighed=1, 1,0) IsCompleted";
                    sql += " " + $"FROM [SaleDeliveryScheduleDetail] DSD";
                    sql += " " + $"LEFT JOIN [SaleMaterial] SM ON SM.MaterialCode = DSD.MaterialCode";
                    sql += " " + $"LEFT JOIN [Destination] D ON D.DestinationCode = DSD.DestinationCode";
                    sql += " " + $"LEFT JOIN [SaleWeightTicket] SWT ON (SWT.DeliveryScheduleDetailID=DSD.DeliveryScheduleDetailID";
                    sql += " " + $"AND SWT.DeliveryScheduleMasterID=DSD.DeliveryScheduleMasterID";
                    sql += " " + $"AND SWT.IsCancelled=0)";
                    sql += " " + $"OUTER APPLY (SELECT STUFF((SELECT DISTINCT ', ' + DOItem.DeliveryOrderNo";
                    sql += " " + $"FROM dbo.DeliveryOrderSchedule DOItem";
                    sql += " " + $"INNER JOIN dbo.DeliveryOrderMaster DOM ON DOM.DeliveryOrderNo=DOItem.DeliveryOrderNo AND DOM.VersionNo=DOItem.VersionNo";
                    sql += " " + $"WHERE DOItem.DeliveryScheduleMasterID=DSD.DeliveryScheduleMasterID AND DOM.IsCancelled=0";
                    sql += " " + $"FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS DeliveryOrderNo) DOList";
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
                    sql += " " + $"DSD.PurchaseOrderNo, DOList.DeliveryOrderNo,";
                    sql += " " + $"DSD.MaterialCode, SM.MaterialName,";
                    sql += " " + $"DSD.DestinationCode, D.DestinationName, SWT.TicketNo,";
                    sql += " " + $"IIF(SWT.IsInWeighed=1 AND SWT.IsOutWeighed=1, 'COMPLETED', 'OPEN') AS Status,";
                    sql += " " + $"IIF(SWT.IsInWeighed=1 AND SWT.IsOutWeighed=1, 1,0) AS IsCompleted, IsInWeighed, IsOutWeighed";
                    sql += " " + $"FROM [SaleDeliveryScheduleDetail] DSD";
                    sql += " " + $"LEFT JOIN [SaleMaterial] SM ON SM.MaterialCode = DSD.MaterialCode";
                    sql += " " + $"LEFT JOIN [Destination] D ON D.DestinationCode = DSD.DestinationCode";
                    sql += " " + $"LEFT JOIN [SaleWeightTicket] SWT ON (SWT.DeliveryScheduleDetailID=DSD.DeliveryScheduleDetailID";
                    sql += " " + $"AND SWT.DeliveryScheduleMasterID=DSD.DeliveryScheduleMasterID";
                    sql += " " + $"AND SWT.IsCancelled=0)";
                    sql += " " + $"OUTER APPLY (SELECT STUFF((SELECT DISTINCT ', ' + DOItem.DeliveryOrderNo";
                    sql += " " + $"FROM dbo.DeliveryOrderSchedule DOItem";
                    sql += " " + $"INNER JOIN dbo.DeliveryOrderMaster DOM ON DOM.DeliveryOrderNo=DOItem.DeliveryOrderNo AND DOM.VersionNo=DOItem.VersionNo";
                    sql += " " + $"WHERE DOItem.DeliveryScheduleMasterID=DSD.DeliveryScheduleMasterID AND DOM.IsCancelled=0";
                    sql += " " + $"FOR XML PATH(''), TYPE).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS DeliveryOrderNo) DOList";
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
                sql += " " + $"FROM SaleDeliveryScheduleMaster";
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

        public bool CheckSaleWeightTicketTransactionExistsByID(string connStr, string deliveryScheduleMasterID)
        {
            bool isExists = false;

            try
            {
                SqlConnection conn = new SqlConnection(connStr);

                conn.Open();

                string sql = $"SELECT *";
                sql += " " + $"FROM SaleWeightTicket";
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
                sql += " " + $"FROM SaleDeliveryScheduleDetail";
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

                    string sql = $"UPDATE [SaleDeliveryScheduleMaster]";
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

                    string sql = $"UPDATE [SaleDeliveryScheduleDetail]";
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

        public bool Add(string connStr, SaleDeliveryScheduleMasterModel saleDeliveryScheduleMasterModel, DataTable dtDetailTemp)
        {
            bool isMasterSucceeded = false;
            bool isDetailSucceeded = false;

            try
            {

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"INSERT INTO [SaleDeliveryScheduleMaster]";
                    sql += " " + $"(DeliveryScheduleMasterID, DeliveryDate, DeliveryDateRemarks, DeliveryPICContactID1, DeliveryPICContactID2,";
                    sql += " " + $"CustomerCode, TransporterCode, DriverNRIC, OriginalDriverNRIC, VehicleNo,";
                    sql += " " + $"Remarks, CreatedOn, CreatedBy, IsCancelled, StatusCode)";
                    sql += " " + $"VALUES";
                    sql += " " + $"('{saleDeliveryScheduleMasterModel.deliveryScheduleMasterID}', '{saleDeliveryScheduleMasterModel.deliveryDate.ToString("yyyyMMdd")}', '{saleDeliveryScheduleMasterModel.deliveryDateRemarks}',";

                    if (saleDeliveryScheduleMasterModel.deliveryPICContactID1 != null)
                    {
                        sql += " " + $"'{saleDeliveryScheduleMasterModel.deliveryPICContactID1}',";
                    }
                    else
                    {
                        sql += " " + $"NULL,";
                    }

                    if (saleDeliveryScheduleMasterModel.deliveryPICContactID2 != null)
                    {
                        sql += " " + $"'{saleDeliveryScheduleMasterModel.deliveryPICContactID2}',";
                    }
                    else
                    {
                        sql += " " + $"NULL,";
                    }

                    sql += " " + $"'{saleDeliveryScheduleMasterModel.customerCode}', '{saleDeliveryScheduleMasterModel.transporterCode}', '{saleDeliveryScheduleMasterModel.driverNRIC}', '{saleDeliveryScheduleMasterModel.driverNRIC}', '{saleDeliveryScheduleMasterModel.vehicleNo}',";
                    sql += " " + $"'{saleDeliveryScheduleMasterModel.remarks}', GetDate(), '{saleDeliveryScheduleMasterModel.createdBy}', '{saleDeliveryScheduleMasterModel.isCancelled}' , '{saleDeliveryScheduleMasterModel.statusCode}')";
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
                                string sql = $"INSERT INTO [SaleDeliveryScheduleDetail]";
                                sql += " " + $"(DeliveryScheduleDetailID, DeliveryScheduleMasterID, PurchaseOrderNo,";
                                sql += " " + $"DeliveryOrderNo, MaterialCode, DestinationCode)";
                                sql += " " + $"VALUES";
                                sql += " " + $"('{dr["DeliveryScheduleDetailID"]}', '{saleDeliveryScheduleMasterModel.deliveryScheduleMasterID}', '{dr["PurchaseOrderNo"]}',";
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

        public bool Edit(string connStr, SaleDeliveryScheduleMasterModel saleDeliveryScheduleMasterModel, DataTable dtDetail, DataTable dtDetailClone)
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

                deliveryScheduleMasterID = saleDeliveryScheduleMasterModel.deliveryScheduleMasterID;

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"UPDATE [SaleDeliveryScheduleMaster]";
                    sql += " " + $"SET DeliveryDate='{saleDeliveryScheduleMasterModel.deliveryDate.ToString("yyyyMMdd")}',";
                    sql += " " + $"DeliveryDateRemarks='{saleDeliveryScheduleMasterModel.deliveryDateRemarks}',";

                    if (saleDeliveryScheduleMasterModel.deliveryPICContactID1 != null)
                    {
                        sql += " " + $"DeliveryPICContactID1='{saleDeliveryScheduleMasterModel.deliveryPICContactID1}',";

                    }
                    else
                    {
                        sql += " " + $"DeliveryPICContactID1=NULL,";
                    }

                    if (saleDeliveryScheduleMasterModel.deliveryPICContactID2 != null)
                    {
                        sql += " " + $"DeliveryPICContactID2='{saleDeliveryScheduleMasterModel.deliveryPICContactID2}',";

                    }
                    else
                    {
                        sql += " " + $"DeliveryPICContactID2=NULL,";
                    }

                    sql += " " + $"TransporterCode='{saleDeliveryScheduleMasterModel.transporterCode}',";
                    sql += " " + $"VehicleNo='{saleDeliveryScheduleMasterModel.vehicleNo}',";
                    sql += " " + $"DriverNRIC='{saleDeliveryScheduleMasterModel.driverNRIC}',";
                    sql += " " + $"Remarks='{saleDeliveryScheduleMasterModel.remarks}',";
                    sql += " " + $"UpdatedBy='{saleDeliveryScheduleMasterModel.updatedBy}',";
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

                            rowFilter = $"PurchaseOrderNo='{purchaseOrderNo}'";
                            rowFilter += " " + $"AND MaterialCode='{materialCode}' AND DestinationCode='{destinationCode}'";

                            dvClone.RowFilter = rowFilter;

                            if (dvClone.Count == 0)
                            {
                                // Delete the data from SaleDeliveryScheduleDetail

                                string sql = $"DELETE [SaleDeliveryScheduleDetail]";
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

                            rowFilter = $"PurchaseOrderNo='{purchaseOrderNo}'";
                            rowFilter += " " + $"AND MaterialCode='{materialCode}' AND DestinationCode='{destinationCode}'";

                            dv.RowFilter = rowFilter;

                            if (dv.Count == 0)
                            {
                                string sql = $"INSERT INTO [SaleDeliveryScheduleDetail]";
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
                    sql += " " + $"FROM [SaleDeliveryScheduleDetail] DSD";
                    sql += " " + $"LEFT JOIN [SaleWeightTicket] SWT ON (SWT.DeliveryScheduleDetailID=DSD.DeliveryScheduleDetailID";
                    sql += " " + $"AND SWT.DeliveryScheduleMasterID=DSD.DeliveryScheduleMasterID";
                    sql += " " + $"AND SWT.IsCancelled=0)";
                    sql += " " + $"WHERE DSD.DeliveryScheduleMasterID='{deliveryScheduleMasterID}'";
                    sql += " " + $"AND SWT.IsOutWeighed=0 OR SWT.TicketNo IS NULL";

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

                    string sql = $"UPDATE [SaleDeliveryScheduleMaster]";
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

                    string sql = $"DELETE [SaleDeliveryScheduleDetail]";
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

                        string sql = $"DELETE [SaleDeliveryScheduleMaster]";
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

                    string sql = $"UPDATE [SaleDeliveryScheduleMaster]";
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
