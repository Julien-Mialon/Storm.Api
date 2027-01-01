-- Sqlite
SELECT "t2"."Email" FROM "orders" "t0" INNER JOIN "users" "t1" ON "t1"."Id" = "t0"."CreatorId" INNER JOIN "users" "t2" ON "t2"."Id" = "t0"."ApproverId"

-- MySql
SELECT `t2`.`Email` FROM `orders` `t0` INNER JOIN `users` `t1` ON `t1`.`Id` = `t0`.`CreatorId` INNER JOIN `users` `t2` ON `t2`.`Id` = `t0`.`ApproverId`

-- PostgreSql
SELECT "t2"."email" FROM "orders" "t0" INNER JOIN "users" "t1" ON "t1"."id" = "t0"."creator_id" INNER JOIN "users" "t2" ON "t2"."id" = "t0"."approver_id"

-- SqlServer
SELECT [t2].[Email] FROM [orders] [t0] INNER JOIN [users] [t1] ON [t1].[Id] = [t0].[CreatorId] INNER JOIN [users] [t2] ON [t2].[Id] = [t0].[ApproverId]

