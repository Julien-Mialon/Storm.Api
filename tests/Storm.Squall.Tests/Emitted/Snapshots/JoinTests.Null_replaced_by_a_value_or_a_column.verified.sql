-- Sqlite
SELECT COALESCE("t0"."DisplayName", "t0"."Email"), COALESCE("t1"."Total", @p0) FROM "users" "t0" LEFT JOIN "orders" "t1" ON "t1"."CreatorId" = "t0"."Id"
--   @p0 = Double 0

-- MySql
SELECT COALESCE(`t0`.`DisplayName`, `t0`.`Email`), COALESCE(`t1`.`Total`, @p0) FROM `users` `t0` LEFT JOIN `orders` `t1` ON `t1`.`CreatorId` = `t0`.`Id`
--   @p0 = Decimal 0

-- PostgreSql
SELECT COALESCE("t0"."display_name", "t0"."email"), COALESCE("t1"."total", @p0) FROM "users" "t0" LEFT JOIN "orders" "t1" ON "t1"."creator_id" = "t0"."id"
--   @p0 = Decimal 0

-- SqlServer
SELECT COALESCE([t0].[DisplayName], [t0].[Email]), COALESCE([t1].[Total], @p0) FROM [users] [t0] LEFT JOIN [orders] [t1] ON [t1].[CreatorId] = [t0].[Id]
--   @p0 = Decimal 0

