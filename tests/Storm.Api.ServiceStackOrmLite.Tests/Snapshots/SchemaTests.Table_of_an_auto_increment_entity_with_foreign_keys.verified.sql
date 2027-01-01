-- Sqlite
SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name = 'Order' COLLATE NOCASE
CREATE TABLE "Order" 
(
  "CreatorId" CHAR(36) NOT NULL, 
  "ApproverId" CHAR(36) NULL, 
  "Total" DECIMAL(18,12) NOT NULL, 
  "Comment" NVARCHAR(8000) NULL, 
  "Id" INTEGER PRIMARY KEY AUTOINCREMENT, 
  "CollationId" CHAR(36) NOT NULL, 
  "EntityCreatedDate" VARCHAR(8000) NOT NULL, 
  "EntityUpdatedDate" VARCHAR(8000) NULL, 

  CONSTRAINT "FK_Order_Users_CreatorId" FOREIGN KEY ("CreatorId") REFERENCES "Users" ("Id"), 

  CONSTRAINT "FK_Order_Users_ApproverId" FOREIGN KEY ("ApproverId") REFERENCES "Users" ("Id") 
);

-- MySql
SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'Order' AND TABLE_SCHEMA = 'storm'
CREATE TABLE `Order` 
(
  `CreatorId` CHAR(36) NOT NULL, 
  `ApproverId` CHAR(36) NULL, 
  `Total` DECIMAL(38,6) NOT NULL, 
  `Comment` NVARCHAR(255) NULL, 
  `Id` BIGINT PRIMARY KEY AUTO_INCREMENT, 
  `CollationId` CHAR(36) NOT NULL, 
  `EntityCreatedDate` DATETIME NOT NULL, 
  `EntityUpdatedDate` DATETIME NULL, 

  CONSTRAINT `FK_Order_Users_CreatorId` FOREIGN KEY (`CreatorId`) REFERENCES `Users` (`Id`), 

  CONSTRAINT `FK_Order_Users_ApproverId` FOREIGN KEY (`ApproverId`) REFERENCES `Users` (`Id`) 
);

-- PostgreSql
SELECT COUNT(*) FROM pg_class JOIN pg_catalog.pg_namespace n ON n.oid = pg_class.relnamespace WHERE relname = 'order' AND relkind = 'r' AND nspname = 'public'
CREATE TABLE "order" 
(
  "creator_id" UUID NOT NULL, 
  "approver_id" UUID NULL, 
  "total" DECIMAL(38,6) NOT NULL, 
  "comment" TEXT NULL, 
  "id" bigserial PRIMARY KEY, 
  "collation_id" UUID NOT NULL, 
  "entity_created_date" timestamp NOT NULL, 
  "entity_updated_date" timestamp NULL, 

  CONSTRAINT "FK_order_Users_CreatorId" FOREIGN KEY ("creator_id") REFERENCES "Users" ("id"), 

  CONSTRAINT "FK_order_Users_ApproverId" FOREIGN KEY ("approver_id") REFERENCES "Users" ("id") 
);

-- SqlServer
SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'Order' AND TABLE_SCHEMA <> 'Security'
CREATE TABLE "Order" 
(
  "Id" BIGINT PRIMARY KEY IDENTITY(1,1), 
  "CollationId" UniqueIdentifier NOT NULL, 
  "CreatorId" UniqueIdentifier NOT NULL, 
  "ApproverId" UniqueIdentifier NULL, 
  "Total" DECIMAL(38,6) NOT NULL, 
  "Comment" NVARCHAR(4000) NULL, 
  "EntityCreatedDate" DATETIME NOT NULL, 
  "EntityUpdatedDate" DATETIME NULL, 

  CONSTRAINT "FK_Order_Users_CreatorId" FOREIGN KEY ("CreatorId") REFERENCES "Users" ("Id"), 

  CONSTRAINT "FK_Order_Users_ApproverId" FOREIGN KEY ("ApproverId") REFERENCES "Users" ("Id") 
);
