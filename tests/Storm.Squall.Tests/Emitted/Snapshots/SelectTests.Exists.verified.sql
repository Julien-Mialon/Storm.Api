-- Sqlite
SELECT 1 FROM "users" "t0" WHERE "t0"."Email" = @p0 LIMIT 1
--   @p0 = String ann@x

-- MySql
SELECT 1 FROM `users` `t0` WHERE `t0`.`Email` = @p0 LIMIT 1
--   @p0 = String ann@x

-- PostgreSql
SELECT 1 FROM "users" "t0" WHERE "t0"."email" = @p0 LIMIT 1
--   @p0 = String ann@x

-- SqlServer
SELECT TOP (1) 1 FROM [users] [t0] WHERE [t0].[Email] = @p0
--   @p0 = String ann@x

