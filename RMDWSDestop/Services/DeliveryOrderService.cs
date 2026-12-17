using RMDWSDesktop.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text.RegularExpressions;

namespace RMDWSDesktop.Services
{
    internal class DeliveryOrderService
    {
        public DataTable GetWeightTicketsForIssue(string connStr, DateTime dateFrom, DateTime dateTo)
        {
            const string sql = @"
                SELECT WT.TicketNo,
                       WT.TicketDate,
                       DSM.DeliveryScheduleMasterID,
                       DSD.DeliveryScheduleDetailID,
                       DSM.DeliveryDate,
                       DSM.CustomerCode,
                       C.CustomerName,
                       DSM.TransporterCode,
                       CT.TransporterName,
                       DSM.VehicleNo,
                       CTD.DriverName,
                       DSM.DriverNRIC AS ICNo,
                       DSD.PurchaseOrderNo,
                       DSD.MaterialCode AS ItemCode,
                       SM.MaterialName AS [Description],
                       WT.NetWeight,
                       CASE WHEN WT.IsCancelled = 1 THEN 'CANCELLED'
                            WHEN WT.IsInWeighed = 1 AND WT.IsOutWeighed = 1 THEN 'COMPLETED'
                            ELSE 'OPEN' END AS Status,
                       ActiveDO.DeliveryOrderNo AS ActiveDeliveryOrderNo,
                       CAST(CASE WHEN WT.IsCancelled = 0 AND DSM.IsCancelled = 0
                                      AND WT.IsInWeighed = 1 AND WT.IsOutWeighed = 1
                                      AND WT.NetWeight > 0 AND ActiveDO.DeliveryOrderNo IS NULL
                                 THEN 1 ELSE 0 END AS BIT) AS CanIssue
                FROM dbo.SaleWeightTicket AS WT
                INNER JOIN dbo.SaleDeliveryScheduleDetail AS DSD
                    ON DSD.DeliveryScheduleMasterID = WT.DeliveryScheduleMasterID
                   AND DSD.DeliveryScheduleDetailID = WT.DeliveryScheduleDetailID
                INNER JOIN dbo.SaleDeliveryScheduleMaster AS DSM
                    ON DSM.DeliveryScheduleMasterID = DSD.DeliveryScheduleMasterID
                LEFT JOIN dbo.Customer AS C ON C.CustomerCode = DSM.CustomerCode
                LEFT JOIN dbo.CustomerTransporter AS CT
                    ON CT.CustomerCode = DSM.CustomerCode
                   AND CT.TransporterCode = DSM.TransporterCode
                LEFT JOIN dbo.CustomerTransporterDriver AS CTD
                    ON CTD.CustomerCode = DSM.CustomerCode
                   AND CTD.TransporterCode = DSM.TransporterCode
                   AND CTD.DriverNRIC = DSM.DriverNRIC
                LEFT JOIN dbo.SaleMaterial AS SM ON SM.MaterialCode = DSD.MaterialCode
                OUTER APPLY
                (
                    SELECT TOP (1) DOM.DeliveryOrderNo
                    FROM dbo.DeliveryOrderWeightTicket AS DOWT
                    INNER JOIN dbo.DeliveryOrderMaster AS DOM
                        ON DOM.DeliveryOrderNo = DOWT.DeliveryOrderNo
                       AND DOM.VersionNo = DOWT.VersionNo
                    WHERE DOWT.TicketNo = WT.TicketNo
                      AND DOM.IsCancelled = 0
                    ORDER BY DOM.CreatedOn DESC, DOM.DeliveryOrderNo DESC
                ) AS ActiveDO
                WHERE WT.TicketDate >= @DateFrom
                  AND WT.TicketDate < DATEADD(DAY, 1, @DateTo)
                ORDER BY WT.TicketNo;";

            var table = new DataTable();
            using (var connection = new SqlConnection(connStr))
            using (var command = new SqlCommand(sql, connection))
            using (var adapter = new SqlDataAdapter(command))
            {
                command.Parameters.Add("@DateFrom", SqlDbType.Date).Value = dateFrom.Date;
                command.Parameters.Add("@DateTo", SqlDbType.Date).Value = dateTo.Date;
                adapter.Fill(table);
            }
            return table;
        }

        public string GetNextDeliveryOrderNo(string connStr, string fallbackLastUsedNo)
        {
            const string sql = @"
                SELECT TOP (1) DeliveryOrderNo
                FROM dbo.DeliveryOrderMaster
                ORDER BY LEN(DeliveryOrderNo) DESC, DeliveryOrderNo DESC;";

            object value;
            using (var connection = new SqlConnection(connStr))
            using (var command = new SqlCommand(sql, connection))
            {
                connection.Open();
                value = command.ExecuteScalar();
            }

            string lastUsedNo = value == null || value == DBNull.Value
                ? fallbackLastUsedNo
                : Convert.ToString(value);

            if (string.IsNullOrWhiteSpace(lastUsedNo))
            {
                throw new InvalidOperationException(
                    "No Delivery Order number exists yet. Set DeliveryOrderLastUsedNo in App.config after confirming the starting number with the client.");
            }

            return GetNextDeliveryOrderNo(lastUsedNo);
        }

