-- Sqlite
SELECT "OrderLine"."Id", "OrderLine"."OrderId", "OrderLine"."ProductId", "OrderLine"."Quantity", "OrderLine"."EntityCreatedDate", "OrderLine"."EntityUpdatedDate" 
FROM "OrderLine" INNER JOIN "Order" ON
("Order"."Id" = "OrderLine"."OrderId")

-- MySql
SELECT `OrderLine`.`Id`, `OrderLine`.`OrderId`, `OrderLine`.`ProductId`, `OrderLine`.`Quantity`, `OrderLine`.`EntityCreatedDate`, `OrderLine`.`EntityUpdatedDate` 
FROM `OrderLine` INNER JOIN `Order` ON
(`Order`.`Id` = `OrderLine`.`OrderId`)

-- PostgreSql
SELECT "order_line"."id", "order_line"."order_id", "order_line"."product_id", "order_line"."quantity", "order_line"."entity_created_date", "order_line"."entity_updated_date" 
FROM "order_line" INNER JOIN "order" ON
("order"."id" = "order_line"."order_id")

-- SqlServer
SELECT "OrderLine"."Id", "OrderLine"."OrderId", "OrderLine"."ProductId", "OrderLine"."Quantity", "OrderLine"."EntityCreatedDate", "OrderLine"."EntityUpdatedDate" 
FROM "OrderLine" INNER JOIN "Order" ON
("Order"."Id" = "OrderLine"."OrderId")
