-- Sqlite
UPDATE "users" SET "Email" = @p0, "DisplayName" = @p1, "EntityUpdatedDate" = @p2, "UpdatedBy" = @p3 WHERE "Id" = @p4
--   @p0 = String ann@x
--   @p1 = NULL
--   @p2 = String 2027-01-01 09:00:00
--   @p3 = String julie
--   @p4 = Byte[] 0x11111111222233334444555555555555

-- MySql
UPDATE `users` SET `Email` = @p0, `DisplayName` = @p1, `EntityUpdatedDate` = @p2, `UpdatedBy` = @p3 WHERE `Id` = @p4
--   @p0 = String ann@x
--   @p1 = NULL
--   @p2 = DateTime 2027-01-01T09:00:00.0000000
--   @p3 = String julie
--   @p4 = Guid 11111111-2222-3333-4444-555555555555

-- PostgreSql
UPDATE "users" SET "email" = @p0, "display_name" = @p1, "entity_updated_date" = @p2, "updated_by" = @p3 WHERE "id" = @p4
--   @p0 = String ann@x
--   @p1 = NULL
--   @p2 = DateTime 2027-01-01T09:00:00.0000000
--   @p3 = String julie
--   @p4 = Guid 11111111-2222-3333-4444-555555555555

-- SqlServer
UPDATE [users] SET [Email] = @p0, [DisplayName] = @p1, [EntityUpdatedDate] = @p2, [UpdatedBy] = @p3 WHERE [Id] = @p4
--   @p0 = String ann@x
--   @p1 = NULL
--   @p2 = DateTime 2027-01-01T09:00:00.0000000
--   @p3 = String julie
--   @p4 = Guid 11111111-2222-3333-4444-555555555555

