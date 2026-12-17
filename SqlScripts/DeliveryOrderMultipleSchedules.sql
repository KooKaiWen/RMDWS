/*
    Enables one Delivery Order to contain multiple Sale Delivery Schedules.
    Run once against RMDWS after backing up the database.
    Existing links are copied from DeliveryOrderMaster, including legacy duplicate schedule links.
*/
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.DeliveryOrderMaster', N'U') IS NULL
        THROW 51000, 'DeliveryOrderMaster was not found.', 1;
    IF OBJECT_ID(N'dbo.DeliveryOrderDetail', N'U') IS NULL
        THROW 51000, 'DeliveryOrderDetail was not found.', 1;
    IF OBJECT_ID(N'dbo.DeliveryOrderSchedule', N'U') IS NOT NULL
        THROW 51000, 'DeliveryOrderSchedule already exists. Inspect the table before running this script again.', 1;

    CREATE TABLE dbo.DeliveryOrderSchedule
    (
        DeliveryOrderNo NVARCHAR(20) NOT NULL,
        DeliveryScheduleMasterID NVARCHAR(20) NOT NULL,
        CONSTRAINT PK_DeliveryOrderSchedule PRIMARY KEY CLUSTERED
            (DeliveryOrderNo, DeliveryScheduleMasterID),
        CONSTRAINT FK_DeliveryOrderSchedule_DeliveryOrderMaster
            FOREIGN KEY (DeliveryOrderNo)
            REFERENCES dbo.DeliveryOrderMaster (DeliveryOrderNo),
        CONSTRAINT FK_DeliveryOrderSchedule_SaleDeliveryScheduleMaster
            FOREIGN KEY (DeliveryScheduleMasterID)
            REFERENCES dbo.SaleDeliveryScheduleMaster (DeliveryScheduleMasterID)
    );

    INSERT INTO dbo.DeliveryOrderSchedule (DeliveryOrderNo, DeliveryScheduleMasterID)
    SELECT DeliveryOrderNo, DeliveryScheduleMasterID
    FROM dbo.DeliveryOrderMaster;

    ALTER TABLE dbo.DeliveryOrderDetail
        DROP CONSTRAINT FK_DeliveryOrderDetail_DeliveryOrderMaster;

    ALTER TABLE dbo.DeliveryOrderDetail
        ADD CONSTRAINT FK_DeliveryOrderDetail_DeliveryOrderSchedule
        FOREIGN KEY (DeliveryOrderNo, DeliveryScheduleMasterID)
        REFERENCES dbo.DeliveryOrderSchedule (DeliveryOrderNo, DeliveryScheduleMasterID);

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;