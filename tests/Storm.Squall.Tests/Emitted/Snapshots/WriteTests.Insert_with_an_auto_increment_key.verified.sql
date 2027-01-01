-- Sqlite
INSERT INTO "Product" ("CollationId", "Name", "UnitPrice", "EntityCreatedDate", "EntityUpdatedDate") VALUES (@p0, @p1, @p2, @p3, @p4) RETURNING "Id"
--   @p0 = Byte[] 0x11111111222233334444555555555555
--   @p1 = String Desk
--   @p2 = Double 300
--   @p3 = String 2027-01-01 09:00:00
--   @p4 = NULL

-- MySql
INSERT INTO `Product` (`CollationId`, `Name`, `UnitPrice`, `EntityCreatedDate`, `EntityUpdatedDate`) VALUES (@p0, @p1, @p2, @p3, @p4); SELECT LAST_INSERT_ID()
--   @p0 = Guid 11111111-2222-3333-4444-555555555555
--   @p1 = String Desk
--   @p2 = Decimal 300
--   @p3 = DateTime 2027-01-01T09:00:00.0000000
--   @p4 = NULL

-- PostgreSql
INSERT INTO "product" ("collation_id", "name", "unit_price", "entity_created_date", "entity_updated_date") VALUES (@p0, @p1, @p2, @p3, @p4) RETURNING "id"
--   @p0 = Guid 11111111-2222-3333-4444-555555555555
--   @p1 = String Desk
--   @p2 = Decimal 300
--   @p3 = DateTime 2027-01-01T09:00:00.0000000
--   @p4 = NULL

-- SqlServer
INSERT INTO [Product] ([CollationId], [Name], [UnitPrice], [EntityCreatedDate], [EntityUpdatedDate]) VALUES (@p0, @p1, @p2, @p3, @p4); SELECT CAST(SCOPE_IDENTITY() AS BIGINT)
--   @p0 = Guid 11111111-2222-3333-4444-555555555555
--   @p1 = String Desk
--   @p2 = Decimal 300
--   @p3 = DateTime 2027-01-01T09:00:00.0000000
--   @p4 = NULL

