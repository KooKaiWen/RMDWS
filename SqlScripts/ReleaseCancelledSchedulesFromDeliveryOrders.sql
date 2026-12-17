/*
    Allows a sales schedule linked to a cancelled Delivery Order to be issued
    again. The old DeliveryOrderSchedule link is retained for audit history.
    Run against RMDWS. The script is safe to run more than once.
*/
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.DeliveryOrderMaster', N'U') IS NULL
        THROW 51000, 'DeliveryOrderMaster was not found.', 1;
    IF OBJECT_ID(N'dbo.DeliveryOrderSchedule', N'U') IS NULL
        THROW 51000, 'DeliveryOrderSchedule was not found.', 1;

    IF EXISTS
    (
        SELECT 1
        FROM sys.key_constraints AS KC
        INNER JOIN sys.tables AS T ON T.object_id = KC.parent_object_id
        INNER JOIN sys.schemas AS S ON S.schema_id = T.schema_id
        WHERE S.name = N'dbo'
          AND T.name = N'DeliveryOrderSchedule'
          AND KC.name = N'UQ_DeliveryOrderSchedule_Schedule'
          AND KC.type = N'UQ'
    )
    BEGIN
        ALTER TABLE dbo.DeliveryOrderSchedule
            DROP CONSTRAINT UQ_DeliveryOrderSchedule_Schedule;
    END;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
