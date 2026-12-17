/*
    Enables Issue by selected completed Sale Weight Tickets.
    A ticket is associated with its DO for traceability; schedule links remain
    many-to-many so the same schedule may appear on later DOs.
    Run once against RMDWS. Existing DO history is retained.
*/
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'dbo.DeliveryOrderMaster', N'U') IS NULL
        THROW 51000, 'DeliveryOrderMaster was not found.', 1;
    IF OBJECT_ID(N'dbo.DeliveryOrderSchedule', N'U') IS NULL
        THROW 51000, 'DeliveryOrderSchedule was not found.', 1;
    IF OBJECT_ID(N'dbo.SaleWeightTicket', N'U') IS NULL
        THROW 51000, 'SaleWeightTicket was not found.', 1;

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

    IF OBJECT_ID(N'dbo.DeliveryOrderWeightTicket', N'U') IS NULL
    BEGIN
        CREATE TABLE dbo.DeliveryOrderWeightTicket
        (
            DeliveryOrderNo NVARCHAR(20) NOT NULL,
            TicketNo NVARCHAR(20) NOT NULL,
            CONSTRAINT PK_DeliveryOrderWeightTicket
                PRIMARY KEY CLUSTERED (DeliveryOrderNo, TicketNo),
            CONSTRAINT FK_DeliveryOrderWeightTicket_DeliveryOrderMaster
                FOREIGN KEY (DeliveryOrderNo)
                REFERENCES dbo.DeliveryOrderMaster (DeliveryOrderNo)
        );

        CREATE INDEX IX_DeliveryOrderWeightTicket_TicketNo
            ON dbo.DeliveryOrderWeightTicket (TicketNo, DeliveryOrderNo);
    END;

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
