USE C21_DB1;

WITH Numbers AS (
    SELECT 1 AS Number -- Anchor
    UNION ALL
    SELECT Number + 1 FROM Numbers WHERE Number < 10 -- Recursive
)

SELECT * FROM Numbers;