USE [RMDWS];
GO

/*
    Resets and initializes the current Delivery Order tables for the
    Weight Ticket based issue flow.

    IMPORTANT: This removes all rows from these four Delivery Order tables:
      dbo.DeliveryOrderDetail
      dbo.DeliveryOrderWeightTicket
      dbo.DeliveryOrderSchedule
      dbo.DeliveryOrderMaster

    It does not drop the legacy dbo.DeliveryOrder table or remove
    SaleDeliveryScheduleDetail.DeliveryOrderNo.

    For a database that already has any of the four tables, set
    @ConfirmReset = 1 only after confirming that resetting their data is intended.
*/
DECLARE @ConfirmReset BIT = 0;

IF @ConfirmReset = 0
   AND
   (
       OBJECT_ID(N'dbo.DeliveryOrderMaster', N'U') IS NOT NULL
       OR OBJECT_ID(N'dbo.DeliveryOrderDetail', N'U') IS NOT NULL
       OR OBJECT_ID(N'dbo.DeliveryOrderSchedule', N'U') IS NOT NULL
       OR OBJECT_ID(N'dbo.DeliveryOrderWeightTicket', N'U') IS NOT NULL
   )
BEGIN
    THROW 51000, 'Delivery Order tables already exist. Review this script and set @ConfirmReset = 1 to reset them.', 1;
END;

IF OBJECT_ID(N'dbo.SaleDeliveryScheduleMaster', N'U') IS NULL
    THROW 51000, 'SaleDeliveryScheduleMaster was not found.', 1;
IF OBJECT_ID(N'dbo.SaleDeliveryScheduleDetail', N'U') IS NULL
    THROW 51000, 'SaleDeliveryScheduleDetail was not found.', 1;
IF OBJECT_ID(N'dbo.SaleWeightTicket', N'U') IS NULL
    THROW 51000, 'SaleWeightTicket was not found.', 1;

SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.DeliveryOrderDetail', N'U') IS NOT NULL
        EXEC sys.sp_executesql N'DROP TABLE dbo.DeliveryOrderDetail;';
    IF OBJECT_ID(N'dbo.DeliveryOrderWeightTicket', N'U') IS NOT NULL
        EXEC sys.sp_executesql N'DROP TABLE dbo.DeliveryOrderWeightTicket;';
    IF OBJECT_ID(N'dbo.DeliveryOrderSchedule', N'U') IS NOT NULL
        EXEC sys.sp_executesql N'DROP TABLE dbo.DeliveryOrderSchedule;';
    IF OBJECT_ID(N'dbo.DeliveryOrderMaster', N'U') IS NOT NULL
        EXEC sys.sp_executesql N'DROP TABLE dbo.DeliveryOrderMaster;';

    EXEC sys.sp_executesql N'
        CREATE TABLE dbo.DeliveryOrderMaster
        (
            DeliveryOrderNo NVARCHAR(20) NOT NULL,
            VersionNo SMALLINT NOT NULL,
            ReusedFromVersionNo SMALLINT NULL,
            DeliveryScheduleMasterID NVARCHAR(20) NOT NULL,
            CreatedOn DATETIME NOT NULL
                CONSTRAINT DF_DeliveryOrderMaster_CreatedOn DEFAULT (GETDATE()),
            CreatedBy NVARCHAR(50) NULL,
            IsCancelled BIT NOT NULL
                CONSTRAINT DF_DeliveryOrderMaster_IsCancelled DEFAULT (0),
            CancellationReason NVARCHAR(500) NULL,
            CancelledOn DATETIME NULL,
            CancelledBy NVARCHAR(50) NULL,
            CONSTRAINT PK_DeliveryOrderMaster
                PRIMARY KEY CLUSTERED (DeliveryOrderNo, VersionNo),
            CONSTRAINT CK_DeliveryOrderMaster_VersionNo CHECK (VersionNo >= 1),
            CONSTRAINT CK_DeliveryOrderMaster_ReusedFromVersionNo
                CHECK (ReusedFromVersionNo IS NULL OR ReusedFromVersionNo < VersionNo),
            CONSTRAINT FK_DeliveryOrderMaster_ReusedFromVersion
                FOREIGN KEY (DeliveryOrderNo, ReusedFromVersionNo)
                REFERENCES dbo.DeliveryOrderMaster (DeliveryOrderNo, VersionNo),
            CONSTRAINT FK_DeliveryOrderMaster_SaleDeliveryScheduleMaster
                FOREIGN KEY (DeliveryScheduleMasterID)
                REFERENCES dbo.SaleDeliveryScheduleMaster (DeliveryScheduleMasterID)
        );';

    EXEC sys.sp_executesql N'
        CREATE TABLE dbo.DeliveryOrderSchedule
        (
            DeliveryOrderNo NVARCHAR(20) NOT NULL,
            VersionNo SMALLINT NOT NULL,
            DeliveryScheduleMasterID NVARCHAR(20) NOT NULL,
            CONSTRAINT PK_DeliveryOrderSchedule
                PRIMARY KEY CLUSTERED (DeliveryOrderNo, VersionNo, DeliveryScheduleMasterID),
            CONSTRAINT FK_DeliveryOrderSchedule_DeliveryOrderMaster
                FOREIGN KEY (DeliveryOrderNo, VersionNo)
                REFERENCES dbo.DeliveryOrderMaster (DeliveryOrderNo, VersionNo),
            CONSTRAINT FK_DeliveryOrderSchedule_SaleDeliveryScheduleMaster
                FOREIGN KEY (DeliveryScheduleMasterID)
                REFERENCES dbo.SaleDeliveryScheduleMaster (DeliveryScheduleMasterID)
        );';

    EXEC sys.sp_executesql N'
        CREATE TABLE dbo.DeliveryOrderWeightTicket
        (
            DeliveryOrderNo NVARCHAR(20) NOT NULL,
            VersionNo SMALLINT NOT NULL,
            TicketNo NVARCHAR(20) NOT NULL,
            CONSTRAINT PK_DeliveryOrderWeightTicket
                PRIMARY KEY CLUSTERED (DeliveryOrderNo, VersionNo, TicketNo),
            CONSTRAINT FK_DeliveryOrderWeightTicket_DeliveryOrderMaster
                FOREIGN KEY (DeliveryOrderNo, VersionNo)
                REFERENCES dbo.DeliveryOrderMaster (DeliveryOrderNo, VersionNo)
        );

        CREATE INDEX IX_DeliveryOrderWeightTicket_TicketNo
            ON dbo.DeliveryOrderWeightTicket (TicketNo, DeliveryOrderNo, VersionNo);';

    EXEC sys.sp_executesql N'
        CREATE TABLE dbo.DeliveryOrderDetail
        (
            DeliveryOrderNo NVARCHAR(20) NOT NULL,
            VersionNo SMALLINT NOT NULL,
            DeliveryScheduleMasterID NVARCHAR(20) NOT NULL,
            DeliveryScheduleDetailID NVARCHAR(20) NOT NULL,
            Quantity DECIMAL(18, 3) NOT NULL,
            Unit NVARCHAR(20) NOT NULL,
            CONSTRAINT PK_DeliveryOrderDetail
                PRIMARY KEY CLUSTERED
                    (DeliveryOrderNo, VersionNo, DeliveryScheduleMasterID, DeliveryScheduleDetailID),
            CONSTRAINT FK_DeliveryOrderDetail_DeliveryOrderSchedule
                FOREIGN KEY (DeliveryOrderNo, VersionNo, DeliveryScheduleMasterID)
                REFERENCES dbo.DeliveryOrderSchedule (DeliveryOrderNo, VersionNo, DeliveryScheduleMasterID),
            CONSTRAINT FK_DeliveryOrderDetail_SaleDeliveryScheduleDetail
                FOREIGN KEY (DeliveryScheduleMasterID, DeliveryScheduleDetailID)
                REFERENCES dbo.SaleDeliveryScheduleDetail
                    (DeliveryScheduleMasterID, DeliveryScheduleDetailID)
        );';

    CREATE UNIQUE INDEX UX_DeliveryOrderMaster_OneActiveNumber
        ON dbo.DeliveryOrderMaster (DeliveryOrderNo)
        WHERE IsCancelled = 0;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;

SELECT N'Delivery Order tables initialized.' AS Result;
