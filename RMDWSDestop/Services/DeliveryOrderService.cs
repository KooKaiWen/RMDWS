using RMDWSDesktop.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace RMDWSDesktop.Services
{
    internal class DeliveryOrderService
    {
        public DataTable GetAvailableSchedules(string connStr, DateTime startDate, DateTime endDate)
        {
            const string sql = @"
                SELECT DSM.DeliveryScheduleMasterID,
                       DSM.DeliveryDate,
                       DSM.CustomerCode,
                       C.CustomerName
                FROM dbo.SaleDeliveryScheduleMaster AS DSM
                LEFT JOIN dbo.Customer AS C ON C.CustomerCode = DSM.CustomerCode
                WHERE DSM.DeliveryDate >= @StartDate
                  AND DSM.DeliveryDate < @EndDate
                  AND DSM.IsCancelled = 0
                ORDER BY DSM.DeliveryDate, DSM.DeliveryScheduleMasterID;";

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

        public bool CreateDeliveryOrder(string connStr, string deliveryOrderNo, string scheduleMasterID)
        {
            const string sql = @"
                INSERT INTO dbo.DeliveryOrderMaster (DeliveryOrderNo, DeliveryScheduleMasterID, CreatedOn)
                VALUES (@DeliveryOrderNo, @DeliveryScheduleMasterID, GETDATE());";

            using (var connection = new SqlConnection(connStr))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@DeliveryOrderNo", SqlDbType.NVarChar, 20).Value = deliveryOrderNo.Trim();
                command.Parameters.Add("@DeliveryScheduleMasterID", SqlDbType.NVarChar, 20).Value = scheduleMasterID;
                connection.Open();
                return command.ExecuteNonQuery() == 1;
            }
        }

        public string GetDeliveryOrderScheduleMasterID(string connStr, string deliveryOrderNo)
        {
            const string sql = @"
                SELECT DeliveryScheduleMasterID
                FROM dbo.DeliveryOrderMaster
                WHERE DeliveryOrderNo = @DeliveryOrderNo;";

            using (var connection = new SqlConnection(connStr))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@DeliveryOrderNo", SqlDbType.NVarChar, 20).Value = deliveryOrderNo;
                connection.Open();
                object value = command.ExecuteScalar();
                return value == null || value == DBNull.Value ? null : Convert.ToString(value);
            }
        }

        public DataTable GetAvailableScheduleItems(string connStr, string scheduleMasterID, string deliveryOrderNo)
        {
            const string sql = @"
                SELECT DSD.DeliveryScheduleMasterID,
                       DSD.DeliveryScheduleDetailID,
                       DSD.PurchaseOrderNo,
                       DSM.DeliveryDate,
                       DSM.CustomerCode,
                       C.CustomerName,
                       DSD.MaterialCode AS ItemCode,
                       SM.MaterialName AS [Description]
                FROM dbo.SaleDeliveryScheduleDetail AS DSD
                INNER JOIN dbo.SaleDeliveryScheduleMaster AS DSM
                    ON DSM.DeliveryScheduleMasterID = DSD.DeliveryScheduleMasterID
                LEFT JOIN dbo.Customer AS C ON C.CustomerCode = DSM.CustomerCode
                LEFT JOIN dbo.SaleMaterial AS SM ON SM.MaterialCode = DSD.MaterialCode
                WHERE DSD.DeliveryScheduleMasterID = @DeliveryScheduleMasterID
                  AND DSM.IsCancelled = 0
                  AND NOT EXISTS
                  (
                      SELECT 1
                      FROM dbo.DeliveryOrderDetail AS ExistingItem
                      WHERE ExistingItem.DeliveryOrderNo = @DeliveryOrderNo
                        AND ExistingItem.DeliveryScheduleMasterID = DSD.DeliveryScheduleMasterID
                        AND ExistingItem.DeliveryScheduleDetailID = DSD.DeliveryScheduleDetailID
                  )
                ORDER BY DSD.PurchaseOrderNo, DSD.DeliveryScheduleDetailID;";

            var table = new DataTable();
            using (var connection = new SqlConnection(connStr))
            using (var command = new SqlCommand(sql, connection))
            using (var adapter = new SqlDataAdapter(command))
            {
                command.Parameters.Add("@DeliveryScheduleMasterID", SqlDbType.NVarChar, 20).Value = scheduleMasterID;
                command.Parameters.Add("@DeliveryOrderNo", SqlDbType.NVarChar, 20).Value = deliveryOrderNo;
                adapter.Fill(table);
            }
            return table;
        }

        public bool AddDeliveryOrderItem(string connStr, string deliveryOrderNo, string masterID, string detailID, decimal quantity, string unit)
        {
            const string sql = @"
                INSERT INTO dbo.DeliveryOrderDetail
                    (DeliveryOrderNo, DeliveryScheduleMasterID, DeliveryScheduleDetailID, Quantity, Unit)
                VALUES
                    (@DeliveryOrderNo, @DeliveryScheduleMasterID, @DeliveryScheduleDetailID, @Quantity, @Unit);";

            using (var connection = new SqlConnection(connStr))
            using (var command = new SqlCommand(sql, connection))
            {
                AddItemParameters(command, deliveryOrderNo, masterID, detailID, quantity, unit);
                connection.Open();
                return command.ExecuteNonQuery() == 1;
            }
        }

        public bool UpdateDeliveryOrderItem(string connStr, string deliveryOrderNo, string masterID, string detailID, decimal quantity, string unit)
        {
            const string sql = @"
                UPDATE dbo.DeliveryOrderDetail
                SET Quantity = @Quantity,
                    Unit = @Unit
                WHERE DeliveryOrderNo = @DeliveryOrderNo
                  AND DeliveryScheduleMasterID = @DeliveryScheduleMasterID
                  AND DeliveryScheduleDetailID = @DeliveryScheduleDetailID;";

            using (var connection = new SqlConnection(connStr))
            using (var command = new SqlCommand(sql, connection))
            {
                AddItemParameters(command, deliveryOrderNo, masterID, detailID, quantity, unit);
                connection.Open();
                return command.ExecuteNonQuery() == 1;
            }
        }

        public bool DeleteDeliveryOrderItem(string connStr, string deliveryOrderNo, string masterID, string detailID)
        {
            const string sql = @"
                DELETE FROM dbo.DeliveryOrderDetail
                WHERE DeliveryOrderNo = @DeliveryOrderNo
                  AND DeliveryScheduleMasterID = @DeliveryScheduleMasterID
                  AND DeliveryScheduleDetailID = @DeliveryScheduleDetailID;";

            using (var connection = new SqlConnection(connStr))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@DeliveryOrderNo", SqlDbType.NVarChar, 20).Value = deliveryOrderNo;
                command.Parameters.Add("@DeliveryScheduleMasterID", SqlDbType.NVarChar, 20).Value = masterID;
                command.Parameters.Add("@DeliveryScheduleDetailID", SqlDbType.NVarChar, 20).Value = detailID;
                connection.Open();
                return command.ExecuteNonQuery() == 1;
            }
        }

        private static void AddItemParameters(SqlCommand command, string deliveryOrderNo, string masterID, string detailID, decimal quantity, string unit)
        {
            command.Parameters.Add("@DeliveryOrderNo", SqlDbType.NVarChar, 20).Value = deliveryOrderNo;
            command.Parameters.Add("@DeliveryScheduleMasterID", SqlDbType.NVarChar, 20).Value = masterID;
            command.Parameters.Add("@DeliveryScheduleDetailID", SqlDbType.NVarChar, 20).Value = detailID;
            SqlParameter quantityParameter = command.Parameters.Add("@Quantity", SqlDbType.Decimal);
            quantityParameter.Precision = 18;
            quantityParameter.Scale = 3;
            quantityParameter.Value = quantity;
            command.Parameters.Add("@Unit", SqlDbType.NVarChar, 20).Value = unit;
        }

        public DataTable GetDeliveryOrders(string connStr, DateTime startDate, DateTime endDate)
        {
            const string sql = @"
                SELECT DOM.DeliveryOrderNo AS DONo,
                       DSM.DeliveryDate,
                       DSM.CustomerCode,
                       C.CustomerName,
                       IIF(DSM.IsCancelled = 0, IIF(DSM.StatusCode = 'O', 'OPEN', 'COMPLETED'), 'CANCELLED') AS Status,
                       COUNT(DOItem.DeliveryOrderNo) AS ItemCount,
                       DSM.VehicleNo AS LorryNo,
                       CTD.DriverName,
                       DSM.DriverNRIC AS ICNo
                FROM dbo.DeliveryOrderMaster AS DOM
                INNER JOIN dbo.SaleDeliveryScheduleMaster AS DSM
                    ON DSM.DeliveryScheduleMasterID = DOM.DeliveryScheduleMasterID
                LEFT JOIN dbo.Customer AS C ON C.CustomerCode = DSM.CustomerCode
                LEFT JOIN dbo.CustomerTransporterDriver AS CTD
                    ON CTD.CustomerCode = DSM.CustomerCode
                   AND CTD.TransporterCode = DSM.TransporterCode
                   AND CTD.DriverNRIC = DSM.DriverNRIC
                LEFT JOIN dbo.DeliveryOrderDetail AS DOItem
                    ON DOItem.DeliveryOrderNo = DOM.DeliveryOrderNo
                WHERE DSM.DeliveryDate >= @StartDate
                  AND DSM.DeliveryDate < @EndDate
                GROUP BY DOM.DeliveryOrderNo, DSM.DeliveryDate, DSM.CustomerCode,
                         C.CustomerName, DSM.StatusCode, DSM.IsCancelled,
                         DSM.VehicleNo, CTD.DriverName, DSM.DriverNRIC
                ORDER BY DOM.DeliveryOrderNo;";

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

        public DeliveryOrderReportModel GetDeliveryOrderHeader(string connStr, string deliveryOrderNo)
        {
            const string sql = @"
                SELECT DOM.DeliveryOrderNo AS DONo,
                       DSM.DeliveryDate,
                       DSM.CustomerCode,
                       C.CustomerName,
                       DSM.VehicleNo AS LorryNo,
                       CTD.DriverName,
                       DSM.DriverNRIC AS ICNo
                FROM dbo.DeliveryOrderMaster AS DOM
                INNER JOIN dbo.SaleDeliveryScheduleMaster AS DSM
                    ON DSM.DeliveryScheduleMasterID = DOM.DeliveryScheduleMasterID
                LEFT JOIN dbo.Customer AS C ON C.CustomerCode = DSM.CustomerCode
                LEFT JOIN dbo.CustomerTransporterDriver AS CTD
                    ON CTD.CustomerCode = DSM.CustomerCode
                   AND CTD.TransporterCode = DSM.TransporterCode
                   AND CTD.DriverNRIC = DSM.DriverNRIC
                WHERE DOM.DeliveryOrderNo = @DeliveryOrderNo;";

            using (var connection = new SqlConnection(connStr))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@DeliveryOrderNo", SqlDbType.NVarChar, 20).Value = deliveryOrderNo;
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    return new DeliveryOrderReportModel
                    {
                        DONo = Convert.ToString(reader["DONo"]),
                        DeliveryDate = Convert.ToDateTime(reader["DeliveryDate"]),
                        CustomerCode = Convert.ToString(reader["CustomerCode"]),
                        CustomerName = Convert.ToString(reader["CustomerName"]),
                        LorryNo = Convert.ToString(reader["LorryNo"]),
                        DriverName = Convert.ToString(reader["DriverName"]),
                        ICNo = Convert.ToString(reader["ICNo"])
                    };
                }
            }
        }

        public List<DeliveryOrderReportModel> GetDeliveryOrderReportRows(string connStr, string deliveryOrderNo)
        {
            const string sql = @"
                SELECT DOM.DeliveryOrderNo AS DONo,
                       ROW_NUMBER() OVER (ORDER BY DSD.PurchaseOrderNo, DSD.DeliveryScheduleDetailID) AS [LineNo],
                       DSD.DeliveryScheduleMasterID,
                       DSD.DeliveryScheduleDetailID,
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
                FROM dbo.DeliveryOrderMaster AS DOM
                INNER JOIN dbo.DeliveryOrderDetail AS DOItem ON DOItem.DeliveryOrderNo = DOM.DeliveryOrderNo
                INNER JOIN dbo.SaleDeliveryScheduleDetail AS DSD
                    ON DSD.DeliveryScheduleMasterID = DOItem.DeliveryScheduleMasterID
                   AND DSD.DeliveryScheduleDetailID = DOItem.DeliveryScheduleDetailID
                INNER JOIN dbo.SaleDeliveryScheduleMaster AS DSM
                    ON DSM.DeliveryScheduleMasterID = DOM.DeliveryScheduleMasterID
                LEFT JOIN dbo.Customer AS C ON C.CustomerCode = DSM.CustomerCode
                LEFT JOIN dbo.CustomerTransporterDriver AS CTD
                    ON CTD.CustomerCode = DSM.CustomerCode
                   AND CTD.TransporterCode = DSM.TransporterCode
                   AND CTD.DriverNRIC = DSM.DriverNRIC
                LEFT JOIN dbo.SaleMaterial AS SM ON SM.MaterialCode = DSD.MaterialCode
                WHERE DOM.DeliveryOrderNo = @DeliveryOrderNo
                ORDER BY DSD.PurchaseOrderNo, DSD.DeliveryScheduleDetailID;";

            var rows = new List<DeliveryOrderReportModel>();
            using (var connection = new SqlConnection(connStr))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@DeliveryOrderNo", SqlDbType.NVarChar, 20).Value = deliveryOrderNo;
                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        rows.Add(new DeliveryOrderReportModel
                        {
                            DeliveryScheduleMasterID = Convert.ToString(reader["DeliveryScheduleMasterID"]),
                            DeliveryScheduleDetailID = Convert.ToString(reader["DeliveryScheduleDetailID"]),
                            DONo = Convert.ToString(reader["DONo"]),
                            LineNo = Convert.ToInt32(reader["LineNo"]),
                            DeliveryDate = Convert.ToDateTime(reader["DeliveryDate"]),
                            CustomerCode = Convert.ToString(reader["CustomerCode"]),
                            CustomerName = Convert.ToString(reader["CustomerName"]),
                            ItemCode = Convert.ToString(reader["ItemCode"]),
                            Description = Convert.ToString(reader["Description"]),
                            Quantity = reader["Quantity"] == DBNull.Value ? 0m : Convert.ToDecimal(reader["Quantity"]),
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
