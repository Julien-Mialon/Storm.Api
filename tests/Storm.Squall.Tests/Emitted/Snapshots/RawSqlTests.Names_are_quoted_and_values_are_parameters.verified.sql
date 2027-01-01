-- Sqlite
SELECT "u"."Email", SUM("o"."Total") AS Total
FROM "users" "u" JOIN "orders" "o" ON "o"."CreatorId" = "u"."Id"
WHERE "u"."IsDeleted" = @p0 AND "u"."DisplayName" <> @p1
GROUP BY "u"."Email" HAVING SUM("o"."Total") > @p2
--   @p0 = Int32 0
--   @p1 = String '; DROP TABLE users; --
--   @p2 = Double 100

-- MySql
SELECT `u`.`Email`, SUM(`o`.`Total`) AS Total
FROM `users` `u` JOIN `orders` `o` ON `o`.`CreatorId` = `u`.`Id`
WHERE `u`.`IsDeleted` = @p0 AND `u`.`DisplayName` <> @p1
GROUP BY `u`.`Email` HAVING SUM(`o`.`Total`) > @p2
--   @p0 = Boolean False
--   @p1 = String '; DROP TABLE users; --
--   @p2 = Decimal 100

-- PostgreSql
SELECT "u"."email", SUM("o"."total") AS Total
FROM "users" "u" JOIN "orders" "o" ON "o"."creator_id" = "u"."id"
WHERE "u"."is_deleted" = @p0 AND "u"."display_name" <> @p1
GROUP BY "u"."email" HAVING SUM("o"."total") > @p2
--   @p0 = Boolean False
--   @p1 = String '; DROP TABLE users; --
--   @p2 = Decimal 100

-- SqlServer
SELECT [u].[Email], SUM([o].[Total]) AS Total
FROM [users] [u] JOIN [orders] [o] ON [o].[CreatorId] = [u].[Id]
WHERE [u].[IsDeleted] = @p0 AND [u].[DisplayName] <> @p1
GROUP BY [u].[Email] HAVING SUM([o].[Total]) > @p2
--   @p0 = Boolean False
--   @p1 = String '; DROP TABLE users; --
--   @p2 = Decimal 100

