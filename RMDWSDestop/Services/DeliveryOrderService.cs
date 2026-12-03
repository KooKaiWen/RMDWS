using RMDWSDesktop.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace RMDWSDesktop.Services
{
    internal class DeliveryOrderService
    {
        public DataTable GetDeliveryOrders(string connStr, DateTime startDate, DateTime endDate)
        {
            const string sql = @"
                SELECT DSD.DeliveryOrderNo AS DONo,
                       MIN(DSM.DeliveryDate) AS DeliveryDate,
                       MAX(DSM.CustomerCode) AS CustomerCode,
                       MAX(C.CustomerName) AS CustomerName,
                       COUNT(*) AS ItemCount,
                       MAX(DSM.VehicleNo) AS LorryNo,
                       MAX(CTD.DriverName) AS DriverName,
                       MAX(DSM.DriverNRIC) AS ICNo
                FROM dbo.DeliveryOrder AS DOItem
                INNER JOIN dbo.SaleDeliveryScheduleDetail AS DSD
                    ON DSD.DeliveryScheduleMasterID = DOItem.DeliveryScheduleMasterID
                   AND DSD.DeliveryScheduleDetailID = DOItem.DeliveryScheduleDetailID
                INNER JOIN dbo.SaleDeliveryScheduleMaster AS DSM
                    ON DSM.DeliveryScheduleMasterID = DSD.DeliveryScheduleMasterID
                LEFT JOIN dbo.Customer AS C
                    ON C.CustomerCode = DSM.CustomerCode
                LEFT JOIN dbo.CustomerTransporterDriver AS CTD
                    ON CTD.CustomerCode = DSM.CustomerCode
                   AND CTD.TransporterCode = DSM.TransporterCode
                   AND CTD.DriverNRIC = DSM.DriverNRIC
                WHERE DSM.DeliveryDate >= @StartDate
                  AND DSM.DeliveryDate < @EndDate
                  AND DSM.IsCancelled = 0
                GROUP BY DSD.DeliveryOrderNo
                ORDER BY DSD.DeliveryOrderNo;";

            var table = new DataTable();

            using (var connection = new SqlConnection(connStr))
            using (var command = new SqlCommand(sql, connection))
            using (var adapter = new SqlDataAdapter(command))
            {
                command.Parameters.Add("@StartDate", SqlDbType.Date).Value = startDate;
                command.Parameters.Add("@EndDate", SqlDbType.Date).Value = endDate;
                adapter.Fill(table);
            }

            return table;
        }

        public List<DeliveryOrderReportModel> GetDeliveryOrderReportRows(string connStr, string deliveryOrderNo)
        {
            const string sql = @"
                SELECT DSD.DeliveryOrderNo AS DONo,
                       ROW_NUMBER() OVER (ORDER BY DSD.DeliveryScheduleMasterID, DSD.DeliveryScheduleDetailID) AS LineNo,
                       DSM.DeliveryDate,
                       DSM.CustomerCode,
                       C.CustomerName,
                       DSD.MaterialCode AS ItemCode,
                       SM.MaterialName AS [Description],
                       DOItem.Quantity,
                       DOItem.Unit,
                       DSM.VehicleNo AS LorryNo,
                       CTD.DriverName,
                       DSM.DriverNRIC AS ICNo
                FROM dbo.DeliveryOrder AS DOItem
                INNER JOIN dbo.SaleDeliveryScheduleDetail AS DSD
                    ON DSD.DeliveryScheduleMasterID = DOItem.DeliveryScheduleMasterID
                   AND DSD.DeliveryScheduleDetailID = DOItem.DeliveryScheduleDetailID
                INNER JOIN dbo.SaleDeliveryScheduleMaster AS DSM
                    ON DSM.DeliveryScheduleMasterID = DSD.DeliveryScheduleMasterID
                LEFT JOIN dbo.Customer AS C
                    ON C.CustomerCode = DSM.CustomerCode
                LEFT JOIN dbo.CustomerTransporterDriver AS CTD
                    ON CTD.CustomerCode = DSM.CustomerCode
                   AND CTD.TransporterCode = DSM.TransporterCode
                   AND CTD.DriverNRIC = DSM.DriverNRIC
                LEFT JOIN dbo.SaleMaterial AS SM
                    ON SM.MaterialCode = DSD.MaterialCode
                WHERE DSD.DeliveryOrderNo = @DeliveryOrderNo
                  AND DSM.IsCancelled = 0
                ORDER BY DSD.DeliveryScheduleMasterID, DSD.DeliveryScheduleDetailID;";

            var rows = new List<DeliveryOrderReportModel>();

            using (var connection = new SqlConnection(connStr))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@DeliveryOrderNo", SqlDbType.NVarChar, 50).Value = deliveryOrderNo;
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        rows.Add(new DeliveryOrderReportModel
                        {
                            DONo = Convert.ToString(reader["DONo"]),
                            LineNo = Convert.ToInt32(reader["LineNo"]),
                            DeliveryDate = Convert.ToDateTime(reader["DeliveryDate"]),
                            CustomerCode = Convert.ToString(reader["CustomerCode"]),
                            CustomerName = Convert.ToString(reader["CustomerName"]),
                            ItemCode = Convert.ToString(reader["ItemCode"]),
                            Description = Convert.ToString(reader["Description"]),
                            Quantity = reader["Quantity"] == DBNull.Value ? (decimal?)null : Convert.ToDecimal(reader["Quantity"]),
                            Unit = Convert.ToString(reader["Unit"]),
                            LorryNo = Convert.ToString(reader["LorryNo"]),
                            DriverName = Convert.ToString(reader["DriverName"]),
                            ICNo = Convert.ToString(reader["ICNo"])
                        });
                    }
                }
            }

            return rows;
        }
    }
}
