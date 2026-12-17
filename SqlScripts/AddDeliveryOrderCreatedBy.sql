/*
    Adds CreatedBy to existing DeliveryOrderMaster tables.
    New DOs store the signed-in username; existing rows remain NULL because
    their original creator cannot be inferred safely.
*/
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.DeliveryOrderMaster', N'U') IS NULL
        THROW 51000, 'DeliveryOrderMaster was not found.', 1;

    IF COL_LENGTH(N'dbo.DeliveryOrderMaster', N'CreatedBy') IS NULL
    BEGIN
        ALTER TABLE dbo.DeliveryOrderMaster
            ADD CreatedBy NVARCHAR(50) NULL;
    END;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
