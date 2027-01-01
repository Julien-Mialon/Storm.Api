-- Sqlite
SELECT "o"."Id", "o"."CollationId", "o"."CreatorId", "o"."ApproverId", "o"."Total", "o"."Comment", "o"."EntityCreatedDate", "o"."EntityUpdatedDate" 
FROM "Order" "o" INNER JOIN "Users" ON ("o"."CreatorId" = "Users"."Id")
WHERE ("o"."Total" > @0)
--   @0 = 10 (Decimal, DbType.Decimal)

-- MySql
SELECT `o`.`Id`, `o`.`CollationId`, `o`.`CreatorId`, `o`.`ApproverId`, `o`.`Total`, `o`.`Comment`, `o`.`EntityCreatedDate`, `o`.`EntityUpdatedDate` 
FROM `Order` `o` INNER JOIN `Users` ON (`o`.`CreatorId` = `Users`.`Id`)
WHERE (`o`.`Total` > @0)
--   @0 = 10 (Decimal, MySqlDbType.Decimal)

-- PostgreSql
SELECT "o"."id", "o"."collation_id", "o"."creator_id", "o"."approver_id", "o"."total", "o"."comment", "o"."entity_created_date", "o"."entity_updated_date" 
FROM "order" "o" INNER JOIN "Users" ON ("o"."creator_id" = "Users"."id")
WHERE ("o"."total" > :0)
--   :0 = 10 (Decimal, NpgsqlDbType.Numeric)

-- SqlServer
SELECT "o"."Id", "o"."CollationId", "o"."CreatorId", "o"."ApproverId", "o"."Total", "o"."Comment", "o"."EntityCreatedDate", "o"."EntityUpdatedDate" 
FROM "Order" "o" INNER JOIN "Users" ON ("o"."CreatorId" = "Users"."Id")
WHERE ("o"."Total" > @0)
--   @0 = 10 (Decimal, SqlDbType.Decimal, precision 2.0)
