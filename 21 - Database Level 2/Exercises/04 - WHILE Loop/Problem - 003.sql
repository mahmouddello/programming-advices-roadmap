-- Task: Write Nested WHILE Loops to analyze cylinder configurations across specific year milestones.
-- Outer loop iterates through years: 2018, 2019, 2020.
-- Inner loop iterates through cylinder options: 4, 6, 8.
-- Inside the inner loop, count how many vehicles exist for that specific Year AND Cylinder count.
-- If the count is greater than 0, print a detailed formatted message showing the matrix combination and count.
USE VehicleMakesDB;

DECLARE @Year INT = 2018;
DECLARE @Cylinders INT;
DECLARE @VehicleCount INT;

WHILE @Year <= 2020
BEGIN
    SET @Cylinders = 4;

    WHILE @Cylinders <= 8
    BEGIN
        SELECT @VehicleCount = COUNT(*)
        FROM VehicleDetails
        WHERE [Year] = @Year AND Engine_Cylinders = @Cylinders;

        IF @VehicleCount > 0
        BEGIN
            PRINT
                'Year: ' + CAST(@Year AS VARCHAR(4)) +
                ' | Cylinders: ' + CAST(@Cylinders AS VARCHAR(2)) +
                ' | Matching Vehicles: ' + CAST(@VehicleCount AS VARCHAR(10));
        END

        SET @Cylinders += 2; -- 4, 6, then 8
    END

    SET @Year += 1;
END