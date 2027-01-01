-- Sqlite
-- missing
SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name = 'OrderLine' COLLATE NOCASE
CREATE TABLE "OrderLine" 
(
  "OrderId" BIGINT NOT NULL, 
  "ProductId" BIGINT NOT NULL, 
  "Quantity" INTEGER NOT NULL, 
  "Id" CHAR(36) PRIMARY KEY, 
  "EntityCreatedDate" VARCHAR(8000) NOT NULL, 
  "EntityUpdatedDate" VARCHAR(8000) NULL, 

  CONSTRAINT "FK_OrderLine_Order_OrderId" FOREIGN KEY ("OrderId") REFERENCES "Order" ("Id") 
);
-- existing
SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name = 'OrderLine' COLLATE NOCASE

-- MySql
-- missing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'OrderLine' AND TABLE_SCHEMA = 'storm'
CREATE TABLE `OrderLine` 
(
  `OrderId` BIGINT NOT NULL, 
  `ProductId` BIGINT NOT NULL, 
  `Quantity` INT(11) NOT NULL, 
  `Id` CHAR(36) PRIMARY KEY, 
  `EntityCreatedDate` DATETIME NOT NULL, 
  `EntityUpdatedDate` DATETIME NULL, 

  CONSTRAINT `FK_OrderLine_Order_OrderId` FOREIGN KEY (`OrderId`) REFERENCES `Order` (`Id`) 
);
-- existing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'OrderLine' AND TABLE_SCHEMA = 'storm'

-- PostgreSql
-- missing
SELECT COUNT(*) FROM pg_class JOIN pg_catalog.pg_namespace n ON n.oid = pg_class.relnamespace WHERE relname = 'order_line' AND relkind = 'r' AND nspname = 'public'
CREATE TABLE "order_line" 
(
  "order_id" BIGINT NOT NULL, 
  "product_id" BIGINT NOT NULL, 
  "quantity" INTEGER NOT NULL, 
  "id" UUID PRIMARY KEY, 
  "entity_created_date" timestamp NOT NULL, 
  "entity_updated_date" timestamp NULL, 

  CONSTRAINT "FK_order_line_order_OrderId" FOREIGN KEY ("order_id") REFERENCES "order" ("id") 
);
-- existing
SELECT COUNT(*) FROM pg_class JOIN pg_catalog.pg_namespace n ON n.oid = pg_class.relnamespace WHERE relname = 'order_line' AND relkind = 'r' AND nspname = 'public'

-- SqlServer
-- missing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'OrderLine' AND TABLE_SCHEMA <> 'Security'
CREATE TABLE "OrderLine" 
(
  "Id" UniqueIdentifier PRIMARY KEY, 
  "OrderId" BIGINT NOT NULL, 
  "ProductId" BIGINT NOT NULL, 
  "Quantity" INTEGER NOT NULL, 
  "EntityCreatedDate" DATETIME NOT NULL, 
  "EntityUpdatedDate" DATETIME NULL, 

  CONSTRAINT "FK_OrderLine_Order_OrderId" FOREIGN KEY ("OrderId") REFERENCES "Order" ("Id") 
);
-- existing
SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'OrderLine' AND TABLE_SCHEMA <> 'Security'
