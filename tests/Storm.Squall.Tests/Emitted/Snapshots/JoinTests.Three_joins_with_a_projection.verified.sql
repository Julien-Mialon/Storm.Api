-- Sqlite
SELECT "t0"."Id", "t1"."Email", "t3"."Name", "t2"."Quantity" FROM "orders" "t0" INNER JOIN "users" "t1" ON "t1"."Id" = "t0"."CreatorId" INNER JOIN "order_lines" "t2" ON "t2"."OrderId" = "t0"."Id" INNER JOIN "Product" "t3" ON "t3"."Id" = "t2"."ProductId" WHERE "t0"."IsDeleted" = @p0 AND "t3"."UnitPrice" > @p1 ORDER BY "t1"."Email"
--   @p0 = Int32 0
--   @p1 = Double 100

-- MySql
SELECT `t0`.`Id`, `t1`.`Email`, `t3`.`Name`, `t2`.`Quantity` FROM `orders` `t0` INNER JOIN `users` `t1` ON `t1`.`Id` = `t0`.`CreatorId` INNER JOIN `order_lines` `t2` ON `t2`.`OrderId` = `t0`.`Id` INNER JOIN `Product` `t3` ON `t3`.`Id` = `t2`.`ProductId` WHERE `t0`.`IsDeleted` = @p0 AND `t3`.`UnitPrice` > @p1 ORDER BY `t1`.`Email`
--   @p0 = Boolean False
--   @p1 = Decimal 100

-- PostgreSql
SELECT "t0"."id", "t1"."email", "t3"."name", "t2"."quantity" FROM "orders" "t0" INNER JOIN "users" "t1" ON "t1"."id" = "t0"."creator_id" INNER JOIN "order_lines" "t2" ON "t2"."order_id" = "t0"."id" INNER JOIN "product" "t3" ON "t3"."id" = "t2"."product_id" WHERE "t0"."is_deleted" = @p0 AND "t3"."unit_price" > @p1 ORDER BY "t1"."email"
--   @p0 = Boolean False
--   @p1 = Decimal 100

-- SqlServer
SELECT [t0].[Id], [t1].[Email], [t3].[Name], [t2].[Quantity] FROM [orders] [t0] INNER JOIN [users] [t1] ON [t1].[Id] = [t0].[CreatorId] INNER JOIN [order_lines] [t2] ON [t2].[OrderId] = [t0].[Id] INNER JOIN [Product] [t3] ON [t3].[Id] = [t2].[ProductId] WHERE [t0].[IsDeleted] = @p0 AND [t3].[UnitPrice] > @p1 ORDER BY [t1].[Email]
--   @p0 = Boolean False
--   @p1 = Decimal 100

