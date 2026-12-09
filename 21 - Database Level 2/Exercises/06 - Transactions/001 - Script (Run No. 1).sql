-- Simulation of how transaction locks and prevents dirty read from
-- other queries where there's an uncomitted changes.
USE C21_DB1;

BEGIN TRAN;
UPDATE dbo.Accounts 
SET Balance = 500
WHERE AccountID = 1;

-- Run it after you run the other windows
COMMIT;