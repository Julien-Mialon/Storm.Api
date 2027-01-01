-- Sqlite
SELECT "t7"."Name" FROM "Product" "t0" INNER JOIN "Product" "t1" ON "t1"."Id" = "t0"."Id" INNER JOIN "Product" "t2" ON "t2"."Id" = "t1"."Id" INNER JOIN "Product" "t3" ON "t3"."Id" = "t2"."Id" INNER JOIN "Product" "t4" ON "t4"."Id" = "t3"."Id" INNER JOIN "Product" "t5" ON "t5"."Id" = "t4"."Id" INNER JOIN "Product" "t6" ON "t6"."Id" = "t5"."Id" LEFT JOIN "Product" "t7" ON "t7"."Id" = "t6"."Id"

-- MySql
SELECT `t7`.`Name` FROM `Product` `t0` INNER JOIN `Product` `t1` ON `t1`.`Id` = `t0`.`Id` INNER JOIN `Product` `t2` ON `t2`.`Id` = `t1`.`Id` INNER JOIN `Product` `t3` ON `t3`.`Id` = `t2`.`Id` INNER JOIN `Product` `t4` ON `t4`.`Id` = `t3`.`Id` INNER JOIN `Product` `t5` ON `t5`.`Id` = `t4`.`Id` INNER JOIN `Product` `t6` ON `t6`.`Id` = `t5`.`Id` LEFT JOIN `Product` `t7` ON `t7`.`Id` = `t6`.`Id`

-- PostgreSql
SELECT "t7"."name" FROM "product" "t0" INNER JOIN "product" "t1" ON "t1"."id" = "t0"."id" INNER JOIN "product" "t2" ON "t2"."id" = "t1"."id" INNER JOIN "product" "t3" ON "t3"."id" = "t2"."id" INNER JOIN "product" "t4" ON "t4"."id" = "t3"."id" INNER JOIN "product" "t5" ON "t5"."id" = "t4"."id" INNER JOIN "product" "t6" ON "t6"."id" = "t5"."id" LEFT JOIN "product" "t7" ON "t7"."id" = "t6"."id"

-- SqlServer
SELECT [t7].[Name] FROM [Product] [t0] INNER JOIN [Product] [t1] ON [t1].[Id] = [t0].[Id] INNER JOIN [Product] [t2] ON [t2].[Id] = [t1].[Id] INNER JOIN [Product] [t3] ON [t3].[Id] = [t2].[Id] INNER JOIN [Product] [t4] ON [t4].[Id] = [t3].[Id] INNER JOIN [Product] [t5] ON [t5].[Id] = [t4].[Id] INNER JOIN [Product] [t6] ON [t6].[Id] = [t5].[Id] LEFT JOIN [Product] [t7] ON [t7].[Id] = [t6].[Id]

