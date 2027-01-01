-- Sqlite
UPDATE "users" SET "UpdatedBy" = @p0, "EntityUpdatedDate" = @p1 WHERE "Id" = @p2
--   @p0 = String import
--   @p1 = NULL
--   @p2 = Byte[] 0x11111111222233334444555555555555

-- MySql
UPDATE `users` SET `UpdatedBy` = @p0, `EntityUpdatedDate` = @p1 WHERE `Id` = @p2
--   @p0 = String import
--   @p1 = NULL
--   @p2 = Guid 11111111-2222-3333-4444-555555555555

-- PostgreSql
UPDATE "users" SET "updated_by" = @p0, "entity_updated_date" = @p1 WHERE "id" = @p2
--   @p0 = String import
--   @p1 = NULL
--   @p2 = Guid 11111111-2222-3333-4444-555555555555

-- SqlServer
UPDATE [users] SET [UpdatedBy] = @p0, [EntityUpdatedDate] = @p1 WHERE [Id] = @p2
--   @p0 = String import
--   @p1 = NULL
--   @p2 = Guid 11111111-2222-3333-4444-555555555555

