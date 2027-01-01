-- Sqlite
SELECT "Order".*, 0 EOT, creator.*, 0 EOT, approver.*, 0 EOT 
FROM "Order" INNER JOIN "Users" "creator" ON ("Order"."CreatorId" = "creator"."Id") LEFT JOIN "Users" "approver" ON ("Order"."ApproverId" = "approver"."Id")

-- MySql
SELECT `Order`.*, 0 EOT, creator.*, 0 EOT, approver.*, 0 EOT 
FROM `Order` INNER JOIN `Users` `creator` ON (`Order`.`CreatorId` = `creator`.`Id`) LEFT JOIN `Users` `approver` ON (`Order`.`ApproverId` = `approver`.`Id`)

-- PostgreSql
SELECT "order".*, 0 EOT, creator.*, 0 EOT, approver.*, 0 EOT 
FROM "order" INNER JOIN "Users" "creator" ON ("order"."creator_id" = "creator"."id") LEFT JOIN "Users" "approver" ON ("order"."approver_id" = "approver"."id")

-- SqlServer
SELECT "Order".*, 0 EOT, creator.*, 0 EOT, approver.*, 0 EOT 
FROM "Order" INNER JOIN "Users" "creator" ON ("Order"."CreatorId" = "creator"."Id") LEFT JOIN "Users" "approver" ON ("Order"."ApproverId" = "approver"."Id")
