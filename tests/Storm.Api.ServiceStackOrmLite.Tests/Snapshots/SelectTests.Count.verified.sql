-- Sqlite
SELECT COUNT(*) 
FROM "Users"
WHERE "IsAdmin"=1
-- ordered and limited
SELECT COUNT(*) 
FROM "Users"

-- MySql
SELECT COUNT(*) 
FROM `Users`
WHERE `IsAdmin`=1
-- ordered and limited
SELECT COUNT(*) 
FROM `Users`

-- PostgreSql
SELECT COUNT(*) 
FROM "Users"
WHERE "is_admin"=True
-- ordered and limited
SELECT COUNT(*) 
FROM "Users"

-- SqlServer
SELECT COUNT(*) 
FROM "Users"
WHERE "IsAdmin"=1
-- ordered and limited
SELECT COUNT(*) 
FROM "Users"
