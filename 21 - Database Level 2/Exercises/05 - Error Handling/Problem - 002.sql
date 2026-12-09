-- Task: Write a script with a TRY...CATCH block. 
-- Inside the TRY block, check if a specific vehicle ID (e.g., ModelID = 99999) exists in the MakeModels table. 
-- If it does not exist, use the THROW statement to raise a custom error with a specific error number (e.g., 50001) and message. 
-- Catch the error and print the error message.
USE VehicleMakesDB;

BEGIN TRY
	IF NOT EXISTS(SELECT 1 FROM MakeModels WHERE ModelID = 99999)
		THROW 50001, 'A model with this ID does not exist!', 1;
END TRY
BEGIN CATCH
	SELECT 
		ERROR_NUMBER() AS ErrorNumber,
		ERROR_MESSAGE() AS ErrorMessage,
		ERROR_LINE() AS ErrorLine,
		ERROR_STATE() AS ErrorState,
		ERROR_SEVERITY() AS ErrorSeverity
END CATCH