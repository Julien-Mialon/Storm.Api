-- Sqlite
SELECT "OrderLine"."Id", "OrderLine"."OrderId", "OrderLine"."ProductId", "OrderLine"."Quantity", "OrderLine"."EntityCreatedDate", "OrderLine"."EntityUpdatedDate" 
FROM "OrderLine" INNER JOIN "Order" ON ("OrderLine"."OrderId" = "Order"."Id") INNER JOIN "Users" ON ("Order"."CreatorId" = "Users"."Id") LEFT JOIN "Product" ON ("OrderLine"."ProductId" = "Product"."Id")
WHERE ("Product"."Name" = @0)
--   @0 = 'Book' (String, DbType.String, size 4000)

-- MySql
SELECT `OrderLine`.`Id`, `OrderLine`.`OrderId`, `OrderLine`.`ProductId`, `OrderLine`.`Quantity`, `OrderLine`.`EntityCreatedDate`, `OrderLine`.`EntityUpdatedDate` 
FROM `OrderLine` INNER JOIN `Order` ON (`OrderLine`.`OrderId` = `Order`.`Id`) INNER JOIN `Users` ON (`Order`.`CreatorId` = `Users`.`Id`) LEFT JOIN `Product` ON (`OrderLine`.`ProductId` = `Product`.`Id`)
WHERE (`Product`.`Name` = @0)
--   @0 = 'Book' (String, MySqlDbType.VarChar, size 4)

-- PostgreSql
SELECT "order_line"."id", "order_line"."order_id", "order_line"."product_id", "order_line"."quantity", "order_line"."entity_created_date", "order_line"."entity_updated_date" 
FROM "order_line" INNER JOIN "order" ON ("order_line"."order_id" = "order"."id") INNER JOIN "Users" ON ("order"."creator_id" = "Users"."id") LEFT JOIN "product" ON ("order_line"."product_id" = "product"."id")
WHERE ("product"."name" = :0)
--   :0 = 'Book' (String, NpgsqlDbType.Text, size 4000)

-- SqlServer
SELECT "OrderLine"."Id", "OrderLine"."OrderId", "OrderLine"."ProductId", "OrderLine"."Quantity", "OrderLine"."EntityCreatedDate", "OrderLine"."EntityUpdatedDate" 
FROM "OrderLine" INNER JOIN "Order" ON ("OrderLine"."OrderId" = "Order"."Id") INNER JOIN "Users" ON ("Order"."CreatorId" = "Users"."Id") LEFT JOIN "Product" ON ("OrderLine"."ProductId" = "Product"."Id")
WHERE ("Product"."Name" = @0)
--   @0 = 'Book' (String, SqlDbType.NVarChar)
