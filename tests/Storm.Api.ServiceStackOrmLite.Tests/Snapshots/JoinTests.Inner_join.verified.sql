-- Sqlite
SELECT "Order"."Id", "Order"."CollationId", "Order"."CreatorId", "Order"."ApproverId", "Order"."Total", "Order"."Comment", "Order"."EntityCreatedDate", "Order"."EntityUpdatedDate" 
FROM "Order" INNER JOIN "Users" ON ("Order"."CreatorId" = "Users"."Id")
WHERE ("Users"."Email" = @0)
--   @0 = 'user@example.com' (String, DbType.String, size 4000)

-- MySql
SELECT `Order`.`Id`, `Order`.`CollationId`, `Order`.`CreatorId`, `Order`.`ApproverId`, `Order`.`Total`, `Order`.`Comment`, `Order`.`EntityCreatedDate`, `Order`.`EntityUpdatedDate` 
FROM `Order` INNER JOIN `Users` ON (`Order`.`CreatorId` = `Users`.`Id`)
WHERE (`Users`.`Email` = @0)
--   @0 = 'user@example.com' (String, MySqlDbType.VarChar, size 16)

-- PostgreSql
SELECT "order"."id", "order"."collation_id", "order"."creator_id", "order"."approver_id", "order"."total", "order"."comment", "order"."entity_created_date", "order"."entity_updated_date" 
FROM "order" INNER JOIN "Users" ON ("order"."creator_id" = "Users"."id")
WHERE ("Users"."email" = :0)
--   :0 = 'user@example.com' (String, NpgsqlDbType.Text, size 4000)

-- SqlServer
SELECT "Order"."Id", "Order"."CollationId", "Order"."CreatorId", "Order"."ApproverId", "Order"."Total", "Order"."Comment", "Order"."EntityCreatedDate", "Order"."EntityUpdatedDate" 
FROM "Order" INNER JOIN "Users" ON ("Order"."CreatorId" = "Users"."Id")
WHERE ("Users"."Email" = @0)
--   @0 = 'user@example.com' (String, SqlDbType.NVarChar)
