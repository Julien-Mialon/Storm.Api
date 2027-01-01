-- Sqlite
SELECT COUNT(*) FROM (SELECT 1 AS "one" FROM "Product" "t0" LIMIT 5) "counted"

-- MySql
SELECT COUNT(*) FROM (SELECT 1 AS `one` FROM `Product` `t0` LIMIT 5) `counted`

-- PostgreSql
SELECT COUNT(*) FROM (SELECT 1 AS "one" FROM "product" "t0" LIMIT 5) "counted"

-- SqlServer
SELECT COUNT(*) FROM (SELECT TOP (5) 1 AS [one] FROM [Product] [t0]) [counted]

