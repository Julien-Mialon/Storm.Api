-- Sqlite

-- MySql
ALTER TABLE `order_lines` ADD CONSTRAINT `order_lines_Product_ProductId_Id` FOREIGN KEY (`ProductId`) REFERENCES `Product` (`Id`)
ALTER TABLE `order_lines` DROP FOREIGN KEY `my_key`

-- PostgreSql
ALTER TABLE "order_lines" ADD CONSTRAINT "order_lines_Product_ProductId_Id" FOREIGN KEY ("product_id") REFERENCES "product" ("id")
ALTER TABLE "order_lines" DROP CONSTRAINT "my_key"

-- SqlServer
ALTER TABLE [order_lines] ADD CONSTRAINT [order_lines_Product_ProductId_Id] FOREIGN KEY ([ProductId]) REFERENCES [Product] ([Id])
ALTER TABLE [order_lines] DROP CONSTRAINT [my_key]

