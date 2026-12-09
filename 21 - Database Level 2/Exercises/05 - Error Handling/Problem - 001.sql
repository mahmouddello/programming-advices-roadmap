-- Task: Write a TRY...CATCH block that triggers a conversion error 
-- (for example, trying to convert a non-numeric string to an integer, like SELECT CONVERT(INT, 'ABC');). 
-- Inside the CATCH block, use system error functions (ERROR_MESSAGE, ERROR_NUMBER, and ERROR_LINE) 
-- to display the details of the error.

USE C21_DB1;

BEGIN TRY
	SELECT CONVERT(INT, 'Mahmoud');
END TRY
BEGIN CATCH
	SELECT 
		ERROR_MESSAGE(),
		ERROR_NUMBER(),
		ERROR_LINE()
END CATCH