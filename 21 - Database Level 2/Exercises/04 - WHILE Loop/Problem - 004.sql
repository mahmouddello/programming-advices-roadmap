-- Task: Write a script with a WHILE loop that iterates through years from 1957 to 2020.
-- Inside the loop:
-- 1. If the year is 2012, use CONTINUE to skip the print/processing for that specific year.
-- 2. For all other years, calculate the total number of vehicles manufactured in that year.
-- 3. If the total number of vehicles in that year is less than 130, use BREAK to terminate the loop entirely.
-- Otherwise, print the year and the vehicle count.

USE VehicleMakesDB;

DECLARE @Year INT = 1957;
DECLARE @VehicleCount INT;

WHILE @Year <= 2020
BEGIN
	IF @Year = 2012
		CONTINUE
	ELSE
	BEGIN
		SELECT @VehicleCount = COUNT(*) 
		FROM VehicleDetails
		WHERE [Year] = @Year;

		IF @VehicleCount < 130
		BEGIN
			PRINT 
				'Terminating Loop becuase year ' + CAST(@Year AS VARCHAR(4)) +
				' vehicle count is lower than 130: ' + CAST(@VehicleCount AS VARCHAR(10))
			BREAK
		END
			
		IF @VehicleCount > 0
			PRINT 
			'Year: ' + CAST(@Year AS VARCHAR(4)) +
			' Vehicle Count: ' + CAST(@VehicleCount AS VARCHAR(10))
	END

	SET @Year += 1;
END
