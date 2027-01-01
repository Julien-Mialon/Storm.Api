-- Sqlite
-- x => Sql.In(x.Int, numbers)
SELECT "Id" 
FROM "EveryType"
WHERE (1=0)
-- x => !Sql.In(x.Int, numbers)
SELECT "Id" 
FROM "EveryType"
WHERE NOT ((1=0))
-- x => numbers.Contains(x.Int)
SELECT "Id" 
FROM "EveryType"
WHERE "Int" IN (NULL)

-- MySql
-- x => Sql.In(x.Int, numbers)
SELECT `Id` 
FROM `EveryType`
WHERE (1=0)
-- x => !Sql.In(x.Int, numbers)
SELECT `Id` 
FROM `EveryType`
WHERE NOT ((1=0))
-- x => numbers.Contains(x.Int)
SELECT `Id` 
FROM `EveryType`
WHERE `Int` IN (NULL)

-- PostgreSql
-- x => Sql.In(x.Int, numbers)
SELECT "id" 
FROM "every_type"
WHERE (1=0)
-- x => !Sql.In(x.Int, numbers)
SELECT "id" 
FROM "every_type"
WHERE NOT ((1=0))
-- x => numbers.Contains(x.Int)
SELECT "id" 
FROM "every_type"
WHERE "int" IN (NULL)

-- SqlServer
-- x => Sql.In(x.Int, numbers)
SELECT "Id" 
FROM "EveryType"
WHERE (1=0)
-- x => !Sql.In(x.Int, numbers)
SELECT "Id" 
FROM "EveryType"
WHERE NOT ((1=0))
-- x => numbers.Contains(x.Int)
SELECT "Id" 
FROM "EveryType"
WHERE "Int" IN (NULL)
