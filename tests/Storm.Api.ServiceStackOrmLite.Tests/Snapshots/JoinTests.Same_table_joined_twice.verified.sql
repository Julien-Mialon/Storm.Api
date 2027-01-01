-- Sqlite
SELECT "Order"."Id", creator."Email" AS CreatorEmail, approver."Email" AS ApproverEmail 
FROM "Order" INNER JOIN "Users" "creator" ON ("Order"."CreatorId" = "creator"."Id") LEFT JOIN "Users" "approver" ON ("Order"."ApproverId" = "approver"."Id")
WHERE (approver."IsDeleted" = @0)
--   @0 = 0 (Int32, DbType.Int32)

-- MySql
SELECT `Order`.`Id`, creator.`Email` AS CreatorEmail, approver.`Email` AS ApproverEmail 
FROM `Order` INNER JOIN `Users` `creator` ON (`Order`.`CreatorId` = `creator`.`Id`) LEFT JOIN `Users` `approver` ON (`Order`.`ApproverId` = `approver`.`Id`)
WHERE (approver.`IsDeleted` = @0)
--   @0 = False (Boolean, MySqlDbType.UByte)

-- PostgreSql
SELECT "order"."id", creator."email" AS CreatorEmail, approver."email" AS ApproverEmail 
FROM "order" INNER JOIN "Users" "creator" ON ("order"."creator_id" = "creator"."id") LEFT JOIN "Users" "approver" ON ("order"."approver_id" = "approver"."id")
WHERE (approver."is_deleted" = :0)
--   :0 = False (Boolean, NpgsqlDbType.Boolean)

-- SqlServer
SELECT "Order"."Id", creator."Email" AS CreatorEmail, approver."Email" AS ApproverEmail 
FROM "Order" INNER JOIN "Users" "creator" ON ("Order"."CreatorId" = "creator"."Id") LEFT JOIN "Users" "approver" ON ("Order"."ApproverId" = "approver"."Id")
WHERE (approver."IsDeleted" = @0)
--   @0 = False (Boolean, SqlDbType.Bit)
