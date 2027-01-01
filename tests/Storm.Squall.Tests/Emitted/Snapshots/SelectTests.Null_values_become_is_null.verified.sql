-- Sqlite
SELECT "t0"."Id", "t0"."Email", "t0"."DisplayName", "t0"."LoginCount", "t0"."LastLoginDate", "t0"."UpdatedBy", "t0"."DeletedBy", "t0"."IsDeleted", "t0"."EntityCreatedDate", "t0"."EntityUpdatedDate", "t0"."EntityDeletedDate" FROM "users" "t0" WHERE "t0"."DisplayName" IS NULL AND "t0"."LastLoginDate" IS NOT NULL AND "t0"."DeletedBy" IS NULL

-- MySql
SELECT `t0`.`Id`, `t0`.`Email`, `t0`.`DisplayName`, `t0`.`LoginCount`, `t0`.`LastLoginDate`, `t0`.`UpdatedBy`, `t0`.`DeletedBy`, `t0`.`IsDeleted`, `t0`.`EntityCreatedDate`, `t0`.`EntityUpdatedDate`, `t0`.`EntityDeletedDate` FROM `users` `t0` WHERE `t0`.`DisplayName` IS NULL AND `t0`.`LastLoginDate` IS NOT NULL AND `t0`.`DeletedBy` IS NULL

-- PostgreSql
SELECT "t0"."id", "t0"."email", "t0"."display_name", "t0"."login_count", "t0"."last_login_date", "t0"."updated_by", "t0"."deleted_by", "t0"."is_deleted", "t0"."entity_created_date", "t0"."entity_updated_date", "t0"."entity_deleted_date" FROM "users" "t0" WHERE "t0"."display_name" IS NULL AND "t0"."last_login_date" IS NOT NULL AND "t0"."deleted_by" IS NULL

-- SqlServer
SELECT [t0].[Id], [t0].[Email], [t0].[DisplayName], [t0].[LoginCount], [t0].[LastLoginDate], [t0].[UpdatedBy], [t0].[DeletedBy], [t0].[IsDeleted], [t0].[EntityCreatedDate], [t0].[EntityUpdatedDate], [t0].[EntityDeletedDate] FROM [users] [t0] WHERE [t0].[DisplayName] IS NULL AND [t0].[LastLoginDate] IS NOT NULL AND [t0].[DeletedBy] IS NULL

