-- Sqlite
-- columns chosen from the properties of the target type
SELECT "Id", "Email" 
FROM "Users"
-- explicit columns
SELECT "Id", "DisplayName" AS "Email" 
FROM "Users"

-- MySql
-- columns chosen from the properties of the target type
SELECT `Id`, `Email` 
FROM `Users`
-- explicit columns
SELECT `Id`, `DisplayName` AS `Email` 
FROM `Users`

-- PostgreSql
-- columns chosen from the properties of the target type
SELECT "id", "email" 
FROM "Users"
-- explicit columns
SELECT "id", "display_name" AS "Email" 
FROM "Users"

-- SqlServer
-- columns chosen from the properties of the target type
SELECT "Id", "Email" 
FROM "Users"
-- explicit columns
SELECT "Id", "DisplayName" AS "Email" 
FROM "Users"
