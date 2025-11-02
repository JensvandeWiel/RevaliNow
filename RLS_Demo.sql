-- =====================================================
-- Row-Level Security (RLS) Demonstration Script
-- =====================================================
-- This script demonstrates RLS by creating three users,
-- a table with sample data, and a security policy that
-- filters data based on the logged-in user.
-- =====================================================

-- A. Create three user accounts that demonstrate different access capabilities
CREATE USER Manager WITHOUT LOGIN;
CREATE USER SalesRep1 WITHOUT LOGIN;
CREATE USER SalesRep2 WITHOUT LOGIN;
GO

-- B. Create a schema and table to hold data
CREATE SCHEMA Sales
GO

CREATE TABLE Sales.Orders
    (
    OrderID int,
    SalesRep nvarchar(50),
    Product nvarchar(50),
    Quantity smallint
    );
GO

-- C. Populate the table with six rows of data
-- (three orders for each sales representative)
INSERT INTO Sales.Orders VALUES (1, 'SalesRep1', 'Valve', 5);
INSERT INTO Sales.Orders VALUES (2, 'SalesRep1', 'Wheel', 2);
INSERT INTO Sales.Orders VALUES (3, 'SalesRep1', 'Valve', 4);
INSERT INTO Sales.Orders VALUES (4, 'SalesRep2', 'Bracket', 2);
INSERT INTO Sales.Orders VALUES (5, 'SalesRep2', 'Wheel', 5);
INSERT INTO Sales.Orders VALUES (6, 'SalesRep2', 'Seat', 5);
GO

-- View the 6 rows in the table
SELECT * FROM Sales.Orders;
GO

-- D. Grant read access on the table to each of the users
GRANT SELECT ON Sales.Orders TO Manager;
GRANT SELECT ON Sales.Orders TO SalesRep1;
GRANT SELECT ON Sales.Orders TO SalesRep2;
GO

-- E. Create a new schema and an inline table-valued function
-- The function returns 1 when:
-- - A row in the SalesRep column matches the current user (@SalesRep = USER_NAME())
-- - OR the user executing the query is the Manager
-- This function serves as a filter for the security policy
CREATE SCHEMA Security;
GO

CREATE FUNCTION Security.tvf_securitypredicate(@SalesRep AS nvarchar(50))
    RETURNS TABLE
WITH SCHEMABINDING
AS
    RETURN SELECT 1 AS tvf_securitypredicate_result
WHERE @SalesRep = USER_NAME() OR USER_NAME() = 'Manager';
GO

-- F. Create a security policy adding the function as a filter predicate
-- STATE = ON enables the policy
CREATE SECURITY POLICY SalesFilter
ADD FILTER PREDICATE Security.tvf_securitypredicate(SalesRep)
ON Sales.Orders
WITH (STATE = ON);
GO

-- G. Grant SELECT permissions to the tvf_securitypredicate function
GRANT SELECT ON Security.tvf_securitypredicate TO Manager;
GRANT SELECT ON Security.tvf_securitypredicate TO SalesRep1;
GRANT SELECT ON Security.tvf_securitypredicate TO SalesRep2;
GO

-- =====================================================
-- H. Test the filtering predicate
-- =====================================================
-- Expected results:
-- - Manager should see all 6 rows
-- - SalesRep1 should only see rows 1, 2, 3 (their sales)
-- - SalesRep2 should only see rows 4, 5, 6 (their sales)

PRINT '--- SalesRep1 View ---';
EXECUTE AS USER = 'SalesRep1';
SELECT * FROM Sales.Orders;
REVERT;
GO

PRINT '--- SalesRep2 View ---';
EXECUTE AS USER = 'SalesRep2';
SELECT * FROM Sales.Orders;
REVERT;
GO

PRINT '--- Manager View (Should see all 6 rows) ---';
EXECUTE AS USER = 'Manager';
SELECT * FROM Sales.Orders;
REVERT;
GO

-- =====================================================
-- I. Disable the security policy
-- =====================================================
-- After disabling, all users with SELECT permission
-- can see all rows in the table
ALTER SECURITY POLICY SalesFilter
WITH (STATE = OFF);
GO

PRINT '--- All users can now see all 6 rows (policy disabled) ---';
EXECUTE AS USER = 'SalesRep1';
SELECT * FROM Sales.Orders;
REVERT;
GO

-- =====================================================
-- J. Clean up resources
-- =====================================================
-- Uncomment the following lines to remove all
-- RLS objects and users created by this script

DROP USER SalesRep1;
DROP USER SalesRep2;
DROP USER Manager;
GO
DROP SECURITY POLICY SalesFilter;
GO
DROP TABLE Sales.Orders;
GO
DROP FUNCTION Security.tvf_securitypredicate;
GO
DROP SCHEMA Security;
GO
DROP SCHEMA Sales;
GO

