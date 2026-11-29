USE C21_DB1;

DECLARE @StartDate DATE = DATEFROMPARTS(2023, 1, 1);
DECLARE @EndDate DATE = DATEFROMPARTS(2023, 2, 29);

WITH DateSeries AS
(
	SELECT @StartDate AS StartDate -- Anchor
	UNION ALL
	SELECT DATEADD(DAY, 1, StartDate) FROM DateSeries
	WHERE StartDate < @EndDate
)

SELECT * FROM DateSeries;