-- Sqlite
SELECT "Order"."Id", "Order"."CollationId", "Order"."CreatorId", "Order"."ApproverId", "Order"."Total", "Order"."Comment", "Order"."EntityCreatedDate", "Order"."EntityUpdatedDate" 
FROM "Order" LEFT JOIN "Users" ON (("Order"."ApproverId" = "Users"."Id") AND ("Users"."IsDeleted" = @0))
WHERE (("Order"."Total" > @1) AND ("Users"."Email" is null))
ORDER BY "Users"."Email"
LIMIT 10 OFFSET 20
--   @0 = 0 (Int32, DbType.Int32)
--   @1 = 10 (Decimal, DbType.Decimal)

-- MySql
SELECT `Order`.`Id`, `Order`.`CollationId`, `Order`.`CreatorId`, `Order`.`ApproverId`, `Order`.`Total`, `Order`.`Comment`, `Order`.`EntityCreatedDate`, `Order`.`EntityUpdatedDate` 
FROM `Order` LEFT JOIN `Users` ON ((`Order`.`ApproverId` = `Users`.`Id`) AND (`Users`.`IsDeleted` = @0))
WHERE ((`Order`.`Total` > @1) AND (`Users`.`Email` is null))
ORDER BY `Users`.`Email`
LIMIT 10 OFFSET 20
--   @0 = False (Boolean, MySqlDbType.UByte)
--   @1 = 10 (Decimal, MySqlDbType.Decimal)

-- PostgreSql
SELECT "order"."id", "order"."collation_id", "order"."creator_id", "order"."approver_id", "order"."total", "order"."comment", "order"."entity_created_date", "order"."entity_updated_date" 
FROM "order" LEFT JOIN "Users" ON (("order"."approver_id" = "Users"."id") AND ("Users"."is_deleted" = :0))
WHERE (("order"."total" > :1) AND ("Users"."email" is null))
ORDER BY "Users"."email"
LIMIT 10 OFFSET 20
--   :0 = False (Boolean, NpgsqlDbType.Boolean)
--   :1 = 10 (Decimal, NpgsqlDbType.Numeric)

-- SqlServer
SELECT "Order"."Id", "Order"."CollationId", "Order"."CreatorId", "Order"."ApproverId", "Order"."Total", "Order"."Comment", "Order"."EntityCreatedDate", "Order"."EntityUpdatedDate" 
FROM "Order" LEFT JOIN "Users" ON (("Order"."ApproverId" = "Users"."Id") AND ("Users"."IsDeleted" = @0))
WHERE (("Order"."Total" > @1) AND ("Users"."Email" is null))
ORDER BY "Users"."Email" OFFSET 20 ROWS FETCH NEXT 10 ROWS ONLY
--   @0 = False (Boolean, SqlDbType.Bit)
--   @1 = 10 (Decimal, SqlDbType.Decimal, precision 2.0)
