-- Sqlite
SELECT last_insert_rowid()
ALTER TABLE "Order" DROP CONSTRAINT "Order_Users_CreatorId_Id";

-- MySql
ALTER TABLE `Order` ADD CONSTRAINT `Order_Users_CreatorId_Id` FOREIGN KEY (`CreatorId`) REFERENCES `Users` (`Id`) ON DELETE NO ACTION ON UPDATE NO ACTION;
ALTER TABLE `Order` DROP FOREIGN KEY `Order_Users_CreatorId_Id`;

-- PostgreSql
ALTER TABLE "order" ADD CONSTRAINT "Order_Users_CreatorId_Id" FOREIGN KEY ("creator_id") REFERENCES "Users" ("id") ON DELETE NO ACTION ON UPDATE NO ACTION;
ALTER TABLE "order" DROP CONSTRAINT "Order_Users_CreatorId_Id";

-- SqlServer
ALTER TABLE "Order" ADD CONSTRAINT "Order_Users_CreatorId_Id" FOREIGN KEY ("CreatorId") REFERENCES "Users" ("Id") ON DELETE NO ACTION ON UPDATE NO ACTION;
ALTER TABLE "Order" DROP CONSTRAINT "Order_Users_CreatorId_Id";
