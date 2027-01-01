-- Sqlite
SELECT "t0"."Id", "t0"."Email", "t0"."DisplayName", "t0"."LoginCount", "t0"."LastLoginDate", "t0"."UpdatedBy", "t0"."DeletedBy", "t0"."IsDeleted", "t0"."EntityCreatedDate", "t0"."EntityUpdatedDate", "t0"."EntityDeletedDate" FROM "users" "t0" WHERE "t0"."Email" LIKE @p0 ESCAPE '!' AND "t0"."DisplayName" LIKE @p1 ESCAPE '!' AND "t0"."Email" LIKE @p2 ESCAPE '!'
--   @p0 = String a!_b%
--   @p1 = String %100!%
--   @p2 = String %![x]!!%

-- MySql
SELECT `t0`.`Id`, `t0`.`Email`, `t0`.`DisplayName`, `t0`.`LoginCount`, `t0`.`LastLoginDate`, `t0`.`UpdatedBy`, `t0`.`DeletedBy`, `t0`.`IsDeleted`, `t0`.`EntityCreatedDate`, `t0`.`EntityUpdatedDate`, `t0`.`EntityDeletedDate` FROM `users` `t0` WHERE `t0`.`Email` LIKE @p0 ESCAPE '!' AND `t0`.`DisplayName` LIKE @p1 ESCAPE '!' AND `t0`.`Email` LIKE @p2 ESCAPE '!'
--   @p0 = String a!_b%
--   @p1 = String %100!%
--   @p2 = String %![x]!!%

-- PostgreSql
SELECT "t0"."id", "t0"."email", "t0"."display_name", "t0"."login_count", "t0"."last_login_date", "t0"."updated_by", "t0"."deleted_by", "t0"."is_deleted", "t0"."entity_created_date", "t0"."entity_updated_date", "t0"."entity_deleted_date" FROM "users" "t0" WHERE "t0"."email" LIKE @p0 ESCAPE '!' AND "t0"."display_name" LIKE @p1 ESCAPE '!' AND "t0"."email" LIKE @p2 ESCAPE '!'
--   @p0 = String a!_b%
--   @p1 = String %100!%
--   @p2 = String %![x]!!%

-- SqlServer
SELECT [t0].[Id], [t0].[Email], [t0].[DisplayName], [t0].[LoginCount], [t0].[LastLoginDate], [t0].[UpdatedBy], [t0].[DeletedBy], [t0].[IsDeleted], [t0].[EntityCreatedDate], [t0].[EntityUpdatedDate], [t0].[EntityDeletedDate] FROM [users] [t0] WHERE [t0].[Email] LIKE @p0 ESCAPE '!' AND [t0].[DisplayName] LIKE @p1 ESCAPE '!' AND [t0].[Email] LIKE @p2 ESCAPE '!'
--   @p0 = String a!_b%
--   @p1 = String %100!%
--   @p2 = String %![x]!!%

