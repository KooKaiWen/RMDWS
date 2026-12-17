/*
    Creates clean tables for the new Sale Delivery Order flow.
    Existing dbo.DeliveryOrder and SaleDeliveryScheduleDetail.DeliveryOrderNo are left untouched.
    Existing legacy values are intentionally not imported because several are placeholders or
    are assigned to more than one schedule.
*/
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.SaleDeliveryScheduleDetail', N'U') IS NULL
        THROW 51000, 'SaleDeliveryScheduleDetail was not found.', 1;
    IF OBJECT_ID(N'dbo.SaleDeliveryScheduleMaster', N'U') IS NULL
        THROW 51000, 'SaleDeliveryScheduleMaster was not found.', 1;

    IF OBJECT_ID(N'dbo.DeliveryOrderMaster', N'U') IS NOT NULL
       OR OBJECT_ID(N'dbo.DeliveryOrderDetail', N'U') IS NOT NULL
        THROW 51000, 'One or both new Delivery Order tables already exist. Inspect them before running this script again.', 1;

    EXEC sys.sp_executesql N'
        CREATE TABLE dbo.DeliveryOrderMaster
        (
            DeliveryOrderNo NVARCHAR(20) NOT NULL,
            DeliveryScheduleMasterID NVARCHAR(20) NOT NULL,
            CreatedOn DATETIME NOT NULL CONSTRAINT DF_DeliveryOrderMaster_CreatedOn DEFAULT (GETDATE()),
            CreatedBy NVARCHAR(50) NULL,
            CONSTRAINT PK_DeliveryOrderMaster PRIMARY KEY CLUSTERED (DeliveryOrderNo),
            CONSTRAINT UQ_DeliveryOrderMaster_DeliveryOrderNo_Schedule UNIQUE
                (DeliveryOrderNo, DeliveryScheduleMasterID),
            CONSTRAINT FK_DeliveryOrderMaster_SaleDeliveryScheduleMaster
                FOREIGN KEY (DeliveryScheduleMasterID)
                REFERENCES dbo.SaleDeliveryScheduleMaster (DeliveryScheduleMasterID)
        );';

    EXEC sys.sp_executesql N'
        CREATE TABLE dbo.DeliveryOrderDetail
        (
            DeliveryOrderNo NVARCHAR(20) NOT NULL,
            DeliveryScheduleMasterID NVARCHAR(20) NOT NULL,
            DeliveryScheduleDetailID NVARCHAR(20) NOT NULL,
            Quantity DECIMAL(18, 3) NOT NULL,
            Unit NVARCHAR(20) NOT NULL,
            CONSTRAINT PK_DeliveryOrderDetail PRIMARY KEY CLUSTERED
                (DeliveryOrderNo, DeliveryScheduleMasterID, DeliveryScheduleDetailID),
            CONSTRAINT FK_DeliveryOrderDetail_DeliveryOrderMaster
                FOREIGN KEY (DeliveryOrderNo, DeliveryScheduleMasterID)
                REFERENCES dbo.DeliveryOrderMaster (DeliveryOrderNo, DeliveryScheduleMasterID),
            CONSTRAINT FK_DeliveryOrderDetail_SaleDeliveryScheduleDetail
                FOREIGN KEY (DeliveryScheduleMasterID, DeliveryScheduleDetailID)
                REFERENCES dbo.SaleDeliveryScheduleDetail (DeliveryScheduleMasterID, DeliveryScheduleDetailID)
        );';

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
