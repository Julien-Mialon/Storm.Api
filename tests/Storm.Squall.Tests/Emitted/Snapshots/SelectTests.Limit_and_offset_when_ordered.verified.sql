-- Sqlite
SELECT "t0"."Id", "t0"."CollationId", "t0"."Name", "t0"."UnitPrice", "t0"."EntityCreatedDate", "t0"."EntityUpdatedDate" FROM "Product" "t0" ORDER BY "t0"."Name" LIMIT 10 OFFSET 20

-- MySql
SELECT `t0`.`Id`, `t0`.`CollationId`, `t0`.`Name`, `t0`.`UnitPrice`, `t0`.`EntityCreatedDate`, `t0`.`EntityUpdatedDate` FROM `Product` `t0` ORDER BY `t0`.`Name` LIMIT 10 OFFSET 20

-- PostgreSql
SELECT "t0"."id", "t0"."collation_id", "t0"."name", "t0"."unit_price", "t0"."entity_created_date", "t0"."entity_updated_date" FROM "product" "t0" ORDER BY "t0"."name" LIMIT 10 OFFSET 20

-- SqlServer
SELECT [t0].[Id], [t0].[CollationId], [t0].[Name], [t0].[UnitPrice], [t0].[EntityCreatedDate], [t0].[EntityUpdatedDate] FROM [Product] [t0] ORDER BY [t0].[Name] OFFSET 20 ROWS FETCH NEXT 10 ROWS ONLY