        public List<DeliveryOrderIssueGroup> IssueDeliveryOrders(
            string connStr, string fallbackLastUsedNo, string createdBy,
            IList<DeliveryOrderIssueGroup> issueGroups, string reuseDeliveryOrderNo = null, int? reusedFromVersionNo = null)
        {
            string creator = (createdBy ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(creator))
            {
                throw new InvalidOperationException("The signed-in user name is unavailable. Sign in again before issuing a Delivery Order.");
            }
            if (creator.Length > 50)
            {
                throw new InvalidOperationException("The signed-in user name exceeds the 50-character CreatedBy limit.");
            }

            if (issueGroups == null || issueGroups.Count == 0)
            {
                throw new ArgumentException("Select at least one customer group of available Weight Tickets.", "issueGroups");
            }

            const string lastNumberSql = @"
                SELECT TOP (1) DeliveryOrderNo
                FROM dbo.DeliveryOrderMaster WITH (TABLOCKX, HOLDLOCK)
                ORDER BY LEN(DeliveryOrderNo) DESC, DeliveryOrderNo DESC;";
            const string insertHeaderSql = @"
                INSERT INTO dbo.DeliveryOrderMaster
                    (DeliveryOrderNo, VersionNo, ReusedFromVersionNo, DeliveryScheduleMasterID, CreatedOn, CreatedBy)
                SELECT @DeliveryOrderNo, @VersionNo, @ReusedFromVersionNo, @PrimaryScheduleMasterID, GETDATE(), @CreatedBy
                WHERE EXISTS
                (
                    SELECT 1
                    FROM dbo.SaleDeliveryScheduleMaster AS DSM
                    WHERE DSM.DeliveryScheduleMasterID = @PrimaryScheduleMasterID
                      AND DSM.CustomerCode = @CustomerCode
                      AND ISNULL(DSM.VehicleNo, N'') = @VehicleNo
                      AND DSM.IsCancelled = 0
                );";
            const string insertScheduleSql = @"
                INSERT INTO dbo.DeliveryOrderSchedule (DeliveryOrderNo, VersionNo, DeliveryScheduleMasterID)
                SELECT @DeliveryOrderNo, @VersionNo, DSM.DeliveryScheduleMasterID
                FROM dbo.SaleDeliveryScheduleMaster AS DSM
                WHERE DSM.DeliveryScheduleMasterID = @DeliveryScheduleMasterID
                  AND DSM.CustomerCode = @CustomerCode
                  AND ISNULL(DSM.VehicleNo, N'') = @VehicleNo
                  AND DSM.IsCancelled = 0;";
            const string insertWeightTicketSql = @"
                INSERT INTO dbo.DeliveryOrderWeightTicket (DeliveryOrderNo, VersionNo, TicketNo)
                SELECT @DeliveryOrderNo, @VersionNo, WT.TicketNo
                FROM dbo.SaleWeightTicket AS WT
                INNER JOIN dbo.SaleDeliveryScheduleMaster AS DSM
                    ON DSM.DeliveryScheduleMasterID = WT.DeliveryScheduleMasterID
                WHERE WT.TicketNo = @TicketNo
                  AND DSM.CustomerCode = @CustomerCode
                  AND ISNULL(DSM.VehicleNo, N'') = @VehicleNo
                  AND DSM.IsCancelled = 0
                  AND WT.IsCancelled = 0
                  AND WT.IsInWeighed = 1
                  AND WT.IsOutWeighed = 1
                  AND WT.NetWeight > 0
                  AND NOT EXISTS
                  (
                      SELECT 1
                      FROM dbo.DeliveryOrderWeightTicket AS Existing
                      INNER JOIN dbo.DeliveryOrderMaster AS ExistingDO
                          ON ExistingDO.DeliveryOrderNo = Existing.DeliveryOrderNo
                         AND ExistingDO.VersionNo = Existing.VersionNo
                      WHERE Existing.TicketNo = WT.TicketNo
                        AND ExistingDO.IsCancelled = 0
                  );";
            const string insertItemsSql = @"
                INSERT INTO dbo.DeliveryOrderDetail
                    (DeliveryOrderNo, VersionNo, DeliveryScheduleMasterID, DeliveryScheduleDetailID, Quantity, Unit)
                SELECT @DeliveryOrderNo, @VersionNo,
                       WT.DeliveryScheduleMasterID,
                       WT.DeliveryScheduleDetailID,
                       SUM(CONVERT(DECIMAL(18, 3), WT.NetWeight)),
                       N'KG'
                FROM dbo.DeliveryOrderWeightTicket AS DOWT
                INNER JOIN dbo.SaleWeightTicket AS WT ON WT.TicketNo = DOWT.TicketNo
                WHERE DOWT.DeliveryOrderNo = @DeliveryOrderNo
                  AND DOWT.VersionNo = @VersionNo
                GROUP BY WT.DeliveryScheduleMasterID, WT.DeliveryScheduleDetailID;";

            if (!string.IsNullOrWhiteSpace(reuseDeliveryOrderNo)
                && (issueGroups.Count != 1 || !reusedFromVersionNo.HasValue))
            {
                throw new InvalidOperationException("Reusing a DO number requires one customer/vehicle group and the selected cancelled version.");
            }

            var issuedOrders = new List<DeliveryOrderIssueGroup>();
            using (var connection = new SqlConnection(connStr))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    try
                    {
                        object value;
                        using (var command = new SqlCommand(lastNumberSql, connection, transaction))
                        {
                            value = command.ExecuteScalar();
                        }

                        string lastUsedNo = value == null || value == DBNull.Value
                            ? fallbackLastUsedNo
                            : Convert.ToString(value);
                        if (string.IsNullOrWhiteSpace(lastUsedNo) && string.IsNullOrWhiteSpace(reuseDeliveryOrderNo))
                        {
                            throw new InvalidOperationException(
                                "No Delivery Order number exists yet. Set DeliveryOrderLastUsedNo in App.config after confirming the starting number with the client.");
                        }

                        foreach (DeliveryOrderIssueGroup group in issueGroups)
                        {
                            if (group == null || group.TicketNos == null || group.TicketNos.Count == 0
                                || string.IsNullOrWhiteSpace(group.CustomerCode) || string.IsNullOrWhiteSpace(group.VehicleNo))
                            {
                                throw new InvalidOperationException("An Issue group is missing its customer, vehicle, or selected Weight Tickets.");
                            }

                            string nextNo;
                            int nextVersion;
                            if (string.IsNullOrWhiteSpace(reuseDeliveryOrderNo))
                            {
                                nextNo = GetNextDeliveryOrderNo(lastUsedNo);
                                nextVersion = 1;
                                group.ReusedFromVersionNo = null;
                            }
                            else
                            {
                                nextNo = reuseDeliveryOrderNo.Trim();
                                using (var command = new SqlCommand(@"
                                    SELECT CASE
                                        WHEN EXISTS
                                        (
                                            SELECT 1 FROM dbo.DeliveryOrderMaster WITH (UPDLOCK, HOLDLOCK)
                                            WHERE DeliveryOrderNo = @DeliveryOrderNo
                                              AND VersionNo = @ReusedFromVersionNo
                                              AND IsCancelled = 1
                                        )
                                        AND NOT EXISTS
                                        (
                                            SELECT 1 FROM dbo.DeliveryOrderMaster WITH (UPDLOCK, HOLDLOCK)
                                            WHERE DeliveryOrderNo = @DeliveryOrderNo AND IsCancelled = 0
                                        )
                                        THEN (SELECT ISNULL(MAX(VersionNo), 0) + 1
                                              FROM dbo.DeliveryOrderMaster WITH (UPDLOCK, HOLDLOCK)
                                              WHERE DeliveryOrderNo = @DeliveryOrderNo)
                                        ELSE NULL
                                    END;", connection, transaction))
                                {
                                    command.Parameters.Add("@DeliveryOrderNo", SqlDbType.NVarChar, 20).Value = nextNo;
                                    command.Parameters.Add("@ReusedFromVersionNo", SqlDbType.SmallInt).Value = reusedFromVersionNo.Value;
                                    object versionValue = command.ExecuteScalar();
                                    if (versionValue == null || versionValue == DBNull.Value)
                                        throw new InvalidOperationException("The selected cancelled DO is no longer available to reuse.");
                                    nextVersion = Convert.ToInt32(versionValue);
                                    if (nextVersion > short.MaxValue)
                                        throw new InvalidOperationException("The selected DO has reached the maximum supported version number.");
                                }
                                group.ReusedFromVersionNo = reusedFromVersionNo;
                            }

                            string primaryScheduleID;
                            using (var command = new SqlCommand(@"
                                SELECT TOP (1) WT.DeliveryScheduleMasterID
                                FROM dbo.SaleWeightTicket AS WT
                                INNER JOIN dbo.SaleDeliveryScheduleMaster AS DSM
                                    ON DSM.DeliveryScheduleMasterID = WT.DeliveryScheduleMasterID
                                WHERE WT.TicketNo = @TicketNo
                                  AND DSM.CustomerCode = @CustomerCode
                                  AND DSM.IsCancelled = 0
                                  AND ISNULL(DSM.VehicleNo, N'') = @VehicleNo
                                  AND WT.IsCancelled = 0
                                  AND WT.IsInWeighed = 1
                                  AND WT.IsOutWeighed = 1
                                  AND WT.NetWeight > 0;", connection, transaction))
                            {
                                command.Parameters.Add("@TicketNo", SqlDbType.NVarChar, 20).Value = group.TicketNos[0];
                                command.Parameters.Add("@CustomerCode", SqlDbType.NVarChar, 20).Value = group.CustomerCode;
                                command.Parameters.Add("@VehicleNo", SqlDbType.NVarChar, 20).Value = group.VehicleNo;
                                object scheduleValue = command.ExecuteScalar();
                                if (scheduleValue == null || scheduleValue == DBNull.Value)
                                {
                                    throw new InvalidOperationException("A selected Weight Ticket is no longer available. Refresh the Issue list and try again.");
                                }
                                primaryScheduleID = Convert.ToString(scheduleValue);
                            }
                            using (var command = new SqlCommand(insertHeaderSql, connection, transaction))
                            {
                                command.Parameters.Add("@DeliveryOrderNo", SqlDbType.NVarChar, 20).Value = nextNo;
                                command.Parameters.Add("@VersionNo", SqlDbType.SmallInt).Value = nextVersion;
                                command.Parameters.Add("@ReusedFromVersionNo", SqlDbType.SmallInt).Value = group.ReusedFromVersionNo.HasValue
                                    ? (object)group.ReusedFromVersionNo.Value
                                    : DBNull.Value;
                                command.Parameters.Add("@PrimaryScheduleMasterID", SqlDbType.NVarChar, 20).Value = primaryScheduleID;
                                command.Parameters.Add("@CustomerCode", SqlDbType.NVarChar, 20).Value = group.CustomerCode;
                                command.Parameters.Add("@VehicleNo", SqlDbType.NVarChar, 20).Value = group.VehicleNo;
                                command.Parameters.Add("@CreatedBy", SqlDbType.NVarChar, 50).Value = creator;
                                if (command.ExecuteNonQuery() != 1)
                                {
                                    throw new InvalidOperationException("The selected Weight Ticket's schedule is no longer available. Refresh the Issue list and try again.");
                                }
                            }

                            var scheduleMasterIDs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                            foreach (string ticketNo in group.TicketNos)
                            {
                                using (var command = new SqlCommand(@"
                                    SELECT WT.DeliveryScheduleMasterID
                                    FROM dbo.SaleWeightTicket AS WT
                                    INNER JOIN dbo.SaleDeliveryScheduleMaster AS DSM
                                        ON DSM.DeliveryScheduleMasterID = WT.DeliveryScheduleMasterID
                                    WHERE WT.TicketNo = @TicketNo
                                      AND DSM.CustomerCode = @CustomerCode
                                      AND DSM.IsCancelled = 0
                                      AND ISNULL(DSM.VehicleNo, N'') = @VehicleNo
                                      AND WT.IsCancelled = 0
                                      AND WT.IsInWeighed = 1
                                      AND WT.IsOutWeighed = 1
                                      AND WT.NetWeight > 0;", connection, transaction))
                                {
                                    command.Parameters.Add("@TicketNo", SqlDbType.NVarChar, 20).Value = ticketNo;
                                    command.Parameters.Add("@CustomerCode", SqlDbType.NVarChar, 20).Value = group.CustomerCode;
                                    command.Parameters.Add("@VehicleNo", SqlDbType.NVarChar, 20).Value = group.VehicleNo;
                                    object scheduleValue = command.ExecuteScalar();
                                    if (scheduleValue == null || scheduleValue == DBNull.Value)
                                    {
                                        throw new InvalidOperationException("Weight Ticket " + ticketNo + " is no longer eligible for issue. Refresh the Issue list and try again.");
                                    }
                                    scheduleMasterIDs.Add(Convert.ToString(scheduleValue));
                                }

                                using (var command = new SqlCommand(insertWeightTicketSql, connection, transaction))
                                {
                                    command.Parameters.Add("@DeliveryOrderNo", SqlDbType.NVarChar, 20).Value = nextNo;
                                    command.Parameters.Add("@VersionNo", SqlDbType.SmallInt).Value = nextVersion;
                                    command.Parameters.Add("@TicketNo", SqlDbType.NVarChar, 20).Value = ticketNo;
                                    command.Parameters.Add("@CustomerCode", SqlDbType.NVarChar, 20).Value = group.CustomerCode;
                                    command.Parameters.Add("@VehicleNo", SqlDbType.NVarChar, 20).Value = group.VehicleNo;
                                    if (command.ExecuteNonQuery() != 1)
                                    {
                                        throw new InvalidOperationException("Weight Ticket " + ticketNo + " has already been issued on an active DO or is no longer eligible. Refresh the Issue list and try again.");
                                    }
                                }
                            }

                            foreach (string scheduleMasterID in scheduleMasterIDs)
                            {
                                using (var command = new SqlCommand(insertScheduleSql, connection, transaction))
                                {
                                    command.Parameters.Add("@DeliveryOrderNo", SqlDbType.NVarChar, 20).Value = nextNo;
                                    command.Parameters.Add("@VersionNo", SqlDbType.SmallInt).Value = nextVersion;
                                    command.Parameters.Add("@DeliveryScheduleMasterID", SqlDbType.NVarChar, 20).Value = scheduleMasterID;
                                    command.Parameters.Add("@CustomerCode", SqlDbType.NVarChar, 20).Value = group.CustomerCode;
                                    command.Parameters.Add("@VehicleNo", SqlDbType.NVarChar, 20).Value = group.VehicleNo;
                                    if (command.ExecuteNonQuery() != 1)
                                    {
                                        throw new InvalidOperationException("Schedule " + scheduleMasterID + " is no longer available. Refresh the Issue list and try again.");
                                    }
                                }
                            }

                            using (var command = new SqlCommand(insertItemsSql, connection, transaction))
                            {
                                command.Parameters.Add("@DeliveryOrderNo", SqlDbType.NVarChar, 20).Value = nextNo;
                                command.Parameters.Add("@VersionNo", SqlDbType.SmallInt).Value = nextVersion;
                                if (command.ExecuteNonQuery() == 0)
                                {
                                    throw new InvalidOperationException("No item details were created from the selected Weight Tickets.");
                                }
                            }

                            group.DeliveryOrderNo = nextNo;
                            group.VersionNo = nextVersion;
                            issuedOrders.Add(group);
                            if (string.IsNullOrWhiteSpace(reuseDeliveryOrderNo))
                                lastUsedNo = nextNo;
                        }

                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }

            return issuedOrders;
        }
        private static string GetNextDeliveryOrderNo(string lastUsedNo)
        {
            string value = (lastUsedNo ?? string.Empty).Trim();
            Match match = Regex.Match(value, @"^(.*?)(\d+)$");
            long sequence;
            if (!match.Success || !long.TryParse(match.Groups[2].Value, NumberStyles.None,
                CultureInfo.InvariantCulture, out sequence))
            {
                throw new InvalidOperationException(
                    "The last used Delivery Order No. must end with a numeric sequence, for example DO001.");
            }

            if (sequence == long.MaxValue)
            {
                throw new InvalidOperationException("The Delivery Order number sequence has reached its maximum value.");
            }

            string nextNo = match.Groups[1].Value
                + (sequence + 1).ToString(new string('0', match.Groups[2].Value.Length), CultureInfo.InvariantCulture);
            if (nextNo.Length > 20)
            {
                throw new InvalidOperationException("The next Delivery Order No. exceeds the 20-character database limit.");
            }

            return nextNo;
        }
        public DataTable GetAvailableScheduleItems(string connStr, string deliveryOrderNo, int versionNo)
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
                INNER JOIN dbo.DeliveryOrderSchedule AS DOS
                    ON DOS.DeliveryOrderNo = @DeliveryOrderNo
                   AND DOS.VersionNo = @VersionNo
                   AND DOS.DeliveryScheduleMasterID = DSD.DeliveryScheduleMasterID
                LEFT JOIN dbo.Customer AS C ON C.CustomerCode = DSM.CustomerCode
                LEFT JOIN dbo.SaleMaterial AS SM ON SM.MaterialCode = DSD.MaterialCode
                WHERE DSM.IsCancelled = 0
                  AND NOT EXISTS
                  (
                      SELECT 1
                      FROM dbo.DeliveryOrderDetail AS ExistingItem
                      WHERE ExistingItem.DeliveryOrderNo = @DeliveryOrderNo
                        AND ExistingItem.VersionNo = @VersionNo
                        AND ExistingItem.DeliveryScheduleMasterID = DSD.DeliveryScheduleMasterID
                        AND ExistingItem.DeliveryScheduleDetailID = DSD.DeliveryScheduleDetailID
                  )
                ORDER BY DSM.DeliveryDate, DSD.PurchaseOrderNo,
                         DSD.DeliveryScheduleMasterID, DSD.DeliveryScheduleDetailID;";

            var table = new DataTable();
            using (var connection = new SqlConnection(connStr))
            using (var command = new SqlCommand(sql, connection))
            using (var adapter = new SqlDataAdapter(command))
            {
                command.Parameters.Add("@DeliveryOrderNo", SqlDbType.NVarChar, 20).Value = deliveryOrderNo;
                command.Parameters.Add("@VersionNo", SqlDbType.SmallInt).Value = versionNo;
                adapter.Fill(table);
            }
            return table;
        }

        public bool AddDeliveryOrderItem(string connStr, string deliveryOrderNo, int versionNo, string masterID, string detailID, decimal quantity, string unit)
        {
            const string sql = @"
                INSERT INTO dbo.DeliveryOrderDetail
                    (DeliveryOrderNo, VersionNo, DeliveryScheduleMasterID, DeliveryScheduleDetailID, Quantity, Unit)
                VALUES
                    (@DeliveryOrderNo, @VersionNo, @DeliveryScheduleMasterID, @DeliveryScheduleDetailID, @Quantity, @Unit);";

            using (var connection = new SqlConnection(connStr))
            using (var command = new SqlCommand(sql, connection))
            {
                AddItemParameters(command, deliveryOrderNo, versionNo, masterID, detailID, quantity, unit);
                connection.Open();
                return command.ExecuteNonQuery() == 1;
            }
        }

        public bool UpdateDeliveryOrderItem(string connStr, string deliveryOrderNo, int versionNo, string masterID, string detailID, decimal quantity, string unit)
        {
            const string sql = @"
                UPDATE dbo.DeliveryOrderDetail
                SET Quantity = @Quantity,
                    Unit = @Unit
                WHERE DeliveryOrderNo = @DeliveryOrderNo
                  AND VersionNo = @VersionNo
                  AND DeliveryScheduleMasterID = @DeliveryScheduleMasterID
                  AND DeliveryScheduleDetailID = @DeliveryScheduleDetailID;";

            using (var connection = new SqlConnection(connStr))
            using (var command = new SqlCommand(sql, connection))
            {
                AddItemParameters(command, deliveryOrderNo, versionNo, masterID, detailID, quantity, unit);
                connection.Open();
                return command.ExecuteNonQuery() == 1;
            }
        }

        public bool DeleteDeliveryOrderItem(string connStr, string deliveryOrderNo, int versionNo, string masterID, string detailID)
        {
            const string sql = @"
                DELETE FROM dbo.DeliveryOrderDetail
                WHERE DeliveryOrderNo = @DeliveryOrderNo
                  AND VersionNo = @VersionNo
                  AND DeliveryScheduleMasterID = @DeliveryScheduleMasterID
                  AND DeliveryScheduleDetailID = @DeliveryScheduleDetailID;";

            using (var connection = new SqlConnection(connStr))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@DeliveryOrderNo", SqlDbType.NVarChar, 20).Value = deliveryOrderNo;
                command.Parameters.Add("@VersionNo", SqlDbType.SmallInt).Value = versionNo;
                command.Parameters.Add("@DeliveryScheduleMasterID", SqlDbType.NVarChar, 20).Value = masterID;
                command.Parameters.Add("@DeliveryScheduleDetailID", SqlDbType.NVarChar, 20).Value = detailID;
                connection.Open();
                return command.ExecuteNonQuery() == 1;
            }
        }

        private static void AddItemParameters(SqlCommand command, string deliveryOrderNo, int versionNo, string masterID, string detailID, decimal quantity, string unit)
        {
            command.Parameters.Add("@DeliveryOrderNo", SqlDbType.NVarChar, 20).Value = deliveryOrderNo;
            command.Parameters.Add("@VersionNo", SqlDbType.SmallInt).Value = versionNo;
            command.Parameters.Add("@DeliveryScheduleMasterID", SqlDbType.NVarChar, 20).Value = masterID;
            command.Parameters.Add("@DeliveryScheduleDetailID", SqlDbType.NVarChar, 20).Value = detailID;
            SqlParameter quantityParameter = command.Parameters.Add("@Quantity", SqlDbType.Decimal);
            quantityParameter.Precision = 18;
            quantityParameter.Scale = 3;
            quantityParameter.Value = quantity;
            command.Parameters.Add("@Unit", SqlDbType.NVarChar, 20).Value = unit;
        }

        public bool CancelDeliveryOrder(string connStr, string deliveryOrderNo, int versionNo, string cancellationReason, string cancelledBy)
        {
            const string sql = @"
                UPDATE dbo.DeliveryOrderMaster
                SET IsCancelled = 1,
                    CancellationReason = @CancellationReason,
                    CancelledOn = GETDATE(),
                    CancelledBy = @CancelledBy
                WHERE DeliveryOrderNo = @DeliveryOrderNo
                  AND VersionNo = @VersionNo
                  AND IsCancelled = 0;";

            using (var connection = new SqlConnection(connStr))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@DeliveryOrderNo", SqlDbType.NVarChar, 20).Value = deliveryOrderNo;
                command.Parameters.Add("@VersionNo", SqlDbType.SmallInt).Value = versionNo;
                command.Parameters.Add("@CancellationReason", SqlDbType.NVarChar, 500).Value = cancellationReason;
                command.Parameters.Add("@CancelledBy", SqlDbType.NVarChar, 50).Value = cancelledBy ?? string.Empty;
                connection.Open();
                return command.ExecuteNonQuery() == 1;
            }
        }
        public DataTable GetDeliveryOrders(string connStr, DateTime startDate, DateTime endDate)
        {
            const string sql = @"
                SELECT DOM.DeliveryOrderNo AS DONo,
                       DOM.VersionNo,
                       COALESCE(TicketSummary.FirstTicketDate, DSM.DeliveryDate) AS DeliveryDate,
                       DSM.CustomerCode,
                       C.CustomerName,
                       DSM.TransporterCode,
                       CT.TransporterName,
                       CASE WHEN DOM.IsCancelled = 1 OR DSM.IsCancelled = 1 THEN 'CANCELLED'
                            WHEN DSM.StatusCode = 'O' THEN 'OPEN'
                            ELSE 'COMPLETED' END AS Status,
                       TicketSummary.WeightTickets,
                       DSM.VehicleNo AS LorryNo,
                       CTD.DriverName,
                       CTD.ContactNo AS DriverContactNo,
                       DSM.DriverNRIC AS ICNo,
                       DOM.CreatedOn,
                       DOM.CreatedBy,
                       DOM.IsCancelled,
                       DOM.CancelledOn,
                       DOM.CancellationReason,
                       DOM.ReusedFromVersionNo,
                       CAST(CASE WHEN DOM.IsCancelled = 1
                                      AND NOT EXISTS
                                      (
                                          SELECT 1 FROM dbo.DeliveryOrderMaster AS ActiveDO
                                          WHERE ActiveDO.DeliveryOrderNo = DOM.DeliveryOrderNo
                                            AND ActiveDO.IsCancelled = 0
                                      )
                                      AND DOM.VersionNo =
                                      (
                                          SELECT MAX(LatestDO.VersionNo)
                                          FROM dbo.DeliveryOrderMaster AS LatestDO
                                          WHERE LatestDO.DeliveryOrderNo = DOM.DeliveryOrderNo
                                      )
                                 THEN 1 ELSE 0 END AS BIT) AS CanReuseDO
                FROM dbo.DeliveryOrderMaster AS DOM
                INNER JOIN dbo.SaleDeliveryScheduleMaster AS DSM
                    ON DSM.DeliveryScheduleMasterID = DOM.DeliveryScheduleMasterID
                OUTER APPLY
                (
                    SELECT MIN(WT.TicketDate) AS FirstTicketDate,
                           STUFF
                           (
                               (
                                   SELECT N', ' + DOWT2.TicketNo
                                   FROM dbo.DeliveryOrderWeightTicket AS DOWT2
                                   WHERE DOWT2.DeliveryOrderNo = DOM.DeliveryOrderNo
                                     AND DOWT2.VersionNo = DOM.VersionNo
                                   ORDER BY DOWT2.TicketNo
                                   FOR XML PATH(''), TYPE
                               ).value('.', 'NVARCHAR(MAX)'),
                               1, 2, N''
                           ) AS WeightTickets
                    FROM dbo.DeliveryOrderWeightTicket AS DOWT
                    INNER JOIN dbo.SaleWeightTicket AS WT ON WT.TicketNo = DOWT.TicketNo
                    WHERE DOWT.DeliveryOrderNo = DOM.DeliveryOrderNo
                      AND DOWT.VersionNo = DOM.VersionNo
                ) AS TicketSummary
                LEFT JOIN dbo.Customer AS C ON C.CustomerCode = DSM.CustomerCode
                LEFT JOIN dbo.CustomerTransporter AS CT
                    ON CT.CustomerCode = DSM.CustomerCode
                   AND CT.TransporterCode = DSM.TransporterCode
                LEFT JOIN dbo.CustomerTransporterDriver AS CTD
                    ON CTD.CustomerCode = DSM.CustomerCode
                   AND CTD.TransporterCode = DSM.TransporterCode
                   AND CTD.DriverNRIC = DSM.DriverNRIC
                WHERE COALESCE(TicketSummary.FirstTicketDate, DSM.DeliveryDate) >= @StartDate
                  AND COALESCE(TicketSummary.FirstTicketDate, DSM.DeliveryDate) < @EndDate
                ORDER BY DOM.DeliveryOrderNo, DOM.VersionNo;";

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

        public DeliveryOrderReportModel GetDeliveryOrderHeader(string connStr, string deliveryOrderNo, int versionNo)
        {
            const string sql = @"
                SELECT DOM.DeliveryOrderNo AS DONo,
                       COALESCE
                       (
                           (SELECT MIN(WT.TicketDate)
                            FROM dbo.DeliveryOrderWeightTicket AS DOWT
                            INNER JOIN dbo.SaleWeightTicket AS WT ON WT.TicketNo = DOWT.TicketNo
                            WHERE DOWT.DeliveryOrderNo = DOM.DeliveryOrderNo
                              AND DOWT.VersionNo = DOM.VersionNo),
                           DSM.DeliveryDate
                       ) AS DeliveryDate,
                       DSM.CustomerCode,
                       C.CustomerName,
                       DSM.VehicleNo AS LorryNo,
                       CTD.DriverName,
                       DSM.DriverNRIC AS ICNo,
                       DOM.IsCancelled,
                       DOM.CancellationReason
                FROM dbo.DeliveryOrderMaster AS DOM
                INNER JOIN dbo.SaleDeliveryScheduleMaster AS DSM
                    ON DSM.DeliveryScheduleMasterID = DOM.DeliveryScheduleMasterID
                LEFT JOIN dbo.Customer AS C ON C.CustomerCode = DSM.CustomerCode
                LEFT JOIN dbo.CustomerTransporterDriver AS CTD
                    ON CTD.CustomerCode = DSM.CustomerCode
                   AND CTD.TransporterCode = DSM.TransporterCode
                   AND CTD.DriverNRIC = DSM.DriverNRIC
                WHERE DOM.DeliveryOrderNo = @DeliveryOrderNo
                  AND DOM.VersionNo = @VersionNo;";

            using (var connection = new SqlConnection(connStr))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@DeliveryOrderNo", SqlDbType.NVarChar, 20).Value = deliveryOrderNo;
                command.Parameters.Add("@VersionNo", SqlDbType.SmallInt).Value = versionNo;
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

        public List<DeliveryOrderReportModel> GetDeliveryOrderReportRows(string connStr, string deliveryOrderNo, int versionNo)
        {
            const string sql = @"
                SELECT DOM.DeliveryOrderNo AS DONo,
                       DOM.CreatedBy,
                       ROW_NUMBER() OVER (ORDER BY DSD.PurchaseOrderNo, DSD.DeliveryScheduleDetailID) AS [LineNo],
                       DSD.DeliveryScheduleMasterID,
                       DSD.DeliveryScheduleDetailID,
                       COALESCE
                       (
                           (SELECT MIN(WT.TicketDate)
                            FROM dbo.DeliveryOrderWeightTicket AS DOWT
                            INNER JOIN dbo.SaleWeightTicket AS WT ON WT.TicketNo = DOWT.TicketNo
                            WHERE DOWT.DeliveryOrderNo = DOM.DeliveryOrderNo
                              AND DOWT.VersionNo = DOM.VersionNo),
                           DSM.DeliveryDate
                       ) AS DeliveryDate,
                       DSM.CustomerCode,
                       C.CustomerName,
                       DSD.MaterialCode AS ItemCode,
                       SM.MaterialName AS [Description],
                       STUFF
                       (
                           (
                               SELECT N', ' + DOWT.TicketNo
                               FROM dbo.DeliveryOrderWeightTicket AS DOWT
                               INNER JOIN dbo.SaleWeightTicket AS WT
                                   ON WT.TicketNo = DOWT.TicketNo
                               WHERE DOWT.DeliveryOrderNo = DOM.DeliveryOrderNo
                                 AND DOWT.VersionNo = DOM.VersionNo
                                 AND WT.DeliveryScheduleMasterID = DSD.DeliveryScheduleMasterID
                                 AND WT.DeliveryScheduleDetailID = DSD.DeliveryScheduleDetailID
                               ORDER BY DOWT.TicketNo
                               FOR XML PATH(''), TYPE
                           ).value('.', 'NVARCHAR(MAX)'),
                           1, 2, N''
                       ) AS TicketNos,
                       DOItem.Quantity,
                       DOItem.Unit,
                       DSM.VehicleNo AS LorryNo,
                       CTD.DriverName,
                       DSM.DriverNRIC AS ICNo,
                       DOM.IsCancelled,
                       DOM.CancellationReason
                FROM dbo.DeliveryOrderMaster AS DOM
                INNER JOIN dbo.DeliveryOrderDetail AS DOItem
                    ON DOItem.DeliveryOrderNo = DOM.DeliveryOrderNo
                   AND DOItem.VersionNo = DOM.VersionNo
                INNER JOIN dbo.SaleDeliveryScheduleDetail AS DSD
                    ON DSD.DeliveryScheduleMasterID = DOItem.DeliveryScheduleMasterID
                   AND DSD.DeliveryScheduleDetailID = DOItem.DeliveryScheduleDetailID
                INNER JOIN dbo.SaleDeliveryScheduleMaster AS DSM
                    ON DSM.DeliveryScheduleMasterID = DSD.DeliveryScheduleMasterID
                LEFT JOIN dbo.Customer AS C ON C.CustomerCode = DSM.CustomerCode
                LEFT JOIN dbo.CustomerTransporterDriver AS CTD
                    ON CTD.CustomerCode = DSM.CustomerCode
                   AND CTD.TransporterCode = DSM.TransporterCode
                   AND CTD.DriverNRIC = DSM.DriverNRIC
                LEFT JOIN dbo.SaleMaterial AS SM ON SM.MaterialCode = DSD.MaterialCode
                WHERE DOM.DeliveryOrderNo = @DeliveryOrderNo
                  AND DOM.VersionNo = @VersionNo
                ORDER BY DSD.PurchaseOrderNo, DSD.DeliveryScheduleDetailID;";

            var rows = new List<DeliveryOrderReportModel>();
            using (var connection = new SqlConnection(connStr))
            using (var command = new SqlCommand(sql, connection))
            {
                command.Parameters.Add("@DeliveryOrderNo", SqlDbType.NVarChar, 20).Value = deliveryOrderNo;
                command.Parameters.Add("@VersionNo", SqlDbType.SmallInt).Value = versionNo;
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
                            CreatedBy = Convert.ToString(reader["CreatedBy"]),
                            LineNo = Convert.ToInt32(reader["LineNo"]),
                            DeliveryDate = Convert.ToDateTime(reader["DeliveryDate"]),
                            CustomerCode = Convert.ToString(reader["CustomerCode"]),
                            CustomerName = Convert.ToString(reader["CustomerName"]),
                            ItemCode = Convert.ToString(reader["ItemCode"]),
                            Description = Convert.ToString(reader["Description"]),
                            TicketNos = Convert.ToString(reader["TicketNos"]),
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

        public List<GatePassReportModel> GetGatePassReportRows(string connStr, string deliveryOrderNo, int versionNo)
        {
            List<DeliveryOrderReportModel> deliveryOrderRows = GetDeliveryOrderReportRows(connStr, deliveryOrderNo, versionNo);
            var gatePassRows = new List<GatePassReportModel>();
            foreach (DeliveryOrderReportModel row in deliveryOrderRows)
            {
                gatePassRows.Add(new GatePassReportModel
                {
                    Date = row.DeliveryDate.Date,
                    SerialNo = row.LineNo.ToString(),
                    ContractorName = row.CustomerName,
                    DriverName = row.DriverName,
                    VehicleNumber = row.LorryNo,
                    OutgoingItem = string.IsNullOrWhiteSpace(row.Description) ? row.ItemCode : row.Description,
                    TicketNos = row.TicketNos,
                    Quantity = row.Quantity,
                    Reason = row.DONo
                });
            }
            return gatePassRows;
        }
    }
}
