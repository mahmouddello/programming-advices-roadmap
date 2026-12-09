-- Task: Write a transaction that performs a cascading multi-table operation considering the correct hierarchy.
-- 1. Insert a new model into MakeModels.
-- 2. Insert a sub-model into SubModels linked to that new model.
-- 3. Insert a vehicle record into VehicleDetails linked to that sub-model.
-- Wrap everything in a TRANSACTION with TRY...CATCH.

USE VehicleMakesDB;

DECLARE @ModelID INT, 
		@MakeID INT = 43, -- BMW
		@SubModelID INT;

BEGIN TRY
	BEGIN TRANSACTION;

	-- 1. Insert a new model into MakeModels
	INSERT INTO MakeModels VALUES (@MakeID, 'M320i');
	SET @ModelID = SCOPE_IDENTITY();

	-- 2. Insert a sub-model into SubModels linked to that new model.
	INSERT INTO SubModels VALUES(@ModelID, 'Sport')
	SET @SubModelID = SCOPE_IDENTITY();

	-- 3. Insert a vehicle record into VehicleDetails linked to that sub-model
	INSERT INTO 
	VehicleDetails 
		   (MakeID, ModelID, SubModelID, BodyID, Vehicle_Display_Name, Year, DriveTypeID, FuelTypeID, NumDoors)
	VALUES (@MakeID, @ModelID, @SubModelID, 16, 'BMW M320i Sport 2026', 2026, 21, 14, 2);

	
    COMMIT TRANSACTION;
    PRINT 'Cascading insertion across all hierarchical tables completed successfully.';
END TRY
BEGIN CATCH
	ROLLBACK TRANSACTION;
    PRINT 'Error encountered. Rolled back changes. Error: ' + ERROR_MESSAGE();
END CATCH