-- Task: Write a T-SQL transaction block using TRY...CATCH to update 
-- the Year of a vehicle in the VehicleDetails table. 
-- For example, update the Year to 2024 where ID = 1. 
-- Ensure that if the operation succeeds, it commits, and if an error occurs, it rolls back.
USE VehicleMakesDB;

BEGIN TRY
	BEGIN TRANSACTION;

	UPDATE VehicleDetails 
	SET [Year] = 2024 
	WHERE ID = 5861231;

	IF @@ROWCOUNT = 0
		THROW 50001, 'No vehicle found with this ID. Nothing was updated.', 1;
	
	COMMIT TRANSACTION;
		PRINT 'Transaction committed successfully.';
END TRY
BEGIN CATCH
	    IF @@TRANCOUNT > 0
			ROLLBACK TRANSACTION;

    PRINT 'An error occurred, the transaction was rolled back.';
    PRINT ERROR_MESSAGE();   -- or use THROW; to re-raise the original error
END CATCH
