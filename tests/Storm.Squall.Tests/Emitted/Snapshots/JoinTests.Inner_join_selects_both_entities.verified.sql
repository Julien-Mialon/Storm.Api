-- Sqlite
SELECT "t0"."Id", "t0"."CreatorId", "t0"."ApproverId", "t0"."Status", "t0"."Total", "t0"."IsDeleted", "t0"."EntityCreatedDate", "t0"."EntityUpdatedDate", "t0"."EntityDeletedDate", "t1"."Id", "t1"."Email", "t1"."DisplayName", "t1"."LoginCount", "t1"."LastLoginDate", "t1"."UpdatedBy", "t1"."DeletedBy", "t1"."IsDeleted", "t1"."EntityCreatedDate", "t1"."EntityUpdatedDate", "t1"."EntityDeletedDate" FROM "orders" "t0" INNER JOIN "users" "t1" ON "t1"."Id" = "t0"."CreatorId"

-- MySql
SELECT `t0`.`Id`, `t0`.`CreatorId`, `t0`.`ApproverId`, `t0`.`Status`, `t0`.`Total`, `t0`.`IsDeleted`, `t0`.`EntityCreatedDate`, `t0`.`EntityUpdatedDate`, `t0`.`EntityDeletedDate`, `t1`.`Id`, `t1`.`Email`, `t1`.`DisplayName`, `t1`.`LoginCount`, `t1`.`LastLoginDate`, `t1`.`UpdatedBy`, `t1`.`DeletedBy`, `t1`.`IsDeleted`, `t1`.`EntityCreatedDate`, `t1`.`EntityUpdatedDate`, `t1`.`EntityDeletedDate` FROM `orders` `t0` INNER JOIN `users` `t1` ON `t1`.`Id` = `t0`.`CreatorId`

-- PostgreSql
SELECT "t0"."id", "t0"."creator_id", "t0"."approver_id", "t0"."status", "t0"."total", "t0"."is_deleted", "t0"."entity_created_date", "t0"."entity_updated_date", "t0"."entity_deleted_date", "t1"."id", "t1"."email", "t1"."display_name", "t1"."login_count", "t1"."last_login_date", "t1"."updated_by", "t1"."deleted_by", "t1"."is_deleted", "t1"."entity_created_date", "t1"."entity_updated_date", "t1"."entity_deleted_date" FROM "orders" "t0" INNER JOIN "users" "t1" ON "t1"."id" = "t0"."creator_id"

-- SqlServer
SELECT [t0].[Id], [t0].[CreatorId], [t0].[ApproverId], [t0].[Status], [t0].[Total], [t0].[IsDeleted], [t0].[EntityCreatedDate], [t0].[EntityUpdatedDate], [t0].[EntityDeletedDate], [t1].[Id], [t1].[Email], [t1].[DisplayName], [t1].[LoginCount], [t1].[LastLoginDate], [t1].[UpdatedBy], [t1].[DeletedBy], [t1].[IsDeleted], [t1].[EntityCreatedDate], [t1].[EntityUpdatedDate], [t1].[EntityDeletedDate] FROM [orders] [t0] INNER JOIN [users] [t1] ON [t1].[Id] = [t0].[CreatorId]

