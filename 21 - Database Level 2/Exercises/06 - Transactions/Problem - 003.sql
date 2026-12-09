-- Task: Write a transaction that attempts to update vehicle data, but includes a business rule validation. 
-- Update the number of doors to 4 for a specific vehicle ID (e.g., ID = 2). 
-- Use an IF condition to check if an unexpected condition occurs (or simulate checking a condition), 
-- and if so, manually trigger a ROLLBACK TRANSACTION and throw/print a custom error message. 
-- Otherwise, COMMIT TRANSACTION.

USE VehicleMakesDB;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    DECLARE @VehicleYear INT;

    SELECT @VehicleYear = [Year]
    FROM dbo.VehicleDetails
    WHERE ID = 2;

    -- Business rule (also catches "not found", since @VehicleYear stays NULL)
    IF @VehicleYear IS NULL OR @VehicleYear < 2000
        THROW 50002, 'Vehicle not found or older than year 2000.', 1;

    UPDATE dbo.VehicleDetails
    SET NumDoors = 4
    WHERE ID = 2;

    COMMIT TRANSACTION;
    PRINT 'Business validation passed, transaction committed.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    PRINT 'Business rule failed or error occurred. Transaction rolled back: ' + ERROR_MESSAGE();
END CATCH;