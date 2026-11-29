USE C21_DB1;

--Using Sub Query
SELECT * FROM
(
    SELECT Department, SUM(Sales) AS TotalSales
    FROM Employees6
    GROUP BY Department
) DepartmentSales;

-- Using CTE
WITH DepartmentSales AS
(
    SELECT Department, SUM(Sales) AS TotalSales
    FROM Employees6
    GROUP BY Department
)

SELECT Department, TotalSales FROM DepartmentSales;
