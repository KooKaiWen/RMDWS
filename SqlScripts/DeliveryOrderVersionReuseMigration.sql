USE [RMDWS];
GO

/*
    Converts Delivery Order identity to (DeliveryOrderNo, VersionNo) while
    preserving existing records and their child rows. Existing rows become
    VersionNo = 1. Reissued DOs retain the same visible number and increment
    VersionNo.

    Run once against a backed-up database while the application is closed.
*/
SET XACT_ABORT ON;

IF OBJECT_ID(N'dbo.DeliveryOrderMaster', N'U') IS NULL
    THROW 51000, 'dbo.DeliveryOrderMaster was not found.', 1;
IF OBJECT_ID(N'dbo.DeliveryOrderSchedule', N'U') IS NULL
    THROW 51000, 'dbo.DeliveryOrderSchedule was not found.', 1;
IF OBJECT_ID(N'dbo.DeliveryOrderWeightTicket', N'U') IS NULL
    THROW 51000, 'dbo.DeliveryOrderWeightTicket was not found.', 1;
IF OBJECT_ID(N'dbo.DeliveryOrderDetail', N'U') IS NULL
    THROW 51000, 'dbo.DeliveryOrderDetail was not found.', 1;
IF COL_LENGTH(N'dbo.DeliveryOrderMaster', N'VersionNo') IS NOT NULL
    THROW 51000, 'VersionNo already exists. This migration may already have been applied; inspect the schema before continuing.', 1;

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @MasterId INT = OBJECT_ID(N'dbo.DeliveryOrderMaster');
    DECLARE @ScheduleId INT = OBJECT_ID(N'dbo.DeliveryOrderSchedule');
    DECLARE @TicketId INT = OBJECT_ID(N'dbo.DeliveryOrderWeightTicket');
    DECLARE @DetailId INT = OBJECT_ID(N'dbo.DeliveryOrderDetail');
    DECLARE @DropSql NVARCHAR(MAX) = N'';

    /*
       Rebuild every FK owned by these four tables. This avoids duplicate-name
       errors for the legacy schedule/detail-to-sales-schedule constraints and
       lets all DO links be recreated with VersionNo included.
    */
    SELECT @DropSql = @DropSql
        + N'ALTER TABLE ' + QUOTENAME(OBJECT_SCHEMA_NAME(FK.parent_object_id)) + N'.'
        + QUOTENAME(OBJECT_NAME(FK.parent_object_id)) + N' DROP CONSTRAINT '
        + QUOTENAME(FK.name) + N';' + CHAR(13) + CHAR(10)
    FROM sys.foreign_keys AS FK
    WHERE FK.parent_object_id IN (@MasterId, @ScheduleId, @TicketId, @DetailId);

    IF LEN(@DropSql) > 0
        EXEC sys.sp_executesql @DropSql;

    /* Add version 1 to all existing rows before rebuilding their keys. */
    ALTER TABLE dbo.DeliveryOrderMaster
        ADD VersionNo SMALLINT NOT NULL
            CONSTRAINT DF_DeliveryOrderMaster_VersionNo DEFAULT (1) WITH VALUES;
    ALTER TABLE dbo.DeliveryOrderMaster
        ADD ReusedFromVersionNo SMALLINT NULL;
    ALTER TABLE dbo.DeliveryOrderSchedule
        ADD VersionNo SMALLINT NOT NULL
            CONSTRAINT DF_DeliveryOrderSchedule_VersionNo DEFAULT (1) WITH VALUES;
    ALTER TABLE dbo.DeliveryOrderWeightTicket
        ADD VersionNo SMALLINT NOT NULL
            CONSTRAINT DF_DeliveryOrderWeightTicket_VersionNo DEFAULT (1) WITH VALUES;
    ALTER TABLE dbo.DeliveryOrderDetail
        ADD VersionNo SMALLINT NOT NULL
            CONSTRAINT DF_DeliveryOrderDetail_VersionNo DEFAULT (1) WITH VALUES;

    /* Remove existing primary/unique key constraints so composite keys can be created. */
    SET @DropSql = N'';
    SELECT @DropSql = @DropSql
        + N'ALTER TABLE ' + QUOTENAME(OBJECT_SCHEMA_NAME(KC.parent_object_id)) + N'.'
        + QUOTENAME(OBJECT_NAME(KC.parent_object_id)) + N' DROP CONSTRAINT '
        + QUOTENAME(KC.name) + N';' + CHAR(13) + CHAR(10)
    FROM sys.key_constraints AS KC
    WHERE KC.parent_object_id IN (@MasterId, @ScheduleId, @TicketId, @DetailId)
      AND KC.type IN ('PK', 'UQ');

    IF LEN(@DropSql) > 0
        EXEC sys.sp_executesql @DropSql;

    ALTER TABLE dbo.DeliveryOrderMaster
        ADD CONSTRAINT PK_DeliveryOrderMaster
            PRIMARY KEY CLUSTERED (DeliveryOrderNo, VersionNo),
        CONSTRAINT CK_DeliveryOrderMaster_VersionNo
            CHECK (VersionNo >= 1),
        CONSTRAINT CK_DeliveryOrderMaster_ReusedFromVersionNo
            CHECK (ReusedFromVersionNo IS NULL OR ReusedFromVersionNo < VersionNo),
        CONSTRAINT FK_DeliveryOrderMaster_ReusedFromVersion
            FOREIGN KEY (DeliveryOrderNo, ReusedFromVersionNo)
            REFERENCES dbo.DeliveryOrderMaster (DeliveryOrderNo, VersionNo),
        CONSTRAINT FK_DeliveryOrderMaster_SaleDeliveryScheduleMaster
            FOREIGN KEY (DeliveryScheduleMasterID)
            REFERENCES dbo.SaleDeliveryScheduleMaster (DeliveryScheduleMasterID);

    ALTER TABLE dbo.DeliveryOrderSchedule
        ADD CONSTRAINT PK_DeliveryOrderSchedule
            PRIMARY KEY CLUSTERED (DeliveryOrderNo, VersionNo, DeliveryScheduleMasterID),
        CONSTRAINT FK_DeliveryOrderSchedule_DeliveryOrderMaster
            FOREIGN KEY (DeliveryOrderNo, VersionNo)
            REFERENCES dbo.DeliveryOrderMaster (DeliveryOrderNo, VersionNo),
        CONSTRAINT FK_DeliveryOrderSchedule_SaleDeliveryScheduleMaster
            FOREIGN KEY (DeliveryScheduleMasterID)
            REFERENCES dbo.SaleDeliveryScheduleMaster (DeliveryScheduleMasterID);

    ALTER TABLE dbo.DeliveryOrderWeightTicket
        ADD CONSTRAINT PK_DeliveryOrderWeightTicket
            PRIMARY KEY CLUSTERED (DeliveryOrderNo, VersionNo, TicketNo),
        CONSTRAINT FK_DeliveryOrderWeightTicket_DeliveryOrderMaster
            FOREIGN KEY (DeliveryOrderNo, VersionNo)
            REFERENCES dbo.DeliveryOrderMaster (DeliveryOrderNo, VersionNo);

    ALTER TABLE dbo.DeliveryOrderDetail
        ADD CONSTRAINT PK_DeliveryOrderDetail
            PRIMARY KEY CLUSTERED
                (DeliveryOrderNo, VersionNo, DeliveryScheduleMasterID, DeliveryScheduleDetailID),
        CONSTRAINT FK_DeliveryOrderDetail_DeliveryOrderSchedule
            FOREIGN KEY (DeliveryOrderNo, VersionNo, DeliveryScheduleMasterID)
            REFERENCES dbo.DeliveryOrderSchedule
                (DeliveryOrderNo, VersionNo, DeliveryScheduleMasterID),
        CONSTRAINT FK_DeliveryOrderDetail_SaleDeliveryScheduleDetail
            FOREIGN KEY (DeliveryScheduleMasterID, DeliveryScheduleDetailID)
            REFERENCES dbo.SaleDeliveryScheduleDetail
                (DeliveryScheduleMasterID, DeliveryScheduleDetailID);

    CREATE UNIQUE INDEX UX_DeliveryOrderMaster_OneActiveNumber
        ON dbo.DeliveryOrderMaster (DeliveryOrderNo)
        WHERE IsCancelled = 0;

    IF EXISTS
    (
        SELECT 1 FROM sys.indexes
        WHERE object_id = @TicketId AND name = N'IX_DeliveryOrderWeightTicket_TicketNo'
    )
        DROP INDEX IX_DeliveryOrderWeightTicket_TicketNo ON dbo.DeliveryOrderWeightTicket;

    CREATE INDEX IX_DeliveryOrderWeightTicket_TicketNo
        ON dbo.DeliveryOrderWeightTicket (TicketNo, DeliveryOrderNo, VersionNo);

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;

SELECT N'Delivery Order version migration completed. Existing records are VersionNo 1.' AS Result;
GO
