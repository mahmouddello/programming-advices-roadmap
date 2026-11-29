USE C21_DB1;

/*
	Imagine we have a table named SalesRecords with columns 
	EmployeeID, SaleAmount, and SaleDate. 
	We want to rank the employees based on their total sales.
*/
WITH SalesTotals AS (
    SELECT 
        EmployeeID, 
        SUM(SaleAmount) AS TotalSales
    FROM SalesRecords
    GROUP BY EmployeeID
), -- First, calculate the total sales for each employee, then group by employee id
RankedSales AS (
    SELECT
        EmployeeID,
        TotalSales,
        RANK() OVER (ORDER BY TotalSales DESC) AS SalesRank
    FROM SalesTotals
) -- Second, rank them using RANK() function, and order the employees 
SELECT EmployeeID, TotalSales, SalesRank
FROM RankedSales;
