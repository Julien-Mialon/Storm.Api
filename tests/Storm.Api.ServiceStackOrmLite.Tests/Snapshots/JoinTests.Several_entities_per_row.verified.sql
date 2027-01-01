-- Sqlite
-- two tables
SELECT "Order".*, 0 EOT, "Users".*, 0 EOT 
FROM "Order" INNER JOIN "Users" ON ("Order"."CreatorId" = "Users"."Id")
-- three tables
SELECT "OrderLine".*, 0 EOT, "Order".*, 0 EOT, "Product".*, 0 EOT 
FROM "OrderLine" INNER JOIN "Order" ON ("OrderLine"."OrderId" = "Order"."Id") LEFT JOIN "Product" ON ("OrderLine"."ProductId" = "Product"."Id")
-- first row
SELECT "Order".*, 0 EOT, "Users".*, 0 EOT 
FROM "Order" INNER JOIN "Users" ON ("Order"."CreatorId" = "Users"."Id")
LIMIT 1

-- MySql
-- two tables
SELECT `Order`.*, 0 EOT, `Users`.*, 0 EOT 
FROM `Order` INNER JOIN `Users` ON (`Order`.`CreatorId` = `Users`.`Id`)
-- three tables
SELECT `OrderLine`.*, 0 EOT, `Order`.*, 0 EOT, `Product`.*, 0 EOT 
FROM `OrderLine` INNER JOIN `Order` ON (`OrderLine`.`OrderId` = `Order`.`Id`) LEFT JOIN `Product` ON (`OrderLine`.`ProductId` = `Product`.`Id`)
-- first row
SELECT `Order`.*, 0 EOT, `Users`.*, 0 EOT 
FROM `Order` INNER JOIN `Users` ON (`Order`.`CreatorId` = `Users`.`Id`)
LIMIT 1

-- PostgreSql
-- two tables
SELECT "order".*, 0 EOT, "Users".*, 0 EOT 
FROM "order" INNER JOIN "Users" ON ("order"."creator_id" = "Users"."id")
-- three tables
SELECT "order_line".*, 0 EOT, "order".*, 0 EOT, "product".*, 0 EOT 
FROM "order_line" INNER JOIN "order" ON ("order_line"."order_id" = "order"."id") LEFT JOIN "product" ON ("order_line"."product_id" = "product"."id")
-- first row
SELECT "order".*, 0 EOT, "Users".*, 0 EOT 
FROM "order" INNER JOIN "Users" ON ("order"."creator_id" = "Users"."id")
LIMIT 1

-- SqlServer
-- two tables
SELECT "Order".*, 0 EOT, "Users".*, 0 EOT 
FROM "Order" INNER JOIN "Users" ON ("Order"."CreatorId" = "Users"."Id")
-- three tables
SELECT "OrderLine".*, 0 EOT, "Order".*, 0 EOT, "Product".*, 0 EOT 
FROM "OrderLine" INNER JOIN "Order" ON ("OrderLine"."OrderId" = "Order"."Id") LEFT JOIN "Product" ON ("OrderLine"."ProductId" = "Product"."Id")
-- first row
SELECT TOP 1 "Order".*, 0 EOT, "Users".*, 0 EOT 
FROM "Order" INNER JOIN "Users" ON ("Order"."CreatorId" = "Users"."Id")
