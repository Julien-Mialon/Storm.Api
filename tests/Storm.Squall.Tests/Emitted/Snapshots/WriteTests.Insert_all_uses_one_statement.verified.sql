-- Sqlite
INSERT INTO "Product" ("CollationId", "Name", "UnitPrice", "EntityCreatedDate", "EntityUpdatedDate") VALUES (@p0, @p1, @p2, @p3, @p4), (@p5, @p6, @p7, @p8, @p9)
--   @p0 = Byte[] 0x11111111222233334444555555555555
--   @p1 = String Desk
--   @p2 = Double 300
--   @p3 = String 2027-01-01 09:00:00
--   @p4 = NULL
--   @p5 = Byte[] 0x11111111222233334444555555555555
--   @p6 = String Pen
--   @p7 = Double 2
--   @p8 = String 2027-01-01 09:00:00
--   @p9 = NULL

-- MySql
INSERT INTO `Product` (`CollationId`, `Name`, `UnitPrice`, `EntityCreatedDate`, `EntityUpdatedDate`) VALUES (@p0, @p1, @p2, @p3, @p4), (@p5, @p6, @p7, @p8, @p9)
--   @p0 = Guid 11111111-2222-3333-4444-555555555555
--   @p1 = String Desk
--   @p2 = Decimal 300
--   @p3 = DateTime 2027-01-01T09:00:00.0000000
--   @p4 = NULL
--   @p5 = Guid 11111111-2222-3333-4444-555555555555
--   @p6 = String Pen
--   @p7 = Decimal 2
--   @p8 = DateTime 2027-01-01T09:00:00.0000000
--   @p9 = NULL

-- PostgreSql
INSERT INTO "product" ("collation_id", "name", "unit_price", "entity_created_date", "entity_updated_date") VALUES (@p0, @p1, @p2, @p3, @p4), (@p5, @p6, @p7, @p8, @p9)
--   @p0 = Guid 11111111-2222-3333-4444-555555555555
--   @p1 = String Desk
--   @p2 = Decimal 300
--   @p3 = DateTime 2027-01-01T09:00:00.0000000
--   @p4 = NULL
--   @p5 = Guid 11111111-2222-3333-4444-555555555555
--   @p6 = String Pen
--   @p7 = Decimal 2
--   @p8 = DateTime 2027-01-01T09:00:00.0000000
--   @p9 = NULL

-- SqlServer
INSERT INTO [Product] ([CollationId], [Name], [UnitPrice], [EntityCreatedDate], [EntityUpdatedDate]) VALUES (@p0, @p1, @p2, @p3, @p4), (@p5, @p6, @p7, @p8, @p9)
--   @p0 = Guid 11111111-2222-3333-4444-555555555555
--   @p1 = String Desk
--   @p2 = Decimal 300
--   @p3 = DateTime 2027-01-01T09:00:00.0000000
--   @p4 = NULL
--   @p5 = Guid 11111111-2222-3333-4444-555555555555
--   @p6 = String Pen
--   @p7 = Decimal 2
--   @p8 = DateTime 2027-01-01T09:00:00.0000000
--   @p9 = NULL

