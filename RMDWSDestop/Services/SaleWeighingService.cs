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
    internal class SaleWeighingService
    {

        SaleDeliveryScheduleService saleDeliveryScheduleService = new SaleDeliveryScheduleService();

        public DataTable GetSaleDeliverySchedule(string connStr, string lprVehcileNo, DateTime deliveryDate)
        {
            DataTable dt = new DataTable();
            DataTable dtSelected = new DataTable();

            String firstDeliveryScheduleMasterID = "";

            try
            {

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"SELECT DSM.DeliveryScheduleMasterID, DSD.DeliveryScheduleDetailID, DSM.DeliveryDate,";
                    sql += " " + $"DSM.DeliveryDateRemarks,";

                    sql += " " + $"DSM.DeliveryPICContactID1, DP1.ContactName AS DeliveryPICContactName1, DP1.ContactNo AS DeliveryPICContactNo1,";
                    sql += " " + $"DSM.DeliveryPICContactID2, DP2.ContactName AS DeliveryPICContactName2, DP2.ContactNo AS DeliveryPICContactNo2,";

                    sql += " " + $"DSM.CustomerCode, C.CustomerName,";
                    sql += " " + $"DSM.TransporterCode, CT.TransporterName,";
                    sql += " " + $"DSM.VehicleNo,";
                    sql += " " + $"DSM.DriverNRIC, CTD.DriverName,";
                    sql += " " + $"CTD.ContactNo AS DriverContactNo, CTD.DriverStatus, DSM.OriginalDriverNRIC,";
                    sql += " " + $"DSD.PurchaseOrderNo, DSD.DeliveryOrderNo,";
                    sql += " " + $"DSD.MaterialCode, PM.MaterialName,";
                    sql += " " + $"DSD.DestinationCode, D.DestinationName,";
                    sql += " " + $"WT.TicketNo, WT.TicketDate,";
                    sql += " " + $"WT.InWeight, WT.InTime,";
                    sql += " " + $"WT.OutWeight, WT.OutTime,";
                    sql += " " + $"WT.NetWeight, WT.Remarks,";
                    sql += " " + $"WT.IsInWeighed, WT.IsOutWeighed,";
                    sql += " " + $"WT.InWeighedBy, WT.OutWeighedBy,";
                    sql += " " + $"IIF(WT.IsInWeighed=1 AND WT.IsOutWeighed=1,1,0) AS IsCompleted,";
                    sql += " " + $"WT.IsCancelled";
                    sql += " " + $"FROM SaleDeliveryScheduleMaster DSM";
                    sql += " " + $"LEFT JOIN SaleDeliveryScheduleDetail DSD ON DSD.DeliveryScheduleMasterID=DSM.DeliveryScheduleMasterID";
                    sql += " " + $"LEFT JOIN Customer C ON C.CustomerCode=DSM.CustomerCode";
                    sql += " " + $"LEFT JOIN CustomerTransporter CT ON CT.CustomerCode=DSM.CustomerCode";
                    sql += " " + $"AND CT.TransporterCode = DSM.TransporterCode";
                    sql += " " + $"LEFT JOIN CustomerTransporterVehicle CTV ON CTV.CustomerCode=DSM.CustomerCode";
                    sql += " " + $"AND CTV.TransporterCode = DSM.TransporterCode";
                    sql += " " + $"AND CTV.VehicleNo = DSM.VehicleNo";
                    sql += " " + $"AND CT.TransporterCode = DSM.TransporterCode";
                    sql += " " + $"LEFT JOIN CustomerTransporterDriver CTD ON CTD.CustomerCode=DSM.CustomerCode";
                    sql += " " + $"AND CTD.TransporterCode = DSM.TransporterCode";
                    sql += " " + $"AND CTD.DriverNRIC = DSM.DriverNRIC";
                    sql += " " + $"LEFT JOIN SaleMaterial PM ON PM.MaterialCode=DSD.MaterialCode";
                    sql += " " + $"LEFT JOIN Destination D ON D.DestinationCode=DSD.DestinationCode";

                    sql += " " + $"LEFT JOIN [DeliveryPIC] DP1 ON (DP1.ContactID = DSM.DeliveryPICContactID1)";
                    sql += " " + $"LEFT JOIN [DeliveryPIC] DP2 ON (DP2.ContactID = DSM.DeliveryPICContactID2)";

                    sql += " " + $"LEFT JOIN SaleWeightTicket WT ON WT.DeliveryScheduleMasterID=DSD.DeliveryScheduleMasterID";
                    sql += " " + $"AND WT.DeliveryScheduleDetailID=DSD.DeliveryScheduleDetailID";
                    sql += " " + $"AND WT.IsCancelled=0";
                    sql += " " + $"WHERE DSM.VehicleNo='{lprVehcileNo}'";
                    sql += " " + $"AND DSM.DeliveryDate='{deliveryDate.ToString("yyyyMMdd")}'";
                    sql += " " + $"AND DSM.IsCancelled=0";
                    sql += " " + $"ORDER BY DSM.DeliveryScheduleMasterID, PM.MaterialCode";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    SqlDataReader dr = cmd.ExecuteReader();

                    dt.Load(dr);
                    
                    if (dt.Rows.Count > 0)
                    {
                        // Distinct DeliveryScheduleMasterIDList
                        List<string> deliveryScheduleMasterIDList = (dt.AsEnumerable()
                                          .Where(d => d["IsOutWeighed"] == DBNull.Value || Convert.ToBoolean(d["IsOutWeighed"]) == false)
                                          .Select(d => d["DeliveryScheduleMasterID"].ToString()).ToList())
                                          .Distinct().ToList();

                        if (deliveryScheduleMasterIDList.Count > 0)
                        {

                            firstDeliveryScheduleMasterID = deliveryScheduleMasterIDList[0];

                            var filteredRows = dt.AsEnumerable()
                                                 .Where(d => d["DeliveryScheduleMasterID"].ToString() == firstDeliveryScheduleMasterID);

                            dtSelected = filteredRows.Any() ? filteredRows.CopyToDataTable() : dt.Clone();

                        }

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
                      
            if (firstDeliveryScheduleMasterID == "")
            {
                // Empty The Table
                dt.Rows.Clear();
                return dt;
            }
            else
            {
                return dtSelected;
            }                        

        }

        public string GetNewTicketNo(string connStr)
        {
            string lastTicketNo = "";
            string newTicketNo = "";
            string prefix = "S";

            try
            {
                SqlConnection conn = new SqlConnection(connStr);

                conn.Open();

                string sql = $"SELECT TOP (1)TicketNo";
                sql += " " + $"FROM SaleWeightTicket";
                sql += " " + $"WHERE FORMAT(TicketDate, 'yyyyMMdd')=FORMAT(GETDATE(), 'yyyyMMdd')";
                sql += " " + $"ORDER BY TicketNo DESC";

                SqlCommand cmd = new SqlCommand(sql, conn);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.HasRows)
                {
                    while (dr.Read())
                    {
                        lastTicketNo = dr["TicketNo"].ToString();
                    }

                    newTicketNo = prefix + "-" + DateTime.Now.ToString("yyMMdd") + "-" + (Convert.ToInt32(lastTicketNo.Substring(lastTicketNo.Length - 2)) + 1).ToString("D3");
                }
                else
                {
                    newTicketNo = prefix + "-" + DateTime.Now.ToString("yyMMdd") + "-" + "001";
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

            return newTicketNo;

        }


        public bool SaveInTicket(string connStr, SaleWeighingModel saleWeighingModel)
        {
            bool isSucceeded = false;

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"INSERT INTO [SaleWeightTicket]";
                    sql += " " + $"(TicketNo, TicketDate,";
                    sql += " " + $"DeliveryScheduleMasterID, DeliveryScheduleDetailID,";
                    sql += " " + $"Remarks, InWeight, InTime,";
                    sql += " " + $"InWeighedBy, IsInWeighed,";
                    sql += " " + $"IsOutWeighed, IsCancelled)";
                    sql += " " + $"VALUES";
                    sql += " " + $"('{saleWeighingModel.ticketNo}', '{saleWeighingModel.ticketDate.ToString("yyyyMMdd")}',";
                    sql += " " + $"'{saleWeighingModel.deliveryScheduleMasterID}', '{saleWeighingModel.deliveryScheduleDetailID}',";
                    sql += " " + $"'{saleWeighingModel.remarks}', '{saleWeighingModel.inWeight}',  '{saleWeighingModel.inTime.ToString("yyyyMMdd HH:mm:ss")}',";
                    sql += " " + $"'{saleWeighingModel.inWeighedBy}', '{saleWeighingModel.isInWeighed}',";
                    sql += " " + $"'{saleWeighingModel.isOutWeighed}', '{saleWeighingModel.isCancelled}')";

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

        public bool SaveOutTicket(string connStr, SaleWeighingModel saleWeighingModel)
        {
            bool isSucceeded = false;

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"UPDATE [SaleWeightTicket]";
                    sql += " " + $"SET Remarks='{saleWeighingModel.remarks}',";
                    sql += " " + $"OutWeight='{saleWeighingModel.outWeight}',";
                    sql += " " + $"OutTime='{saleWeighingModel.outTime.ToString("yyyyMMdd HH:mm:ss")}',";
                    sql += " " + $"OutWeighedBy='{saleWeighingModel.outWeighedBy}',";
                    sql += " " + $"NetWeight='{saleWeighingModel.netWeight}',";
                    sql += " " + $"IsOutWeighed='{saleWeighingModel.isOutWeighed}',";
                    sql += " " + $"IsCancelled='{saleWeighingModel.isCancelled}'";
                    sql += " " + $"WHERE TicketNo='{saleWeighingModel.ticketNo}'";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    int count = cmd.ExecuteNonQuery(); // Returns number of rows inserted

                    if (count > 0)
                    {
                        isSucceeded = true;

                        MessageBox.Show("Data is saved successfully !", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    conn.Close();
                }

                // Update Document Status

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



        public bool CancelTicket(string connStr, string deliveryScheduleMasterID, string ticketNo, string cancellationReason)
        {
            bool isSucceeded = false;

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"UPDATE [SaleWeightTicket]";
                    sql += " " + $"SET IsCancelled=1,";
                    sql += " " + $"CancelledBy='{Globals.currentUserName}',";
                    sql += " " + $"CancelledDate=GetDate(),";
                    sql += " " + $"CancellationReason='{cancellationReason}'";
                    sql += " " + $"WHERE TicketNo='{ticketNo}'";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    int count = cmd.ExecuteNonQuery(); // Returns number of rows inserted

                    if (count > 0)
                    {
                        isSucceeded = true;

                        MessageBox.Show("Ticket is cancelled successfully !", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    conn.Close();
                }

                saleDeliveryScheduleService.CheckAndUpdateStatus(Globals.conn, deliveryScheduleMasterID);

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

        public DataTable GetTicket(string connStr, string yearMonth)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"SELECT DSM.DeliveryScheduleMasterID, DSD.DeliveryScheduleDetailID, DSM.DeliveryDate,";
                    sql += " " + $"DSM.DeliveryDateRemarks,";

                    sql += " " + $"DSM.DeliveryPICContactID1, DP1.ContactName AS DeliveryPICContactName1, DP1.ContactNo AS DeliveryPICContactNo1,";
                    sql += " " + $"DSM.DeliveryPICContactID2, DP2.ContactName AS DeliveryPICContactName2, DP2.ContactNo AS DeliveryPICContactNo2,";

                    sql += " " + $"DSM.CustomerCode, C.CustomerName,";
                    sql += " " + $"DSM.TransporterCode, CT.TransporterName,";
                    sql += " " + $"DSM.VehicleNo,";
                    sql += " " + $"DSM.DriverNRIC, CTD.DriverName,";
                    sql += " " + $"CTD.ContactNo AS DriverContactNo, CTD.DriverStatus,";
                    sql += " " + $"DSD.PurchaseOrderNo, DSD.DeliveryOrderNo,";
                    sql += " " + $"DSD.MaterialCode, PM.MaterialName,";
                    sql += " " + $"DSD.DestinationCode, D.DestinationName,";
                    sql += " " + $"WT.TicketNo, WT.TicketDate,";
                    sql += " " + $"WT.InWeight, WT.InTime,";
                    sql += " " + $"WT.OutWeight, WT.OutTime,";
                    sql += " " + $"WT.NetWeight, WT.Remarks,";
                    sql += " " + $"WT.IsInWeighed, WT.IsOutWeighed,";
                    sql += " " + $"IIF(WT.IsCancelled=1,'CANCELLED', IIF(WT.IsInWeighed=1 AND WT.IsOutWeighed=1,'COMPLETED','OPEN')) AS Status,";
                    sql += " " + $"WT.IsCancelled, WT.CancellationReason";
                    sql += " " + $"FROM SaleDeliveryScheduleMaster DSM";
                    sql += " " + $"LEFT JOIN SaleDeliveryScheduleDetail DSD ON DSD.DeliveryScheduleMasterID=DSM.DeliveryScheduleMasterID";
                    sql += " " + $"LEFT JOIN Customer C ON C.CustomerCode=DSM.CustomerCode";
                    sql += " " + $"LEFT JOIN CustomerTransporter CT ON CT.CustomerCode=DSM.CustomerCode";
                    sql += " " + $"AND CT.TransporterCode = DSM.TransporterCode";
                    sql += " " + $"LEFT JOIN CustomerTransporterVehicle CTV ON CTV.CustomerCode=DSM.CustomerCode";
                    sql += " " + $"AND CTV.TransporterCode = DSM.TransporterCode";
                    sql += " " + $"AND CTV.VehicleNo = DSM.VehicleNo";
                    sql += " " + $"AND CT.TransporterCode = DSM.TransporterCode";
                    sql += " " + $"LEFT JOIN CustomerTransporterDriver CTD ON CTD.CustomerCode=DSM.CustomerCode";
                    sql += " " + $"AND CTD.TransporterCode = DSM.TransporterCode";
                    sql += " " + $"AND CTD.DriverNRIC = DSM.DriverNRIC";
                    sql += " " + $"LEFT JOIN SaleMaterial PM ON PM.MaterialCode=DSD.MaterialCode";
                    sql += " " + $"LEFT JOIN Destination D ON D.DestinationCode=DSD.DestinationCode";

                    sql += " " + $"LEFT JOIN [DeliveryPIC] DP1 ON (DP1.ContactID = DSM.DeliveryPICContactID1)";
                    sql += " " + $"LEFT JOIN [DeliveryPIC] DP2 ON (DP2.ContactID = DSM.DeliveryPICContactID2)";

                    sql += " " + $"LEFT JOIN SaleWeightTicket WT ON WT.DeliveryScheduleMasterID=DSD.DeliveryScheduleMasterID";
                    sql += " " + $"AND WT.DeliveryScheduleDetailID=DSD.DeliveryScheduleDetailID";
                    sql += " " + $"AND WT.IsCancelled=0";
                    sql += " " + $"WHERE WT.IsInWeighed=1";
                    sql += " " + $"AND FORMAT(WT.TicketDate,'yyyyMM')='{yearMonth}'";
                    sql += " " + $"ORDER BY WT.TicketNo DESC";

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

        public DataTable GetTicketByStatus(string connStr, string yearMonth, string status)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    string sql = $"SELECT DSM.DeliveryScheduleMasterID, DSD.DeliveryScheduleDetailID, DSM.DeliveryDate,";

                    sql += " " + $"DSM.DeliveryDateRemarks,";

                    sql += " " + $"DSM.DeliveryPICContactID1, DP1.ContactName AS DeliveryPICContactName1, DP1.ContactNo AS DeliveryPICContactNo1,";
                    sql += " " + $"DSM.DeliveryPICContactID2, DP2.ContactName AS DeliveryPICContactName2, DP2.ContactNo AS DeliveryPICContactNo2,";

                    sql += " " + $"DSM.CustomerCode, C.CustomerName,";
                    sql += " " + $"DSM.TransporterCode, CT.TransporterName,";
                    sql += " " + $"DSM.VehicleNo,";
                    sql += " " + $"DSM.DriverNRIC, CTD.DriverName,";
                    sql += " " + $"CTD.ContactNo AS DriverContactNo, CTD.DriverStatus,";
                    sql += " " + $"DSD.PurchaseOrderNo, DSD.DeliveryOrderNo,";
                    sql += " " + $"DSD.MaterialCode, PM.MaterialName,";
                    sql += " " + $"DSD.DestinationCode, D.DestinationName,";
                    sql += " " + $"WT.TicketNo, WT.TicketDate,";
                    sql += " " + $"WT.InWeight, WT.InTime,";
                    sql += " " + $"WT.OutWeight, WT.OutTime,";
                    sql += " " + $"WT.NetWeight, WT.Remarks,";
                    sql += " " + $"WT.IsInWeighed, WT.IsOutWeighed,";
                    sql += " " + $"WT.InWeighedBy, WT.OutWeighedBy,";
                    sql += " " + $"IIF(WT.IsCancelled=1,'CANCELLED', IIF(WT.IsInWeighed=1 AND WT.IsOutWeighed=1,'COMPLETED','OPEN')) AS Status,";
                    sql += " " + $"WT.IsCancelled, WT.CancellationReason";
                    sql += " " + $"FROM SaleDeliveryScheduleMaster DSM";
                    sql += " " + $"LEFT JOIN SaleDeliveryScheduleDetail DSD ON DSD.DeliveryScheduleMasterID=DSM.DeliveryScheduleMasterID";
                    sql += " " + $"LEFT JOIN Customer C ON C.CustomerCode=DSM.CustomerCode";
                    sql += " " + $"LEFT JOIN CustomerTransporter CT ON CT.CustomerCode=DSM.CustomerCode";
                    sql += " " + $"AND CT.TransporterCode = DSM.TransporterCode";
                    sql += " " + $"LEFT JOIN CustomerTransporterVehicle CTV ON CTV.CustomerCode=DSM.CustomerCode";
                    sql += " " + $"AND CTV.TransporterCode = DSM.TransporterCode";
                    sql += " " + $"AND CTV.VehicleNo = DSM.VehicleNo";
                    sql += " " + $"AND CT.TransporterCode = DSM.TransporterCode";
                    sql += " " + $"LEFT JOIN CustomerTransporterDriver CTD ON CTD.CustomerCode=DSM.CustomerCode";
                    sql += " " + $"AND CTD.TransporterCode = DSM.TransporterCode";
                    sql += " " + $"AND CTD.DriverNRIC = DSM.DriverNRIC";
                    sql += " " + $"LEFT JOIN SaleMaterial PM ON PM.MaterialCode=DSD.MaterialCode";
                    sql += " " + $"LEFT JOIN Destination D ON D.DestinationCode=DSD.DestinationCode";

                    sql += " " + $"LEFT JOIN [DeliveryPIC] DP1 ON (DP1.ContactID = DSM.DeliveryPICContactID1)";
                    sql += " " + $"LEFT JOIN [DeliveryPIC] DP2 ON (DP2.ContactID = DSM.DeliveryPICContactID2)";

                    sql += " " + $"LEFT JOIN SaleWeightTicket WT ON WT.DeliveryScheduleMasterID=DSD.DeliveryScheduleMasterID";
                    sql += " " + $"AND WT.DeliveryScheduleDetailID=DSD.DeliveryScheduleDetailID";

                    switch (status.ToUpper())
                    {
                        case "ALL":
                            {
                                sql += " " + $"WHERE FORMAT(WT.TicketDate,'yyyyMM')='{yearMonth}'";
                            }
                            break;
                        case "OPEN":
                            {
                                sql += " " + $"WHERE IsInWeighed=1 AND IsOutWeighed=0";
                                sql += " " + $"AND WT.IsCancelled=0";
                                sql += " " + $"AND FORMAT(WT.TicketDate,'yyyyMM')='{yearMonth}'";
                            }
                            break;
                        case "COMPLETED":
                            {
                                sql += " " + $"WHERE IsInWeighed=1 AND IsOutWeighed=1";
                                sql += " " + $"AND WT.IsCancelled=0";
                                sql += " " + $"AND FORMAT(WT.TicketDate,'yyyyMM')='{yearMonth}'";
                            }
                            break;
                        case "CANCELLED":
                            {
                                sql += " " + $"WHERE WT.IsCancelled=1";
                                sql += " " + $"AND FORMAT(WT.TicketDate,'yyyyMM')='{yearMonth}'";
                            }
                            break;
                    }
                    //sql += " " + $"AND IsCancelled=0";
                    sql += " " + $"ORDER BY WT.TicketNo ASC";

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

        public bool AmendTicket(string connStr, string deliveryScheduleMasterID, string driverNRIC, string remarks, string deliveryScheduleDetailID, string deliveryOrderNo, string destinationCode)
        {
            bool isSucceeded = false;

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();

                    // Update Sale Delivery Schedule Master
                    string sql = $"UPDATE [SaleDeliveryScheduleMaster]";
                    sql += " " + $"SET DriverNRIC='{driverNRIC}',";
                    sql += " " + $"Remarks='{remarks}'";
                    sql += " " + $"WHERE DeliveryScheduleMasterID='{deliveryScheduleMasterID}'";

                    SqlCommand cmd = new SqlCommand(sql, conn);

                    // Update Sale Delivery Schedule Detail
                    sql = $"UPDATE [SaleDeliveryScheduleDetail]";
                    sql += " " + $"SET DeliveryOrderNo='{deliveryOrderNo}',";
                    sql += " " + $"DestinationCode='{destinationCode}'";
                    sql += " " + $"WHERE DeliveryScheduleMasterID='{deliveryScheduleMasterID}'";
                    sql += " " + $"AND DeliveryScheduleDetailID='{deliveryScheduleDetailID}'";

                    cmd = new SqlCommand(sql, conn);

                    int count = cmd.ExecuteNonQuery(); // Returns number of rows inserted

                    if (count > 0)
                    {
                        isSucceeded = true;

                        MessageBox.Show("Ticket is amended successfully !", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
