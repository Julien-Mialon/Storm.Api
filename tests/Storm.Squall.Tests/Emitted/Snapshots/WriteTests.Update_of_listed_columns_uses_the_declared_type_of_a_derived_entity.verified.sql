-- Sqlite
UPDATE "trucks" SET "Name" = @p0, "Load" = @p1, "EntityUpdatedDate" = @p2 WHERE "Id" = @p3
--   @p0 = String Truck
--   @p1 = Int32 3
--   @p2 = String 2027-01-01 09:00:00
--   @p3 = Byte[] 0x11111111222233334444555555555555
UPDATE "tankers" SET "Name" = @p0, "Load" = @p1, "Volume" = @p2, "EntityUpdatedDate" = @p3 WHERE "Id" = @p4
--   @p0 = String Tanker
--   @p1 = Int32 4
--   @p2 = Int32 5
--   @p3 = String 2027-01-01 09:00:00
--   @p4 = Byte[] 0x11111111222233334444555555555555
UPDATE "tankers" SET "Name" = @p0, "EntityUpdatedDate" = @p1 WHERE "Id" = @p2
--   @p0 = String Tanker
--   @p1 = String 2027-01-01 09:00:00
--   @p2 = Byte[] 0x11111111222233334444555555555555
UPDATE "vehicles" SET "Name" = @p0, "EntityUpdatedDate" = @p1 WHERE "Id" = @p2
--   @p0 = String Tanker
--   @p1 = String 2027-01-01 09:00:00
--   @p2 = Byte[] 0x11111111222233334444555555555555

-- MySql
UPDATE `trucks` SET `Name` = @p0, `Load` = @p1, `EntityUpdatedDate` = @p2 WHERE `Id` = @p3
--   @p0 = String Truck
--   @p1 = Int32 3
--   @p2 = DateTime 2027-01-01T09:00:00.0000000
--   @p3 = Guid 11111111-2222-3333-4444-555555555555
UPDATE `tankers` SET `Name` = @p0, `Load` = @p1, `Volume` = @p2, `EntityUpdatedDate` = @p3 WHERE `Id` = @p4
--   @p0 = String Tanker
--   @p1 = Int32 4
--   @p2 = Int32 5
--   @p3 = DateTime 2027-01-01T09:00:00.0000000
--   @p4 = Guid 11111111-2222-3333-4444-555555555555
UPDATE `tankers` SET `Name` = @p0, `EntityUpdatedDate` = @p1 WHERE `Id` = @p2
--   @p0 = String Tanker
--   @p1 = DateTime 2027-01-01T09:00:00.0000000
--   @p2 = Guid 11111111-2222-3333-4444-555555555555
UPDATE `vehicles` SET `Name` = @p0, `EntityUpdatedDate` = @p1 WHERE `Id` = @p2
--   @p0 = String Tanker
--   @p1 = DateTime 2027-01-01T09:00:00.0000000
--   @p2 = Guid 11111111-2222-3333-4444-555555555555

-- PostgreSql
UPDATE "trucks" SET "name" = @p0, "load" = @p1, "entity_updated_date" = @p2 WHERE "id" = @p3
--   @p0 = String Truck
--   @p1 = Int32 3
--   @p2 = DateTime 2027-01-01T09:00:00.0000000
--   @p3 = Guid 11111111-2222-3333-4444-555555555555
UPDATE "tankers" SET "name" = @p0, "load" = @p1, "volume" = @p2, "entity_updated_date" = @p3 WHERE "id" = @p4
--   @p0 = String Tanker
--   @p1 = Int32 4
--   @p2 = Int32 5
--   @p3 = DateTime 2027-01-01T09:00:00.0000000
--   @p4 = Guid 11111111-2222-3333-4444-555555555555
UPDATE "tankers" SET "name" = @p0, "entity_updated_date" = @p1 WHERE "id" = @p2
--   @p0 = String Tanker
--   @p1 = DateTime 2027-01-01T09:00:00.0000000
--   @p2 = Guid 11111111-2222-3333-4444-555555555555
UPDATE "vehicles" SET "name" = @p0, "entity_updated_date" = @p1 WHERE "id" = @p2
--   @p0 = String Tanker
--   @p1 = DateTime 2027-01-01T09:00:00.0000000
--   @p2 = Guid 11111111-2222-3333-4444-555555555555

-- SqlServer
UPDATE [trucks] SET [Name] = @p0, [Load] = @p1, [EntityUpdatedDate] = @p2 WHERE [Id] = @p3
--   @p0 = String Truck
--   @p1 = Int32 3
--   @p2 = DateTime 2027-01-01T09:00:00.0000000
--   @p3 = Guid 11111111-2222-3333-4444-555555555555
UPDATE [tankers] SET [Name] = @p0, [Load] = @p1, [Volume] = @p2, [EntityUpdatedDate] = @p3 WHERE [Id] = @p4
--   @p0 = String Tanker
--   @p1 = Int32 4
--   @p2 = Int32 5
--   @p3 = DateTime 2027-01-01T09:00:00.0000000
--   @p4 = Guid 11111111-2222-3333-4444-555555555555
UPDATE [tankers] SET [Name] = @p0, [EntityUpdatedDate] = @p1 WHERE [Id] = @p2
--   @p0 = String Tanker
--   @p1 = DateTime 2027-01-01T09:00:00.0000000
--   @p2 = Guid 11111111-2222-3333-4444-555555555555
UPDATE [vehicles] SET [Name] = @p0, [EntityUpdatedDate] = @p1 WHERE [Id] = @p2
--   @p0 = String Tanker
--   @p1 = DateTime 2027-01-01T09:00:00.0000000
--   @p2 = Guid 11111111-2222-3333-4444-555555555555

