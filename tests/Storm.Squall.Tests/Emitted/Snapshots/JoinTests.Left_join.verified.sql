-- Sqlite
SELECT "t0"."Id", "t0"."Email", "t0"."DisplayName", "t0"."LoginCount", "t0"."LastLoginDate", "t0"."UpdatedBy", "t0"."DeletedBy", "t0"."IsDeleted", "t0"."EntityCreatedDate", "t0"."EntityUpdatedDate", "t0"."EntityDeletedDate", "t1"."Id", "t1"."CreatorId", "t1"."ApproverId", "t1"."Status", "t1"."Total", "t1"."IsDeleted", "t1"."EntityCreatedDate", "t1"."EntityUpdatedDate", "t1"."EntityDeletedDate" FROM "users" "t0" LEFT JOIN "orders" "t1" ON "t1"."CreatorId" = "t0"."Id" AND "t1"."IsDeleted" = @p0 WHERE "t1"."Id" IS NULL
--   @p0 = Int32 0

-- MySql
SELECT `t0`.`Id`, `t0`.`Email`, `t0`.`DisplayName`, `t0`.`LoginCount`, `t0`.`LastLoginDate`, `t0`.`UpdatedBy`, `t0`.`DeletedBy`, `t0`.`IsDeleted`, `t0`.`EntityCreatedDate`, `t0`.`EntityUpdatedDate`, `t0`.`EntityDeletedDate`, `t1`.`Id`, `t1`.`CreatorId`, `t1`.`ApproverId`, `t1`.`Status`, `t1`.`Total`, `t1`.`IsDeleted`, `t1`.`EntityCreatedDate`, `t1`.`EntityUpdatedDate`, `t1`.`EntityDeletedDate` FROM `users` `t0` LEFT JOIN `orders` `t1` ON `t1`.`CreatorId` = `t0`.`Id` AND `t1`.`IsDeleted` = @p0 WHERE `t1`.`Id` IS NULL
--   @p0 = Boolean False

-- PostgreSql
SELECT "t0"."id", "t0"."email", "t0"."display_name", "t0"."login_count", "t0"."last_login_date", "t0"."updated_by", "t0"."deleted_by", "t0"."is_deleted", "t0"."entity_created_date", "t0"."entity_updated_date", "t0"."entity_deleted_date", "t1"."id", "t1"."creator_id", "t1"."approver_id", "t1"."status", "t1"."total", "t1"."is_deleted", "t1"."entity_created_date", "t1"."entity_updated_date", "t1"."entity_deleted_date" FROM "users" "t0" LEFT JOIN "orders" "t1" ON "t1"."creator_id" = "t0"."id" AND "t1"."is_deleted" = @p0 WHERE "t1"."id" IS NULL
--   @p0 = Boolean False

-- SqlServer
SELECT [t0].[Id], [t0].[Email], [t0].[DisplayName], [t0].[LoginCount], [t0].[LastLoginDate], [t0].[UpdatedBy], [t0].[DeletedBy], [t0].[IsDeleted], [t0].[EntityCreatedDate], [t0].[EntityUpdatedDate], [t0].[EntityDeletedDate], [t1].[Id], [t1].[CreatorId], [t1].[ApproverId], [t1].[Status], [t1].[Total], [t1].[IsDeleted], [t1].[EntityCreatedDate], [t1].[EntityUpdatedDate], [t1].[EntityDeletedDate] FROM [users] [t0] LEFT JOIN [orders] [t1] ON [t1].[CreatorId] = [t0].[Id] AND [t1].[IsDeleted] = @p0 WHERE [t1].[Id] IS NULL
--   @p0 = Boolean False

