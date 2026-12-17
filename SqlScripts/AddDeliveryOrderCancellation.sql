/*
    Adds auditable cancellation fields to DeliveryOrderMaster.
    Run once against RMDWS before using the Delivery Order cancellation button.
*/
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.DeliveryOrderMaster', N'U') IS NULL
        THROW 51000, 'DeliveryOrderMaster was not found.', 1;

    IF COL_LENGTH(N'dbo.DeliveryOrderMaster', N'IsCancelled') IS NULL
    BEGIN
        ALTER TABLE dbo.DeliveryOrderMaster
            ADD IsCancelled BIT NOT NULL
                CONSTRAINT DF_DeliveryOrderMaster_IsCancelled DEFAULT (0) WITH VALUES;
    END;

    IF COL_LENGTH(N'dbo.DeliveryOrderMaster', N'CancellationReason') IS NULL
    BEGIN
        ALTER TABLE dbo.DeliveryOrderMaster
            ADD CancellationReason NVARCHAR(500) NULL;
    END;

    IF COL_LENGTH(N'dbo.DeliveryOrderMaster', N'CancelledOn') IS NULL
    BEGIN
        ALTER TABLE dbo.DeliveryOrderMaster
            ADD CancelledOn DATETIME NULL;
    END;

    IF COL_LENGTH(N'dbo.DeliveryOrderMaster', N'CancelledBy') IS NULL
    BEGIN
        ALTER TABLE dbo.DeliveryOrderMaster
            ADD CancelledBy NVARCHAR(50) NULL;
    END;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;