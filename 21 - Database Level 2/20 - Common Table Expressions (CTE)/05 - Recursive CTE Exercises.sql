
-- Exercise 1: Countdown timer from 10 to 0
WITH CountDownTimer AS
(
	SELECT 10 AS [Second]
	UNION ALL
	SELECT [Second] - 1 FROM CountDownTimer WHERE [Second] > 0
)

SELECT * FROM CountDownTimer;

--	Exercise 2: Number and it's square
WITH NumberSquares AS 
(
	SELECT 1 AS n, 1 AS s
	UNION ALL
	SELECT n + 1, (n + 1) * (n + 1) FROM NumberSquares WHERE  n < 10
)

SELECT * FROM NumberSquares;

-- Exercise 3: Fibonacci
WITH Fibonacci AS
(
	SELECT 0 AS PreviousValue, 1 AS NextValue, 1 AS Position 
	UNION ALL
	SELECT NextValue, PreviousValue + NextValue, Position + 1 FROM Fibonacci WHERE Position < 10
)

SELECT * FROM Fibonacci;