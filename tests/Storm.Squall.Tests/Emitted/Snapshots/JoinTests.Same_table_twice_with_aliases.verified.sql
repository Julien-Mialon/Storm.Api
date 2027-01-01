-- Sqlite
SELECT "t0"."Id", "creator"."Email", "approver"."Email" FROM "orders" "t0" INNER JOIN "users" "creator" ON "creator"."Id" = "t0"."CreatorId" LEFT JOIN "users" "approver" ON "approver"."Id" = "t0"."ApproverId" AND "approver"."IsDeleted" = @p0 WHERE "t0"."IsDeleted" = @p1 ORDER BY "t0"."Id"
--   @p0 = Int32 0
--   @p1 = Int32 0

-- MySql
SELECT `t0`.`Id`, `creator`.`Email`, `approver`.`Email` FROM `orders` `t0` INNER JOIN `users` `creator` ON `creator`.`Id` = `t0`.`CreatorId` LEFT JOIN `users` `approver` ON `approver`.`Id` = `t0`.`ApproverId` AND `approver`.`IsDeleted` = @p0 WHERE `t0`.`IsDeleted` = @p1 ORDER BY `t0`.`Id`
--   @p0 = Boolean False
--   @p1 = Boolean False

-- PostgreSql
SELECT "t0"."id", "creator"."email", "approver"."email" FROM "orders" "t0" INNER JOIN "users" "creator" ON "creator"."id" = "t0"."creator_id" LEFT JOIN "users" "approver" ON "approver"."id" = "t0"."approver_id" AND "approver"."is_deleted" = @p0 WHERE "t0"."is_deleted" = @p1 ORDER BY "t0"."id"
--   @p0 = Boolean False
--   @p1 = Boolean False

-- SqlServer
SELECT [t0].[Id], [creator].[Email], [approver].[Email] FROM [orders] [t0] INNER JOIN [users] [creator] ON [creator].[Id] = [t0].[CreatorId] LEFT JOIN [users] [approver] ON [approver].[Id] = [t0].[ApproverId] AND [approver].[IsDeleted] = @p0 WHERE [t0].[IsDeleted] = @p1 ORDER BY [t0].[Id]
--   @p0 = Boolean False
--   @p1 = Boolean False

