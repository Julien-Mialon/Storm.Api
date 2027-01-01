-- Sqlite
SELECT COUNT(*) FROM "users" "t0" WHERE "t0"."IsDeleted" = @p0
--   @p0 = Int32 0

-- MySql
SELECT COUNT(*) FROM `users` `t0` WHERE `t0`.`IsDeleted` = @p0
--   @p0 = Boolean False

-- PostgreSql
SELECT COUNT(*) FROM "users" "t0" WHERE "t0"."is_deleted" = @p0
--   @p0 = Boolean False

-- SqlServer
SELECT COUNT(*) FROM [users] [t0] WHERE [t0].[IsDeleted] = @p0
--   @p0 = Boolean False

