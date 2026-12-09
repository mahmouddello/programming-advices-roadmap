-- Task: Write a WHILE loop that acts as a simple counter starting from 1 up to 10. 
-- Inside the loop, print the counter value, but use a conditional IF statement with a BREAK command 
-- to exit the loop entirely when the counter reaches 5.

DECLARE @Counter INT = 1;

WHILE @Counter < 10
BEGIN
	PRINT 'Counter = ' + CAST(@Counter AS VARCHAR(2))

	IF @Counter = 5
		BREAK
	ELSE
		SET @Counter = @Counter + 1;
END
